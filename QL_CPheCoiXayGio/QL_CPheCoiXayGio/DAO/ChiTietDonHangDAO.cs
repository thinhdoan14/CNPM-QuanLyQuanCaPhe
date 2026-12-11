using System;
using System.Data;
using System.Data.SqlClient;

namespace QL_CaPhe.DAO
{
    public class ChiTietDonHangDAO
    {
        public static object layMaDonHangMoiNhat()
        {
            var dt = DanhMucDAO.Read("SELECT TOP 1 MaHoaDon FROM HoaDon ORDER BY MaHoaDon DESC");
            return dt.Rows.Count == 0 ? null : dt.Rows[0][0];
        }

        public static int luuChiTietDonHang(string maDonHang, string maSP, int soLuong)
        {
            using (var con = new SqlConnection(DBConnect.conStr))
            using (var cmd = new SqlCommand("INSERT INTO ChiTietHoaDon(MaHoaDon, MaSanPham, SoLuong) VALUES (@hd, @sp, @sl);", con))
            {
                cmd.Parameters.Add("@hd", SqlDbType.VarChar, 10).Value = maDonHang ?? "";
                cmd.Parameters.Add("@sp", SqlDbType.VarChar, 10).Value = maSP ?? "";
                cmd.Parameters.Add("@sl", SqlDbType.Int).Value = soLuong;
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
