/* =========================================================
   FILE SQL PHỤC VỤ 4 CHỨC NĂNG GIAO DIỆN
   Đề tài: Quản lý cửa hàng ăn uống - Nhân viên & Lương

   4 chức năng:
   1. Thêm nhân viên
   2. Tra cứu nhân viên
   3. Tính toán lương nhân viên
   4. Lập báo cáo thống kê lương nhân viên
   ========================================================= */

IF DB_ID(N'QL_CuaHang_AnUong') IS NULL
BEGIN
    CREATE DATABASE QL_CuaHang_AnUong;
END
GO

USE QL_CuaHang_AnUong;
GO

/* XÓA BẢNG NẾU ĐÃ TỒN TẠI */
IF OBJECT_ID('BAOCAOTHONGKE', 'U') IS NOT NULL DROP TABLE BAOCAOTHONGKE;
IF OBJECT_ID('TINHTOANLUONG', 'U') IS NOT NULL DROP TABLE TINHTOANLUONG;
IF OBJECT_ID('CHITIETLUONG', 'U') IS NOT NULL DROP TABLE CHITIETLUONG;
IF OBJECT_ID('HOADONLUONG', 'U') IS NOT NULL DROP TABLE HOADONLUONG;
IF OBJECT_ID('NHANVIEN', 'U') IS NOT NULL DROP TABLE NHANVIEN;
IF OBJECT_ID('CHUCVU', 'U') IS NOT NULL DROP TABLE CHUCVU;
IF OBJECT_ID('THAMSO', 'U') IS NOT NULL DROP TABLE THAMSO;
GO

/* =========================================================
   1. BẢNG CHỨC VỤ
   ========================================================= */
CREATE TABLE CHUCVU
(
    MaCV VARCHAR(10) PRIMARY KEY,
    TenCV NVARCHAR(50) NOT NULL,
    LuongCoBan DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (LuongCoBan >= 0)
);
GO

/* =========================================================
   2. BẢNG THAM SỐ
   ========================================================= */
CREATE TABLE THAMSO
(
    MaTS VARCHAR(10) PRIMARY KEY,
    TenTS NVARCHAR(50) NOT NULL,
    DonViTinh NVARCHAR(20) NULL,
    GiaTri DECIMAL(18,2) NOT NULL CHECK (GiaTri >= 0),
    TinhTrang BIT NOT NULL DEFAULT 1
);
GO

/* =========================================================
   3. BẢNG NHÂN VIÊN
   - Đã bỏ NgayVaoLam và TrangThai theo giao diện hiện tại.
   ========================================================= */
CREATE TABLE NHANVIEN
(
    MaNV VARCHAR(10) PRIMARY KEY,
    HoNV NVARCHAR(20) NOT NULL,
    TenLot NVARCHAR(30) NULL,
    TenNV NVARCHAR(30) NOT NULL,
    NgaySinh DATE NOT NULL,
    GioiTinh BIT NOT NULL, -- 1: Nam, 0: Nữ
    DiaChi NVARCHAR(100) NULL,
    Email VARCHAR(50) NULL,
    SoDienThoai VARCHAR(12) NULL,
    MaCV VARCHAR(10) NOT NULL,
    CONSTRAINT FK_NHANVIEN_CHUCVU FOREIGN KEY (MaCV) REFERENCES CHUCVU(MaCV)
);
GO

/* =========================================================
   4. BẢNG HÓA ĐƠN LƯƠNG
   ========================================================= */
CREATE TABLE HOADONLUONG
(
    MaHD VARCHAR(10) PRIMARY KEY,
    KyLuong INT NOT NULL CHECK (KyLuong BETWEEN 1 AND 12),
    Nam INT NOT NULL CHECK (Nam >= 2000),
    NgayTao DATE NOT NULL DEFAULT GETDATE(),
    NguoiTao VARCHAR(10) NULL,
    CONSTRAINT FK_HOADONLUONG_NHANVIEN FOREIGN KEY (NguoiTao) REFERENCES NHANVIEN(MaNV)
);
GO

/* =========================================================
   5. BẢNG CHI TIẾT LƯƠNG
   ========================================================= */
CREATE TABLE CHITIETLUONG
(
    MaCTLuong VARCHAR(20) PRIMARY KEY,
    MaHD VARCHAR(10) NOT NULL,
    MaNV VARCHAR(10) NOT NULL,
    SoNgayCong INT NOT NULL CHECK (SoNgayCong >= 0),
    LuongCoBan DECIMAL(18,2) NOT NULL CHECK (LuongCoBan >= 0),
    PhuCap DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (PhuCap >= 0),
    Thuong DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (Thuong >= 0),
    KhauTru DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (KhauTru >= 0),
    GhiChu NVARCHAR(200) NULL,
    CONSTRAINT FK_CTL_HDL FOREIGN KEY (MaHD) REFERENCES HOADONLUONG(MaHD),
    CONSTRAINT FK_CTL_NV FOREIGN KEY (MaNV) REFERENCES NHANVIEN(MaNV)
);
GO

/* =========================================================
   6. BẢNG TÍNH TOÁN LƯƠNG
   ========================================================= */
CREATE TABLE TINHTOANLUONG
(
    MaTT VARCHAR(20) PRIMARY KEY,
    MaCTLuong VARCHAR(20) NOT NULL,
    TongLuong DECIMAL(18,2) NOT NULL CHECK (TongLuong >= 0),
    LuongThucNhan DECIMAL(18,2) NOT NULL CHECK (LuongThucNhan >= 0),
    CONSTRAINT FK_TTL_CTL FOREIGN KEY (MaCTLuong) REFERENCES CHITIETLUONG(MaCTLuong)
);
GO

/* =========================================================
   7. BẢNG BÁO CÁO THỐNG KÊ LƯƠNG
   ========================================================= */
CREATE TABLE BAOCAOTHONGKE
(
    MaBC VARCHAR(10) PRIMARY KEY,
    MaTT VARCHAR(20) NULL,
    TongLuongCoBan DECIMAL(18,2) NOT NULL DEFAULT 0,
    TongPhuCap DECIMAL(18,2) NOT NULL DEFAULT 0,
    TongThuong DECIMAL(18,2) NOT NULL DEFAULT 0,
    TongLuongThucNhan DECIMAL(18,2) NOT NULL DEFAULT 0,
    ThangQuyLuongCaoNhat INT NULL CHECK (ThangQuyLuongCaoNhat BETWEEN 1 AND 12),
    NXBienDongQuyLuong NVARCHAR(500) NULL,
    DeXuatGiaiPhap NVARCHAR(500) NULL,
    NgayLap DATE NOT NULL DEFAULT GETDATE(),
    NguoiLap NVARCHAR(100) NULL,
    CONSTRAINT FK_BCTK_TTL FOREIGN KEY (MaTT) REFERENCES TINHTOANLUONG(MaTT)
);
GO

/* =========================================================
   DỮ LIỆU MẪU BAN ĐẦU
   ========================================================= */

/* CHUCVU */
INSERT INTO CHUCVU(MaCV, TenCV, LuongCoBan) VALUES
('CV01', N'Quản lý', 400000),
('CV02', N'Thu ngân', 300000),
('CV03', N'Nhân viên phục vụ', 290000),
('CV04', N'Kế toán', 350000),
('CV05', N'Bếp', 280000);
GO

/* THAMSO */
INSERT INTO THAMSO(MaTS, TenTS, DonViTinh, GiaTri, TinhTrang) VALUES
('TS01', N'Tuổi tối thiểu', N'Tuổi', 18, 1),
('TS02', N'Tuổi tối đa', N'Tuổi', 60, 1),
('TS03', N'Phụ cấp mặc định', N'VNĐ', 1000000, 1),
('TS04', N'Thưởng mặc định', N'VNĐ', 500000, 1),
('TS05', N'Khấu trừ mặc định', N'VNĐ', 300000, 1),
('TS06', N'Phụ cấp quản lý', N'VNĐ', 2000000, 1),
('TS07', N'Thưởng quản lý', N'VNĐ', 1500000, 1),
('TS08', N'Khấu trừ quản lý', N'VNĐ', 500000, 1);
GO

/* NHANVIEN */
INSERT INTO NHANVIEN(MaNV, HoNV, TenLot, TenNV, NgaySinh, GioiTinh, DiaChi, Email, SoDienThoai, MaCV) VALUES
('NV001', N'Nguyễn', N'Văn', N'An', '1998-01-10', 1, N'Nha Trang', 'an1@gmail.com', '0901000001', 'CV01'),
('NV002', N'Trần', N'Thị', N'Bình', '1999-02-12', 0, N'Nha Trang', 'binh2@gmail.com', '0901000002', 'CV02'),
('NV003', N'Lê', N'Văn', N'Cường', '1997-03-15', 1, N'Nha Trang', 'cuong3@gmail.com', '0901000003', 'CV03'),
('NV004', N'Phạm', N'Thị', N'Dung', '1996-04-18', 0, N'Nha Trang', 'dung4@gmail.com', '0901000004', 'CV04'),
('NV005', N'Hoàng', N'Văn', N'Em', '1995-05-20', 1, N'Nha Trang', 'em5@gmail.com', '0901000005', 'CV05'),
('NV006', N'Đặng', N'Thị', N'Giang', '1998-06-11', 0, N'Nha Trang', 'giang6@gmail.com', '0901000006', 'CV02'),
('NV007', N'Ngô', N'Văn', N'Hải', '1997-07-09', 1, N'Nha Trang', 'hai7@gmail.com', '0901000007', 'CV03'),
('NV008', N'Bùi', N'Thị', N'Hoa', '1999-08-08', 0, N'Nha Trang', 'hoa8@gmail.com', '0901000008', 'CV01'),
('NV009', N'Võ', N'Văn', N'Khang', '1996-09-01', 1, N'Nha Trang', 'khang9@gmail.com', '0901000009', 'CV02'),
('NV010', N'Đỗ', N'Thị', N'Lan', '1998-10-02', 0, N'Nha Trang', 'lan10@gmail.com', '0901000010', 'CV04');
GO

--Test lưu kết quả tính lương

USE QL_CuaHang_AnUong;

SELECT * FROM CHITIETLUONG ORDER BY MaCTLuong DESC;
SELECT * FROM TINHTOANLUONG ORDER BY MaTT DESC;

DELETE FROM TINHTOANLUONG;
DELETE FROM CHITIETLUONG;
