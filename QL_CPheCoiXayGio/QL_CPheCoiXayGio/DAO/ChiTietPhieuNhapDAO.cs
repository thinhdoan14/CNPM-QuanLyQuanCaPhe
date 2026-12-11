using System;
using System.Data;
using System.Data.SqlClient;

namespace QL_CaPhe.DAO
{
    public class ChiTietPhieuNhapDAO
    {
        public static object layMaPhieuNhapMoiNhat()
        {
            var dt = DanhMucDAO.Read("SELECT TOP 1 MaPhieuNhap FROM PhieuNhap ORDER BY MaPhieuNhap DESC");
            return dt.Rows.Count == 0 ? null : dt.Rows[0][0];
        }

        public static int luuChiTietPhieuNhap(string maPN, string maNL, int soLuong, int donGia)
        {
            using (var con = new SqlConnection(DBConnect.conStr))
            using (var cmd = new SqlCommand("INSERT INTO ChiTietPhieuNhap(MaPhieuNhap, MaNguyenLieu, SoLuong, DonGia) VALUES (@pn, @nl, @sl, @dg);", con))
            {
                cmd.Parameters.Add("@pn", SqlDbType.VarChar, 10).Value = maPN ?? "";
                cmd.Parameters.Add("@nl", SqlDbType.VarChar, 10).Value = maNL ?? "";
                cmd.Parameters.Add("@sl", SqlDbType.Int).Value = soLuong;
                cmd.Parameters.Add("@dg", SqlDbType.Int).Value = donGia;
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
