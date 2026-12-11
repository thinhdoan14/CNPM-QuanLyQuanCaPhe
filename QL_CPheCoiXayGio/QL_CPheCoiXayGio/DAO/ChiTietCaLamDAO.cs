using System;
using System.Data;
using System.Data.SqlClient;

namespace QL_CaPhe.DAO
{
    class ChiTietCaLamDAO
    {
        public static bool chamCongTheoChucVu(string maCaLam, string maNhanVien, string role, DateTime ngayLam)
        {
            return WorkflowDAO.CompleteShift(maCaLam, maNhanVien, role, ngayLam, DateTime.Now);
        }

        public static DataTable layDSCTCL(string maNV)
        {
            return DanhMucDAO.Read("SELECT MaCaLam, NgayLam FROM ChiTietCaLam WHERE MaNhanVien=@id", new SqlParameter("@id", maNV));
        }

        public static void luuCTCL(string maCaLam, string maNhanVien, DateTime ngayLam)
        {
            var employee = DanhMucDAO.Read("SELECT MaChucVu FROM NhanVien WHERE MaNhanVien=@id", new SqlParameter("@id", maNhanVien));
            if (employee.Rows.Count == 0) throw new InvalidOperationException("Không tìm thấy nhân viên.");
            if (!WorkflowDAO.CompleteShift(maCaLam, maNhanVien, Convert.ToString(employee.Rows[0][0]), ngayLam, DateTime.Now))
                throw new InvalidOperationException("Ca đã được chấm công.");
        }

        public static string layTongGioLam(string maNhanVien)
        {
            using (var con = new SqlConnection(DBConnect.conStr))
            using (var cmd = new SqlCommand("PROC_TINHTONGSOGIOLAM", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@MANHANVIEN", SqlDbType.VarChar).Value = maNhanVien;
                cmd.Parameters.Add("@TongGioLam", SqlDbType.Int).Direction = ParameterDirection.Output;
                con.Open();
                cmd.ExecuteNonQuery();
                return Convert.ToString(cmd.Parameters["@TongGioLam"].Value);
            }
        }

        public static string layTongPhuCap(string maNhanVien)
        {
            using (var con = new SqlConnection(DBConnect.conStr))
            using (var cmd = new SqlCommand("PROC_TINHPHUCAP_THEOGIOLAM", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@MANHANVIEN", SqlDbType.VarChar).Value = maNhanVien;
                cmd.Parameters.Add("@Phucap", SqlDbType.Int).Direction = ParameterDirection.Output;
                con.Open();
                cmd.ExecuteNonQuery();
                return Convert.ToString(cmd.Parameters["@Phucap"].Value);
            }
        }

        public static string layTongLuong(string maNhanVien)
        {
            using (var con = new SqlConnection(DBConnect.conStr))
            using (var cmd = new SqlCommand("PROC_TinhTongLuongNhanVien", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@MaNhanVien", SqlDbType.VarChar).Value = maNhanVien;
                cmd.Parameters.Add("@Luong", SqlDbType.Int).Direction = ParameterDirection.Output;
                con.Open();
                cmd.ExecuteNonQuery();
                return Convert.ToString(cmd.Parameters["@Luong"].Value);
            }
        }
    }
}
