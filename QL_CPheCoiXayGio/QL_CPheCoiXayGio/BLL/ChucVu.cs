using QL_CaPhe.DAO;
using System;
using System.Collections.Generic;
using System.Data;

namespace QL_CaPhe
{
    // Thực thể Chức vụ (1 - N với Nhân viên và 1 - N với Tài khoản)
    public class ChucVu
    {
        public string MaChucVu { get; set; }
        public string TenChucVu { get; set; }
        public int LuongCoBan { get; set; }
        public List<NhanVien> DanhSachNhanVien { get; set; }
        public List<TaiKhoan> DanhSachTaiKhoan { get; set; }

        public ChucVu()
        {
            DanhSachNhanVien = new List<NhanVien>();
            DanhSachTaiKhoan = new List<TaiKhoan>();
        }

        public ChucVu(string maChucVu, string tenChucVu, int luongCoBan) : this()
        {
            MaChucVu = maChucVu;
            TenChucVu = tenChucVu;
            LuongCoBan = luongCoBan;
        }

        public static List<ChucVu> LayDSChucVu()
        {
            var list = new List<ChucVu>();
            DataTable dt = DanhMucDAO.Read("SELECT MaChucVu, TenChucVu, ISNULL(LuongCoBan,0) AS LuongCoBan FROM ChucVu ORDER BY MaChucVu;");
            foreach (DataRow row in dt.Rows)
                list.Add(new ChucVu(row["MaChucVu"].ToString(), row["TenChucVu"].ToString(), Convert.ToInt32(row["LuongCoBan"])));
            return list;
        }
    }
}
