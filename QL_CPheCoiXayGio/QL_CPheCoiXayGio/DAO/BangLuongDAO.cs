using System;
using System.Data;
using System.Data.SqlClient;

namespace QL_CaPhe.DAO
{
    class BangLuongDAO
    {
        public static DataTable layDSBangLuong()
        {
            return DanhMucDAO.Read("SELECT * FROM BangLuong");
        }

        public static DateTime layNgayTraLuongGanNhat(string maNV)
        {
            var table = DanhMucDAO.Read("SELECT ISNULL(MAX(ThoiGianTraLuong), GETDATE()) FROM BangLuong WHERE MaNhanVien = @id",
                new SqlParameter("@id", SqlDbType.VarChar, 10) { Value = maNV ?? "" });
            return table.Rows.Count == 0 ? DateTime.Today : Convert.ToDateTime(table.Rows[0][0]);
        }

        public static void luuBangLuong(string maNhanVien, int luong, int phuCap, DateTime ngayTraLuong)
        {
            var quote = WorkflowDAO.GetPayroll(maNhanVien);
            if (ngayTraLuong.Date != DateTime.Today || quote.Total != luong || quote.Allowance != phuCap) throw new InvalidOperationException("Bảng lương không khớp dữ liệu hiện tại.");
            WorkflowDAO.PayPayroll(quote, true);
        }
    }
}
