using System;
using System.Data;
using System.Data.SqlClient;

namespace QL_CaPhe.DAO
{
    public class NhaCungCapDAO
    {
        private const string StoppedTag = " [Ngừng SD]";

        public static bool IsStoppedAddress(string address)
        {
            return !string.IsNullOrEmpty(address) && address.EndsWith(StoppedTag, StringComparison.OrdinalIgnoreCase);
        }

        public static string CleanAddress(string address)
        {
            if (string.IsNullOrEmpty(address)) return "";
            return IsStoppedAddress(address) ? address.Substring(0, address.Length - StoppedTag.Length).Trim() : address;
        }

        public static string PackAddress(string address, bool stopped)
        {
            string clean = CleanAddress(address);
            if (!stopped) return clean;
            if (clean.Length > 200 - StoppedTag.Length) clean = clean.Substring(0, 200 - StoppedTag.Length);
            return clean + StoppedTag;
        }

        public static DataTable layDSNhaCungCap(bool onlyActive = false)
        {
            DanhMucDAO.EnsureSchema();
            using (var connection = new SqlConnection(DBConnect.conStr))
            using (var adapter = new SqlDataAdapter("SELECT MaNhaCungCap,TenNhaCungCap,SoDienThoai,Email,DiaChi FROM NhaCungCap ORDER BY MaNhaCungCap", connection))
            {
                var raw = new DataTable();
                adapter.Fill(raw);
                var table = new DataTable();
                table.Columns.Add("MaNhaCungCap", typeof(string));
                table.Columns.Add("TenNhaCungCap", typeof(string));
                table.Columns.Add("SoDienThoai", typeof(string));
                table.Columns.Add("Email", typeof(string));
                table.Columns.Add("DiaChi", typeof(string));
                table.Columns.Add("TrangThai", typeof(string));
                foreach (DataRow r in raw.Rows)
                {
                    string rawAddr = Convert.ToString(r["DiaChi"]);
                    bool stopped = IsStoppedAddress(rawAddr);
                    if (onlyActive && stopped) continue;
                    table.Rows.Add(
                        Convert.ToString(r["MaNhaCungCap"]),
                        Convert.ToString(r["TenNhaCungCap"]),
                        Convert.ToString(r["SoDienThoai"]),
                        Convert.ToString(r["Email"]),
                        CleanAddress(rawAddr),
                        stopped ? "Ngừng sử dụng" : "Đang sử dụng");
                }
                return table;
            }
        }

        public static int themNhaCungCap(string ten, string dienThoai, string email, string diaChi, bool stopped = false)
        {
            using (var connection = new SqlConnection(DBConnect.conStr))
            {
                connection.Open();
                return themNhaCungCap(connection, null, ten, dienThoai, email, PackAddress(diaChi, stopped));
            }
        }

        public static int suaNhaCungCap(string ma, string ten, string dienThoai, string email, string diaChi, bool stopped = false)
        {
            DanhMucDAO.EnsureSchema();
            using (var connection = new SqlConnection(DBConnect.conStr))
            {
                connection.Open();
                return suaNhaCungCap(connection, null, ma, ten, dienThoai, email, PackAddress(diaChi, stopped));
            }
        }

        public static int xoaNhaCungCap(string ma)
        {
            return (int)DanhMucDAO.Delete("NhaCungCap", ma);
        }

        internal static int themNhaCungCap(SqlConnection connection, SqlTransaction transaction,
            string ten, string dienThoai, string email, string diaChi)
        {
            using (var command = new SqlCommand(
                "INSERT INTO NhaCungCap (TenNhaCungCap, SoDienThoai, Email, DiaChi) " +
                "VALUES (@ten, @dienThoai, @email, @diaChi); SELECT @@ROWCOUNT;", connection, transaction))
            {
                AddDetails(command, ten, dienThoai, email, diaChi);
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        internal static int suaNhaCungCap(SqlConnection connection, SqlTransaction transaction,
            string ma, string ten, string dienThoai, string email, string diaChi)
        {
            using (var command = new SqlCommand(
                "UPDATE NhaCungCap SET TenNhaCungCap=@ten, SoDienThoai=@dienThoai, " +
                "Email=@email, DiaChi=@diaChi WHERE MaNhaCungCap=@ma; SELECT @@ROWCOUNT;", connection, transaction))
            {
                command.Parameters.Add("@ma", SqlDbType.VarChar, 10).Value = ma;
                AddDetails(command, ten, dienThoai, email, diaChi);
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        private static void AddDetails(SqlCommand command, string ten, string dienThoai, string email, string diaChi)
        {
            command.Parameters.Add("@ten", SqlDbType.NVarChar, 200).Value = ten ?? "";
            command.Parameters.Add("@dienThoai", SqlDbType.VarChar, 12).Value = dienThoai ?? "";
            command.Parameters.Add("@email", SqlDbType.VarChar, 100).Value = email ?? "";
            command.Parameters.Add("@diaChi", SqlDbType.NVarChar, 200).Value = diaChi ?? "";
        }
    }
}
