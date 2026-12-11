using QL_CaPhe.DAO;
using System.Collections.Generic;
using System.Data;

namespace QL_CaPhe
{
    public class NhaCungCap
    {
        public string MaNhaCungCap { get; set; }
        public string TenNhaCungCap { get; set; }
        public string SoDienThoai { get; set; }
        public string Email { get; set; }
        public string DiaChi { get; set; }
        public List<PhieuNhap> DanhSachPhieuNhap { get; set; }

        public NhaCungCap() { DanhSachPhieuNhap = new List<PhieuNhap>(); }

        public NhaCungCap(string maNCC, string tenNCC, string sdt, string email, string diaChi)
        {
            MaNhaCungCap = maNCC;
            TenNhaCungCap = tenNCC;
            SoDienThoai = sdt;
            Email = email;
            DiaChi = diaChi;
        }

        public static List<NhaCungCap> LayDSNhaCungCap()
        {
            var dsNhaCungCap = new List<NhaCungCap>();
            DataTable dt = NhaCungCapDAO.layDSNhaCungCap(onlyActive: true);
            foreach (DataRow row in dt.Rows)
            {
                dsNhaCungCap.Add(new NhaCungCap(
                    row["MaNhaCungCap"].ToString(),
                    row["TenNhaCungCap"].ToString(),
                    row["SoDienThoai"].ToString(),
                    row["Email"].ToString(),
                    row["DiaChi"].ToString()));
            }
            return dsNhaCungCap;
        }
    }
}
