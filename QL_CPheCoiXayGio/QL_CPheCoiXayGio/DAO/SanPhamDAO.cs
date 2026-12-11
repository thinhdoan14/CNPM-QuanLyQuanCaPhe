using System.Data;
using System.Data.SqlClient;

namespace QL_CaPhe.DAO
{
    public class SanPhamDAO
    {
        private const string Fields = "MaSanPham,TenSanPham,GiaBan,MaLoai,TrangThai";
        public static DataTable layDSSanPham()
        {
            DanhMucDAO.EnsureSchema();
            return DanhMucDAO.Read("SELECT " + Fields + " FROM SanPham ORDER BY MaSanPham");
        }
        public static DataTable layDSSanPhamDangBan()
        {
            DanhMucDAO.EnsureSchema();
            return DanhMucDAO.Read("SELECT " + Fields + " FROM SanPham WHERE TrangThai=N'Đang bán' ORDER BY MaSanPham");
        }
        public static DataTable timSanPham(string tenSP)
        {
            DanhMucDAO.EnsureSchema();
            string text = (tenSP ?? "").Replace("~", "~~").Replace("[", "~[").Replace("%", "~%").Replace("_", "~_");
            return DanhMucDAO.Read("SELECT " + Fields + " FROM SanPham WHERE TrangThai=N'Đang bán' AND TenSanPham LIKE @name ESCAPE '~' ORDER BY MaSanPham",
                new SqlParameter("@name", SqlDbType.NVarChar, 500) { Value = "%" + text + "%" });
        }
    }
}
