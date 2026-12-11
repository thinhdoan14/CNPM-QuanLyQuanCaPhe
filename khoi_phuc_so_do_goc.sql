USE [QL_CPheCoiXayGio_BanTrang];
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;
DECLARE @Today date = CONVERT(date, GETDATE());
IF COL_LENGTH('dbo.NhanVien', 'DaXoa') IS NOT NULL
    EXEC sys.sp_executesql N'UPDATE dbo.NhanVien SET NgayNghi = CASE WHEN NgayNghi IS NULL OR NgayNghi > @today THEN @today ELSE NgayNghi END WHERE DaXoa = 1;', N'@today date', @Today;
IF COL_LENGTH('dbo.SanPham', 'DaXoa') IS NOT NULL
    EXEC(N'UPDATE dbo.SanPham SET TrangThai = N''Tạm ngưng'' WHERE DaXoa = 1;');
DECLARE @Table sysname, @Default sysname, @Sql nvarchar(max);
DECLARE RemovedColumns CURSOR LOCAL FAST_FORWARD FOR
    SELECT t.name, dc.name
    FROM sys.tables t
    JOIN sys.schemas s ON s.schema_id = t.schema_id
    JOIN sys.columns c ON c.object_id = t.object_id
    LEFT JOIN sys.default_constraints dc ON dc.parent_object_id = c.object_id AND dc.parent_column_id = c.column_id
    WHERE s.name = N'dbo' AND c.name = N'DaXoa';
OPEN RemovedColumns;
FETCH NEXT FROM RemovedColumns INTO @Table, @Default;
WHILE @@FETCH_STATUS = 0
BEGIN
    IF @Default IS NOT NULL
    BEGIN
        SET @Sql = N'ALTER TABLE dbo.' + QUOTENAME(@Table) + N' DROP CONSTRAINT ' + QUOTENAME(@Default);
        EXEC sys.sp_executesql @Sql;
    END;
    SET @Sql = N'ALTER TABLE dbo.' + QUOTENAME(@Table) + N' DROP COLUMN DaXoa';
    EXEC sys.sp_executesql @Sql;
    FETCH NEXT FROM RemovedColumns INTO @Table, @Default;
END;
CLOSE RemovedColumns;
DEALLOCATE RemovedColumns;
IF OBJECT_ID('dbo.FK_TaiKhoan_NhanVien', 'F') IS NOT NULL
    EXEC sp_rename N'dbo.FK_TaiKhoan_NhanVien', N'FK_TaiKhoan_ChucVu', N'OBJECT';
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID('dbo.BangLuong') AND referenced_object_id = OBJECT_ID('dbo.NhanVien'))
    ALTER TABLE dbo.BangLuong WITH CHECK ADD CONSTRAINT FK_BangLuong_NhanVien FOREIGN KEY(MaNhanVien) REFERENCES dbo.NhanVien(MaNhanVien);
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID('dbo.ChiTietCaLam') AND referenced_object_id = OBJECT_ID('dbo.CaLam'))
    ALTER TABLE dbo.ChiTietCaLam WITH CHECK ADD CONSTRAINT FK_ChiTietCaLam_CaLam FOREIGN KEY(MaCaLam) REFERENCES dbo.CaLam(MaCaLam);
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID('dbo.ChiTietCaLam') AND referenced_object_id = OBJECT_ID('dbo.NhanVien'))
    ALTER TABLE dbo.ChiTietCaLam WITH CHECK ADD CONSTRAINT FK_ChiTietCaLam_NhanVien FOREIGN KEY(MaNhanVien) REFERENCES dbo.NhanVien(MaNhanVien);
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID('dbo.ChiTietHoaDon') AND referenced_object_id = OBJECT_ID('dbo.HoaDon'))
    ALTER TABLE dbo.ChiTietHoaDon WITH CHECK ADD CONSTRAINT FK_ChiTietHoaDon_HoaDon FOREIGN KEY(MaHoaDon) REFERENCES dbo.HoaDon(MaHoaDon);
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID('dbo.ChiTietHoaDon') AND referenced_object_id = OBJECT_ID('dbo.SanPham'))
    ALTER TABLE dbo.ChiTietHoaDon WITH CHECK ADD CONSTRAINT FK_ChiTietHoaDon_SanPham FOREIGN KEY(MaSanPham) REFERENCES dbo.SanPham(MaSanPham);
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID('dbo.ChiTietPhieuNhap') AND referenced_object_id = OBJECT_ID('dbo.NguyenLieu'))
    ALTER TABLE dbo.ChiTietPhieuNhap WITH CHECK ADD CONSTRAINT FK_ChiTietPhieuNhap_NguyenLieu FOREIGN KEY(MaNguyenLieu) REFERENCES dbo.NguyenLieu(MaNguyenLieu);
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID('dbo.ChiTietPhieuNhap') AND referenced_object_id = OBJECT_ID('dbo.PhieuNhap'))
    ALTER TABLE dbo.ChiTietPhieuNhap WITH CHECK ADD CONSTRAINT FK_ChiTietPhieuNhap_PhieuNhap FOREIGN KEY(MaPhieuNhap) REFERENCES dbo.PhieuNhap(MaPhieuNhap);
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID('dbo.HoaDon') AND referenced_object_id = OBJECT_ID('dbo.NhanVien'))
    ALTER TABLE dbo.HoaDon WITH CHECK ADD CONSTRAINT FK_HoaDon_NhanVien FOREIGN KEY(MaNhanVien) REFERENCES dbo.NhanVien(MaNhanVien);
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID('dbo.NhanVien') AND referenced_object_id = OBJECT_ID('dbo.ChucVu'))
    ALTER TABLE dbo.NhanVien WITH CHECK ADD CONSTRAINT FK_NhanVien_ChucVu FOREIGN KEY(MaChucVu) REFERENCES dbo.ChucVu(MaChucVu);
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID('dbo.PhieuNhap') AND referenced_object_id = OBJECT_ID('dbo.NhaCungCap'))
    ALTER TABLE dbo.PhieuNhap WITH CHECK ADD CONSTRAINT FK_PhieuNhap_NhaCungCap FOREIGN KEY(MaNhaCungCap) REFERENCES dbo.NhaCungCap(MaNhaCungCap);
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID('dbo.PhieuNhap') AND referenced_object_id = OBJECT_ID('dbo.NhanVien'))
    ALTER TABLE dbo.PhieuNhap WITH CHECK ADD CONSTRAINT FK_PhieuNhap_NhanVien FOREIGN KEY(MaNhanVien) REFERENCES dbo.NhanVien(MaNhanVien);
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID('dbo.SanPham') AND referenced_object_id = OBJECT_ID('dbo.LoaiSanPham'))
    ALTER TABLE dbo.SanPham WITH CHECK ADD CONSTRAINT FK_SanPham_LoaiSanPham FOREIGN KEY(MaLoai) REFERENCES dbo.LoaiSanPham(MaLoai);
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID('dbo.TaiKhoan') AND referenced_object_id = OBJECT_ID('dbo.ChucVu'))
    ALTER TABLE dbo.TaiKhoan WITH CHECK ADD CONSTRAINT FK_TaiKhoan_ChucVu FOREIGN KEY(MaChucVu) REFERENCES dbo.ChucVu(MaChucVu);
COMMIT TRANSACTION;

GO
