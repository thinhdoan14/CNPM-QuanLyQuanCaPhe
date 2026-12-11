using System;
using System.Data;
using System.Data.SqlClient;

namespace QL_CaPhe.DAO
{
    public class NguyenLieuDAO
    {
        public static string ExtractUnit(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName)) return "kg";
            int open = fullName.LastIndexOf('(');
            int close = fullName.LastIndexOf(')');
            if (open >= 0 && close > open + 1 && close == fullName.Trim().Length - 1)
                return fullName.Substring(open + 1, close - open - 1).Trim();
            return "kg";
        }

        public static string ExtractBaseName(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName)) return "";
            int open = fullName.LastIndexOf('(');
            int close = fullName.LastIndexOf(')');
            if (open > 0 && close > open + 1 && close == fullName.Trim().Length - 1)
                return fullName.Substring(0, open).Trim();
            return fullName.Trim();
        }

        public static string FormatNameWithUnit(string baseName, string unit)
        {
            string cleanName = ExtractBaseName(baseName);
            string cleanUnit = string.IsNullOrWhiteSpace(unit) ? "kg" : unit.Trim().Trim('(', ')');
            string combined = cleanName + " (" + cleanUnit + ")";
            return combined.Length > 100 ? combined.Substring(0, 100) : combined;
        }

        public static DataTable layDSNguyenLieu()
        {
            DataTable dt = DanhMucDAO.Read("SELECT MaNguyenLieu, TenNguyenLieu, XuatXu, ISNULL(SoLuongTon,0) AS SoLuongTon FROM NguyenLieu ORDER BY MaNguyenLieu;");
            if (!dt.Columns.Contains("DonViTinh")) dt.Columns.Add("DonViTinh", typeof(string));
            foreach (DataRow r in dt.Rows) r["DonViTinh"] = ExtractUnit(Convert.ToString(r["TenNguyenLieu"]));
            return dt;
        }

        public static DataTable timNguyenLieu(string tenNL)
        {
            string text = (tenNL ?? "").Replace("~", "~~").Replace("[", "~[").Replace("%", "~%").Replace("_", "~_");
            DataTable dt = DanhMucDAO.Read(
                "SELECT MaNguyenLieu, TenNguyenLieu, XuatXu, ISNULL(SoLuongTon,0) AS SoLuongTon FROM NguyenLieu WHERE TenNguyenLieu LIKE @name ESCAPE '~' ORDER BY MaNguyenLieu;",
                new SqlParameter("@name", SqlDbType.NVarChar, 200) { Value = "%" + text + "%" });
            if (!dt.Columns.Contains("DonViTinh")) dt.Columns.Add("DonViTinh", typeof(string));
            foreach (DataRow r in dt.Rows) r["DonViTinh"] = ExtractUnit(Convert.ToString(r["TenNguyenLieu"]));
            return dt;
        }

        public static int capNhatSoLuongNguyenLieu(string maNL, int soLuong)
        {
            if (soLuong < 0) throw new ArgumentException("Số lượng tồn không được âm.");
            using (var connection = new SqlConnection(DBConnect.conStr))
            using (var command = new SqlCommand("UPDATE NguyenLieu SET SoLuongTon=@quantity WHERE MaNguyenLieu=@id; SELECT @@ROWCOUNT;", connection))
            {
                command.Parameters.Add("@quantity", SqlDbType.Int).Value = soLuong;
                command.Parameters.Add("@id", SqlDbType.VarChar, 10).Value = maNL;
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }
    }
}
