using QL_CaPhe.DAO;
using System;
using System.Collections.Generic;
using System.Data;

namespace QL_CaPhe
{
    // Thực thể Chi tiết ca làm (Liên kết Nhân viên và Ca làm theo Ngày làm)
    public class ChiTietCaLam
    {
        public string MaCaLam { get; set; }
        public string MaNhanVien { get; set; }
        public DateTime NgayLam { get; set; }
        public CaLam CaLam { get; set; }
        public NhanVien NhanVien { get; set; }

        public ChiTietCaLam() { }

        public ChiTietCaLam(string maCaLam, string maNhanVien, DateTime ngayLam)
        {
            MaCaLam = maCaLam;
            MaNhanVien = maNhanVien;
            NgayLam = ngayLam;
        }

        public static List<ChiTietCaLam> LayDSChiTietCaLam(string maNV)
        {
            var list = new List<ChiTietCaLam>();
            DataTable dt = ChiTietCaLamDAO.layDSCTCL(maNV);
            foreach (DataRow row in dt.Rows)
                list.Add(new ChiTietCaLam(row["MaCaLam"].ToString(), maNV, Convert.ToDateTime(row["NgayLam"])));
            return list;
        }
    }
}
