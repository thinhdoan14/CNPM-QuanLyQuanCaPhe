using System;
using System.Data;
using System.Data.SqlClient;

namespace QL_CaPhe.DAO
{
    public class PhieuNhapDAO
    {
        public static int luuPhieuNhap(string maNCC, string maNV)
        {
            using (var con = new SqlConnection(DBConnect.conStr))
            using (var cmd = new SqlCommand("INSERT INTO PhieuNhap(NgayNhap, MaNhaCungCap, MaNhanVien) VALUES (@date, @ncc, @nv);", con))
            {
                cmd.Parameters.Add("@date", SqlDbType.Date).Value = DateTime.Today;
                cmd.Parameters.Add("@ncc", SqlDbType.VarChar, 10).Value = maNCC ?? "";
                cmd.Parameters.Add("@nv", SqlDbType.VarChar, 10).Value = maNV ?? "";
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
