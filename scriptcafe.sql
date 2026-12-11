USE [master]
GO

IF DB_ID(N'QL_CPheCoiXayGio_BanTrang') IS NOT NULL THROW 51200, N'Cơ sở dữ liệu đã tồn tại.', 1;
CREATE DATABASE [QL_CPheCoiXayGio_BanTrang]
GO
USE [QL_CPheCoiXayGio_BanTrang]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[BangLuong](
	[MaBangLuong] [varchar](10) NOT NULL,
	[MaNhanVien] [varchar](10) NOT NULL,
	[ThoiGianTraLuong] [date] NULL,
	[PhuCap] [int] NULL,
	[Luong] [int] NULL,
 CONSTRAINT [PK_BangLuong] PRIMARY KEY CLUSTERED 
(
	[MaBangLuong] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CaLam](
	[MaCaLam] [varchar](10) NOT NULL,
	[GioBatDau] [time](7) NULL,
	[GioKetThuc] [time](7) NULL,
	[TongGio] [int] NULL,
 CONSTRAINT [PK_CaLam] PRIMARY KEY CLUSTERED 
(
	[MaCaLam] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ChiTietCaLam](
	[MaCaLam] [varchar](10) NOT NULL,
	[MaNhanVien] [varchar](10) NOT NULL,
	[NgayLam] [date] NOT NULL,
 CONSTRAINT [PK_ChiTietCaLam] PRIMARY KEY CLUSTERED 
(
	[MaCaLam] ASC,
	[MaNhanVien] ASC,
	[NgayLam] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ChiTietHoaDon](
	[MaHoaDon] [varchar](10) NOT NULL,
	[MaSanPham] [varchar](10) NOT NULL,
	[SoLuong] [int] NULL,
	[ThanhTien] [int] NULL,
	[GhiChu] [text] NULL,
 CONSTRAINT [PK_ChiTietHoaDon] PRIMARY KEY CLUSTERED 
(
	[MaSanPham] ASC,
	[MaHoaDon] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ChiTietPhieuNhap](
	[MaPhieuNhap] [varchar](10) NOT NULL,
	[MaNguyenLieu] [varchar](10) NOT NULL,
	[SoLuong] [int] NULL,
	[DonGia] [int] NULL,
	[ThanhTien] [int] NULL,
	[GhiChu] [text] NULL,
 CONSTRAINT [PK_ChiTietPhieuNhap] PRIMARY KEY CLUSTERED 
(
	[MaPhieuNhap] ASC,
	[MaNguyenLieu] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ChucVu](
	[MaChucVu] [varchar](10) NOT NULL,
	[TenChucVu] [nvarchar](20) NULL,
	[LuongCoBan] [int] NULL,
 CONSTRAINT [PK_ChucVu] PRIMARY KEY CLUSTERED 
(
	[MaChucVu] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[HoaDon](
	[MaHoaDon] [varchar](10) NOT NULL,
	[TongTien] [int] NULL,
	[ThoiGianLap] [datetime] NULL,
	[MaNhanVien] [varchar](10) NULL,
	[GhiChu] [varchar](100) NULL,
 CONSTRAINT [PK_HoaDon] PRIMARY KEY CLUSTERED 
(
	[MaHoaDon] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[LoaiSanPham](
	[MaLoai] [varchar](10) NOT NULL,
	[TenLoai] [nvarchar](100) NULL,
 CONSTRAINT [PK_LoaiSanPham] PRIMARY KEY CLUSTERED 
(
	[MaLoai] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[NguyenLieu](
	[MaNguyenLieu] [varchar](10) NOT NULL,
	[TenNguyenLieu] [nvarchar](100) NULL,
	[XuatXu] [nvarchar](30) NULL,
	[SoLuongTon] [int] NULL,
 CONSTRAINT [PK_NguyenLieu] PRIMARY KEY CLUSTERED 
(
	[MaNguyenLieu] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[NhaCungCap](
	[MaNhaCungCap] [varchar](10) NOT NULL,
	[TenNhaCungCap] [nvarchar](200) NULL,
	[SoDienThoai] [varchar](12) NULL,
	[Email] [varchar](100) NULL,
	[DiaChi] [nvarchar](200) NULL,
 CONSTRAINT [PK_NhaCungCap] PRIMARY KEY CLUSTERED 
(
	[MaNhaCungCap] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[NhanVien](
	[MaNhanVien] [varchar](10) NOT NULL,
	[TenNhanVien] [nvarchar](200) NULL,
	[NgaySinh] [date] NULL,
	[GioiTinh] [bit] NULL,
	[DiaChi] [nvarchar](200) NULL,
	[NgayVaoLam] [date] NULL,
	[NgayNghi] [date] NULL,
	[MaChucVu] [varchar](10) NULL,
 CONSTRAINT [PK_NhanVien] PRIMARY KEY CLUSTERED 
(
	[MaNhanVien] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PhieuNhap](
	[MaPhieuNhap] [varchar](10) NOT NULL,
	[NgayNhap] [date] NULL,
	[TongTien] [int] NULL,
	[MaNhaCungCap] [varchar](10) NULL,
	[MaNhanVien] [varchar](10) NULL,
 CONSTRAINT [PK_PhieuNhap] PRIMARY KEY CLUSTERED 
(
	[MaPhieuNhap] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SanPham](
	[MaSanPham] [varchar](10) NOT NULL,
	[TenSanPham] [nvarchar](200) NULL,
	[GiaBan] [int] NULL,
	[MaLoai] [varchar](10) NULL,
	[TrangThai] [nvarchar](10) NULL,
 CONSTRAINT [PK_SanPham] PRIMARY KEY CLUSTERED 
(
	[MaSanPham] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TaiKhoan](
	[TenDangNhap] [varchar](50) NOT NULL,
	[MatKhau] [varchar](50) NULL,
	[MaChucVu] [varchar](10) NULL,
 CONSTRAINT [PK_TaiKhoan] PRIMARY KEY CLUSTERED 
(
	[TenDangNhap] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
GO
GO
GO
GO
GO
GO
GO
GO
GO
GO
GO
GO
GO
GO
GO
GO
GO
GO

INSERT dbo.ChucVu (MaChucVu, TenChucVu, LuongCoBan) VALUES
('QL', N'Quản lý', 40000), ('BH', N'Nhân viên bán hàng', 25000), ('K', N'Nhân viên kho', 20000);
GO
INSERT dbo.CaLam (MaCaLam, GioBatDau, GioKetThuc, TongGio) VALUES
('CL001','08:00','12:00',4), ('CL002','12:00','18:00',6), ('CL003','18:00','22:00',4);
GO
INSERT dbo.LoaiSanPham (MaLoai, TenLoai) VALUES
('Coffee',N'Cà phê'), ('Tea',N'Trà'), ('MilkTea',N'Trà sữa'),
('Cold',N'Đá xay'), ('PhinDi',N'Cà phê phin'), ('Cake',N'Bánh ngọt');
GO
INSERT dbo.NguyenLieu (MaNguyenLieu, TenNguyenLieu, XuatXu, SoLuongTon) VALUES
('NL001',N'Cà phê Arabica (kg)',N'Việt Nam',0),
('NL002',N'Cà phê Robusta (kg)',N'Việt Nam',0),
('NL003',N'Sữa tươi (hộp)',N'Việt Nam',0),
('NL004',N'Sữa đặc (lon)',N'Việt Nam',0),
('NL005',N'Đường (kg)',N'Việt Nam',0),
('NL006',N'Trà đen (gói)',N'Việt Nam',0),
('NL007',N'Đào ngâm (hộp)',N'Việt Nam',0),
('NL008',N'Bột matcha (gói)',N'Nhật Bản',0);
GO
INSERT dbo.NhaCungCap (MaNhaCungCap, TenNhaCungCap, SoDienThoai, Email, DiaChi) VALUES
('NCC001',N'Cà phê Tây Nguyên', '0900000001','caphe@example.com',N'Địa chỉ mẫu 01, TP. Hồ Chí Minh'),
('NCC002',N'Sữa Thành Phát', '0900000002','sua@example.com',N'Địa chỉ mẫu 02, TP. Hồ Chí Minh'),
('NCC003',N'Trà Việt', '0900000003','tra@example.com',N'Địa chỉ mẫu 03, TP. Hồ Chí Minh'),
('NCC004',N'Nguyên liệu An Bình', '0900000004','nguyenlieu@example.com',N'Địa chỉ mẫu 04, TP. Hồ Chí Minh');
GO
INSERT dbo.SanPham (MaSanPham, TenSanPham, GiaBan, MaLoai, TrangThai) VALUES
('SP001',N'Cà phê đen đá',25000,'Coffee',N'Đang bán'),
('SP002',N'Cà phê sữa đá',30000,'Coffee',N'Đang bán'),
('SP003',N'Bạc xỉu',35000,'Coffee',N'Đang bán'),
('SP004',N'Latte',40000,'Coffee',N'Đang bán'),
('SP005',N'Trà đào cam sả',45000,'Tea',N'Đang bán'),
('SP006',N'Trà chanh',30000,'Tea',N'Đang bán'),
('SP007',N'Trà sữa truyền thống',40000,'MilkTea',N'Đang bán'),
('SP008',N'Trà sữa matcha',45000,'MilkTea',N'Đang bán'),
('SP009',N'Matcha đá xay',50000,'Cold',N'Đang bán'),
('SP010',N'Cà phê phin sữa',35000,'PhinDi',N'Đang bán'),
('SP011',N'Bánh tiramisu',35000,'Cake',N'Đang bán'),
('SP012',N'Bánh phô mai',35000,'Cake',N'Đang bán');
GO
INSERT dbo.TaiKhoan (TenDangNhap, MatKhau, MaChucVu) VALUES
('admin','123','QL'), ('banhang','123','BH'), ('quanlykho','123','K');
GO

ALTER TABLE [dbo].[BangLuong] ADD  DEFAULT ('BL000') FOR [MaBangLuong]
GO
ALTER TABLE [dbo].[CaLam] ADD  DEFAULT ('CL000') FOR [MaCaLam]
GO
ALTER TABLE [dbo].[ChiTietHoaDon] ADD  DEFAULT ((1)) FOR [SoLuong]
GO
ALTER TABLE [dbo].[ChiTietHoaDon] ADD  DEFAULT ((0)) FOR [ThanhTien]
GO
ALTER TABLE [dbo].[ChiTietPhieuNhap] ADD  DEFAULT ((1)) FOR [SoLuong]
GO
ALTER TABLE [dbo].[ChiTietPhieuNhap] ADD  DEFAULT ((0)) FOR [ThanhTien]
GO
ALTER TABLE [dbo].[HoaDon] ADD  DEFAULT ('HD000') FOR [MaHoaDon]
GO
ALTER TABLE [dbo].[HoaDon] ADD  DEFAULT ((0)) FOR [TongTien]
GO
ALTER TABLE [dbo].[NguyenLieu] ADD  DEFAULT ('NL000') FOR [MaNguyenLieu]
GO
ALTER TABLE [dbo].[NhaCungCap] ADD  DEFAULT ('NCC000') FOR [MaNhaCungCap]
GO
ALTER TABLE [dbo].[NhanVien] ADD  DEFAULT ('NV000') FOR [MaNhanVien]
GO
ALTER TABLE [dbo].[PhieuNhap] ADD  DEFAULT ('PN000') FOR [MaPhieuNhap]
GO
ALTER TABLE [dbo].[PhieuNhap] ADD  DEFAULT ((0)) FOR [TongTien]
GO
ALTER TABLE [dbo].[SanPham] ADD  DEFAULT ('SP000') FOR [MaSanPham]
GO
ALTER TABLE [dbo].[BangLuong]  WITH CHECK ADD  CONSTRAINT [FK_BangLuong_NhanVien] FOREIGN KEY([MaNhanVien])
REFERENCES [dbo].[NhanVien] ([MaNhanVien])
GO
ALTER TABLE [dbo].[BangLuong] CHECK CONSTRAINT [FK_BangLuong_NhanVien]
GO
ALTER TABLE [dbo].[ChiTietCaLam]  WITH CHECK ADD  CONSTRAINT [FK_ChiTietCaLam_CaLam] FOREIGN KEY([MaCaLam])
REFERENCES [dbo].[CaLam] ([MaCaLam])
GO
ALTER TABLE [dbo].[ChiTietCaLam] CHECK CONSTRAINT [FK_ChiTietCaLam_CaLam]
GO
ALTER TABLE [dbo].[ChiTietCaLam]  WITH CHECK ADD  CONSTRAINT [FK_ChiTietCaLam_NhanVien] FOREIGN KEY([MaNhanVien])
REFERENCES [dbo].[NhanVien] ([MaNhanVien])
GO
ALTER TABLE [dbo].[ChiTietCaLam] CHECK CONSTRAINT [FK_ChiTietCaLam_NhanVien]
GO
ALTER TABLE [dbo].[ChiTietHoaDon]  WITH CHECK ADD  CONSTRAINT [FK_ChiTietHoaDon_HoaDon] FOREIGN KEY([MaHoaDon])
REFERENCES [dbo].[HoaDon] ([MaHoaDon])
GO
ALTER TABLE [dbo].[ChiTietHoaDon] CHECK CONSTRAINT [FK_ChiTietHoaDon_HoaDon]
GO
ALTER TABLE [dbo].[ChiTietHoaDon]  WITH CHECK ADD  CONSTRAINT [FK_ChiTietHoaDon_SanPham] FOREIGN KEY([MaSanPham])
REFERENCES [dbo].[SanPham] ([MaSanPham])
GO
ALTER TABLE [dbo].[ChiTietHoaDon] CHECK CONSTRAINT [FK_ChiTietHoaDon_SanPham]
GO
ALTER TABLE [dbo].[ChiTietPhieuNhap]  WITH CHECK ADD  CONSTRAINT [FK_ChiTietPhieuNhap_NguyenLieu] FOREIGN KEY([MaNguyenLieu])
REFERENCES [dbo].[NguyenLieu] ([MaNguyenLieu])
GO
ALTER TABLE [dbo].[ChiTietPhieuNhap] CHECK CONSTRAINT [FK_ChiTietPhieuNhap_NguyenLieu]
GO
ALTER TABLE [dbo].[ChiTietPhieuNhap]  WITH CHECK ADD  CONSTRAINT [FK_ChiTietPhieuNhap_PhieuNhap] FOREIGN KEY([MaPhieuNhap])
REFERENCES [dbo].[PhieuNhap] ([MaPhieuNhap])
GO
ALTER TABLE [dbo].[ChiTietPhieuNhap] CHECK CONSTRAINT [FK_ChiTietPhieuNhap_PhieuNhap]
GO
ALTER TABLE [dbo].[HoaDon]  WITH CHECK ADD  CONSTRAINT [FK_HoaDon_NhanVien] FOREIGN KEY([MaNhanVien])
REFERENCES [dbo].[NhanVien] ([MaNhanVien])
GO
ALTER TABLE [dbo].[HoaDon] CHECK CONSTRAINT [FK_HoaDon_NhanVien]
GO
ALTER TABLE [dbo].[NhanVien]  WITH CHECK ADD  CONSTRAINT [FK_NhanVien_ChucVu] FOREIGN KEY([MaChucVu])
REFERENCES [dbo].[ChucVu] ([MaChucVu])
GO
ALTER TABLE [dbo].[NhanVien] CHECK CONSTRAINT [FK_NhanVien_ChucVu]
GO
ALTER TABLE [dbo].[PhieuNhap]  WITH CHECK ADD  CONSTRAINT [FK_PhieuNhap_NhaCungCap] FOREIGN KEY([MaNhaCungCap])
REFERENCES [dbo].[NhaCungCap] ([MaNhaCungCap])
GO
ALTER TABLE [dbo].[PhieuNhap] CHECK CONSTRAINT [FK_PhieuNhap_NhaCungCap]
GO
ALTER TABLE [dbo].[PhieuNhap]  WITH CHECK ADD  CONSTRAINT [FK_PhieuNhap_NhanVien] FOREIGN KEY([MaNhanVien])
REFERENCES [dbo].[NhanVien] ([MaNhanVien])
GO
ALTER TABLE [dbo].[PhieuNhap] CHECK CONSTRAINT [FK_PhieuNhap_NhanVien]
GO
ALTER TABLE [dbo].[SanPham]  WITH CHECK ADD  CONSTRAINT [FK_SanPham_LoaiSanPham] FOREIGN KEY([MaLoai])
REFERENCES [dbo].[LoaiSanPham] ([MaLoai])
GO
ALTER TABLE [dbo].[SanPham] CHECK CONSTRAINT [FK_SanPham_LoaiSanPham]
GO
ALTER TABLE [dbo].[TaiKhoan]  WITH CHECK ADD  CONSTRAINT [FK_TaiKhoan_ChucVu] FOREIGN KEY([MaChucVu])
REFERENCES [dbo].[ChucVu] ([MaChucVu])
GO
ALTER TABLE [dbo].[TaiKhoan] CHECK CONSTRAINT [FK_TaiKhoan_ChucVu]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROC [dbo].[pc_TimMaTiepTheo]
    @table VARCHAR(20),
    @id VARCHAR(10) OUT
 AS
 BEGIN
     DECLARE @index INT
     SET @index = 1
     IF @table = 'SanPham'
         BEGIN 
         SET @id = 'SP001'
         
         WHILE EXISTS(SELECT MaSanPham FROM SanPham WHERE MaSanPham = @id)
         BEGIN
             SET @index = @index + 1
             SET @id = 'SP' + REPLICATE('0',3 - LEN(CAST(@index AS VARCHAR))) + CAST(@index AS VARCHAR)
         END
     END

	ELSE IF @table = 'NhaCungCap'
    BEGIN
        SET @id = 'NCC001'
        
        WHILE EXISTS(SELECT MaNhaCungCap FROM NhaCungCap WHERE MaNhaCungCap = @id)
        BEGIN
            SET @index = @index + 1
            SET @id = 'NCC' + REPLICATE('0',3 - LEN(CAST(@index AS VARCHAR))) + CAST(@index AS VARCHAR)
        END
    END
 
 	ELSE IF @table = 'NhanVien'
         BEGIN 
         SET @id = 'NV001'
         
         WHILE EXISTS(SELECT MaNhanVien  FROM NhanVien WHERE MaNhanVien = @id)
         BEGIN
             SET @index = @index + 1
             SET @id = 'NV' + REPLICATE('0',3 - LEN(CAST(@index AS VARCHAR))) + CAST(@index AS VARCHAR)
         END
     END

	 ELSE IF @table = 'PhieuNhap'
         BEGIN 
         SET @id = 'PN001'
         
         WHILE EXISTS(SELECT MaPhieuNhap  FROM PhieuNhap WHERE MaPhieuNhap = @id)
         BEGIN
             SET @index = @index + 1
             SET @id = 'PN' + REPLICATE('0',3 - LEN(CAST(@index AS VARCHAR))) + CAST(@index AS VARCHAR)
         END
     END

	 ELSE IF @table = 'HoaDon'
         BEGIN 
         SET @id = 'HD001'
         
         WHILE EXISTS(SELECT MaHoaDon  FROM HoaDon WHERE MaHoaDon = @id)
         BEGIN
             SET @index = @index + 1
             SET @id = 'HD' + REPLICATE('0',3 - LEN(CAST(@index AS VARCHAR))) + CAST(@index AS VARCHAR)
         END
     END

	 ELSE IF @table = 'NguyenLieu'
         BEGIN 
         SET @id = 'NL001'
         
         WHILE EXISTS(SELECT MaNguyenLieu  FROM NguyenLieu WHERE MaNguyenLieu = @id)
         BEGIN
             SET @index = @index + 1
             SET @id = 'NL' + REPLICATE('0',3 - LEN(CAST(@index AS VARCHAR))) + CAST(@index AS VARCHAR)
         END
     END

	 ELSE IF @table = 'CaLam'
         BEGIN 
         SET @id = 'CL001'
         
         WHILE EXISTS(SELECT MaCaLam  FROM CaLam WHERE MaCaLam = @id)
         BEGIN
             SET @index = @index + 1
             SET @id = 'CL' + REPLICATE('0',3 - LEN(CAST(@index AS VARCHAR))) + CAST(@index AS VARCHAR)
         END
     END

	 ELSE IF @table = 'BangLuong'
         BEGIN 
         SET @id = 'BL001'
         
         WHILE EXISTS(SELECT MaBangLuong  FROM BangLuong WHERE MaBangLuong = @id)
         BEGIN
             SET @index = @index + 1
             SET @id = 'BL' + REPLICATE('0',3 - LEN(CAST(@index AS VARCHAR))) + CAST(@index AS VARCHAR)
         END
     END
 
 END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[PROC_TINHPHUCAP_THEOGIOLAM] (
  @MANHANVIEN VARCHAR(10),
  @Phucap INT OUTPUT
)
AS
BEGIN
  DECLARE @LatestPaymentDate DATE;
  DECLARE @TongGioLam INT;

  SELECT TOP 1 @LatestPaymentDate = THOIGIANTRALUONG
  FROM BANGLUONG
  WHERE MANHANVIEN = @MaNhanVien
  ORDER BY THOIGIANTRALUONG DESC;

  IF @@ROWCOUNT = 0
  BEGIN
    SET @Phucap = -1;
    RETURN;
  END;

  SELECT @TongGioLam = ISNULL(SUM(TONGGIO), 0)
  FROM CHITIETCALAM CT
  JOIN CALAM C ON CT.MACALAM = C.MACALAM
  WHERE CT.MANHANVIEN = @MaNhanVien
    AND CT.NGAYLAM > @LatestPaymentDate;

  SET @Phucap = 
    CASE 
      WHEN @TongGioLam > 50 THEN 200000
      WHEN @TongGioLam > 20 THEN 100000
      ELSE 0
    END;

END;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[PROC_TinhTongLuongNhanVien]
    @MaNhanVien VARCHAR(10),
    @Luong INT OUTPUT
AS
BEGIN
    DECLARE @TongGioLam INT = 0;
    DECLARE @LuongCoBan INT = 0;
    DECLARE @PhuCap INT = 0;
    DECLARE @TongLuong INT = 0;

    EXEC PROC_TINHTONGSOGIOLAM @MaNhanVien, @TongGioLam OUTPUT;
    EXEC PROC_TINHPHUCAP_THEOGIOLAM @MaNhanVien, @PhuCap OUTPUT;

    SELECT @LuongCoBan = CV.LUONGCOBAN
    FROM NHANVIEN NV
    JOIN CHUCVU CV ON NV.MACHUCVU = CV.MACHUCVU
    WHERE NV.MANHANVIEN = @MaNhanVien;

    SET @TongLuong = @TongGioLam * @LuongCoBan + @PhuCap;
    SET @Luong = @TongLuong;

    SELECT @MaNhanVien AS MANHANVIEN, @TongLuong AS TongLuong;
END;

GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[PROC_TINHTONGSOGIOLAM]
    @MANHANVIEN VARCHAR(10),
	@TongGioLam INT OUTPUT
AS
BEGIN
    DECLARE @LatestPaymentDate DATE;

    SELECT @LatestPaymentDate = MAX(THOIGIANTRALUONG)
    FROM BANGLUONG
    WHERE MANHANVIEN = @MaNhanVien;

    SELECT 
        @TongGioLam = SUM(TONGGIO)
    FROM CHITIETCALAM CT
    JOIN CALAM C ON CT.MACALAM = C.MACALAM
    WHERE CT.MANHANVIEN = @MaNhanVien
        AND CT.NGAYLAM > @LatestPaymentDate;
END;
GO
USE [master]
GO
ALTER DATABASE [QL_CPheCoiXayGio_BanTrang] SET  READ_WRITE 
GO

USE [QL_CPheCoiXayGio_BanTrang];
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;
GO

DECLARE @Default_NhanVien sysname;
SELECT @Default_NhanVien = dc.name
FROM sys.default_constraints dc
JOIN sys.columns c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id
WHERE dc.parent_object_id = OBJECT_ID('dbo.[NhanVien]') AND c.name = 'MaNhanVien';
IF @Default_NhanVien IS NOT NULL
    EXEC('ALTER TABLE dbo.[NhanVien] DROP CONSTRAINT [' + @Default_NhanVien + ']');
ALTER TABLE dbo.[NhanVien] ADD CONSTRAINT [DF_NhanVien_TuSinhMa] DEFAULT ('') FOR [MaNhanVien];
GO
CREATE OR ALTER TRIGGER dbo.[trg_NhanVien_TuSinhMa]
ON dbo.[NhanVien]
INSTEAD OF INSERT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Max bigint;
    SELECT @Max = ISNULL(MAX(TRY_CONVERT(bigint, SUBSTRING([MaNhanVien], 3, 10))), 0)
    FROM dbo.[NhanVien] WITH (TABLOCKX, HOLDLOCK)
    WHERE LEFT([MaNhanVien], 2) = 'NV';
    SELECT @Max = ISNULL(MAX(CASE WHEN TRY_CONVERT(bigint, SUBSTRING([MaNhanVien], 3, 10)) > @Max THEN TRY_CONVERT(bigint, SUBSTRING([MaNhanVien], 3, 10)) ELSE @Max END), @Max)
    FROM inserted
    WHERE LEFT([MaNhanVien], 2) = 'NV';
    IF @Max + (SELECT COUNT_BIG(*) FROM inserted WHERE [MaNhanVien] IS NULL OR LTRIM(RTRIM([MaNhanVien])) = '' OR [MaNhanVien] = 'NV000') > 99999999
        THROW 51001, 'Ma vuot qua do dai 10 ky tu cua bang NhanVien.', 1;

    SET NOCOUNT OFF;
    ;WITH NewRows AS
    (
        SELECT *,
            SUM(CONVERT(bigint, CASE WHEN [MaNhanVien] IS NULL OR LTRIM(RTRIM([MaNhanVien])) = '' OR [MaNhanVien] = 'NV000' THEN 1 ELSE 0 END))
                OVER (ORDER BY (SELECT NULL) ROWS UNBOUNDED PRECEDING) AS NewIndex
        FROM inserted
    )
    INSERT dbo.[NhanVien] ([MaNhanVien], [TenNhanVien], [NgaySinh], [GioiTinh], [DiaChi], [NgayVaoLam], [NgayNghi], [MaChucVu])
    SELECT CASE WHEN [MaNhanVien] IS NULL OR LTRIM(RTRIM([MaNhanVien])) = '' OR [MaNhanVien] = 'NV000'
        THEN 'NV' + REPLICATE('0', CASE WHEN LEN(CONVERT(varchar(20), @Max + NewIndex)) < 3 THEN 3 - LEN(CONVERT(varchar(20), @Max + NewIndex)) ELSE 0 END) + CONVERT(varchar(20), @Max + NewIndex)
        ELSE [MaNhanVien] END, [TenNhanVien], [NgaySinh], [GioiTinh], [DiaChi], [NgayVaoLam], [NgayNghi], [MaChucVu]
    FROM NewRows;
END;
GO

DECLARE @Default_PhieuNhap sysname;
SELECT @Default_PhieuNhap = dc.name
FROM sys.default_constraints dc
JOIN sys.columns c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id
WHERE dc.parent_object_id = OBJECT_ID('dbo.[PhieuNhap]') AND c.name = 'MaPhieuNhap';
IF @Default_PhieuNhap IS NOT NULL
    EXEC('ALTER TABLE dbo.[PhieuNhap] DROP CONSTRAINT [' + @Default_PhieuNhap + ']');
ALTER TABLE dbo.[PhieuNhap] ADD CONSTRAINT [DF_PhieuNhap_TuSinhMa] DEFAULT ('') FOR [MaPhieuNhap];
GO
CREATE OR ALTER TRIGGER dbo.[trg_PhieuNhap_TuSinhMa]
ON dbo.[PhieuNhap]
INSTEAD OF INSERT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Max bigint;
    SELECT @Max = ISNULL(MAX(TRY_CONVERT(bigint, SUBSTRING([MaPhieuNhap], 3, 10))), 0)
    FROM dbo.[PhieuNhap] WITH (TABLOCKX, HOLDLOCK)
    WHERE LEFT([MaPhieuNhap], 2) = 'PN';
    SELECT @Max = ISNULL(MAX(CASE WHEN TRY_CONVERT(bigint, SUBSTRING([MaPhieuNhap], 3, 10)) > @Max THEN TRY_CONVERT(bigint, SUBSTRING([MaPhieuNhap], 3, 10)) ELSE @Max END), @Max)
    FROM inserted
    WHERE LEFT([MaPhieuNhap], 2) = 'PN';
    IF @Max + (SELECT COUNT_BIG(*) FROM inserted WHERE [MaPhieuNhap] IS NULL OR LTRIM(RTRIM([MaPhieuNhap])) = '' OR [MaPhieuNhap] = 'PN000') > 99999999
        THROW 51001, 'Ma vuot qua do dai 10 ky tu cua bang PhieuNhap.', 1;

    SET NOCOUNT OFF;
    ;WITH NewRows AS
    (
        SELECT *,
            SUM(CONVERT(bigint, CASE WHEN [MaPhieuNhap] IS NULL OR LTRIM(RTRIM([MaPhieuNhap])) = '' OR [MaPhieuNhap] = 'PN000' THEN 1 ELSE 0 END))
                OVER (ORDER BY (SELECT NULL) ROWS UNBOUNDED PRECEDING) AS NewIndex
        FROM inserted
    )
    INSERT dbo.[PhieuNhap] ([MaPhieuNhap], [NgayNhap], [TongTien], [MaNhaCungCap], [MaNhanVien])
    SELECT CASE WHEN [MaPhieuNhap] IS NULL OR LTRIM(RTRIM([MaPhieuNhap])) = '' OR [MaPhieuNhap] = 'PN000'
        THEN 'PN' + REPLICATE('0', CASE WHEN LEN(CONVERT(varchar(20), @Max + NewIndex)) < 3 THEN 3 - LEN(CONVERT(varchar(20), @Max + NewIndex)) ELSE 0 END) + CONVERT(varchar(20), @Max + NewIndex)
        ELSE [MaPhieuNhap] END, [NgayNhap], [TongTien], [MaNhaCungCap], [MaNhanVien]
    FROM NewRows;
END;
GO

DECLARE @Default_HoaDon sysname;
SELECT @Default_HoaDon = dc.name
FROM sys.default_constraints dc
JOIN sys.columns c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id
WHERE dc.parent_object_id = OBJECT_ID('dbo.[HoaDon]') AND c.name = 'MaHoaDon';
IF @Default_HoaDon IS NOT NULL
    EXEC('ALTER TABLE dbo.[HoaDon] DROP CONSTRAINT [' + @Default_HoaDon + ']');
ALTER TABLE dbo.[HoaDon] ADD CONSTRAINT [DF_HoaDon_TuSinhMa] DEFAULT ('') FOR [MaHoaDon];
GO
CREATE OR ALTER TRIGGER dbo.[trg_HoaDon_TuSinhMa]
ON dbo.[HoaDon]
INSTEAD OF INSERT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Max bigint;
    SELECT @Max = ISNULL(MAX(TRY_CONVERT(bigint, SUBSTRING([MaHoaDon], 3, 10))), 0)
    FROM dbo.[HoaDon] WITH (TABLOCKX, HOLDLOCK)
    WHERE LEFT([MaHoaDon], 2) = 'HD';
    SELECT @Max = ISNULL(MAX(CASE WHEN TRY_CONVERT(bigint, SUBSTRING([MaHoaDon], 3, 10)) > @Max THEN TRY_CONVERT(bigint, SUBSTRING([MaHoaDon], 3, 10)) ELSE @Max END), @Max)
    FROM inserted
    WHERE LEFT([MaHoaDon], 2) = 'HD';
    IF @Max + (SELECT COUNT_BIG(*) FROM inserted WHERE [MaHoaDon] IS NULL OR LTRIM(RTRIM([MaHoaDon])) = '' OR [MaHoaDon] = 'HD000') > 99999999
        THROW 51001, 'Ma vuot qua do dai 10 ky tu cua bang HoaDon.', 1;

    SET NOCOUNT OFF;
    ;WITH NewRows AS
    (
        SELECT *,
            SUM(CONVERT(bigint, CASE WHEN [MaHoaDon] IS NULL OR LTRIM(RTRIM([MaHoaDon])) = '' OR [MaHoaDon] = 'HD000' THEN 1 ELSE 0 END))
                OVER (ORDER BY (SELECT NULL) ROWS UNBOUNDED PRECEDING) AS NewIndex
        FROM inserted
    )
    INSERT dbo.[HoaDon] ([MaHoaDon], [TongTien], [ThoiGianLap], [MaNhanVien], [GhiChu])
    SELECT CASE WHEN [MaHoaDon] IS NULL OR LTRIM(RTRIM([MaHoaDon])) = '' OR [MaHoaDon] = 'HD000'
        THEN 'HD' + REPLICATE('0', CASE WHEN LEN(CONVERT(varchar(20), @Max + NewIndex)) < 3 THEN 3 - LEN(CONVERT(varchar(20), @Max + NewIndex)) ELSE 0 END) + CONVERT(varchar(20), @Max + NewIndex)
        ELSE [MaHoaDon] END, [TongTien], [ThoiGianLap], [MaNhanVien], [GhiChu]
    FROM NewRows;
END;
GO

DECLARE @Default_BangLuong sysname;
SELECT @Default_BangLuong = dc.name
FROM sys.default_constraints dc
JOIN sys.columns c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id
WHERE dc.parent_object_id = OBJECT_ID('dbo.[BangLuong]') AND c.name = 'MaBangLuong';
IF @Default_BangLuong IS NOT NULL
    EXEC('ALTER TABLE dbo.[BangLuong] DROP CONSTRAINT [' + @Default_BangLuong + ']');
ALTER TABLE dbo.[BangLuong] ADD CONSTRAINT [DF_BangLuong_TuSinhMa] DEFAULT ('') FOR [MaBangLuong];
GO
CREATE OR ALTER TRIGGER dbo.[trg_BangLuong_TuSinhMa]
ON dbo.[BangLuong]
INSTEAD OF INSERT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Max bigint;
    SELECT @Max = ISNULL(MAX(TRY_CONVERT(bigint, SUBSTRING([MaBangLuong], 3, 10))), 0)
    FROM dbo.[BangLuong] WITH (TABLOCKX, HOLDLOCK)
    WHERE LEFT([MaBangLuong], 2) = 'BL';
    SELECT @Max = ISNULL(MAX(CASE WHEN TRY_CONVERT(bigint, SUBSTRING([MaBangLuong], 3, 10)) > @Max THEN TRY_CONVERT(bigint, SUBSTRING([MaBangLuong], 3, 10)) ELSE @Max END), @Max)
    FROM inserted
    WHERE LEFT([MaBangLuong], 2) = 'BL';
    IF @Max + (SELECT COUNT_BIG(*) FROM inserted WHERE [MaBangLuong] IS NULL OR LTRIM(RTRIM([MaBangLuong])) = '' OR [MaBangLuong] = 'BL000') > 99999999
        THROW 51001, 'Ma vuot qua do dai 10 ky tu cua bang BangLuong.', 1;

    SET NOCOUNT OFF;
    ;WITH NewRows AS
    (
        SELECT *,
            SUM(CONVERT(bigint, CASE WHEN [MaBangLuong] IS NULL OR LTRIM(RTRIM([MaBangLuong])) = '' OR [MaBangLuong] = 'BL000' THEN 1 ELSE 0 END))
                OVER (ORDER BY (SELECT NULL) ROWS UNBOUNDED PRECEDING) AS NewIndex
        FROM inserted
    )
    INSERT dbo.[BangLuong] ([MaBangLuong], [MaNhanVien], [ThoiGianTraLuong], [PhuCap], [Luong])
    SELECT CASE WHEN [MaBangLuong] IS NULL OR LTRIM(RTRIM([MaBangLuong])) = '' OR [MaBangLuong] = 'BL000'
        THEN 'BL' + REPLICATE('0', CASE WHEN LEN(CONVERT(varchar(20), @Max + NewIndex)) < 3 THEN 3 - LEN(CONVERT(varchar(20), @Max + NewIndex)) ELSE 0 END) + CONVERT(varchar(20), @Max + NewIndex)
        ELSE [MaBangLuong] END, [MaNhanVien], [ThoiGianTraLuong], [PhuCap], [Luong]
    FROM NewRows;
END;
GO

DECLARE @Default_NhaCungCap sysname;
SELECT @Default_NhaCungCap = dc.name
FROM sys.default_constraints dc
JOIN sys.columns c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id
WHERE dc.parent_object_id = OBJECT_ID('dbo.[NhaCungCap]') AND c.name = 'MaNhaCungCap';
IF @Default_NhaCungCap IS NOT NULL
    EXEC('ALTER TABLE dbo.[NhaCungCap] DROP CONSTRAINT [' + @Default_NhaCungCap + ']');
ALTER TABLE dbo.[NhaCungCap] ADD CONSTRAINT [DF_NhaCungCap_TuSinhMa] DEFAULT ('') FOR [MaNhaCungCap];
GO
CREATE OR ALTER TRIGGER dbo.[trg_NhaCungCap_TuSinhMa]
ON dbo.[NhaCungCap]
INSTEAD OF INSERT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Max bigint;
    SELECT @Max = ISNULL(MAX(TRY_CONVERT(bigint, SUBSTRING([MaNhaCungCap], 4, 10))), 0)
    FROM dbo.[NhaCungCap] WITH (TABLOCKX, HOLDLOCK)
    WHERE LEFT([MaNhaCungCap], 3) = 'NCC';
    SELECT @Max = ISNULL(MAX(CASE WHEN TRY_CONVERT(bigint, SUBSTRING([MaNhaCungCap], 4, 10)) > @Max THEN TRY_CONVERT(bigint, SUBSTRING([MaNhaCungCap], 4, 10)) ELSE @Max END), @Max)
    FROM inserted
    WHERE LEFT([MaNhaCungCap], 3) = 'NCC';
    IF @Max + (SELECT COUNT_BIG(*) FROM inserted WHERE [MaNhaCungCap] IS NULL OR LTRIM(RTRIM([MaNhaCungCap])) = '' OR [MaNhaCungCap] = 'NCC000') > 9999999
        THROW 51001, 'Ma vuot qua do dai 10 ky tu cua bang NhaCungCap.', 1;

    SET NOCOUNT OFF;
    ;WITH NewRows AS
    (
        SELECT *,
            SUM(CONVERT(bigint, CASE WHEN [MaNhaCungCap] IS NULL OR LTRIM(RTRIM([MaNhaCungCap])) = '' OR [MaNhaCungCap] = 'NCC000' THEN 1 ELSE 0 END))
                OVER (ORDER BY (SELECT NULL) ROWS UNBOUNDED PRECEDING) AS NewIndex
        FROM inserted
    )
    INSERT dbo.[NhaCungCap] ([MaNhaCungCap], [TenNhaCungCap], [SoDienThoai], [Email], [DiaChi])
    SELECT CASE WHEN [MaNhaCungCap] IS NULL OR LTRIM(RTRIM([MaNhaCungCap])) = '' OR [MaNhaCungCap] = 'NCC000'
        THEN 'NCC' + REPLICATE('0', CASE WHEN LEN(CONVERT(varchar(20), @Max + NewIndex)) < 3 THEN 3 - LEN(CONVERT(varchar(20), @Max + NewIndex)) ELSE 0 END) + CONVERT(varchar(20), @Max + NewIndex)
        ELSE [MaNhaCungCap] END, [TenNhaCungCap], [SoDienThoai], [Email], [DiaChi]
    FROM NewRows;
END;
GO

DECLARE @Default_SanPham sysname;
SELECT @Default_SanPham = dc.name
FROM sys.default_constraints dc
JOIN sys.columns c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id
WHERE dc.parent_object_id = OBJECT_ID('dbo.[SanPham]') AND c.name = 'MaSanPham';
IF @Default_SanPham IS NOT NULL
    EXEC('ALTER TABLE dbo.[SanPham] DROP CONSTRAINT [' + @Default_SanPham + ']');
ALTER TABLE dbo.[SanPham] ADD CONSTRAINT [DF_SanPham_TuSinhMa] DEFAULT ('') FOR [MaSanPham];
GO
CREATE OR ALTER TRIGGER dbo.[trg_SanPham_TuSinhMa]
ON dbo.[SanPham]
INSTEAD OF INSERT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Max bigint;
    SELECT @Max = ISNULL(MAX(TRY_CONVERT(bigint, SUBSTRING([MaSanPham], 3, 10))), 0)
    FROM dbo.[SanPham] WITH (TABLOCKX, HOLDLOCK)
    WHERE LEFT([MaSanPham], 2) = 'SP';
    SELECT @Max = ISNULL(MAX(CASE WHEN TRY_CONVERT(bigint, SUBSTRING([MaSanPham], 3, 10)) > @Max THEN TRY_CONVERT(bigint, SUBSTRING([MaSanPham], 3, 10)) ELSE @Max END), @Max)
    FROM inserted
    WHERE LEFT([MaSanPham], 2) = 'SP';
    IF @Max + (SELECT COUNT_BIG(*) FROM inserted WHERE [MaSanPham] IS NULL OR LTRIM(RTRIM([MaSanPham])) = '' OR [MaSanPham] = 'SP000') > 99999999
        THROW 51001, 'Ma vuot qua do dai 10 ky tu cua bang SanPham.', 1;

    SET NOCOUNT OFF;
    ;WITH NewRows AS
    (
        SELECT *,
            SUM(CONVERT(bigint, CASE WHEN [MaSanPham] IS NULL OR LTRIM(RTRIM([MaSanPham])) = '' OR [MaSanPham] = 'SP000' THEN 1 ELSE 0 END))
                OVER (ORDER BY (SELECT NULL) ROWS UNBOUNDED PRECEDING) AS NewIndex
        FROM inserted
    )
    INSERT dbo.[SanPham] ([MaSanPham], [TenSanPham], [GiaBan], [MaLoai], [TrangThai])
    SELECT CASE WHEN [MaSanPham] IS NULL OR LTRIM(RTRIM([MaSanPham])) = '' OR [MaSanPham] = 'SP000'
        THEN 'SP' + REPLICATE('0', CASE WHEN LEN(CONVERT(varchar(20), @Max + NewIndex)) < 3 THEN 3 - LEN(CONVERT(varchar(20), @Max + NewIndex)) ELSE 0 END) + CONVERT(varchar(20), @Max + NewIndex)
        ELSE [MaSanPham] END, [TenSanPham], [GiaBan], [MaLoai], [TrangThai]
    FROM NewRows;
END;
GO

DECLARE @Default_NguyenLieu sysname;
SELECT @Default_NguyenLieu = dc.name
FROM sys.default_constraints dc
JOIN sys.columns c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id
WHERE dc.parent_object_id = OBJECT_ID('dbo.[NguyenLieu]') AND c.name = 'MaNguyenLieu';
IF @Default_NguyenLieu IS NOT NULL
    EXEC('ALTER TABLE dbo.[NguyenLieu] DROP CONSTRAINT [' + @Default_NguyenLieu + ']');
ALTER TABLE dbo.[NguyenLieu] ADD CONSTRAINT [DF_NguyenLieu_TuSinhMa] DEFAULT ('') FOR [MaNguyenLieu];
GO
CREATE OR ALTER TRIGGER dbo.[trg_NguyenLieu_TuSinhMa]
ON dbo.[NguyenLieu]
INSTEAD OF INSERT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Max bigint;
    SELECT @Max = ISNULL(MAX(TRY_CONVERT(bigint, SUBSTRING([MaNguyenLieu], 3, 10))), 0)
    FROM dbo.[NguyenLieu] WITH (TABLOCKX, HOLDLOCK)
    WHERE LEFT([MaNguyenLieu], 2) = 'NL';
    SELECT @Max = ISNULL(MAX(CASE WHEN TRY_CONVERT(bigint, SUBSTRING([MaNguyenLieu], 3, 10)) > @Max THEN TRY_CONVERT(bigint, SUBSTRING([MaNguyenLieu], 3, 10)) ELSE @Max END), @Max)
    FROM inserted
    WHERE LEFT([MaNguyenLieu], 2) = 'NL';
    IF @Max + (SELECT COUNT_BIG(*) FROM inserted WHERE [MaNguyenLieu] IS NULL OR LTRIM(RTRIM([MaNguyenLieu])) = '' OR [MaNguyenLieu] = 'NL000') > 99999999
        THROW 51001, 'Ma vuot qua do dai 10 ky tu cua bang NguyenLieu.', 1;

    SET NOCOUNT OFF;
    ;WITH NewRows AS
    (
        SELECT *,
            SUM(CONVERT(bigint, CASE WHEN [MaNguyenLieu] IS NULL OR LTRIM(RTRIM([MaNguyenLieu])) = '' OR [MaNguyenLieu] = 'NL000' THEN 1 ELSE 0 END))
                OVER (ORDER BY (SELECT NULL) ROWS UNBOUNDED PRECEDING) AS NewIndex
        FROM inserted
    )
    INSERT dbo.[NguyenLieu] ([MaNguyenLieu], [TenNguyenLieu], [XuatXu], [SoLuongTon])
    SELECT CASE WHEN [MaNguyenLieu] IS NULL OR LTRIM(RTRIM([MaNguyenLieu])) = '' OR [MaNguyenLieu] = 'NL000'
        THEN 'NL' + REPLICATE('0', CASE WHEN LEN(CONVERT(varchar(20), @Max + NewIndex)) < 3 THEN 3 - LEN(CONVERT(varchar(20), @Max + NewIndex)) ELSE 0 END) + CONVERT(varchar(20), @Max + NewIndex)
        ELSE [MaNguyenLieu] END, [TenNguyenLieu], [XuatXu], [SoLuongTon]
    FROM NewRows;
END;
GO

DECLARE @Default_CaLam sysname;
SELECT @Default_CaLam = dc.name
FROM sys.default_constraints dc
JOIN sys.columns c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id
WHERE dc.parent_object_id = OBJECT_ID('dbo.[CaLam]') AND c.name = 'MaCaLam';
IF @Default_CaLam IS NOT NULL
    EXEC('ALTER TABLE dbo.[CaLam] DROP CONSTRAINT [' + @Default_CaLam + ']');
ALTER TABLE dbo.[CaLam] ADD CONSTRAINT [DF_CaLam_TuSinhMa] DEFAULT ('') FOR [MaCaLam];
GO
CREATE OR ALTER TRIGGER dbo.[trg_CaLam_TuSinhMa]
ON dbo.[CaLam]
INSTEAD OF INSERT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Max bigint;
    SELECT @Max = ISNULL(MAX(TRY_CONVERT(bigint, SUBSTRING([MaCaLam], 3, 10))), 0)
    FROM dbo.[CaLam] WITH (TABLOCKX, HOLDLOCK)
    WHERE LEFT([MaCaLam], 2) = 'CL';
    SELECT @Max = ISNULL(MAX(CASE WHEN TRY_CONVERT(bigint, SUBSTRING([MaCaLam], 3, 10)) > @Max THEN TRY_CONVERT(bigint, SUBSTRING([MaCaLam], 3, 10)) ELSE @Max END), @Max)
    FROM inserted
    WHERE LEFT([MaCaLam], 2) = 'CL';
    IF @Max + (SELECT COUNT_BIG(*) FROM inserted WHERE [MaCaLam] IS NULL OR LTRIM(RTRIM([MaCaLam])) = '' OR [MaCaLam] = 'CL000') > 99999999
        THROW 51001, 'Ma vuot qua do dai 10 ky tu cua bang CaLam.', 1;

    SET NOCOUNT OFF;
    ;WITH NewRows AS
    (
        SELECT *,
            SUM(CONVERT(bigint, CASE WHEN [MaCaLam] IS NULL OR LTRIM(RTRIM([MaCaLam])) = '' OR [MaCaLam] = 'CL000' THEN 1 ELSE 0 END))
                OVER (ORDER BY (SELECT NULL) ROWS UNBOUNDED PRECEDING) AS NewIndex
        FROM inserted
    )
    INSERT dbo.[CaLam] ([MaCaLam], [GioBatDau], [GioKetThuc], [TongGio])
    SELECT CASE WHEN [MaCaLam] IS NULL OR LTRIM(RTRIM([MaCaLam])) = '' OR [MaCaLam] = 'CL000'
        THEN 'CL' + REPLICATE('0', CASE WHEN LEN(CONVERT(varchar(20), @Max + NewIndex)) < 3 THEN 3 - LEN(CONVERT(varchar(20), @Max + NewIndex)) ELSE 0 END) + CONVERT(varchar(20), @Max + NewIndex)
        ELSE [MaCaLam] END, [GioBatDau], [GioKetThuc], [TongGio]
    FROM NewRows;
END;
GO

CREATE OR ALTER PROCEDURE dbo.pc_TimMaTiepTheo
    @table varchar(20),
    @id varchar(10) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Column sysname, @Prefix varchar(3), @Max bigint, @Sql nvarchar(max);
    SELECT @Column = IdColumn, @Prefix = Prefix
    FROM (VALUES
        ('NhanVien', 'MaNhanVien', 'NV'),
        ('PhieuNhap', 'MaPhieuNhap', 'PN'),
        ('HoaDon', 'MaHoaDon', 'HD'),
        ('BangLuong', 'MaBangLuong', 'BL'),
        ('NhaCungCap', 'MaNhaCungCap', 'NCC'),
        ('SanPham', 'MaSanPham', 'SP'),
        ('NguyenLieu', 'MaNguyenLieu', 'NL'),
        ('CaLam', 'MaCaLam', 'CL')
    ) AS Supported(TableName, IdColumn, Prefix)
    WHERE TableName = @table;
    IF @Column IS NULL
        THROW 51002, 'Bang khong ho tro tu sinh ma.', 1;
    SET @Sql = N'SELECT @Max = ISNULL(MAX(TRY_CONVERT(bigint, SUBSTRING('
        + QUOTENAME(@Column) + N', @Start, 10))), 0) FROM dbo.' + QUOTENAME(@table)
        + N' WHERE LEFT(' + QUOTENAME(@Column) + N', @PrefixLength) = @Prefix';
    DECLARE @Start int = LEN(@Prefix) + 1, @PrefixLength int = LEN(@Prefix);
    EXEC sys.sp_executesql @Sql,
        N'@Max bigint OUTPUT, @Start int, @PrefixLength int, @Prefix varchar(3)',
        @Max OUTPUT, @Start, @PrefixLength, @Prefix;
    DECLARE @Number varchar(20) = CONVERT(varchar(20), @Max + 1);
    IF LEN(@Prefix) + LEN(@Number) > 10
        THROW 51001, 'Ma vuot qua do dai 10 ky tu.', 1;
    SET @id = @Prefix + REPLICATE('0', CASE WHEN LEN(@Number) < 3 THEN 3 - LEN(@Number) ELSE 0 END) + @Number;
END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.default_constraints dc JOIN sys.columns c
    ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id
    WHERE dc.parent_object_id = OBJECT_ID('dbo.NguyenLieu') AND c.name = 'SoLuongTon')
    ALTER TABLE dbo.NguyenLieu ADD CONSTRAINT DF_NguyenLieu_SoLuongTon DEFAULT (0) FOR SoLuongTon;
GO

CREATE OR ALTER TRIGGER dbo.trg_ChiTietHoaDon_TinhTien
ON dbo.ChiTietHoaDon AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    IF TRIGGER_NESTLEVEL(OBJECT_ID('dbo.trg_ChiTietHoaDon_TinhTien')) > 1 RETURN;
    UPDATE ct SET ThanhTien = ISNULL(ct.SoLuong, 0) * ISNULL(sp.GiaBan, 0)
    FROM dbo.ChiTietHoaDon ct
    JOIN inserted i ON i.MaHoaDon = ct.MaHoaDon AND i.MaSanPham = ct.MaSanPham
    JOIN dbo.SanPham sp ON sp.MaSanPham = ct.MaSanPham;
    UPDATE hd SET TongTien = ISNULL((
        SELECT SUM(ct.ThanhTien) FROM dbo.ChiTietHoaDon ct WHERE ct.MaHoaDon = hd.MaHoaDon), 0)
    FROM dbo.HoaDon hd
    JOIN (SELECT MaHoaDon FROM inserted UNION SELECT MaHoaDon FROM deleted) changed
        ON changed.MaHoaDon = hd.MaHoaDon;
END;
GO
CREATE OR ALTER TRIGGER dbo.trg_ChiTietPhieuNhap_TinhTienVaTon
ON dbo.ChiTietPhieuNhap AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    IF TRIGGER_NESTLEVEL(OBJECT_ID('dbo.trg_ChiTietPhieuNhap_TinhTienVaTon')) > 1 RETURN;
    UPDATE ct SET ThanhTien = ISNULL(ct.SoLuong, 0) * ISNULL(ct.DonGia, 0)
    FROM dbo.ChiTietPhieuNhap ct
    JOIN inserted i ON i.MaPhieuNhap = ct.MaPhieuNhap AND i.MaNguyenLieu = ct.MaNguyenLieu;
    UPDATE pn SET TongTien = ISNULL((
        SELECT SUM(ct.ThanhTien) FROM dbo.ChiTietPhieuNhap ct WHERE ct.MaPhieuNhap = pn.MaPhieuNhap), 0)
    FROM dbo.PhieuNhap pn
    JOIN (SELECT MaPhieuNhap FROM inserted UNION SELECT MaPhieuNhap FROM deleted) changed
        ON changed.MaPhieuNhap = pn.MaPhieuNhap;
    ;WITH Delta AS
    (
        SELECT MaNguyenLieu, SUM(SoLuong) AS SoLuong
        FROM (
            SELECT MaNguyenLieu, ISNULL(SoLuong, 0) AS SoLuong FROM inserted
            UNION ALL SELECT MaNguyenLieu, -ISNULL(SoLuong, 0) FROM deleted
        ) changes GROUP BY MaNguyenLieu
    )
    UPDATE nl SET SoLuongTon = ISNULL(nl.SoLuongTon, 0) + d.SoLuong
    FROM dbo.NguyenLieu nl JOIN Delta d ON d.MaNguyenLieu = nl.MaNguyenLieu;
END;
GO

CREATE OR ALTER PROCEDURE dbo.PROC_TINHTONGSOGIOLAM
    @MANHANVIEN varchar(10), @TongGioLam int OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @LatestPaymentDate date, @StartDate date;
    SELECT @LatestPaymentDate = MAX(ThoiGianTraLuong) FROM dbo.BangLuong WHERE MaNhanVien = @MANHANVIEN;
    SELECT @StartDate = ISNULL(NgayVaoLam, CONVERT(date, '19000101', 112))
        FROM dbo.NhanVien WHERE MaNhanVien = @MANHANVIEN;
    SELECT @TongGioLam = ISNULL(SUM(c.TongGio), 0)
    FROM dbo.ChiTietCaLam ct JOIN dbo.CaLam c ON c.MaCaLam = ct.MaCaLam
    WHERE ct.MaNhanVien = @MANHANVIEN
        AND ((@LatestPaymentDate IS NOT NULL AND ct.NgayLam > @LatestPaymentDate)
          OR (@LatestPaymentDate IS NULL AND ct.NgayLam >= @StartDate));
END;
GO
CREATE OR ALTER PROCEDURE dbo.PROC_TINHPHUCAP_THEOGIOLAM
    @MANHANVIEN varchar(10), @Phucap int OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @TongGioLam int;
    EXEC dbo.PROC_TINHTONGSOGIOLAM @MANHANVIEN, @TongGioLam OUTPUT;
    SET @Phucap = CASE WHEN @TongGioLam > 50 THEN 200000 WHEN @TongGioLam > 20 THEN 100000 ELSE 0 END;
END;
GO
CREATE OR ALTER PROCEDURE dbo.PROC_TinhTongLuongNhanVien
    @MaNhanVien varchar(10), @Luong int OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @TongGioLam int, @PhuCap int, @LuongCoBan int;
    EXEC dbo.PROC_TINHTONGSOGIOLAM @MaNhanVien, @TongGioLam OUTPUT;
    EXEC dbo.PROC_TINHPHUCAP_THEOGIOLAM @MaNhanVien, @PhuCap OUTPUT;
    SELECT @LuongCoBan = cv.LuongCoBan
    FROM dbo.NhanVien nv JOIN dbo.ChucVu cv ON cv.MaChucVu = nv.MaChucVu
    WHERE nv.MaNhanVien = @MaNhanVien;
    SET @Luong = @TongGioLam * ISNULL(@LuongCoBan, 0) + @PhuCap;
    SELECT @MaNhanVien AS MANHANVIEN, @Luong AS TongLuong;
END;
GO
COMMIT TRANSACTION;
GO
