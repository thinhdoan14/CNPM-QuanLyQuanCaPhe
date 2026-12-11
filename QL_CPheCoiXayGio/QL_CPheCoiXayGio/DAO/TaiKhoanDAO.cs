using System;
using System.Data;
using System.Data.SqlClient;

namespace QL_CaPhe.DAO
{
    class TaiKhoanDAO
    {
        public bool CheckPrimaryKey(string primaryKey)
        {
            using (var con = new SqlConnection(DBConnect.conStr))
            using (var cmd = new SqlCommand("SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap=@u;", con))
            {
                cmd.Parameters.Add("@u", SqlDbType.VarChar, 50).Value = primaryKey ?? "";
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public bool checkDangNhapHople(string tenTK, string Password)
        {
            using (var con = new SqlConnection(DBConnect.conStr))
            using (var cmd = new SqlCommand("SELECT MatKhau, MaChucVu FROM TaiKhoan WHERE TenDangNhap = @username;", con))
            {
                cmd.Parameters.Add(new SqlParameter("@username", SqlDbType.VarChar, 50) { Value = tenTK ?? "" });
                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) return false;
                    string storedPassword = reader.IsDBNull(0) ? "" : reader.GetString(0);
                    string maChucVu = reader.IsDBNull(1) ? "" : reader.GetString(1);
                    if (storedPassword.StartsWith("LOCKED:", StringComparison.OrdinalIgnoreCase))
                        throw new InvalidOperationException("Tài khoản đã bị khóa hoặc ngừng cấp quyền truy cập. Vui lòng liên hệ Quản lý cửa hàng.");
                    if (storedPassword == Password)
                    {
                        Properties.Settings.Default.LoaiTK = maChucVu;
                        Properties.Settings.Default.Username = tenTK;
                        Properties.Settings.Default.Save();
                        return true;
                    }
                }
            }
            return false;
        }

        public static DataTable LayDSTaiKhoan()
        {
            DataTable raw = DanhMucDAO.Read("SELECT tk.TenDangNhap AS TenTaiKhoan, tk.MatKhau, tk.MaChucVu AS LoaiTaiKhoan, ISNULL(cv.TenChucVu, tk.MaChucVu) AS TenChucVu FROM TaiKhoan tk LEFT JOIN ChucVu cv ON cv.MaChucVu = tk.MaChucVu ORDER BY tk.TenDangNhap;");
            var dt = new DataTable();
            dt.Columns.Add("TenTaiKhoan", typeof(string));
            dt.Columns.Add("LoaiTaiKhoan", typeof(string));
            dt.Columns.Add("TenChucVu", typeof(string));
            dt.Columns.Add("TrangThai", typeof(string));
            foreach (DataRow r in raw.Rows)
            {
                string pass = Convert.ToString(r["MatKhau"]);
                bool locked = pass.StartsWith("LOCKED:", StringComparison.OrdinalIgnoreCase);
                dt.Rows.Add(
                    Convert.ToString(r["TenTaiKhoan"]),
                    Convert.ToString(r["LoaiTaiKhoan"]),
                    Convert.ToString(r["TenChucVu"]),
                    locked ? "Đã khóa" : "Hoạt động");
            }
            return dt;
        }

        public static void LuuTaiKhoan(string user, string pass, string role, bool locked, bool editing)
        {
            if (string.IsNullOrWhiteSpace(user)) throw new ArgumentException("Vui lòng nhập tên đăng nhập.");
            string cleanPass = pass;
            if (editing && string.IsNullOrWhiteSpace(cleanPass))
            {
                DataTable existing = DanhMucDAO.Read("SELECT MatKhau FROM TaiKhoan WHERE TenDangNhap=@u;", new SqlParameter("@u", user.Trim()));
                if (existing.Rows.Count > 0)
                {
                    cleanPass = Convert.ToString(existing.Rows[0][0]);
                    if (cleanPass.StartsWith("LOCKED:", StringComparison.OrdinalIgnoreCase))
                        cleanPass = cleanPass.Substring(7);
                }
                else cleanPass = "123";
            }
            if (string.IsNullOrWhiteSpace(cleanPass)) cleanPass = "123";
            DanhMucDAO.SaveAccount(user.Trim(), cleanPass.Trim(), string.IsNullOrWhiteSpace(role) ? "BH" : role.Trim(), locked);
        }

        public static void XoaTaiKhoan(string user)
        {
            if (string.Equals(user, "admin", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Không thể xóa tài khoản quản trị mặc định (admin).");
            using (var con = new SqlConnection(DBConnect.conStr))
            using (var cmd = new SqlCommand("DELETE FROM TaiKhoan WHERE TenDangNhap=@u;", con))
            {
                cmd.Parameters.Add("@u", SqlDbType.VarChar, 50).Value = user;
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
