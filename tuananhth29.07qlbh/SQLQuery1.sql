

-- 2) Tạo bảng SanPham

CREATE TABLE dbo.SanPham (
    MaSP     INT IDENTITY(1,1) PRIMARY KEY,
    TenSP    NVARCHAR(200) NOT NULL,
    DonVi    NVARCHAR(50)  NOT NULL,
    DonGia   DECIMAL(18,2) NOT NULL DEFAULT 0,
    SoLuong  INT           NOT NULL DEFAULT 0
);

-- 3) Dữ liệu mẫu
INSERT INTO dbo.SanPham (TenSP, DonVi, DonGia, SoLuong) VALUES
(N'Chuột không dây', N'Cái', 150000, 20),
(N'Bàn phím cơ',     N'Cái', 890000, 10),
(N'Màn hình 24"',    N'Cái', 2490000, 5);


select * from SanPham