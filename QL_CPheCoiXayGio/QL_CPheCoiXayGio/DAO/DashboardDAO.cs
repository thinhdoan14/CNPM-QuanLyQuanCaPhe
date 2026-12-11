using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using DoanhThuTheoNgay = QL_CaPhe.POJO.Dashboard.DoanhThuTheoNgay;
using ChiTieuTheoNgay = QL_CaPhe.POJO.Dashboard.ChiTieuTheoNgay;

namespace QL_CaPhe.DAO
{
    public class DashboardDAO : DBConnect
    {
        private DateTime NgayBD;
        private DateTime NgayKT;
        private int SoNgay;

        public int SoNCC { get; private set; }
        public int SoSanPham { get; private set; }
        public List<KeyValuePair<string, int>> ListTopSP { get; private set; }
        public List<KeyValuePair<string, int>> ListNLSapHetHang { get; private set; }
        public List<DoanhThuTheoNgay> ListDoanhThu { get; private set; }
        public List<ChiTieuTheoNgay> ListChiTien { get; private set; }
        public List<KeyValuePair<DateTime, decimal>> RawDoanhThuNgay { get; private set; }
        public List<KeyValuePair<DateTime, decimal>> RawChiTienNgay { get; private set; }
        public DataTable TopSPTheoNgay { get; private set; }
        public DataTable TonKhoDayDu { get; private set; }
        public DataTable DoanhThuChiTiet { get; private set; }
        public DataTable ChiTienChiTiet { get; private set; }
        public int SoDH { get; private set; }
        public int SoPN { get; private set; }
        public decimal TongDoanhThu { get; set; }
        public decimal TongChiTien { get; set; }

        private const string PaidFilter = "(HD.GhiChu IS NULL OR (HD.GhiChu NOT LIKE 'Pending%' AND HD.GhiChu NOT LIKE 'Cancelled%'))";

        private void GetNumberItems()
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = "SELECT COUNT(*) FROM NhaCungCap WHERE DiaChi IS NULL OR DiaChi NOT LIKE N'%[[]Ngừng SD]'";
                    SoNCC = (int)command.ExecuteScalar();

                    command.CommandText = "SELECT COUNT(*) FROM SanPham";
                    SoSanPham = (int)command.ExecuteScalar();

                    command.CommandText = @"SELECT COUNT(*) FROM HoaDon HD WHERE HD.ThoiGianLap >= @fromDate AND HD.ThoiGianLap < @toDate AND " + PaidFilter;
                    command.Parameters.Add("@fromDate", SqlDbType.DateTime).Value = NgayBD;
                    command.Parameters.Add("@toDate", SqlDbType.DateTime).Value = NgayKT;
                    SoDH = (int)command.ExecuteScalar();

                    command.CommandText = @"SELECT COUNT(*) FROM PhieuNhap WHERE NgayNhap >= @fromDate AND NgayNhap < @toDate";
                    SoPN = (int)command.ExecuteScalar();
                }
            }
        }

        private void GetOrderAnalisys()
        {
            ListDoanhThu = new List<DoanhThuTheoNgay>();
            RawDoanhThuNgay = new List<KeyValuePair<DateTime, decimal>>();
            DoanhThuChiTiet = new DataTable();
            TongDoanhThu = 0;
            using (var connection = GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = @"SELECT CAST(HD.ThoiGianLap AS date), ISNULL(SUM(HD.TongTien),0)
                        FROM HoaDon HD
                        WHERE HD.ThoiGianLap >= @fromDate AND HD.ThoiGianLap < @toDate AND " + PaidFilter + @"
                        GROUP BY CAST(HD.ThoiGianLap AS date)
                        ORDER BY CAST(HD.ThoiGianLap AS date)";
                    command.Parameters.Add("@fromDate", SqlDbType.DateTime).Value = NgayBD;
                    command.Parameters.Add("@toDate", SqlDbType.DateTime).Value = NgayKT;
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            decimal val = Convert.ToDecimal(reader[1]);
                            RawDoanhThuNgay.Add(new KeyValuePair<DateTime, decimal>((DateTime)reader[0], val));
                            TongDoanhThu += val;
                        }
                    }

                    command.CommandText = @"SELECT HD.MaHoaDon, CAST(HD.ThoiGianLap AS date) AS NgayLap, HD.ThoiGianLap,
                        ISNULL(NV.TenNhanVien, HD.MaNhanVien) AS TenNhanVien,
                        ISNULL((SELECT SUM(CT.SoLuong) FROM ChiTietHoaDon CT WHERE CT.MaHoaDon = HD.MaHoaDon), 0) AS SoLuongMon,
                        ISNULL(HD.TongTien, 0) AS TongTien
                        FROM HoaDon HD
                        LEFT JOIN NhanVien NV ON NV.MaNhanVien = HD.MaNhanVien
                        WHERE HD.ThoiGianLap >= @fromDate AND HD.ThoiGianLap < @toDate AND " + PaidFilter + @"
                        ORDER BY HD.ThoiGianLap DESC, HD.MaHoaDon DESC";
                    using (var adapter = new SqlDataAdapter(command)) adapter.Fill(DoanhThuChiTiet);

                    if (SoNgay <= 31)
                    {
                        foreach (var item in RawDoanhThuNgay)
                            ListDoanhThu.Add(new DoanhThuTheoNgay { Date = item.Key.ToString("dd/MM/yyyy"), TotalAmount = item.Value });
                    }
                    else if (SoNgay <= 92)
                    {
                        ListDoanhThu = (from orderList in RawDoanhThuNgay
                                        group orderList by CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(
                                            orderList.Key, CalendarWeekRule.FirstDay, DayOfWeek.Monday)
                                        into order
                                        select new DoanhThuTheoNgay
                                        {
                                            Date = "Tuần " + order.Key + " (" + order.Min(x => x.Key).ToString("dd/MM") + ")",
                                            TotalAmount = order.Sum(amount => amount.Value)
                                        }).ToList();
                    }
                    else
                    {
                        ListDoanhThu = (from orderList in RawDoanhThuNgay
                                        group orderList by orderList.Key.ToString("MM/yyyy")
                                        into order
                                        select new DoanhThuTheoNgay
                                        {
                                            Date = order.Key,
                                            TotalAmount = order.Sum(amount => amount.Value)
                                        }).ToList();
                    }
                }
            }
        }

        private void GetGoodsImportAnalisys()
        {
            ListChiTien = new List<ChiTieuTheoNgay>();
            RawChiTienNgay = new List<KeyValuePair<DateTime, decimal>>();
            ChiTienChiTiet = new DataTable();
            TongChiTien = 0;
            using (var connection = GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = @"SELECT CAST(NgayNhap AS date), ISNULL(SUM(TongTien),0)
                        FROM PhieuNhap
                        WHERE NgayNhap >= @fromDate AND NgayNhap < @toDate
                        GROUP BY CAST(NgayNhap AS date)
                        ORDER BY CAST(NgayNhap AS date)";
                    command.Parameters.Add("@fromDate", SqlDbType.DateTime).Value = NgayBD;
                    command.Parameters.Add("@toDate", SqlDbType.DateTime).Value = NgayKT;
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            decimal val = Convert.ToDecimal(reader[1]);
                            RawChiTienNgay.Add(new KeyValuePair<DateTime, decimal>((DateTime)reader[0], val));
                            TongChiTien += val;
                        }
                    }

                    command.CommandText = @"SELECT PN.MaPhieuNhap, CAST(PN.NgayNhap AS date) AS NgayNhap,
                        ISNULL(NCC.TenNhaCungCap, PN.MaNhaCungCap) AS TenNhaCungCap,
                        ISNULL(NV.TenNhanVien, PN.MaNhanVien) AS TenNhanVien,
                        ISNULL((SELECT SUM(CT.SoLuong) FROM ChiTietPhieuNhap CT WHERE CT.MaPhieuNhap = PN.MaPhieuNhap), 0) AS SoLuongNhap,
                        ISNULL(PN.TongTien, 0) AS TongTien
                        FROM PhieuNhap PN
                        LEFT JOIN NhaCungCap NCC ON NCC.MaNhaCungCap = PN.MaNhaCungCap
                        LEFT JOIN NhanVien NV ON NV.MaNhanVien = PN.MaNhanVien
                        WHERE PN.NgayNhap >= @fromDate AND PN.NgayNhap < @toDate
                        ORDER BY PN.NgayNhap DESC, PN.MaPhieuNhap DESC";
                    using (var adapter = new SqlDataAdapter(command)) adapter.Fill(ChiTienChiTiet);

                    if (SoNgay <= 31)
                    {
                        foreach (var item in RawChiTienNgay)
                            ListChiTien.Add(new ChiTieuTheoNgay { Date = item.Key.ToString("dd/MM/yyyy"), TotalAmount = item.Value });
                    }
                    else if (SoNgay <= 92)
                    {
                        ListChiTien = (from orderList in RawChiTienNgay
                                       group orderList by CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(
                                           orderList.Key, CalendarWeekRule.FirstDay, DayOfWeek.Monday)
                                       into order
                                       select new ChiTieuTheoNgay
                                       {
                                           Date = "Tuần " + order.Key + " (" + order.Min(x => x.Key).ToString("dd/MM") + ")",
                                           TotalAmount = order.Sum(amount => amount.Value)
                                       }).ToList();
                    }
                    else
                    {
                        ListChiTien = (from orderList in RawChiTienNgay
                                       group orderList by orderList.Key.ToString("MM/yyyy")
                                       into order
                                       select new ChiTieuTheoNgay
                                       {
                                           Date = order.Key,
                                           TotalAmount = order.Sum(amount => amount.Value)
                                       }).ToList();
                    }
                }
            }
        }

        private void GetGoodsAnalisys()
        {
            ListTopSP = new List<KeyValuePair<string, int>>();
            ListNLSapHetHang = new List<KeyValuePair<string, int>>();
            TopSPTheoNgay = new DataTable();
            TonKhoDayDu = new DataTable();
            using (var connection = GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = @"SELECT TOP 5 SP.TenSanPham, SUM(CTHD.SoLuong) AS SL
                        FROM ChiTietHoaDon CTHD
                        JOIN SanPham SP ON CTHD.MaSanPham = SP.MaSanPham
                        JOIN HoaDon HD ON CTHD.MaHoaDon = HD.MaHoaDon
                        WHERE HD.ThoiGianLap >= @fromDate AND HD.ThoiGianLap < @toDate AND " + PaidFilter + @"
                        GROUP BY SP.TenSanPham ORDER BY SL DESC";
                    command.Parameters.Add("@fromDate", SqlDbType.DateTime).Value = NgayBD;
                    command.Parameters.Add("@toDate", SqlDbType.DateTime).Value = NgayKT;
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                            ListTopSP.Add(new KeyValuePair<string, int>(reader[0].ToString(), Convert.ToInt32(reader[1])));
                    }

                    command.CommandText = @"SELECT CAST(HD.ThoiGianLap AS date) AS NgayBan, SP.TenSanPham, SUM(CTHD.SoLuong) AS SoLuong, SUM(ISNULL(CTHD.ThanhTien,0)) AS ThanhTien
                        FROM ChiTietHoaDon CTHD
                        JOIN SanPham SP ON CTHD.MaSanPham = SP.MaSanPham
                        JOIN HoaDon HD ON CTHD.MaHoaDon = HD.MaHoaDon
                        WHERE HD.ThoiGianLap >= @fromDate AND HD.ThoiGianLap < @toDate AND " + PaidFilter + @"
                        GROUP BY CAST(HD.ThoiGianLap AS date), SP.TenSanPham
                        ORDER BY NgayBan DESC, SoLuong DESC";
                    using (var adapter = new SqlDataAdapter(command)) adapter.Fill(TopSPTheoNgay);

                    command.CommandText = @"SELECT TenNguyenLieu, ISNULL(SoLuongTon,0) FROM NguyenLieu WHERE ISNULL(SoLuongTon,0) <= 10 ORDER BY SoLuongTon ASC, TenNguyenLieu ASC";
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                            ListNLSapHetHang.Add(new KeyValuePair<string, int>(reader[0].ToString(), Convert.ToInt32(reader[1])));
                    }

                    command.CommandText = @"SELECT NL.MaNguyenLieu, NL.TenNguyenLieu, NL.XuatXu,
                        ISNULL((SELECT SUM(CTPN.SoLuong) FROM ChiTietPhieuNhap CTPN JOIN PhieuNhap PN ON PN.MaPhieuNhap=CTPN.MaPhieuNhap WHERE CTPN.MaNguyenLieu=NL.MaNguyenLieu AND PN.NgayNhap>=@fromDate AND PN.NgayNhap<@toDate), 0) AS NhapTrongKy,
                        ISNULL(NL.SoLuongTon, 0) AS SoLuongTon,
                        (SELECT MAX(PN.NgayNhap) FROM ChiTietPhieuNhap CTPN JOIN PhieuNhap PN ON PN.MaPhieuNhap=CTPN.MaPhieuNhap WHERE CTPN.MaNguyenLieu=NL.MaNguyenLieu AND PN.NgayNhap<@toDate) AS NgayNhapGanNhat
                        FROM NguyenLieu NL ORDER BY NL.MaNguyenLieu";
                    using (var adapter = new SqlDataAdapter(command)) adapter.Fill(TonKhoDayDu);
                }
            }
        }

        public bool LoadData(DateTime ngayBD, DateTime ngayKT)
        {
            NgayBD = ngayBD.Date;
            NgayKT = ngayKT.Date.AddDays(1);
            SoNgay = (NgayKT - NgayBD).Days;

            GetNumberItems();
            GetOrderAnalisys();
            GetGoodsAnalisys();
            GetGoodsImportAnalisys();

            return true;
        }
    }
}
