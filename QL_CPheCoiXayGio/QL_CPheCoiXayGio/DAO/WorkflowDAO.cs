using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace QL_CaPhe.DAO
{
    public static class WorkflowDAO
    {
        private static SqlCommand Command(SqlConnection connection, SqlTransaction transaction, string sql, params object[] values)
        {
            var command = new SqlCommand(sql, connection, transaction);
            for (int i = 0; i < values.Length; i++) command.Parameters.AddWithValue("@p" + i, values[i] ?? DBNull.Value);
            return command;
        }

        private static T Atomic<T>(Func<SqlConnection, SqlTransaction, T> work)
        {
            using (var connection = new SqlConnection(DBConnect.conStr))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    T result = work(connection, transaction);
                    transaction.Commit();
                    return result;
                }
            }
        }

        private static void Lock(SqlConnection connection, SqlTransaction transaction, string resource)
        {
            using (var command = Command(connection, transaction, @"DECLARE @result int;
                EXEC @result=sys.sp_getapplock @Resource=@p0,@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=10000;
                IF @result<0 THROW 51010, N'Có thao tác khác đang xử lý. Vui lòng thử lại.',1;", resource)) command.ExecuteNonQuery();
        }

        private static string NextCode(SqlConnection connection, SqlTransaction transaction, string table)
        {
            using (var command = new SqlCommand("pc_TimMaTiepTheo", connection, transaction))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@table", SqlDbType.VarChar, 20).Value = table;
                command.Parameters.Add("@id", SqlDbType.VarChar, 10).Direction = ParameterDirection.Output;
                command.ExecuteNonQuery();
                return Convert.ToString(command.Parameters["@id"].Value);
            }
        }

        private static string Employee(SqlConnection connection, SqlTransaction transaction, string code, string role, DateTime day)
        {
            string sql = string.IsNullOrEmpty(role) || role == "QL"
                ? @"SELECT TenNhanVien FROM NhanVien WITH (UPDLOCK,HOLDLOCK)
                    WHERE MaNhanVien=@p0 AND (NgayVaoLam IS NULL OR NgayVaoLam<=@p2)
                    AND (NgayNghi IS NULL OR NgayNghi>@p2);"
                : @"SELECT TenNhanVien FROM NhanVien WITH (UPDLOCK,HOLDLOCK)
                    WHERE MaNhanVien=@p0 AND MaChucVu=@p1 AND (NgayVaoLam IS NULL OR NgayVaoLam<=@p2)
                    AND (NgayNghi IS NULL OR NgayNghi>@p2);";
            using (var command = Command(connection, transaction, sql, code, role ?? "", day.Date))
            {
                object name = command.ExecuteScalar();
                if (name == null || name == DBNull.Value) throw new InvalidOperationException("Nhân viên không thuộc chức vụ phù hợp hoặc không làm việc trong ngày đã chọn.");
                return Convert.ToString(name);
            }
        }

        public static int ValidateLines(IList<WorkflowLine> lines, bool import)
        {
            if (lines == null || lines.Count == 0) throw new InvalidOperationException("Phiếu phải có ít nhất một mặt hàng.");
            var codes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            int total = 0;
            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line.Code) || line.Code.Length > 10 || !codes.Add(line.Code)) throw new InvalidOperationException("Mã mặt hàng thiếu hoặc bị trùng trong phiếu.");
                if (line.Quantity <= 0 || line.UnitPrice < 0 || (import && line.UnitPrice == 0)) throw new InvalidOperationException("Số lượng phải lớn hơn 0 và đơn giá phải hợp lệ.");
                if (line.StoredAmount.HasValue || (line.Note ?? "").Length > 500) throw new InvalidOperationException("Thông tin chi tiết phiếu không hợp lệ.");
                total = checked(total + line.Amount);
            }
            return total;
        }

        private static void CheckProducts(SqlConnection connection, SqlTransaction transaction, IList<WorkflowLine> lines)
        {
            foreach (var line in lines)
            {
                using (var command = Command(connection, transaction, "SELECT GiaBan FROM SanPham WITH (UPDLOCK,HOLDLOCK) WHERE MaSanPham=@p0 AND TrangThai=N'Đang bán';", line.Code))
                {
                    object price = command.ExecuteScalar();
                    if (price == null || price == DBNull.Value || Convert.ToInt32(price) != line.UnitPrice)
                        throw new InvalidOperationException("Món " + line.Name + " đã hết/ngừng bán hoặc thay đổi giá. Vui lòng kiểm tra và sửa đơn trước khi thanh toán.");
                }
            }
        }

        public static WorkflowReceipt PreviewSale(string employee, IList<WorkflowLine> lines, string tableCode = null)
        {
            ValidateLines(lines, false);
            return Atomic((connection, transaction) =>
            {
                string name = Employee(connection, transaction, employee, "BH", DateTime.Today);
                CheckProducts(connection, transaction, lines);
                return new WorkflowReceipt
                {
                    Title = "HÓA ĐƠN KIỂM TRA",
                    Code = "CHƯA THANH TOÁN",
                    Date = DateTime.Now,
                    Employee = name,
                    Party = PaymentConfirmation.FormatTable(tableCode),
                    Lines = lines.ToList(),
                    Note = "Khách kiểm tra món, số lượng và tổng tiền. Đóng cửa sổ để sửa lại hóa đơn nếu có sai sót."
                };
            });
        }

        public static string SaveDraftSale(string employee, IList<WorkflowLine> lines, string tableCode = null, string existingCode = null)
        {
            int total = ValidateLines(lines, false);
            string note = "Pending;Ban=" + (string.IsNullOrWhiteSpace(tableCode) ? "MangDi" : tableCode.Trim());
            return Atomic((connection, transaction) =>
            {
                Lock(connection, transaction, "CoiXayGio.HoaDon");
                Employee(connection, transaction, employee, "BH", DateTime.Today);
                CheckProducts(connection, transaction, lines);
                string code = existingCode;
                if (string.IsNullOrWhiteSpace(code))
                {
                    code = NextCode(connection, transaction, "HoaDon");
                    using (var cmd = Command(connection, transaction, "INSERT HoaDon(MaHoaDon,TongTien,ThoiGianLap,MaNhanVien,GhiChu) VALUES(@p0,@p1,@p2,@p3,@p4);", code, total, DateTime.Now, employee, note))
                        cmd.ExecuteNonQuery();
                }
                else
                {
                    using (var cmd = Command(connection, transaction, "UPDATE HoaDon SET TongTien=@p1,ThoiGianLap=@p2,MaNhanVien=@p3,GhiChu=@p4 WHERE MaHoaDon=@p0;", code, total, DateTime.Now, employee, note))
                        cmd.ExecuteNonQuery();
                    using (var cmd = Command(connection, transaction, "DELETE ChiTietHoaDon WHERE MaHoaDon=@p0;", code))
                        cmd.ExecuteNonQuery();
                }
                foreach (var line in lines)
                    using (var cmd = Command(connection, transaction, "INSERT ChiTietHoaDon(MaHoaDon,MaSanPham,SoLuong,ThanhTien,GhiChu) VALUES(@p0,@p1,@p2,@p3,@p4);", code, line.Code, line.Quantity, line.Amount, line.Note ?? ""))
                        cmd.ExecuteNonQuery();
                return code;
            });
        }

        public static void CancelInvoice(string code, string reason = null)
        {
            Atomic((connection, transaction) =>
            {
                Lock(connection, transaction, "CoiXayGio.HoaDon");
                string oldNote;
                using (var cmd = Command(connection, transaction, "SELECT GhiChu FROM HoaDon WITH (UPDLOCK,HOLDLOCK) WHERE MaHoaDon=@p0;", code))
                    oldNote = Convert.ToString(cmd.ExecuteScalar());
                string table = "MangDi";
                if (!string.IsNullOrEmpty(oldNote))
                    foreach (string p in oldNote.Split(';'))
                        if (p.StartsWith("Ban=")) table = p.Substring(4);
                string newNote = "Cancelled;Ban=" + table;
                if (newNote.Length > 100) newNote = newNote.Substring(0, 100);
                using (var cmd = Command(connection, transaction, "UPDATE HoaDon SET GhiChu=@p1 WHERE MaHoaDon=@p0;", code, newNote))
                    return cmd.ExecuteNonQuery();
            });
        }

        public static WorkflowReceipt PayPendingInvoice(string code, PaymentConfirmation payment)
        {
            var existing = ReadReceipt(false, code);
            string empCode = Properties.Settings.Default.MaNV;
            if (string.IsNullOrWhiteSpace(empCode))
            {
                DataTable dt = DanhMucDAO.Read("SELECT MaNhanVien FROM HoaDon WHERE MaHoaDon=@id;", new SqlParameter("@id", code));
                if (dt.Rows.Count > 0) empCode = Convert.ToString(dt.Rows[0][0]);
            }
            foreach (var line in existing.Lines) line.StoredAmount = null;
            return SaveSale(empCode, existing.Lines, payment, code);
        }

        public static WorkflowReceipt SaveSale(string employee, IList<WorkflowLine> lines, PaymentConfirmation payment, string existingCode = null)
        {
            int total = ValidateLines(lines, false);
            if (payment == null) throw new InvalidOperationException("Chưa xác nhận thanh toán.");
            string note = payment.Validate(total);
            return Atomic((connection, transaction) =>
            {
                Lock(connection, transaction, "CoiXayGio.HoaDon");
                string name = Employee(connection, transaction, employee, "BH", DateTime.Today);
                CheckProducts(connection, transaction, lines);
                string code = existingCode;
                DateTime date = DateTime.Now;
                if (string.IsNullOrWhiteSpace(code))
                {
                    code = NextCode(connection, transaction, "HoaDon");
                    using (var command = Command(connection, transaction, "INSERT HoaDon(MaHoaDon,TongTien,ThoiGianLap,MaNhanVien,GhiChu) VALUES(@p0,@p1,@p2,@p3,@p4);", code, total, date, employee, note)) command.ExecuteNonQuery();
                }
                else
                {
                    using (var command = Command(connection, transaction, "UPDATE HoaDon SET TongTien=@p1,ThoiGianLap=@p2,MaNhanVien=@p3,GhiChu=@p4 WHERE MaHoaDon=@p0;", code, total, date, employee, note)) command.ExecuteNonQuery();
                    using (var command = Command(connection, transaction, "DELETE ChiTietHoaDon WHERE MaHoaDon=@p0;", code)) command.ExecuteNonQuery();
                }
                foreach (var line in lines)
                    using (var command = Command(connection, transaction, "INSERT ChiTietHoaDon(MaHoaDon,MaSanPham,SoLuong,ThanhTien,GhiChu) VALUES(@p0,@p1,@p2,@p3,@p4);", code, line.Code, line.Quantity, line.Amount, line.Note ?? "")) command.ExecuteNonQuery();
                return new WorkflowReceipt
                {
                    Title = "HÓA ĐƠN BÁN HÀNG",
                    Code = code,
                    Date = date,
                    Employee = name,
                    Party = PaymentConfirmation.FormatTable(payment.TableCode),
                    Lines = lines.ToList(),
                    Payment = payment.Describe(total)
                };
            });
        }

        public static WorkflowReceipt SaveImport(string employee, string supplier, IList<WorkflowLine> lines, bool goodsAccepted, bool supplierPaid)
        {
            int total = ValidateLines(lines, true);
            if (!goodsAccepted || !supplierPaid) throw new InvalidOperationException("Cần kiểm tra hàng và xác nhận thanh toán nhà cung cấp trước khi hoàn tất phiếu.");
            return Atomic((connection, transaction) =>
            {
                Lock(connection, transaction, "CoiXayGio.PhieuNhap");
                string name = Employee(connection, transaction, employee, "K", DateTime.Today);
                string party, address;
                using (var command = Command(connection, transaction, "SELECT TenNhaCungCap, DiaChi FROM NhaCungCap WITH (UPDLOCK,HOLDLOCK) WHERE MaNhaCungCap=@p0;", supplier))
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read()) throw new InvalidOperationException("Vui lòng chọn nhà cung cấp còn tồn tại.");
                    party = Convert.ToString(reader[0]);
                    address = Convert.ToString(reader[1]);
                }
                if (NhaCungCapDAO.IsStoppedAddress(address))
                    throw new InvalidOperationException("Nhà cung cấp này đã ngừng hợp tác, không thể lập phiếu nhập mới.");

                foreach (var line in lines)
                    using (var command = Command(connection, transaction, "SELECT SoLuongTon FROM NguyenLieu WITH (UPDLOCK,HOLDLOCK) WHERE MaNguyenLieu=@p0;", line.Code))
                    {
                        object stock = command.ExecuteScalar();
                        if (stock == null) throw new InvalidOperationException("Nguyên liệu không còn tồn tại: " + line.Name);
                        checked { int after = (stock == DBNull.Value ? 0 : Convert.ToInt32(stock)) + line.Quantity; }
                    }
                string code = NextCode(connection, transaction, "PhieuNhap");
                DateTime date = DateTime.Today;
                using (var command = Command(connection, transaction, "INSERT PhieuNhap(MaPhieuNhap,NgayNhap,TongTien,MaNhaCungCap,MaNhanVien) VALUES(@p0,@p1,@p2,@p3,@p4);", code, date, total, supplier, employee)) command.ExecuteNonQuery();
                foreach (var line in lines)
                    using (var command = Command(connection, transaction, "INSERT ChiTietPhieuNhap(MaPhieuNhap,MaNguyenLieu,SoLuong,DonGia,ThanhTien,GhiChu) VALUES(@p0,@p1,@p2,@p3,@p4,@p5);", code, line.Code, line.Quantity, line.UnitPrice, line.Amount, line.Note ?? "")) command.ExecuteNonQuery();
                return new WorkflowReceipt { Title = "PHIẾU NHẬP HÀNG", Code = code, Date = date, Employee = name, Party = party, Lines = lines.ToList(), Payment = "Đã kiểm tra hàng và xác nhận thanh toán nhà cung cấp." };
            });
        }

        public static DateTime ShiftEnd(DateTime workday, TimeSpan start, TimeSpan end)
        {
            return workday.Date.Add(end).AddDays(end <= start ? 1 : 0);
        }

        public static bool CompleteShift(string shift, string employee, string role, DateTime workday, DateTime now, string note = "")
        {
            if (workday.Date > now.Date) throw new InvalidOperationException("Không thể chấm công cho ngày trong tương lai.");
            return Atomic((connection, transaction) =>
            {
                Lock(connection, transaction, "CoiXayGio.NhanVien." + employee);
                Employee(connection, transaction, employee, role, workday);
                TimeSpan start, end;
                using (var command = Command(connection, transaction, "SELECT GioBatDau,GioKetThuc,TongGio FROM CaLam WHERE MaCaLam=@p0;", shift))
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read() || reader.IsDBNull(0) || reader.IsDBNull(1) || reader.IsDBNull(2) || reader.GetInt32(2) <= 0)
                        throw new InvalidOperationException("Ca làm chưa có giờ bắt đầu/kết thúc hợp lệ.");
                    start = reader.GetTimeSpan(0);
                    end = reader.GetTimeSpan(1);
                }
                using (var command = Command(connection, transaction, "SELECT COUNT(*) FROM BangLuong WHERE MaNhanVien=@p0 AND ThoiGianTraLuong>=@p1;", employee, workday.Date))
                    if (Convert.ToInt32(command.ExecuteScalar()) > 0)
                        throw new InvalidOperationException("Ngày này đã được chốt lương. Không thể bổ sung ca vào kỳ đã thanh toán.");

                using (var command = Command(connection, transaction, @"INSERT ChiTietCaLam(MaCaLam,MaNhanVien,NgayLam)
                    SELECT @p0,@p1,@p2 WHERE NOT EXISTS(SELECT 1 FROM ChiTietCaLam WITH(UPDLOCK,HOLDLOCK) WHERE MaCaLam=@p0 AND MaNhanVien=@p1 AND NgayLam=@p2);", shift, employee, workday.Date))
                {
                    bool inserted = command.ExecuteNonQuery() > 0;
                    if (inserted)
                    {
                        bool onTime = ShiftEnd(workday, start, end) <= now;
                        string status = onTime ? "Đã hoàn thành ca" : ("Chấm lúc " + now.ToString("HH:mm") + " (Đã ghi nhận)");
                        WorkflowMeta.SaveAttendanceMeta(shift, employee, workday.Date, start.ToString(@"hh\:mm"), now.ToString("HH:mm"), status, note);
                    }
                    return inserted;
                }
            });
        }

        private static PayrollQuote Quote(SqlConnection connection, SqlTransaction transaction, string employee, DateTime? reqFrom, DateTime? reqTo, int? reqBonus)
        {
            DateTime today = DateTime.Today;
            DateTime through = reqTo.HasValue && reqTo.Value.Date <= today ? reqTo.Value.Date : today;
            var quote = new PayrollQuote { EmployeeCode = employee, Through = through };
            DateTime? last;
            DateTime hireDate;
            using (var command = Command(connection, transaction, @"SELECT nv.TenNhanVien,cv.TenChucVu,cv.LuongCoBan,ISNULL(nv.NgayVaoLam,CONVERT(date,'19000101',112)),
                (SELECT MAX(ThoiGianTraLuong) FROM BangLuong WHERE MaNhanVien=nv.MaNhanVien)
                FROM NhanVien nv JOIN ChucVu cv ON cv.MaChucVu=nv.MaChucVu WHERE nv.MaNhanVien=@p0;", employee))
            using (var reader = command.ExecuteReader())
            {
                if (!reader.Read()) throw new InvalidOperationException("Không tìm thấy nhân viên hoặc chức vụ.");
                quote.EmployeeName = Convert.ToString(reader[0]);
                quote.Role = Convert.ToString(reader[1]);
                quote.HourlyRate = reader.IsDBNull(2) ? 0 : reader.GetInt32(2);
                hireDate = reader.GetDateTime(3);
                last = reader.IsDBNull(4) ? (DateTime?)null : reader.GetDateTime(4);
            }
            DateTime minFrom = last.HasValue ? last.Value.AddDays(1) : hireDate;
            quote.From = reqFrom.HasValue && reqFrom.Value.Date > minFrom ? reqFrom.Value.Date : minFrom;
            if (quote.From > quote.Through) quote.From = quote.Through;

            using (var command = Command(connection, transaction, @"SELECT ISNULL(SUM(CONVERT(bigint,c.TongGio)),0) FROM ChiTietCaLam ct JOIN CaLam c ON c.MaCaLam=ct.MaCaLam
                WHERE ct.MaNhanVien=@p0 AND ct.NgayLam>=@p1 AND ct.NgayLam<=@p2 AND (@p3 IS NULL OR ct.NgayLam>@p3);",
                employee, quote.From.Date, quote.Through.Date, (object)last ?? DBNull.Value))
                quote.Hours = checked(Convert.ToInt32(command.ExecuteScalar()));

            quote.Allowance = quote.Hours > 50 ? 200000 : quote.Hours > 20 ? 100000 : 0;

            var savedMeta = WorkflowMeta.GetApprovedPayroll(employee);
            int bonus = reqBonus ?? (savedMeta != null ? Convert.ToInt32((string)savedMeta.Attribute("Bonus") ?? "0") : 0);
            if (bonus < 0) bonus = 0;
            quote.Bonus = bonus;
            quote.Approved = savedMeta != null && Convert.ToBoolean((string)savedMeta.Attribute("Approved") ?? "false");
            quote.Total = quote.Hours > 0 ? checked(quote.Hours * quote.HourlyRate + quote.Allowance + quote.Bonus) : 0;
            return quote;
        }

        public static PayrollQuote GetPayroll(string employee, DateTime? from = null, DateTime? to = null, int? bonus = null)
        {
            return Atomic((connection, transaction) => Quote(connection, transaction, employee, from, to, bonus));
        }

        public static void ApprovePayroll(PayrollQuote quote)
        {
            if (quote == null || quote.Hours <= 0) throw new InvalidOperationException("Không có ca làm việc hợp lệ để duyệt lương.");
            WorkflowMeta.SaveApprovedPayroll(quote.EmployeeCode, quote.From, quote.Through, quote.Bonus, true);
            quote.Approved = true;
        }

        public static WorkflowReceipt PayrollReceipt(PayrollQuote quote)
        {
            var lines = new List<WorkflowLine>
            {
                new WorkflowLine { Code = "GIO", Name = "Lương theo ca (" + quote.Role + ")", Quantity = quote.Hours, UnitPrice = quote.HourlyRate }
            };
            if (quote.Allowance > 0) lines.Add(new WorkflowLine { Code = "PC", Name = "Phụ cấp theo giờ công", Quantity = 1, UnitPrice = quote.Allowance });
            if (quote.Bonus > 0) lines.Add(new WorkflowLine { Code = "THUONG", Name = "Thưởng / Khoản cộng thêm", Quantity = 1, UnitPrice = quote.Bonus });
            return new WorkflowReceipt
            {
                Title = "BẢNG LƯƠNG NHÂN VIÊN",
                Code = quote.Approved ? "ĐÃ DUYỆT" : "DỰ KIẾN",
                Date = DateTime.Now,
                Employee = quote.EmployeeName,
                Lines = lines,
                Note = "Kỳ lương: " + quote.From.ToString("dd/MM/yyyy") + " – " + quote.Through.ToString("dd/MM/yyyy") + " · Trạng thái: " + (quote.Approved ? "Đã duyệt chờ chi" : "Dự kiến")
            };
        }

        public static WorkflowReceipt PayPayroll(PayrollQuote expected, bool paid)
        {
            if (expected == null || !paid) throw new InvalidOperationException("Chưa xác nhận thanh toán lương.");
            return Atomic((connection, transaction) =>
            {
                Lock(connection, transaction, "CoiXayGio.NhanVien." + expected.EmployeeCode);
                PayrollQuote quote = Quote(connection, transaction, expected.EmployeeCode, expected.From, expected.Through, expected.Bonus);
                if (quote.Hours <= 0 || quote.HourlyRate <= 0) throw new InvalidOperationException("Không có ca chưa trả lương hoặc lương cơ bản chưa hợp lệ. Bỏ qua thanh toán.");
                if (quote.Total != expected.Total || quote.Hours != expected.Hours)
                    throw new InvalidOperationException("Dữ liệu lương đã thay đổi. Vui lòng kiểm tra bảng lương mới trước khi thanh toán.");
                Lock(connection, transaction, "CoiXayGio.BangLuong");
                string code = NextCode(connection, transaction, "BangLuong");
                int totalAllowance = checked(quote.Allowance + quote.Bonus);
                DateTime settledThrough = quote.Through.Date;
                using (var command = Command(connection, transaction, "INSERT BangLuong(MaBangLuong,MaNhanVien,ThoiGianTraLuong,PhuCap,Luong) VALUES(@p0,@p1,@p2,@p3,@p4);", code, quote.EmployeeCode, settledThrough, totalAllowance, quote.Total))
                    command.ExecuteNonQuery();
                WorkflowMeta.SaveApprovedPayroll(quote.EmployeeCode, quote.From, quote.Through, 0, false);
                var receipt = PayrollReceipt(quote);
                receipt.Code = code;
                receipt.Payment = "Người quản lý đã duyệt và xác nhận thanh toán lương.";
                return receipt;
            });
        }

        public static WorkflowReceipt ReadPayrollReceipt(string code)
        {
            var table = DanhMucDAO.Read(@"SELECT bl.MaBangLuong,bl.ThoiGianTraLuong,nv.TenNhanVien,ISNULL(bl.Luong,0) AS Luong,ISNULL(bl.PhuCap,0) AS PhuCap
                FROM BangLuong bl JOIN NhanVien nv ON nv.MaNhanVien=bl.MaNhanVien WHERE bl.MaBangLuong=@id;", new SqlParameter("@id", code));
            if (table.Rows.Count == 0) throw new InvalidOperationException("Không tìm thấy bảng lương.");
            var row = table.Rows[0]; int total = Convert.ToInt32(row["Luong"]), allowance = Convert.ToInt32(row["PhuCap"]);
            var lines = new List<WorkflowLine>();
            if (total >= allowance && allowance >= 0)
            {
                lines.Add(new WorkflowLine { Name = "Lương theo ca (đã lưu)", Quantity = 1, UnitPrice = total - allowance });
                if (allowance > 0) lines.Add(new WorkflowLine { Name = "Phụ cấp & thưởng (đã lưu)", Quantity = 1, UnitPrice = allowance });
            }
            else lines.Add(new WorkflowLine { Name = "Tiền lương theo hồ sơ", Quantity = 1, UnitPrice = total });
            return new WorkflowReceipt { Title = "BẢNG LƯƠNG ĐÃ THANH TOÁN", Code = code, Date = row.IsNull("ThoiGianTraLuong") ? DateTime.MinValue : Convert.ToDateTime(row["ThoiGianTraLuong"]), Employee = Convert.ToString(row["TenNhanVien"]), Lines = lines, Note = "Số tiền lấy từ bảng lương đã lưu; không tính lại theo mức lương hiện tại." };
        }

        public static WorkflowReceipt ReadReceipt(bool import, string code)
        {
            var receipt = new WorkflowReceipt { Title = import ? "PHIẾU NHẬP HÀNG" : "HÓA ĐƠN BÁN HÀNG", Code = code, Lines = new List<WorkflowLine>() };
            using (var connection = new SqlConnection(DBConnect.conStr))
            {
                connection.Open();
                string sql = import ? @"SELECT pn.NgayNhap,nv.TenNhanVien,ncc.TenNhaCungCap FROM PhieuNhap pn LEFT JOIN NhanVien nv ON nv.MaNhanVien=pn.MaNhanVien LEFT JOIN NhaCungCap ncc ON ncc.MaNhaCungCap=pn.MaNhaCungCap WHERE pn.MaPhieuNhap=@p0;"
                    : @"SELECT hd.ThoiGianLap,nv.TenNhanVien,hd.GhiChu FROM HoaDon hd LEFT JOIN NhanVien nv ON nv.MaNhanVien=hd.MaNhanVien WHERE hd.MaHoaDon=@p0;";
                using (var command = Command(connection, null, sql, code))
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read()) throw new InvalidOperationException("Không tìm thấy chứng từ.");
                    receipt.Date = reader.IsDBNull(0) ? DateTime.MinValue : reader.GetDateTime(0);
                    receipt.Employee = Convert.ToString(reader[1]);
                    if (import) receipt.Party = Convert.ToString(reader[2]);
                    else
                    {
                        string note = Convert.ToString(reader[2]);
                        receipt.Party = PaymentConfirmation.ExtractTable(note);
                        receipt.Payment = PaymentConfirmation.StoredDescription(note);
                    }
                }
                sql = import ? @"SELECT ct.MaNguyenLieu,nl.TenNguyenLieu,ISNULL(ct.SoLuong,0),ISNULL(ct.DonGia,0),ISNULL(ct.ThanhTien,0),CAST(ct.GhiChu AS varchar(max)) FROM ChiTietPhieuNhap ct JOIN NguyenLieu nl ON nl.MaNguyenLieu=ct.MaNguyenLieu WHERE ct.MaPhieuNhap=@p0 ORDER BY ct.MaNguyenLieu;"
                    : @"SELECT ct.MaSanPham,sp.TenSanPham,ISNULL(ct.SoLuong,0),CASE WHEN ISNULL(ct.SoLuong,0)>0 THEN ISNULL(ct.ThanhTien,0)/ct.SoLuong ELSE 0 END,ISNULL(ct.ThanhTien,0),CAST(ct.GhiChu AS varchar(max)) FROM ChiTietHoaDon ct JOIN SanPham sp ON sp.MaSanPham=ct.MaSanPham WHERE ct.MaHoaDon=@p0 ORDER BY ct.MaSanPham;";
                using (var command = Command(connection, null, sql, code))
                using (var reader = command.ExecuteReader())
                    while (reader.Read()) receipt.Lines.Add(new WorkflowLine { Code = reader.GetString(0), Name = Convert.ToString(reader[1]), Quantity = reader.GetInt32(2), UnitPrice = reader.GetInt32(3), StoredAmount = reader.GetInt32(4), Note = Convert.ToString(reader[5]) });
            }
            return receipt;
        }

        // Sao lưu và phục hồi dữ liệu an toàn cho Quản lý
        public static void ExportBackup(string path)
        {
            string[] tables = { "ChucVu", "LoaiSanPham", "CaLam", "TaiKhoan", "NhanVien", "NhaCungCap", "NguyenLieu", "SanPham", "ChiTietCaLam", "BangLuong", "HoaDon", "ChiTietHoaDon", "PhieuNhap", "ChiTietPhieuNhap" };
            var root = new XElement("CoiXayGioBackup", new XAttribute("CreatedAt", DateTime.Now.ToString("o")));
            foreach (string table in tables)
            {
                DataTable dt = DanhMucDAO.Read("SELECT * FROM dbo." + table);
                var tableEl = new XElement("Table", new XAttribute("Name", table));
                foreach (DataRow row in dt.Rows)
                {
                    var rowEl = new XElement("Row");
                    foreach (DataColumn col in dt.Columns)
                    {
                        if (!row.IsNull(col))
                        {
                            object val = row[col];
                            string str = val is DateTime ? ((DateTime)val).ToString("o") : val is TimeSpan ? ((TimeSpan)val).ToString() : Convert.ToString(val);
                            rowEl.Add(new XElement(col.ColumnName, str));
                        }
                    }
                    tableEl.Add(rowEl);
                }
                root.Add(tableEl);
            }
            new XDocument(root).Save(path);
        }

        public static void ImportBackup(string path)
        {
            var doc = XDocument.Load(path);
            if (doc.Root == null || doc.Root.Name != "CoiXayGioBackup")
                throw new InvalidOperationException("Tệp sao lưu không hợp lệ.");
            string[] deleteOrder = { "ChiTietHoaDon", "HoaDon", "ChiTietPhieuNhap", "PhieuNhap", "BangLuong", "ChiTietCaLam", "SanPham", "NguyenLieu", "NhaCungCap", "NhanVien", "TaiKhoan", "CaLam", "LoaiSanPham", "ChucVu" };
            string[] insertOrder = deleteOrder.Reverse().ToArray();
            Atomic((connection, transaction) =>
            {
                foreach (string t in deleteOrder)
                    using (var cmd = new SqlCommand("ALTER TABLE dbo." + t + " NOCHECK CONSTRAINT ALL; DELETE FROM dbo." + t + ";", connection, transaction))
                        cmd.ExecuteNonQuery();
                foreach (string t in insertOrder)
                {
                    var tableEl = doc.Root.Elements("Table").FirstOrDefault(x => (string)x.Attribute("Name") == t);
                    if (tableEl == null) continue;
                    foreach (var rowEl in tableEl.Elements("Row"))
                    {
                        var cols = rowEl.Elements().ToList();
                        if (cols.Count == 0) continue;
                        string colList = string.Join(",", cols.Select(c => "[" + c.Name.LocalName + "]"));
                        string paramList = string.Join(",", cols.Select((c, i) => "@p" + i));
                        using (var cmd = new SqlCommand("INSERT INTO dbo." + t + " (" + colList + ") VALUES (" + paramList + ");", connection, transaction))
                        {
                            for (int i = 0; i < cols.Count; i++) cmd.Parameters.AddWithValue("@p" + i, cols[i].Value);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                foreach (string t in insertOrder)
                    using (var cmd = new SqlCommand("ALTER TABLE dbo." + t + " WITH CHECK CHECK CONSTRAINT ALL;", connection, transaction))
                        cmd.ExecuteNonQuery();
                return true;
            });
        }
    }
}
