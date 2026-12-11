using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Reflection;

namespace QL_CaPhe.DAO
{
    public enum DeleteResult { NotFound, Deleted, StoppedSelling, HasHistory }

    public static class DanhMucDAO
    {
        private static readonly HashSet<string> upgraded = new HashSet<string>();
        private static readonly object schemaLock = new object();

        public static void EnsureSchema()
        {
            string key = DBConnect.conStr;
            lock (schemaLock)
            {
                if (upgraded.Contains(key)) return;
                using (var connection = new SqlConnection(key))
                using (var command = connection.CreateCommand())
                {
                    connection.Open();
                    command.CommandText = "SELECT COUNT(*) FROM sys.columns c JOIN sys.tables t ON t.object_id=c.object_id JOIN sys.schemas s ON s.schema_id=t.schema_id WHERE s.name=N'dbo' AND c.name=N'DaXoa';";
                    if (Convert.ToInt32(command.ExecuteScalar()) > 0)
                    {
                        using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Database.restore_schema.sql"))
                        using (var reader = new StreamReader(stream)) command.CommandText = reader.ReadToEnd();
                        command.CommandTimeout = 60;
                        command.ExecuteNonQuery();
                    }
                    command.CommandText = @"
CREATE OR ALTER TRIGGER dbo.trg_ChiTietHoaDon_TinhTien
ON dbo.ChiTietHoaDon AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    IF TRIGGER_NESTLEVEL(OBJECT_ID('dbo.trg_ChiTietHoaDon_TinhTien')) > 1 RETURN;
    UPDATE ct SET ThanhTien = CASE WHEN ISNULL(i.ThanhTien, 0) > 0 THEN i.ThanhTien ELSE ISNULL(ct.SoLuong, 0) * ISNULL(sp.GiaBan, 0) END
    FROM dbo.ChiTietHoaDon ct
    JOIN inserted i ON i.MaHoaDon = ct.MaHoaDon AND i.MaSanPham = ct.MaSanPham
    JOIN dbo.SanPham sp ON sp.MaSanPham = ct.MaSanPham;
    UPDATE hd SET TongTien = ISNULL((
        SELECT SUM(ct.ThanhTien) FROM dbo.ChiTietHoaDon ct WHERE ct.MaHoaDon = hd.MaHoaDon), 0)
    FROM dbo.HoaDon hd
    JOIN (SELECT MaHoaDon FROM inserted UNION SELECT MaHoaDon FROM deleted) changed
        ON changed.MaHoaDon = hd.MaHoaDon;
END;";
                    command.ExecuteNonQuery();
                }
                upgraded.Add(key);
            }
        }

        public static DataTable Read(string sql, params SqlParameter[] parameters)
        {
            using (var connection = new SqlConnection(DBConnect.conStr))
            using (var command = new SqlCommand(sql, connection))
            {
                if (parameters != null && parameters.Length > 0) command.Parameters.AddRange(parameters);
                var table = new DataTable();
                using (var adapter = new SqlDataAdapter(command)) adapter.Fill(table);
                return table;
            }
        }

        public static string NextCode(string table)
        {
            if (table != "NhanVien" && table != "SanPham" && table != "NhaCungCap" && table != "NguyenLieu" && table != "CaLam" && table != "HoaDon" && table != "PhieuNhap" && table != "BangLuong")
                throw new ArgumentException("Danh mục không hợp lệ.");
            using (var connection = new SqlConnection(DBConnect.conStr))
            using (var command = new SqlCommand("pc_TimMaTiepTheo", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@table", SqlDbType.VarChar, 50).Value = table;
                command.Parameters.Add("@id", SqlDbType.VarChar, 10).Direction = ParameterDirection.Output;
                connection.Open();
                command.ExecuteNonQuery();
                return Convert.ToString(command.Parameters["@id"].Value);
            }
        }

        public static DeleteResult Delete(string table, string code)
        {
            EnsureSchema();
            string id, references;
            switch (table)
            {
                case "NhanVien":
                    id = "MaNhanVien";
                    references = "EXISTS (SELECT 1 FROM BangLuong WHERE MaNhanVien=@id) OR " +
                        "EXISTS (SELECT 1 FROM ChiTietCaLam WHERE MaNhanVien=@id) OR " +
                        "EXISTS (SELECT 1 FROM HoaDon WHERE MaNhanVien=@id) OR " +
                        "EXISTS (SELECT 1 FROM PhieuNhap WHERE MaNhanVien=@id)";
                    break;
                case "SanPham":
                    id = "MaSanPham";
                    references = "EXISTS (SELECT 1 FROM ChiTietHoaDon WHERE MaSanPham=@id)";
                    break;
                case "NhaCungCap":
                    id = "MaNhaCungCap";
                    references = "EXISTS (SELECT 1 FROM PhieuNhap WHERE MaNhaCungCap=@id)";
                    break;
                case "NguyenLieu":
                    id = "MaNguyenLieu";
                    references = "EXISTS (SELECT 1 FROM ChiTietPhieuNhap WHERE MaNguyenLieu=@id) OR EXISTS (SELECT 1 FROM NguyenLieu WHERE MaNguyenLieu=@id AND ISNULL(SoLuongTon,0)>0)";
                    break;
                case "CaLam":
                    id = "MaCaLam";
                    references = "EXISTS (SELECT 1 FROM ChiTietCaLam WHERE MaCaLam=@id)";
                    break;
                case "LoaiSanPham":
                    id = "MaLoai";
                    references = "EXISTS (SELECT 1 FROM SanPham WHERE MaLoai=@id)";
                    break;
                case "ChucVu":
                    id = "MaChucVu";
                    references = "EXISTS (SELECT 1 FROM NhanVien WHERE MaChucVu=@id) OR EXISTS (SELECT 1 FROM TaiKhoan WHERE MaChucVu=@id)";
                    break;
                default: throw new ArgumentException("Danh mục không hợp lệ.");
            }
            using (var connection = new SqlConnection(DBConnect.conStr))
            {
                connection.Open();
                string relatedAction = table == "SanPham"
                    ? "UPDATE dbo.SanPham SET TrangThai=N'Tạm ngưng' WHERE MaSanPham=@id; SELECT 2;"
                    : table == "NhaCungCap"
                    ? "UPDATE dbo.NhaCungCap SET DiaChi=CASE WHEN DiaChi LIKE N'%[[]Ngừng SD]' THEN DiaChi ELSE LEFT(ISNULL(DiaChi,N''),185) + N' [Ngừng SD]' END WHERE MaNhaCungCap=@id; SELECT 2;"
                    : "SELECT 3;";
                using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                using (var command = new SqlCommand(
                    "IF NOT EXISTS (SELECT 1 FROM dbo." + table + " WITH (UPDLOCK,HOLDLOCK) WHERE " + id + "=@id) SELECT 0; " +
                    "ELSE IF " + references + " BEGIN " + relatedAction + " END " +
                    "ELSE BEGIN DELETE FROM dbo." + table + " WHERE " + id + "=@id; SELECT 1; END", connection, transaction))
                {
                    command.Parameters.Add("@id", SqlDbType.VarChar, 10).Value = code;
                    var result = (DeleteResult)Convert.ToInt32(command.ExecuteScalar());
                    transaction.Commit();
                    return result;
                }
            }
        }

        public static int SetEmployeeEmployment(string code, bool retired)
        {
            EnsureSchema();
            using (var connection = new SqlConnection(DBConnect.conStr))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                using (var command = new SqlCommand(@"
                    IF @retired=1 AND EXISTS (SELECT 1 FROM NhanVien WITH (UPDLOCK,HOLDLOCK) WHERE MaNhanVien=@id AND NgayVaoLam>@today)
                        THROW 50002, N'Ngày nghỉ không được trước ngày vào làm. Vui lòng chọn ngày nghỉ trong thông tin chi tiết.', 1;
                    UPDATE NhanVien SET NgayNghi=CASE WHEN @retired=1 THEN @today ELSE NULL END
                    WHERE MaNhanVien=@id AND ((@retired=1 AND (NgayNghi IS NULL OR NgayNghi>@today)) OR (@retired=0 AND NgayNghi<=@today));
                    SELECT @@ROWCOUNT;", connection, transaction))
                {
                    command.Parameters.Add("@id", SqlDbType.VarChar, 10).Value = code;
                    command.Parameters.Add("@retired", SqlDbType.Bit).Value = retired;
                    command.Parameters.Add("@today", SqlDbType.Date).Value = DateTime.Today;
                    int count = Convert.ToInt32(command.ExecuteScalar());
                    transaction.Commit(); return count;
                }
            }
        }

        public static int SaveEmployee(string code, string name, DateTime? birth, bool? gender,
            string address, DateTime? start, DateTime? end, string role)
        {
            EnsureSchema();
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(role))
                throw new ArgumentException("Vui lòng nhập tên và chọn chức vụ.");
            if (start.HasValue && end.HasValue && end.Value.Date < start.Value.Date)
                throw new ArgumentException("Ngày nghỉ không được trước ngày vào làm.");
            string sql = code == null
                ? "INSERT NhanVien (TenNhanVien,NgaySinh,GioiTinh,DiaChi,NgayVaoLam,NgayNghi,MaChucVu) VALUES (@name,@birth,@gender,@address,@start,@end,@role); SELECT @@ROWCOUNT;"
                : "UPDATE NhanVien SET TenNhanVien=@name,NgaySinh=@birth,GioiTinh=@gender,DiaChi=@address,NgayVaoLam=@start,NgayNghi=@end,MaChucVu=@role WHERE MaNhanVien=@id; SELECT @@ROWCOUNT;";
            using (var connection = new SqlConnection(DBConnect.conStr))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@name", SqlDbType.NVarChar, 200).Value = name.Trim();
                command.Parameters.Add("@birth", SqlDbType.Date).Value = (object)birth ?? DBNull.Value;
                command.Parameters.Add("@gender", SqlDbType.Bit).Value = (object)gender ?? DBNull.Value;
                command.Parameters.Add("@address", SqlDbType.NVarChar, 200).Value = address ?? "";
                command.Parameters.Add("@start", SqlDbType.Date).Value = (object)start ?? DBNull.Value;
                command.Parameters.Add("@end", SqlDbType.Date).Value = (object)end ?? DBNull.Value;
                command.Parameters.Add("@role", SqlDbType.VarChar, 10).Value = role;
                if (code != null) command.Parameters.Add("@id", SqlDbType.VarChar, 10).Value = code;
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public static int SaveProduct(string code, string name, int price, string type, string status)
        {
            EnsureSchema();
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(type) || string.IsNullOrWhiteSpace(status))
                throw new ArgumentException("Vui lòng nhập tên, chọn loại và trạng thái sản phẩm.");
            if (price < 0) throw new ArgumentException("Giá bán phải lớn hơn hoặc bằng 0.");
            string cleanStatus = status.Trim();
            if (cleanStatus.Length > 10) cleanStatus = cleanStatus.Substring(0, 10);
            string sql = code == null
                ? "INSERT SanPham (TenSanPham,GiaBan,MaLoai,TrangThai) VALUES (@name,@price,@type,@status); SELECT @@ROWCOUNT;"
                : "UPDATE SanPham SET TenSanPham=@name,GiaBan=@price,MaLoai=@type,TrangThai=@status WHERE MaSanPham=@id; SELECT @@ROWCOUNT;";
            using (var connection = new SqlConnection(DBConnect.conStr))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@name", SqlDbType.NVarChar, 200).Value = name.Trim();
                command.Parameters.Add("@price", SqlDbType.Int).Value = price;
                command.Parameters.Add("@type", SqlDbType.VarChar, 10).Value = type;
                command.Parameters.Add("@status", SqlDbType.NVarChar, 10).Value = cleanStatus;
                if (code != null) command.Parameters.Add("@id", SqlDbType.VarChar, 10).Value = code;
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public static int SaveIngredient(string code, string name, string unit, string origin, int stock)
        {
            EnsureSchema();
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Vui lòng nhập tên nguyên liệu.");
            if (stock < 0) throw new ArgumentException("Số lượng tồn không được âm.");
            string fullName = NguyenLieuDAO.FormatNameWithUnit(name, unit);
            int finalStock = code == null ? 0 : stock;
            string sql = code == null
                ? "INSERT NguyenLieu (TenNguyenLieu,XuatXu,SoLuongTon) VALUES (@name,@origin,@stock); SELECT @@ROWCOUNT;"
                : "UPDATE NguyenLieu SET TenNguyenLieu=@name,XuatXu=@origin,SoLuongTon=@stock WHERE MaNguyenLieu=@id; SELECT @@ROWCOUNT;";
            using (var connection = new SqlConnection(DBConnect.conStr))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = fullName;
                command.Parameters.Add("@origin", SqlDbType.NVarChar, 30).Value = (origin ?? "Việt Nam").Trim();
                command.Parameters.Add("@stock", SqlDbType.Int).Value = finalStock;
                if (code != null) command.Parameters.Add("@id", SqlDbType.VarChar, 10).Value = code;
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public static int SaveShift(string code, TimeSpan start, TimeSpan end, int hours)
        {
            EnsureSchema();
            if (hours <= 0 || hours > 24) throw new ArgumentException("Tổng giờ ca làm phải từ 1 đến 24 giờ.");
            string sql = string.IsNullOrWhiteSpace(code)
                ? "INSERT CaLam (GioBatDau,GioKetThuc,TongGio) VALUES (@start,@end,@hours); SELECT @@ROWCOUNT;"
                : "UPDATE CaLam SET GioBatDau=@start,GioKetThuc=@end,TongGio=@hours WHERE MaCaLam=@id; SELECT @@ROWCOUNT;";
            using (var connection = new SqlConnection(DBConnect.conStr))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@start", SqlDbType.Time).Value = start;
                command.Parameters.Add("@end", SqlDbType.Time).Value = end;
                command.Parameters.Add("@hours", SqlDbType.Int).Value = hours;
                if (!string.IsNullOrWhiteSpace(code)) command.Parameters.Add("@id", SqlDbType.VarChar, 10).Value = code;
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public static int SaveProductCategory(string code, string name)
        {
            EnsureSchema();
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Vui lòng nhập tên loại sản phẩm.");
            string cleanName = name.Trim();
            if (cleanName.Length > 20) cleanName = cleanName.Substring(0, 20);
            string id = string.IsNullOrWhiteSpace(code) ? ("L" + DateTime.Now.ToString("mmssfff")) : code.Trim();
            if (id.Length > 10) id = id.Substring(0, 10);
            using (var connection = new SqlConnection(DBConnect.conStr))
            using (var command = new SqlCommand(@"
                IF EXISTS (SELECT 1 FROM LoaiSanPham WHERE MaLoai=@id)
                    UPDATE LoaiSanPham SET TenLoai=@name WHERE MaLoai=@id;
                ELSE
                    INSERT LoaiSanPham(MaLoai,TenLoai) VALUES(@id,@name);
                SELECT @@ROWCOUNT;", connection))
            {
                command.Parameters.Add("@id", SqlDbType.VarChar, 10).Value = id;
                command.Parameters.Add("@name", SqlDbType.NVarChar, 20).Value = cleanName;
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public static int SaveRole(string code, string name, int hourlyRate)
        {
            EnsureSchema();
            if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(name) || hourlyRate <= 0)
                throw new ArgumentException("Vui lòng nhập mã, tên chức vụ và mức lương theo giờ lớn hơn 0.");
            string cleanName = name.Trim();
            if (cleanName.Length > 20) cleanName = cleanName.Substring(0, 20);
            using (var connection = new SqlConnection(DBConnect.conStr))
            using (var command = new SqlCommand(@"
                IF EXISTS (SELECT 1 FROM ChucVu WHERE MaChucVu=@id)
                    UPDATE ChucVu SET TenChucVu=@name, LuongCoBan=@rate WHERE MaChucVu=@id;
                ELSE
                    INSERT ChucVu(MaChucVu,TenChucVu,LuongCoBan) VALUES(@id,@name,@rate);
                SELECT @@ROWCOUNT;", connection))
            {
                command.Parameters.Add("@id", SqlDbType.VarChar, 10).Value = code.Trim();
                command.Parameters.Add("@name", SqlDbType.NVarChar, 20).Value = cleanName;
                command.Parameters.Add("@rate", SqlDbType.Int).Value = hourlyRate;
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public static int SaveAccount(string username, string password, string role, bool locked)
        {
            EnsureSchema();
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(role))
                throw new ArgumentException("Vui lòng nhập tên đăng nhập, mật khẩu và chọn chức vụ.");
            string cleanPass = password.StartsWith("LOCKED:") ? password.Substring(7) : password;
            string storedPass = locked ? ("LOCKED:" + cleanPass) : cleanPass;
            if (storedPass.Length > 50) throw new ArgumentException("Mật khẩu vượt quá độ dài cho phép.");
            using (var connection = new SqlConnection(DBConnect.conStr))
            using (var command = new SqlCommand(@"
                IF EXISTS (SELECT 1 FROM TaiKhoan WHERE TenDangNhap=@u)
                    UPDATE TaiKhoan SET MatKhau=@p, MaChucVu=@r WHERE TenDangNhap=@u;
                ELSE
                    INSERT TaiKhoan(TenDangNhap,MatKhau,MaChucVu) VALUES(@u,@p,@r);
                SELECT @@ROWCOUNT;", connection))
            {
                command.Parameters.Add("@u", SqlDbType.VarChar, 50).Value = username.Trim();
                command.Parameters.Add("@p", SqlDbType.VarChar, 50).Value = storedPass;
                command.Parameters.Add("@r", SqlDbType.VarChar, 10).Value = role.Trim();
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }
    }
}
