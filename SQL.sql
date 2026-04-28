CREATE DATABASE QLVintageShop;
GO

USE QLVintageShop;
GO

CREATE TABLE LoaiSanPham (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    TenLoai NVARCHAR(255) NOT NULL,
    MoTa NVARCHAR(500)
);

CREATE TABLE HangSanXuat (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    TenHangSanXuat NVARCHAR(255) NOT NULL,
    Email NVARCHAR(255),
    DiaChi NVARCHAR(255)
);

CREATE TABLE NhanVien (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    TenNhanVien NVARCHAR(255) NOT NULL,
    DienThoai NVARCHAR(20),
    DiaChi NVARCHAR(255),
    TenDangNhap NVARCHAR(100) NOT NULL UNIQUE,
    MatKhau NVARCHAR(255) NOT NULL,
    QuyenHan INT NOT NULL
);

CREATE TABLE KhachHang (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    TenKhachHang NVARCHAR(255) NOT NULL,
    DienThoai NVARCHAR(20),
    DiaChi NVARCHAR(255)
);

CREATE TABLE SanPham (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    HangSanXuatID INT NOT NULL,
    LoaiSanPhamID INT NOT NULL,
    TenSanPham NVARCHAR(255) NOT NULL,
    DonGia INT NOT NULL,
    SoLuong INT NOT NULL,

    FOREIGN KEY (HangSanXuatID) REFERENCES HangSanXuat(ID),
    FOREIGN KEY (LoaiSanPhamID) REFERENCES LoaiSanPham(ID)
);

CREATE TABLE HoaDon (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    NhanVienID INT NOT NULL,
    KhachHangID INT NOT NULL,
    NgayLap DATETIME NOT NULL,
    TrangThai INT NOT NULL DEFAULT 0,

    FOREIGN KEY (NhanVienID) REFERENCES NhanVien(ID),
    FOREIGN KEY (KhachHangID) REFERENCES KhachHang(ID),

    CONSTRAINT CK_TrangThai CHECK (TrangThai IN (0,1))
);

CREATE TABLE HoaDon_ChiTiet (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    HoaDonID INT NOT NULL,
    SanPhamID INT NOT NULL,
    SoLuong INT NOT NULL,
    DonGia INT NOT NULL,

    FOREIGN KEY (HoaDonID) REFERENCES HoaDon(ID) ON DELETE CASCADE,
    FOREIGN KEY (SanPhamID) REFERENCES SanPham(ID)
);
CREATE TABLE PhieuNhap (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    NhanVienID INT NOT NULL,
    HangSanXuatID INT NOT NULL,
    NgayNhap DATETIME NOT NULL,
    TrangThai INT NOT NULL DEFAULT 0,

    FOREIGN KEY (NhanVienID) REFERENCES NhanVien(ID),
    FOREIGN KEY (HangSanXuatID) REFERENCES HangSanXuat(ID),

    CONSTRAINT CK_TrangThai_PhieuNhap CHECK (TrangThai IN (0,1))
);

CREATE TABLE PhieuNhap_ChiTiet (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    PhieuNhapID INT NOT NULL,
    SanPhamID INT NOT NULL,
    SoLuong INT NOT NULL,

    FOREIGN KEY (PhieuNhapID) REFERENCES PhieuNhap(ID) ON DELETE CASCADE,
    FOREIGN KEY (SanPhamID) REFERENCES SanPham(ID)
);

-- Loại sản phẩm
INSERT INTO LoaiSanPham (TenLoai, MoTa) VALUES
(N'Áo Vintage', N'Các loại áo phong cách vintage cổ điển'),
(N'Quần Vintage', N'Quần jean, kaki mang phong cách xưa'),
(N'Áo khoác Retro', N'Áo khoác kiểu retro thập niên 80-90'),
(N'Phụ kiện cổ điển', N'Phụ kiện như nón, thắt lưng'),
(N'Giày Vintage', N'Giày phong cách cổ điển'),
(N'Túi xách Retro', N'Túi mang phong cách retro');

-- Hãng
INSERT INTO HangSanXuat (TenHangSanXuat, Email, DiaChi) VALUES
(N'Levi Strauss & Co.', 'contact@levis.com', N'1155 Battery St, San Francisco, CA, USA'),
(N'Wrangler Jeans', 'support@wrangler.com', N'400 N Elm St, Greensboro, NC, USA'),
(N'Lee Cooper', 'info@leecooper.com', N'1 Kingsway, London, UK'),
(N'Champion', 'help@champion.com', N'1000 E Hanes Mill Rd, Winston-Salem, NC, USA'),
(N'Nike Inc.', 'support@nike.com', N'One Bowerman Dr, Beaverton, OR, USA'),
(N'Adidas AG', 'contact@adidas.com', N'Adi-Dassler-Strasse 1, Herzogenaurach, Germany'),
(N'Converse', 'support@converse.com', N'160 N Washington St, Boston, MA, USA'),
(N'Vans', 'info@vans.com', N'1588 S Coast Dr, Costa Mesa, CA, USA'),
(N'Uniqlo', 'support@uniqlo.com', N'1-6-7 Shibuya, Tokyo, Japan'),
(N'Ralph Lauren', 'rl@ralphlauren.com', N'650 Madison Ave, New York, NY, USA');

-- Nhân viên
INSERT INTO NhanVien VALUES
(N'Thái Hòa Retro', '0901234567', N'Cần Thơ', 'admin', '123456', 3),
(N'Trần Vintage', '0912345678', N'HCM', 'staff1', '123456', 1),
(N'Lê Classic', '0933333333', N'Hà Nội', 'staff2', '123456', 2),
(N'Phạm OldStyle', '0955555555', N'Đà Lạt', 'staff3', '123456', 1);

-- Khách hàng
INSERT INTO KhachHang VALUES
(N'Lý Hoài Cổ', '0971111111', N'Thành phố Huế, Tỉnh Thừa Thiên Huế'),
(N'Nguyễn Streetwear', '0982222222', N'Thành phố Hồ Chí Minh'),
(N'Tạ Vintage Lover', '0993333333', N'Thành phố Hà Nội'),
(N'Đoàn Retro Fit', '0904444444', N'Thành phố Đà Nẵng'),
(N'Phùng Classic Man', '0915555555', N'Thành phố Cần Thơ'),
(N'Hoàng Old Vibes', '0926666666', N'Thành phố Nha Trang, Tỉnh Khánh Hòa'),
(N'Đinh Secondhand', '0937777777', N'Thành phố Hải Dương, Tỉnh Hải Dương'),
(N'Lâm Hoài Niệm', '0948888888', N'Thành phố Hạ Long, Tỉnh Quảng Ninh'),
(N'Võ Retro Boy', '0961111111', N'Thành phố Thủ Dầu Một, Tỉnh Bình Dương'),
(N'Trịnh Vintage Girl', '0962222222', N'Thành phố Hải Phòng'),
(N'Bùi Classic Style', '0963333333', N'Thành phố Vũng Tàu, Tỉnh Bà Rịa - Vũng Tàu'),
(N'Ngô Old Fashion', '0964444444', N'Thành phố Tân An, Tỉnh Long An'),
(N'Dương Second Life', '0965555555', N'Thành phố Rạch Giá, Tỉnh Kiên Giang'),
(N'Nguyễn Hoài Cổ 2', '0979999999', N'Thành phố Cà Mau, Tỉnh Cà Mau'),
(N'Trần Vintage Pro', '0988888888', N'Thành phố Bạc Liêu, Tỉnh Bạc Liêu');

-- Sản phẩm
INSERT INTO SanPham VALUES
-- Áo
(1,1,N'Áo thun Levi Vintage 90s',350000,30),
(4,1,N'Áo hoodie Champion',550000,20),
(9,1,N'Áo thun Uniqlo cổ điển',250000,40),

-- Quần
(1,2,N'Quần jean Levi 501',750000,5),
(2,2,N'Quần jean Wrangler cổ điển',650000,18),
(3,2,N'Quần kaki Lee Cooper',500000,25),

-- Áo khoác
(4,3,N'Champion Jacket 1990s',900000,10),
(5,3,N'Nike Windbreaker Retro',850000,12),
(6,3,N'Adidas Track Jacket',800000,14),

-- Phụ kiện
(4,4,N'Nón len vintage',150000,50),
(4,4,N'Thắt lưng da cổ điển',200000,35),
(10,4,N'Kính mát Ralph Lauren',600000,4),

-- Giày
(5,5,N'Nike Air Force 1 Retro',1500000,8),
(6,5,N'Adidas Superstar Classic',1400000,10),
(7,5,N'Converse Chuck 70s',1200000,12),
(8,5,N'Vans Old Skool',1100000,0),

-- Túi
(9,6,N'Túi tote Uniqlo',300000,20),
(4,6,N'Balo vintage local',400000,18),
(10,6,N'Túi da Ralph Lauren',900000,2);

DECLARE @ThangNay DATETIME = DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1);
DECLARE @ThangTruoc DATETIME = DATEADD(MONTH, -1, @ThangNay);

INSERT INTO HoaDon VALUES
-- THÁNG TRƯỚC
(1,1, DATEADD(HOUR, 1,  DATEADD(DAY, 1,  @ThangTruoc)), 1),
(2,2, DATEADD(HOUR, 1, DATEADD(DAY, 5,  @ThangTruoc)), 1),
(3,3, DATEADD(HOUR, 1, DATEADD(DAY, 9,  @ThangTruoc)), 0),
(4,4, DATEADD(HOUR, 1, DATEADD(DAY, 13, @ThangTruoc)), 1),
(1,5, DATEADD(HOUR, 1, DATEADD(DAY, 17, @ThangTruoc)), 1),
(2,6, DATEADD(HOUR, 1, DATEADD(DAY, 21, @ThangTruoc)), 0),

-- THÁNG NÀY
(3,7, DATEADD(HOUR, 1,  DATEADD(DAY, 1,  @ThangNay)), 1),
(4,8, DATEADD(HOUR, 1, DATEADD(DAY, 3,  @ThangNay)), 1),
(1,9, DATEADD(HOUR, 1, DATEADD(DAY, 6,  @ThangNay)), 1),
(2,10, DATEADD(HOUR, 1, DATEADD(DAY, 9, @ThangNay)), 0),
(3,11, DATEADD(HOUR, 1, DATEADD(DAY, 12, @ThangNay)), 1),
(4,12, DATEADD(HOUR, 1, DATEADD(DAY, 15, @ThangNay)), 1),
(1,13, DATEADD(HOUR, 1,  DATEADD(DAY, 18, @ThangNay)), 1),
(2,14, DATEADD(HOUR, 1, DATEADD(DAY, 20, @ThangNay)), 1),
(3,15, DATEADD(HOUR, 1, DATEADD(DAY, 22, @ThangNay)), 1),

-- HÔM NAY
(1,1, DATEADD(HOUR, -4, CAST(GETDATE() AS DATETIME)), 1),
(2,2, DATEADD(HOUR, -3, CAST(GETDATE() AS DATETIME)), 1);


-- Chi tiết hóa đơn
INSERT INTO HoaDon_ChiTiet VALUES
(1,1,1,300000),
(1,3,1,600000),
(2,2,1,350000),
(1,5,1,800000),
(2,4,1,450000),
(2,6,1,900000),
(3,7,1,150000),
(3,8,2,200000),
(3,11,1,350000),
(4,1,2,300000),
(4,5,1,800000),
(4,8,1,200000),
(4,12,1,500000),
(5,6,1,900000),
(5,9,1,1200000),
(6,9,1,1200000),
(6,10,2,1100000),
(7,2,2,350000),
(7,7,1,150000),
(8,3,1,600000),
(8,11,1,350000),
(8,12,1,500000),
(9,4,1,450000),
(9,12,2,500000),
(10,5,1,800000),
(10,8,1,200000),
(11,6,1,900000),
(11,1,1,300000),
(12,2,1,350000),
(12,9,1,1200000),
(12,7,2,150000),
(13,10,1,1100000),
(13,11,1,350000),
(14,3,2,600000),
(14,6,1,900000),
(15,1,3,300000),
(15,12,1,500000),
(16, 1, 2, 300000),
(16, 5, 1, 800000),
(17, 3, 1, 600000),
(17, 10, 2, 200000);

INSERT INTO PhieuNhap VALUES
-- Cũ nhất
(1,1, DATEADD(DAY, -40, GETDATE()), 1),
(2,2, DATEADD(DAY, -35, GETDATE()), 1),

-- 1 tháng trước
(3,3, DATEADD(DAY, -30, GETDATE()), 1),

-- 2-3 tuần trước
(4,4, DATEADD(DAY, -20, GETDATE()), 0),
(1,5, DATEADD(DAY, -15, GETDATE()), 1),

-- 1-2 tuần trước
(2,6, DATEADD(DAY, -10, GETDATE()), 1),

-- Gần nhất
(3,7, DATEADD(DAY, -3, GETDATE()), 1);

-- Chi tiết phiếu nhập
INSERT INTO PhieuNhap_ChiTiet VALUES
(1,1,20),
(1,4,10),
(1,13,5),
(2,2,15),
(2,5,10),
(2,14,6),
(3,3,25),
(3,6,20),
(3,15,8),
(4,7,5),
(4,8,7),
(5,9,10),
(5,16,12),
(6,10,30),
(6,17,15),
(7,11,8),
(7,18,10);


DELETE FROM HoaDon_ChiTiet;
DELETE FROM HoaDon;
DELETE FROM SanPham;
DELETE FROM KhachHang;
DELETE FROM NhanVien;
DELETE FROM HangSanXuat;
DELETE FROM LoaiSanPham;

DBCC CHECKIDENT ('HoaDon_ChiTiet', RESEED, 0);
DBCC CHECKIDENT ('HoaDon', RESEED, 0);
DBCC CHECKIDENT ('SanPham', RESEED, 0);
DBCC CHECKIDENT ('KhachHang', RESEED, 0);
DBCC CHECKIDENT ('NhanVien', RESEED, 0);
DBCC CHECKIDENT ('HangSanXuat', RESEED, 0);
DBCC CHECKIDENT ('LoaiSanPham', RESEED, 0);

DROP TABLE HoaDon_ChiTiet;
DROP TABLE HoaDon;
DROP TABLE SanPham;
DROP TABLE KhachHang;
DROP TABLE NhanVien;
DROP TABLE HangSanXuat;
DROP TABLE LoaiSanPham;

SELECT * FROM KhachHang;
SELECT * FROM NhanVien;