using System;
using System.Data;
using System.Data.SqlClient;

namespace QL_CaPhe.DAO
{
    class NhanVienDAO
    {
        private const string Fields = "MaNhanVien,TenNhanVien,NgaySinh,GioiTinh,DiaChi,NgayVaoLam,NgayNghi,MaChucVu";
        public static DataTable layDSNhanVienTheoChucVu(string maChucVu)
        {
            DanhMucDAO.EnsureSchema();
            return DanhMucDAO.Read("SELECT " + Fields + " FROM NhanVien WHERE MaChucVu=@role AND (NgayNghi IS NULL OR NgayNghi>@today) ORDER BY TenNhanVien",
                new SqlParameter("@role", SqlDbType.VarChar, 10) { Value = maChucVu },
                new SqlParameter("@today", SqlDbType.Date) { Value = DateTime.Today });
        }
        public static DataTable layDSNhanVien()
        {
            DanhMucDAO.EnsureSchema();
            return DanhMucDAO.Read("SELECT " + Fields + " FROM NhanVien ORDER BY MaNhanVien");
        }
        public static DataTable layDSNhanVienTheoTrangThai(bool daNghiViec)
        {
            DanhMucDAO.EnsureSchema();
            string status = daNghiViec ? "NgayNghi<=@today" : "(NgayNghi IS NULL OR NgayNghi>@today)";
            return DanhMucDAO.Read("SELECT " + Fields + " FROM NhanVien WHERE " + status + " ORDER BY MaNhanVien",
                new SqlParameter("@today", SqlDbType.Date) { Value = DateTime.Today });
        }
        public static string layTenNhanVien(string maNV)
        {
            var table = DanhMucDAO.Read("SELECT TenNhanVien FROM NhanVien WHERE MaNhanVien=@id", new SqlParameter("@id", SqlDbType.VarChar, 10) { Value = maNV });
            return table.Rows.Count == 0 ? "" : Convert.ToString(table.Rows[0][0]);
        }
        public static string layChucVu(string maNV)
        {
            var table = DanhMucDAO.Read("SELECT CV.TenChucVu FROM ChucVu CV JOIN NhanVien NV ON CV.MaChucVu=NV.MaChucVu WHERE NV.MaNhanVien=@id", new SqlParameter("@id", SqlDbType.VarChar, 10) { Value = maNV });
            return table.Rows.Count == 0 ? "" : Convert.ToString(table.Rows[0][0]);
        }
        public static string layMaChucVu(string maNV)
        {
            var table = DanhMucDAO.Read("SELECT MaChucVu FROM NhanVien WHERE MaNhanVien=@id", new SqlParameter("@id", SqlDbType.VarChar, 10) { Value = maNV });
            return table.Rows.Count == 0 ? "" : Convert.ToString(table.Rows[0][0]);
        }
        public static DataTable layDSNhanVienBH() { return layDSNhanVienTheoChucVu("BH"); }
        public static DataTable layDSNhanVienKho() { return layDSNhanVienTheoChucVu("K"); }
    }
}
