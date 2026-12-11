using QL_CaPhe.DAO;
using System;
using System.Collections.Generic;
using System.Data;

namespace QL_CaPhe
{
    // Thực thể Ca làm (1 - N với Chi tiết ca làm)
    public class CaLam
    {
        public string MaCaLam { get; set; }
        public TimeSpan GioBatDau { get; set; }
        public TimeSpan GioKetThuc { get; set; }
        public int TongGio { get; set; }
        public List<ChiTietCaLam> DanhSachChiTietCaLam { get; set; }

        public CaLam()
        {
            DanhSachChiTietCaLam = new List<ChiTietCaLam>();
        }

        public CaLam(string maCaLam, TimeSpan gioBatDau, TimeSpan gioKetThuc, int tongGio) : this()
        {
            MaCaLam = maCaLam;
            GioBatDau = gioBatDau;
            GioKetThuc = gioKetThuc;
            TongGio = tongGio;
        }

        public static List<CaLam> LayDSCaLam()
        {
            var list = new List<CaLam>();
            DataTable dt = CaLamDAO.layDSCaLam();
            foreach (DataRow row in dt.Rows)
            {
                TimeSpan bd = row.IsNull("GioBatDau") ? TimeSpan.Zero : (TimeSpan)row["GioBatDau"];
                TimeSpan kt = row.IsNull("GioKetThuc") ? TimeSpan.Zero : (TimeSpan)row["GioKetThuc"];
                int tg = row.IsNull("TongGio") ? 0 : Convert.ToInt32(row["TongGio"]);
                list.Add(new CaLam(row["MaCaLam"].ToString(), bd, kt, tg));
            }
            return list;
        }
    }
}
