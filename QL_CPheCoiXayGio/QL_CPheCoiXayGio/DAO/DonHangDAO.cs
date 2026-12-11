using System;
using System.Data;
using System.Data.SqlClient;

namespace QL_CaPhe.DAO
{
    public class DonHangDAO
    {
        public static string TaoMoiMaDonHang()
        {
            return DanhMucDAO.NextCode("HoaDon");
        }

        public static int luuDonHang(string maHoaDon, double TongTien, string maNV)
        {
            using (var con = new SqlConnection(DBConnect.conStr))
            using (var cmd = new SqlCommand("INSERT INTO HoaDon(MaHoaDon, TongTien, ThoiGianLap, MaNhanVien) VALUES (@id, @total, @date, @emp);", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.VarChar, 10).Value = maHoaDon ?? "";
                cmd.Parameters.Add("@total", SqlDbType.Int).Value = Convert.ToInt32(TongTien);
                cmd.Parameters.Add("@date", SqlDbType.DateTime).Value = DateTime.Now;
                cmd.Parameters.Add("@emp", SqlDbType.VarChar, 10).Value = maNV ?? "";
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
