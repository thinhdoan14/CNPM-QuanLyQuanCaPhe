using QL_CaPhe.DAO;
using QL_CaPhe.POJO;
using System.Collections.Generic;
using System.Data;

namespace QL_CaPhe
{
    // Thực thể Loại sản phẩm (1 - N với Sản phẩm)
    public class LoaiSanPham
    {
        public string MaLoai { get; set; }
        public string TenLoai { get; set; }
        public List<SanPham> DanhSachSanPham { get; set; }

        public LoaiSanPham()
        {
            DanhSachSanPham = new List<SanPham>();
        }

        public LoaiSanPham(string maLoai, string tenLoai) : this()
        {
            MaLoai = maLoai;
            TenLoai = tenLoai;
        }

        public static List<LoaiSanPham> LayDSLoaiSanPham()
        {
            var list = new List<LoaiSanPham>();
            DataTable dt = DanhMucDAO.Read("SELECT MaLoai, TenLoai FROM LoaiSanPham ORDER BY MaLoai;");
            foreach (DataRow row in dt.Rows)
                list.Add(new LoaiSanPham(row["MaLoai"].ToString(), row["TenLoai"].ToString()));
            return list;
        }
    }
}
