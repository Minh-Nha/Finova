USE [master]
GO
/****** Object:  Database [QuanLyTaiChinhAI]    Script Date: 10/26/2026 07:32:22 ******/
CREATE DATABASE [QuanLyTaiChinhAI]
 CONTAINMENT = NONE
 ON  PRIMARY 
( NAME = N'QuanLyTaiChinhAI', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL17.SQLEXPRESS\MSSQL\DATA\QuanLyTaiChinhAI.mdf' , SIZE = 10304KB , MAXSIZE = UNLIMITED, FILEGROWTH = 65536KB )
 LOG ON 
( NAME = N'QuanLyTaiChinhAI_log', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL17.SQLEXPRESS\MSSQL\DATA\QuanLyTaiChinhAI_log.ldf' , SIZE = 8192KB , MAXSIZE = 2048GB , FILEGROWTH = 65536KB )
 WITH CATALOG_COLLATION = DATABASE_DEFAULT, LEDGER = OFF
GO
ALTER DATABASE [QuanLyTaiChinhAI] SET COMPATIBILITY_LEVEL = 170
GO
IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
EXEC [QuanLyTaiChinhAI].[dbo].[sp_fulltext_database] @action = 'enable'
end
GO
ALTER DATABASE [QuanLyTaiChinhAI] SET ANSI_NULL_DEFAULT OFF 
GO
ALTER DATABASE [QuanLyTaiChinhAI] SET ANSI_NULLS OFF 
GO
ALTER DATABASE [QuanLyTaiChinhAI] SET ANSI_PADDING OFF 
GO
ALTER DATABASE [QuanLyTaiChinhAI] SET ANSI_WARNINGS OFF 
GO
ALTER DATABASE [QuanLyTaiChinhAI] SET ARITHABORT OFF 
GO
ALTER DATABASE [QuanLyTaiChinhAI] SET AUTO_CLOSE ON 
GO
ALTER DATABASE [QuanLyTaiChinhAI] SET AUTO_SHRINK OFF 
GO
ALTER DATABASE [QuanLyTaiChinhAI] SET AUTO_UPDATE_STATISTICS ON 
GO
ALTER DATABASE [QuanLyTaiChinhAI] SET CURSOR_CLOSE_ON_COMMIT OFF 
GO
ALTER DATABASE [QuanLyTaiChinhAI] SET CURSOR_DEFAULT  GLOBAL 
GO
ALTER DATABASE [QuanLyTaiChinhAI] SET CONCAT_NULL_YIELDS_NULL OFF 
GO
ALTER DATABASE [QuanLyTaiChinhAI] SET NUMERIC_ROUNDABORT OFF 
GO
ALTER DATABASE [QuanLyTaiChinhAI] SET QUOTED_IDENTIFIER OFF 
GO
ALTER DATABASE [QuanLyTaiChinhAI] SET RECURSIVE_TRIGGERS OFF 
GO
ALTER DATABASE [QuanLyTaiChinhAI] SET  ENABLE_BROKER 
GO
ALTER DATABASE [QuanLyTaiChinhAI] SET AUTO_UPDATE_STATISTICS_ASYNC OFF 
GO
ALTER DATABASE [QuanLyTaiChinhAI] SET DATE_CORRELATION_OPTIMIZATION OFF 
GO
ALTER DATABASE [QuanLyTaiChinhAI] SET TRUSTWORTHY OFF 
GO
ALTER DATABASE [QuanLyTaiChinhAI] SET ALLOW_SNAPSHOT_ISOLATION OFF 
GO
ALTER DATABASE [QuanLyTaiChinhAI] SET PARAMETERIZATION SIMPLE 
GO
ALTER DATABASE [QuanLyTaiChinhAI] SET READ_COMMITTED_SNAPSHOT OFF 
GO
ALTER DATABASE [QuanLyTaiChinhAI] SET HONOR_BROKER_PRIORITY OFF 
GO
ALTER DATABASE [QuanLyTaiChinhAI] SET RECOVERY SIMPLE 
GO
ALTER DATABASE [QuanLyTaiChinhAI] SET  MULTI_USER 
GO
ALTER DATABASE [QuanLyTaiChinhAI] SET PAGE_VERIFY CHECKSUM  
GO
ALTER DATABASE [QuanLyTaiChinhAI] SET DB_CHAINING OFF 
GO
ALTER DATABASE [QuanLyTaiChinhAI] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF ) 
GO
ALTER DATABASE [QuanLyTaiChinhAI] SET TARGET_RECOVERY_TIME = 60 SECONDS 
GO
ALTER DATABASE [QuanLyTaiChinhAI] SET DELAYED_DURABILITY = DISABLED 
GO
ALTER DATABASE [QuanLyTaiChinhAI] SET OPTIMIZED_LOCKING = OFF 
GO
ALTER DATABASE [QuanLyTaiChinhAI] SET ACCELERATED_DATABASE_RECOVERY = OFF  
GO
ALTER DATABASE [QuanLyTaiChinhAI] SET QUERY_STORE = ON
GO
ALTER DATABASE [QuanLyTaiChinhAI] SET QUERY_STORE (OPERATION_MODE = READ_WRITE, CLEANUP_POLICY = (STALE_QUERY_THRESHOLD_DAYS = 30), DATA_FLUSH_INTERVAL_SECONDS = 900, INTERVAL_LENGTH_MINUTES = 60, MAX_STORAGE_SIZE_MB = 1000, QUERY_CAPTURE_MODE = AUTO, SIZE_BASED_CLEANUP_MODE = AUTO, MAX_PLANS_PER_QUERY = 200, WAIT_STATS_CAPTURE_MODE = ON)
GO
USE [QuanLyTaiChinhAI]
GO
/****** Object:  User [user]    Script Date: 10/26/2026 07:32:29 ******/
CREATE USER [user] FOR LOGIN [user] WITH DEFAULT_SCHEMA=[dbo]
GO
ALTER ROLE [db_owner] ADD MEMBER [user]
GO
ALTER ROLE [db_datareader] ADD MEMBER [user]
GO
ALTER ROLE [db_datawriter] ADD MEMBER [user]
GO
/****** Object:  Table [dbo].[ChiTietNganSach]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ChiTietNganSach](
	[MaChiTiet] [int] IDENTITY(1,1) NOT NULL,
	[MaNganSach] [int] NOT NULL,
	[MaDanhMuc] [int] NOT NULL,
	[HanMuc] [decimal](18, 2) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[MaChiTiet] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_ChiTietNganSach] UNIQUE NONCLUSTERED 
(
	[MaNganSach] ASC,
	[MaDanhMuc] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ChuyenTien]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ChuyenTien](
	[MaChuyenTien] [bigint] IDENTITY(1,1) NOT NULL,
	[MaNguoiDung] [int] NOT NULL,
	[TaiKhoanNguon] [int] NOT NULL,
	[TaiKhoanDich] [int] NOT NULL,
	[SoTien] [decimal](18, 2) NOT NULL,
	[NgayChuyen] [datetime] NOT NULL,
	[NoiDung] [nvarchar](255) NULL,
	[NgayTao] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[MaChuyenTien] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[CuocTroChuyenAI]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CuocTroChuyenAI](
	[MaCuocTroChuyen] [bigint] IDENTITY(1,1) NOT NULL,
	[MaNguoiDung] [int] NOT NULL,
	[TieuDe] [nvarchar](200) NULL,
	[NgayTao] [datetime] NOT NULL,
	[NgayCapNhat] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[MaCuocTroChuyen] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[DanhMuc]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DanhMuc](
	[MaDanhMuc] [int] IDENTITY(1,1) NOT NULL,
	[MaNguoiDung] [int] NULL,
	[TenDanhMuc] [nvarchar](100) NOT NULL,
	[BieuTuong] [varchar](100) NULL,
	[TrangThai] [bit] NOT NULL,
	[NhomDanhMuc] [varchar](20) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[MaDanhMuc] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GiaoDich]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GiaoDich](
	[MaGiaoDich] [bigint] IDENTITY(1,1) NOT NULL,
	[MaNguoiDung] [int] NOT NULL,
	[MaTaiKhoan] [int] NOT NULL,
	[MaDanhMuc] [int] NOT NULL,
	[SoTien] [decimal](18, 2) NOT NULL,
	[LoaiGiaoDich] [varchar](20) NOT NULL,
	[NoiDung] [nvarchar](255) NULL,
	[NgayGiaoDich] [datetime] NOT NULL,
	[Nguon] [varchar](20) NOT NULL,
	[NgayTao] [datetime] NOT NULL,
	[NgayCapNhat] [datetime] NULL,
	[TrangThai] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[MaGiaoDich] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GiaoDichDinhKy]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GiaoDichDinhKy](
	[MaDinhKy] [int] IDENTITY(1,1) NOT NULL,
	[MaNguoiDung] [int] NOT NULL,
	[MaTaiKhoan] [int] NOT NULL,
	[MaDanhMuc] [int] NULL,
	[TenGiaoDich] [nvarchar](100) NOT NULL,
	[SoTien] [decimal](18, 2) NOT NULL,
	[Loai] [varchar](20) NOT NULL,
	[TanSuat] [varchar](30) NOT NULL,
	[NgayBatDau] [date] NOT NULL,
	[NgayTiepTheo] [date] NOT NULL,
	[NgayKetThuc] [date] NULL,
	[TrangThai] [bit] NOT NULL,
	[TaiKhoanDich] [int] NULL,
	[GhiChu] [nvarchar](255) NULL,
	[SoLanDaThucHien] [int] NOT NULL,
	[TongSoLanLap] [int] NULL,
	[TrangThaiText] [varchar](20) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[MaDinhKy] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[LichSuNapTienMucTieu]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[LichSuNapTienMucTieu](
	[MaLichSu] [int] IDENTITY(1,1) NOT NULL,
	[MaMucTieu] [int] NOT NULL,
	[MaNguoiDung] [int] NOT NULL,
	[SoTienNap] [decimal](18, 2) NOT NULL,
	[NgayNap] [datetime] NOT NULL,
	[GhiChu] [nvarchar](255) NULL,
PRIMARY KEY CLUSTERED 
(
	[MaLichSu] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[LichSuThucHienDinhKy]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[LichSuThucHienDinhKy](
	[MaLichSu] [bigint] IDENTITY(1,1) NOT NULL,
	[MaDinhKy] [int] NOT NULL,
	[MaGiaoDich] [bigint] NULL,
	[MaChuyenTien] [bigint] NULL,
	[NgayThucHien] [datetime] NOT NULL,
	[KyThucHien] [date] NOT NULL,
	[SoTien] [decimal](18, 2) NOT NULL,
	[TrangThai] [varchar](20) NOT NULL,
	[GhiChuLoi] [nvarchar](500) NULL,
PRIMARY KEY CLUSTERED 
(
	[MaLichSu] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[MucTieuTaiChinh]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[MucTieuTaiChinh](
	[MaMucTieu] [int] IDENTITY(1,1) NOT NULL,
	[MaNguoiDung] [int] NOT NULL,
	[TenMucTieu] [nvarchar](100) NOT NULL,
	[MoTa] [nvarchar](255) NULL,
	[SoTienMucTieu] [decimal](18, 2) NOT NULL,
	[SoTienHienTai] [decimal](18, 2) NOT NULL,
	[NgayBatDau] [date] NOT NULL,
	[HanHoanThanh] [date] NOT NULL,
	[TrangThai] [varchar](30) NOT NULL,
	[NgayTao] [datetime] NOT NULL,
	[MauSac] [varchar](20) NOT NULL,
	[MucDoUuTien] [nvarchar](30) NOT NULL,
	[SoTienMoiThang] [decimal](18, 2) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[MaMucTieu] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[NganSach]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[NganSach](
	[MaNganSach] [int] IDENTITY(1,1) NOT NULL,
	[MaNguoiDung] [int] NOT NULL,
	[TenNganSach] [nvarchar](100) NOT NULL,
	[NgayBatDau] [date] NOT NULL,
	[NgayKetThuc] [date] NOT NULL,
	[TongNganSach] [decimal](18, 2) NOT NULL,
	[NgayTao] [datetime] NOT NULL,
	[TrangThai] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[MaNganSach] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[NguoiDung]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[NguoiDung](
	[MaNguoiDung] [int] IDENTITY(1,1) NOT NULL,
	[HoTen] [nvarchar](100) NOT NULL,
	[Email] [varchar](100) NOT NULL,
	[MatKhau] [varchar](255) NOT NULL,
	[SoDienThoai] [varchar](20) NULL,
	[NgayTao] [datetime] NOT NULL,
	[TrangThai] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[MaNguoiDung] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[Email] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[PasswordResetToken]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PasswordResetToken](
	[MaToken] [int] IDENTITY(1,1) NOT NULL,
	[MaNguoiDung] [int] NOT NULL,
	[OTPHash] [varchar](128) NOT NULL,
	[ThoiGianTao] [datetime] NOT NULL,
	[ThoiGianHetHan] [datetime] NOT NULL,
	[DaSuDung] [bit] NOT NULL,
	[SoLanNhap] [int] NOT NULL,
 CONSTRAINT [PK_PasswordResetToken] PRIMARY KEY CLUSTERED 
(
	[MaToken] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TaiKhoanTaiChinh]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TaiKhoanTaiChinh](
	[MaTaiKhoan] [int] IDENTITY(1,1) NOT NULL,
	[MaNguoiDung] [int] NOT NULL,
	[TenTaiKhoan] [nvarchar](100) NOT NULL,
	[LoaiTaiKhoan] [nvarchar](50) NOT NULL,
	[TenNganHang] [nvarchar](100) NULL,
	[SoTaiKhoan] [varchar](30) NULL,
	[SoDu] [decimal](18, 2) NOT NULL,
	[LoaiTien] [varchar](10) NOT NULL,
	[NgayTao] [datetime] NOT NULL,
	[TrangThai] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[MaTaiKhoan] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ThongBao]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ThongBao](
	[MaThongBao] [bigint] IDENTITY(1,1) NOT NULL,
	[MaNguoiDung] [int] NOT NULL,
	[TieuDe] [nvarchar](200) NOT NULL,
	[NoiDung] [nvarchar](500) NOT NULL,
	[LoaiThongBao] [varchar](50) NOT NULL,
	[DaDoc] [bit] NOT NULL,
	[NgayTao] [datetime] NOT NULL,
	[DaXoa] [bit] NOT NULL,
	[LienKetLoai] [varchar](50) NULL,
	[LienKetId] [int] NULL,
	[MaSuKien] [varchar](150) NULL,
	[MucDoUuTien] [varchar](20) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[MaThongBao] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TinNhanAI]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TinNhanAI](
	[MaTinNhan] [bigint] IDENTITY(1,1) NOT NULL,
	[MaCuocTroChuyen] [bigint] NOT NULL,
	[VaiTro] [varchar](20) NOT NULL,
	[NoiDung] [nvarchar](max) NOT NULL,
	[NgayTao] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[MaTinNhan] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
ALTER TABLE [dbo].[ChuyenTien] ADD  DEFAULT (getdate()) FOR [NgayChuyen]
GO
ALTER TABLE [dbo].[ChuyenTien] ADD  DEFAULT (getdate()) FOR [NgayTao]
GO
ALTER TABLE [dbo].[CuocTroChuyenAI] ADD  DEFAULT (getdate()) FOR [NgayTao]
GO
ALTER TABLE [dbo].[DanhMuc] ADD  DEFAULT ((1)) FOR [TrangThai]
GO
ALTER TABLE [dbo].[DanhMuc] ADD  CONSTRAINT [DF_DanhMuc_NhomDanhMuc]  DEFAULT ('KHAC') FOR [NhomDanhMuc]
GO
ALTER TABLE [dbo].[GiaoDich] ADD  DEFAULT ('NHAP_TAY') FOR [Nguon]
GO
ALTER TABLE [dbo].[GiaoDich] ADD  DEFAULT (getdate()) FOR [NgayTao]
GO
ALTER TABLE [dbo].[GiaoDich] ADD  DEFAULT ((1)) FOR [TrangThai]
GO
ALTER TABLE [dbo].[GiaoDichDinhKy] ADD  DEFAULT ((1)) FOR [TrangThai]
GO
ALTER TABLE [dbo].[GiaoDichDinhKy] ADD  CONSTRAINT [DF_DinhKy_SoLanDaThucHien]  DEFAULT ((0)) FOR [SoLanDaThucHien]
GO
ALTER TABLE [dbo].[GiaoDichDinhKy] ADD  CONSTRAINT [DF_DinhKy_TrangThaiText]  DEFAULT ('HOAT_DONG') FOR [TrangThaiText]
GO
ALTER TABLE [dbo].[LichSuNapTienMucTieu] ADD  CONSTRAINT [DF_LichSuNapTien_NgayNap]  DEFAULT (getdate()) FOR [NgayNap]
GO
ALTER TABLE [dbo].[LichSuThucHienDinhKy] ADD  DEFAULT (getdate()) FOR [NgayThucHien]
GO
ALTER TABLE [dbo].[MucTieuTaiChinh] ADD  DEFAULT ((0)) FOR [SoTienHienTai]
GO
ALTER TABLE [dbo].[MucTieuTaiChinh] ADD  DEFAULT ('DANG_THUC_HIEN') FOR [TrangThai]
GO
ALTER TABLE [dbo].[MucTieuTaiChinh] ADD  DEFAULT (getdate()) FOR [NgayTao]
GO
ALTER TABLE [dbo].[MucTieuTaiChinh] ADD  CONSTRAINT [DF_MucTieu_MauSac]  DEFAULT ('#E8472A') FOR [MauSac]
GO
ALTER TABLE [dbo].[MucTieuTaiChinh] ADD  CONSTRAINT [DF_MucTieu_MucDoUuTien]  DEFAULT (N'Trung bÃ¬nh') FOR [MucDoUuTien]
GO
ALTER TABLE [dbo].[MucTieuTaiChinh] ADD  CONSTRAINT [DF_MucTieu_SoTienMoiThang]  DEFAULT ((0)) FOR [SoTienMoiThang]
GO
ALTER TABLE [dbo].[NganSach] ADD  DEFAULT (getdate()) FOR [NgayTao]
GO
ALTER TABLE [dbo].[NganSach] ADD  DEFAULT ((1)) FOR [TrangThai]
GO
ALTER TABLE [dbo].[NguoiDung] ADD  DEFAULT (getdate()) FOR [NgayTao]
GO
ALTER TABLE [dbo].[NguoiDung] ADD  DEFAULT ((1)) FOR [TrangThai]
GO
ALTER TABLE [dbo].[PasswordResetToken] ADD  DEFAULT (getdate()) FOR [ThoiGianTao]
GO
ALTER TABLE [dbo].[PasswordResetToken] ADD  DEFAULT ((0)) FOR [DaSuDung]
GO
ALTER TABLE [dbo].[PasswordResetToken] ADD  DEFAULT ((0)) FOR [SoLanNhap]
GO
ALTER TABLE [dbo].[TaiKhoanTaiChinh] ADD  DEFAULT ((0)) FOR [SoDu]
GO
ALTER TABLE [dbo].[TaiKhoanTaiChinh] ADD  DEFAULT ('VND') FOR [LoaiTien]
GO
ALTER TABLE [dbo].[TaiKhoanTaiChinh] ADD  DEFAULT (getdate()) FOR [NgayTao]
GO
ALTER TABLE [dbo].[TaiKhoanTaiChinh] ADD  DEFAULT ((1)) FOR [TrangThai]
GO
ALTER TABLE [dbo].[ThongBao] ADD  DEFAULT ((0)) FOR [DaDoc]
GO
ALTER TABLE [dbo].[ThongBao] ADD  DEFAULT (getdate()) FOR [NgayTao]
GO
ALTER TABLE [dbo].[ThongBao] ADD  DEFAULT ((0)) FOR [DaXoa]
GO
ALTER TABLE [dbo].[ThongBao] ADD  DEFAULT ('THUONG') FOR [MucDoUuTien]
GO
ALTER TABLE [dbo].[TinNhanAI] ADD  DEFAULT (getdate()) FOR [NgayTao]
GO
ALTER TABLE [dbo].[ChiTietNganSach]  WITH CHECK ADD  CONSTRAINT [FK_ChiTietNganSach_DanhMuc] FOREIGN KEY([MaDanhMuc])
REFERENCES [dbo].[DanhMuc] ([MaDanhMuc])
GO
ALTER TABLE [dbo].[ChiTietNganSach] CHECK CONSTRAINT [FK_ChiTietNganSach_DanhMuc]
GO
ALTER TABLE [dbo].[ChiTietNganSach]  WITH CHECK ADD  CONSTRAINT [FK_ChiTietNganSach_NganSach] FOREIGN KEY([MaNganSach])
REFERENCES [dbo].[NganSach] ([MaNganSach])
GO
ALTER TABLE [dbo].[ChiTietNganSach] CHECK CONSTRAINT [FK_ChiTietNganSach_NganSach]
GO
ALTER TABLE [dbo].[ChuyenTien]  WITH CHECK ADD  CONSTRAINT [FK_ChuyenTien_NguoiDung] FOREIGN KEY([MaNguoiDung])
REFERENCES [dbo].[NguoiDung] ([MaNguoiDung])
GO
ALTER TABLE [dbo].[ChuyenTien] CHECK CONSTRAINT [FK_ChuyenTien_NguoiDung]
GO
ALTER TABLE [dbo].[ChuyenTien]  WITH CHECK ADD  CONSTRAINT [FK_ChuyenTien_TaiKhoanDich] FOREIGN KEY([TaiKhoanDich])
REFERENCES [dbo].[TaiKhoanTaiChinh] ([MaTaiKhoan])
GO
ALTER TABLE [dbo].[ChuyenTien] CHECK CONSTRAINT [FK_ChuyenTien_TaiKhoanDich]
GO
ALTER TABLE [dbo].[ChuyenTien]  WITH CHECK ADD  CONSTRAINT [FK_ChuyenTien_TaiKhoanNguon] FOREIGN KEY([TaiKhoanNguon])
REFERENCES [dbo].[TaiKhoanTaiChinh] ([MaTaiKhoan])
GO
ALTER TABLE [dbo].[ChuyenTien] CHECK CONSTRAINT [FK_ChuyenTien_TaiKhoanNguon]
GO
ALTER TABLE [dbo].[CuocTroChuyenAI]  WITH CHECK ADD  CONSTRAINT [FK_CuocTroChuyenAI_NguoiDung] FOREIGN KEY([MaNguoiDung])
REFERENCES [dbo].[NguoiDung] ([MaNguoiDung])
GO
ALTER TABLE [dbo].[CuocTroChuyenAI] CHECK CONSTRAINT [FK_CuocTroChuyenAI_NguoiDung]
GO
ALTER TABLE [dbo].[DanhMuc]  WITH CHECK ADD  CONSTRAINT [FK_DanhMuc_NguoiDung] FOREIGN KEY([MaNguoiDung])
REFERENCES [dbo].[NguoiDung] ([MaNguoiDung])
GO
ALTER TABLE [dbo].[DanhMuc] CHECK CONSTRAINT [FK_DanhMuc_NguoiDung]
GO
ALTER TABLE [dbo].[GiaoDich]  WITH CHECK ADD  CONSTRAINT [FK_GiaoDich_DanhMuc] FOREIGN KEY([MaDanhMuc])
REFERENCES [dbo].[DanhMuc] ([MaDanhMuc])
GO
ALTER TABLE [dbo].[GiaoDich] CHECK CONSTRAINT [FK_GiaoDich_DanhMuc]
GO
ALTER TABLE [dbo].[GiaoDich]  WITH CHECK ADD  CONSTRAINT [FK_GiaoDich_NguoiDung] FOREIGN KEY([MaNguoiDung])
REFERENCES [dbo].[NguoiDung] ([MaNguoiDung])
GO
ALTER TABLE [dbo].[GiaoDich] CHECK CONSTRAINT [FK_GiaoDich_NguoiDung]
GO
ALTER TABLE [dbo].[GiaoDich]  WITH CHECK ADD  CONSTRAINT [FK_GiaoDich_TaiKhoan] FOREIGN KEY([MaTaiKhoan])
REFERENCES [dbo].[TaiKhoanTaiChinh] ([MaTaiKhoan])
GO
ALTER TABLE [dbo].[GiaoDich] CHECK CONSTRAINT [FK_GiaoDich_TaiKhoan]
GO
ALTER TABLE [dbo].[GiaoDichDinhKy]  WITH CHECK ADD  CONSTRAINT [FK_DinhKy_DanhMuc] FOREIGN KEY([MaDanhMuc])
REFERENCES [dbo].[DanhMuc] ([MaDanhMuc])
GO
ALTER TABLE [dbo].[GiaoDichDinhKy] CHECK CONSTRAINT [FK_DinhKy_DanhMuc]
GO
ALTER TABLE [dbo].[GiaoDichDinhKy]  WITH CHECK ADD  CONSTRAINT [FK_DinhKy_NguoiDung] FOREIGN KEY([MaNguoiDung])
REFERENCES [dbo].[NguoiDung] ([MaNguoiDung])
GO
ALTER TABLE [dbo].[GiaoDichDinhKy] CHECK CONSTRAINT [FK_DinhKy_NguoiDung]
GO
ALTER TABLE [dbo].[GiaoDichDinhKy]  WITH CHECK ADD  CONSTRAINT [FK_DinhKy_TaiKhoan] FOREIGN KEY([MaTaiKhoan])
REFERENCES [dbo].[TaiKhoanTaiChinh] ([MaTaiKhoan])
GO
ALTER TABLE [dbo].[GiaoDichDinhKy] CHECK CONSTRAINT [FK_DinhKy_TaiKhoan]
GO
ALTER TABLE [dbo].[GiaoDichDinhKy]  WITH CHECK ADD  CONSTRAINT [FK_DinhKy_TaiKhoanDich] FOREIGN KEY([TaiKhoanDich])
REFERENCES [dbo].[TaiKhoanTaiChinh] ([MaTaiKhoan])
GO
ALTER TABLE [dbo].[GiaoDichDinhKy] CHECK CONSTRAINT [FK_DinhKy_TaiKhoanDich]
GO
ALTER TABLE [dbo].[LichSuNapTienMucTieu]  WITH CHECK ADD  CONSTRAINT [FK_LichSuNapTien_MucTieu] FOREIGN KEY([MaMucTieu])
REFERENCES [dbo].[MucTieuTaiChinh] ([MaMucTieu])
GO
ALTER TABLE [dbo].[LichSuNapTienMucTieu] CHECK CONSTRAINT [FK_LichSuNapTien_MucTieu]
GO
ALTER TABLE [dbo].[LichSuNapTienMucTieu]  WITH CHECK ADD  CONSTRAINT [FK_LichSuNapTien_NguoiDung] FOREIGN KEY([MaNguoiDung])
REFERENCES [dbo].[NguoiDung] ([MaNguoiDung])
GO
ALTER TABLE [dbo].[LichSuNapTienMucTieu] CHECK CONSTRAINT [FK_LichSuNapTien_NguoiDung]
GO
ALTER TABLE [dbo].[LichSuThucHienDinhKy]  WITH CHECK ADD  CONSTRAINT [FK_LichSu_DinhKy] FOREIGN KEY([MaDinhKy])
REFERENCES [dbo].[GiaoDichDinhKy] ([MaDinhKy])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[LichSuThucHienDinhKy] CHECK CONSTRAINT [FK_LichSu_DinhKy]
GO
ALTER TABLE [dbo].[MucTieuTaiChinh]  WITH CHECK ADD  CONSTRAINT [FK_MucTieu_NguoiDung] FOREIGN KEY([MaNguoiDung])
REFERENCES [dbo].[NguoiDung] ([MaNguoiDung])
GO
ALTER TABLE [dbo].[MucTieuTaiChinh] CHECK CONSTRAINT [FK_MucTieu_NguoiDung]
GO
ALTER TABLE [dbo].[NganSach]  WITH CHECK ADD  CONSTRAINT [FK_NganSach_NguoiDung] FOREIGN KEY([MaNguoiDung])
REFERENCES [dbo].[NguoiDung] ([MaNguoiDung])
GO
ALTER TABLE [dbo].[NganSach] CHECK CONSTRAINT [FK_NganSach_NguoiDung]
GO
ALTER TABLE [dbo].[PasswordResetToken]  WITH CHECK ADD  CONSTRAINT [FK_PasswordResetToken_NguoiDung] FOREIGN KEY([MaNguoiDung])
REFERENCES [dbo].[NguoiDung] ([MaNguoiDung])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[PasswordResetToken] CHECK CONSTRAINT [FK_PasswordResetToken_NguoiDung]
GO
ALTER TABLE [dbo].[TaiKhoanTaiChinh]  WITH CHECK ADD  CONSTRAINT [FK_TaiKhoan_NguoiDung] FOREIGN KEY([MaNguoiDung])
REFERENCES [dbo].[NguoiDung] ([MaNguoiDung])
GO
ALTER TABLE [dbo].[TaiKhoanTaiChinh] CHECK CONSTRAINT [FK_TaiKhoan_NguoiDung]
GO
ALTER TABLE [dbo].[ThongBao]  WITH CHECK ADD  CONSTRAINT [FK_ThongBao_NguoiDung] FOREIGN KEY([MaNguoiDung])
REFERENCES [dbo].[NguoiDung] ([MaNguoiDung])
GO
ALTER TABLE [dbo].[ThongBao] CHECK CONSTRAINT [FK_ThongBao_NguoiDung]
GO
ALTER TABLE [dbo].[TinNhanAI]  WITH CHECK ADD  CONSTRAINT [FK_TinNhanAI_CuocTroChuyen] FOREIGN KEY([MaCuocTroChuyen])
REFERENCES [dbo].[CuocTroChuyenAI] ([MaCuocTroChuyen])
GO
ALTER TABLE [dbo].[TinNhanAI] CHECK CONSTRAINT [FK_TinNhanAI_CuocTroChuyen]
GO
ALTER TABLE [dbo].[ChiTietNganSach]  WITH CHECK ADD  CONSTRAINT [CK_ChiTietNganSach_HanMuc] CHECK  (([HanMuc]>(0)))
GO
ALTER TABLE [dbo].[ChiTietNganSach] CHECK CONSTRAINT [CK_ChiTietNganSach_HanMuc]
GO
ALTER TABLE [dbo].[ChuyenTien]  WITH CHECK ADD  CONSTRAINT [CK_ChuyenTien_SoTien] CHECK  (([SoTien]>(0)))
GO
ALTER TABLE [dbo].[ChuyenTien] CHECK CONSTRAINT [CK_ChuyenTien_SoTien]
GO
ALTER TABLE [dbo].[ChuyenTien]  WITH CHECK ADD  CONSTRAINT [CK_ChuyenTien_TaiKhoan] CHECK  (([TaiKhoanNguon]<>[TaiKhoanDich]))
GO
ALTER TABLE [dbo].[ChuyenTien] CHECK CONSTRAINT [CK_ChuyenTien_TaiKhoan]
GO
ALTER TABLE [dbo].[GiaoDich]  WITH CHECK ADD  CONSTRAINT [CK_GiaoDich_Loai] CHECK  (([LoaiGiaoDich]='CHI' OR [LoaiGiaoDich]='THU'))
GO
ALTER TABLE [dbo].[GiaoDich] CHECK CONSTRAINT [CK_GiaoDich_Loai]
GO
ALTER TABLE [dbo].[GiaoDich]  WITH CHECK ADD  CONSTRAINT [CK_GiaoDich_Nguon] CHECK  (([Nguon]='API' OR [Nguon]='NHAP_TAY'))
GO
ALTER TABLE [dbo].[GiaoDich] CHECK CONSTRAINT [CK_GiaoDich_Nguon]
GO
ALTER TABLE [dbo].[GiaoDich]  WITH CHECK ADD  CONSTRAINT [CK_GiaoDich_SoTien] CHECK  (([SoTien]>(0)))
GO
ALTER TABLE [dbo].[GiaoDich] CHECK CONSTRAINT [CK_GiaoDich_SoTien]
GO
ALTER TABLE [dbo].[GiaoDichDinhKy]  WITH CHECK ADD  CONSTRAINT [CK_DinhKy_Loai] CHECK  (([Loai]='CHUYEN_TIEN' OR [Loai]='CHI' OR [Loai]='THU'))
GO
ALTER TABLE [dbo].[GiaoDichDinhKy] CHECK CONSTRAINT [CK_DinhKy_Loai]
GO
ALTER TABLE [dbo].[GiaoDichDinhKy]  WITH CHECK ADD  CONSTRAINT [CK_DinhKy_SoTien] CHECK  (([SoTien]>(0)))
GO
ALTER TABLE [dbo].[GiaoDichDinhKy] CHECK CONSTRAINT [CK_DinhKy_SoTien]
GO
ALTER TABLE [dbo].[GiaoDichDinhKy]  WITH CHECK ADD  CONSTRAINT [CK_DinhKy_TanSuat] CHECK  (([TanSuat]='HANG_NAM' OR [TanSuat]='HANG_THANG' OR [TanSuat]='HANG_TUAN' OR [TanSuat]='HANG_NGAY'))
GO
ALTER TABLE [dbo].[GiaoDichDinhKy] CHECK CONSTRAINT [CK_DinhKy_TanSuat]
GO
ALTER TABLE [dbo].[MucTieuTaiChinh]  WITH CHECK ADD  CONSTRAINT [CK_MucTieu_Ngay] CHECK  (([HanHoanThanh]>=[NgayBatDau]))
GO
ALTER TABLE [dbo].[MucTieuTaiChinh] CHECK CONSTRAINT [CK_MucTieu_Ngay]
GO
ALTER TABLE [dbo].[MucTieuTaiChinh]  WITH CHECK ADD  CONSTRAINT [CK_MucTieu_SoTien] CHECK  (([SoTienMucTieu]>(0) AND [SoTienHienTai]>=(0) AND [SoTienHienTai]<=[SoTienMucTieu]))
GO
ALTER TABLE [dbo].[MucTieuTaiChinh] CHECK CONSTRAINT [CK_MucTieu_SoTien]
GO
ALTER TABLE [dbo].[MucTieuTaiChinh]  WITH CHECK ADD  CONSTRAINT [CK_MucTieu_TrangThai] CHECK  (([TrangThai]='DA_HUY' OR [TrangThai]='TAM_DUNG' OR [TrangThai]='DA_HOAN_THANH' OR [TrangThai]='HOAN_THANH' OR [TrangThai]='DANG_THUC_HIEN'))
GO
ALTER TABLE [dbo].[MucTieuTaiChinh] CHECK CONSTRAINT [CK_MucTieu_TrangThai]
GO
ALTER TABLE [dbo].[NganSach]  WITH CHECK ADD  CONSTRAINT [CK_NganSach_Ngay] CHECK  (([NgayKetThuc]>=[NgayBatDau]))
GO
ALTER TABLE [dbo].[NganSach] CHECK CONSTRAINT [CK_NganSach_Ngay]
GO
ALTER TABLE [dbo].[NganSach]  WITH CHECK ADD  CONSTRAINT [CK_NganSach_SoTien] CHECK  (([TongNganSach]>(0)))
GO
ALTER TABLE [dbo].[NganSach] CHECK CONSTRAINT [CK_NganSach_SoTien]
GO
ALTER TABLE [dbo].[TaiKhoanTaiChinh]  WITH CHECK ADD  CONSTRAINT [CK_TaiKhoan_SoDu] CHECK  (([SoDu]>=(0)))
GO
ALTER TABLE [dbo].[TaiKhoanTaiChinh] CHECK CONSTRAINT [CK_TaiKhoan_SoDu]
GO
ALTER TABLE [dbo].[TinNhanAI]  WITH CHECK ADD  CONSTRAINT [CK_TinNhanAI_VaiTro] CHECK  (([VaiTro]='AI' OR [VaiTro]='NGUOI_DUNG'))
GO
ALTER TABLE [dbo].[TinNhanAI] CHECK CONSTRAINT [CK_TinNhanAI_VaiTro]
GO
/****** Object:  StoredProcedure [dbo].[sp_BaoCao_GetChiTietGiaoDich]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_BaoCao_GetChiTietGiaoDich]
    @MaNguoiDung INT,
    @TuNgay DATETIME,
    @DenNgay DATETIME,
    @MaTaiKhoan INT = NULL,
    @LoaiGiaoDich VARCHAR(20) = NULL,
    @Keyword NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @LoaiGiaoDich = 'ALL' OR @LoaiGiaoDich = '' SET @LoaiGiaoDich = NULL;
    IF @Keyword IS NOT NULL SET @Keyword = RTRIM(LTRIM(@Keyword));
    IF @Keyword = '' SET @Keyword = NULL;

    SELECT 
        g.MaGiaoDich,
        g.MaNguoiDung,
        g.MaTaiKhoan,
        g.MaDanhMuc,
        g.SoTien,
        g.LoaiGiaoDich,
        ISNULL(g.NoiDung, d.TenDanhMuc) AS NoiDung,
        g.NgayGiaoDich,
        g.Nguon,
        g.NgayTao,
        g.NgayCapNhat,
        g.TrangThai,
        ISNULL(d.TenDanhMuc, N'Chung') AS TenDanhMuc,
        ISNULL(d.BieuTuong, CASE WHEN g.LoaiGiaoDich = 'THU' THEN N'💰' ELSE N'💸' END) AS BieuTuongDanhMuc,
        ISNULL(t.TenTaiKhoan, N'Tài khoản') AS TenTaiKhoan
    FROM dbo.GiaoDich g
    LEFT JOIN dbo.DanhMuc d ON g.MaDanhMuc = d.MaDanhMuc
    LEFT JOIN dbo.TaiKhoanTaiChinh t ON g.MaTaiKhoan = t.MaTaiKhoan
    WHERE g.MaNguoiDung = @MaNguoiDung
      AND g.TrangThai = 1
      AND g.NgayGiaoDich >= @TuNgay
      AND g.NgayGiaoDich <= @DenNgay
      AND (@LoaiGiaoDich IS NULL OR g.LoaiGiaoDich = @LoaiGiaoDich)
      AND (@MaTaiKhoan IS NULL OR @MaTaiKhoan = 0 OR g.MaTaiKhoan = @MaTaiKhoan)
      AND (@Keyword IS NULL OR (
            g.NoiDung LIKE N'%' + @Keyword + N'%' OR
            d.TenDanhMuc LIKE N'%' + @Keyword + N'%' OR
            t.TenTaiKhoan LIKE N'%' + @Keyword + N'%'
          ))
    ORDER BY g.NgayGiaoDich DESC, g.MaGiaoDich DESC;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_BaoCao_GetChiTieuTheoDanhMuc]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_BaoCao_GetChiTieuTheoDanhMuc]
    @MaNguoiDung INT,
    @TuNgay DATETIME,
    @DenNgay DATETIME,
    @MaTaiKhoan INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @TongChiToanKy DECIMAL(18, 2) = 0;
    SELECT @TongChiToanKy = ISNULL(SUM(SoTien), 0)
    FROM dbo.GiaoDich
    WHERE MaNguoiDung = @MaNguoiDung
      AND TrangThai = 1
      AND LoaiGiaoDich = 'CHI'
      AND NgayGiaoDich >= @TuNgay
      AND NgayGiaoDich <= @DenNgay
      AND (@MaTaiKhoan IS NULL OR @MaTaiKhoan = 0 OR MaTaiKhoan = @MaTaiKhoan);

    ;WITH NganSachTheoDanhMuc AS (
        SELECT 
            ct.MaDanhMuc,
            SUM(ct.HanMuc) AS TongHanMuc
        FROM dbo.ChiTietNganSach ct
        INNER JOIN dbo.NganSach ns ON ct.MaNganSach = ns.MaNganSach
        WHERE ns.MaNguoiDung = @MaNguoiDung
          AND ns.TrangThai = 1
          AND ns.NgayBatDau <= @DenNgay
          AND ns.NgayKetThuc >= @TuNgay
        GROUP BY ct.MaDanhMuc
    )
    SELECT 
        d.MaDanhMuc,
        ISNULL(d.TenDanhMuc, N'Khác') AS TenDanhMuc,
        ISNULL(d.BieuTuong, N'🏷️') AS BieuTuong,
        'CHI' AS Loai,
        SUM(g.SoTien) AS TongChi,
        COUNT(g.MaGiaoDich) AS SoGiaoDich,
        CASE 
            WHEN @TongChiToanKy > 0 THEN ROUND((SUM(g.SoTien) / @TongChiToanKy) * 100.0, 1)
            ELSE 0.0 
        END AS PhanTram,
        ISNULL(ns.TongHanMuc, 0) AS NganSach
    FROM dbo.GiaoDich g
    LEFT JOIN dbo.DanhMuc d ON g.MaDanhMuc = d.MaDanhMuc
    LEFT JOIN NganSachTheoDanhMuc ns ON d.MaDanhMuc = ns.MaDanhMuc
    WHERE g.MaNguoiDung = @MaNguoiDung
      AND g.TrangThai = 1
      AND g.LoaiGiaoDich = 'CHI'
      AND g.NgayGiaoDich >= @TuNgay
      AND g.NgayGiaoDich <= @DenNgay
      AND (@MaTaiKhoan IS NULL OR @MaTaiKhoan = 0 OR g.MaTaiKhoan = @MaTaiKhoan)
    GROUP BY d.MaDanhMuc, d.TenDanhMuc, d.BieuTuong, ns.TongHanMuc
    ORDER BY TongChi DESC;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_BaoCao_GetChiTieuTheoTuan]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_BaoCao_GetChiTieuTheoTuan]
    @MaNguoiDung INT,
    @Thang INT = NULL,
    @Nam INT = NULL,
    @MaTaiKhoan INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @Thang IS NULL SET @Thang = MONTH(GETDATE());
    IF @Nam IS NULL SET @Nam = YEAR(GETDATE());

    DECLARE @FirstDay DATE = DATEFROMPARTS(@Nam, @Thang, 1);
    DECLARE @LastDay DATE = EOMONTH(@FirstDay);
    DECLARE @MaxDay INT = DAY(@LastDay);

    DECLARE @Weeks TABLE (
        Tuan INT,
        NhanTuan NVARCHAR(50),
        TuNgay DATETIME,
        DenNgay DATETIME
    );

    INSERT INTO @Weeks VALUES
    (1, N'Tuần 1', CAST(DATEFROMPARTS(@Nam, @Thang, 1) AS DATETIME), DATEADD(MILLISECOND, -3, CAST(DATEFROMPARTS(@Nam, @Thang, 8) AS DATETIME))),
    (2, N'Tuần 2', CAST(DATEFROMPARTS(@Nam, @Thang, 8) AS DATETIME), DATEADD(MILLISECOND, -3, CAST(DATEFROMPARTS(@Nam, @Thang, 15) AS DATETIME))),
    (3, N'Tuần 3', CAST(DATEFROMPARTS(@Nam, @Thang, 15) AS DATETIME), DATEADD(MILLISECOND, -3, CAST(DATEFROMPARTS(@Nam, @Thang, 22) AS DATETIME))),
    (4, N'Tuần 4', CAST(DATEFROMPARTS(@Nam, @Thang, 22) AS DATETIME), 
        DATEADD(MILLISECOND, -3, CAST(DATEADD(DAY, 1, DATEFROMPARTS(@Nam, @Thang, CASE WHEN @MaxDay > 28 THEN 28 ELSE @MaxDay END)) AS DATETIME)));

    IF @MaxDay > 28
    BEGIN
        INSERT INTO @Weeks VALUES
        (5, N'Tuần 5', CAST(DATEFROMPARTS(@Nam, @Thang, 29) AS DATETIME), 
            DATEADD(MILLISECOND, -3, CAST(DATEADD(DAY, 1, @LastDay) AS DATETIME)));
    END

    DECLARE @TongChiThang DECIMAL(18, 2) = 0;
    SELECT @TongChiThang = ISNULL(SUM(SoTien), 0)
    FROM dbo.GiaoDich
    WHERE MaNguoiDung = @MaNguoiDung
      AND TrangThai = 1
      AND LoaiGiaoDich = 'CHI'
      AND NgayGiaoDich >= CAST(@FirstDay AS DATETIME)
      AND NgayGiaoDich < DATEADD(DAY, 1, CAST(@LastDay AS DATETIME))
      AND (@MaTaiKhoan IS NULL OR @MaTaiKhoan = 0 OR MaTaiKhoan = @MaTaiKhoan);

    ;WITH WeekSpending AS (
        SELECT 
            w.Tuan,
            w.NhanTuan,
            w.TuNgay,
            w.DenNgay,
            ISNULL(SUM(g.SoTien), 0) AS TongChi,
            COUNT(g.MaGiaoDich) AS SoGiaoDich
        FROM @Weeks w
        LEFT JOIN dbo.GiaoDich g ON g.MaNguoiDung = @MaNguoiDung
                                AND g.TrangThai = 1
                                AND g.LoaiGiaoDich = 'CHI'
                                AND g.NgayGiaoDich >= w.TuNgay
                                AND g.NgayGiaoDich <= w.DenNgay
                                AND (@MaTaiKhoan IS NULL OR @MaTaiKhoan = 0 OR g.MaTaiKhoan = @MaTaiKhoan)
        GROUP BY w.Tuan, w.NhanTuan, w.TuNgay, w.DenNgay
    )
    SELECT 
        ws.Tuan,
        ws.NhanTuan,
        ws.TuNgay,
        ws.DenNgay,
        ws.TongChi,
        ws.SoGiaoDich,
        CASE 
            WHEN @TongChiThang > 0 THEN ROUND(ws.TongChi / @TongChiThang * 100.0, 1)
            ELSE 0.0 
        END AS PhanTram,
        CASE 
            WHEN ws.TongChi > 0 AND ws.TongChi = MAX(ws.TongChi) OVER() THEN CAST(1 AS BIT)
            ELSE CAST(0 AS BIT)
        END AS IsHighest
    FROM WeekSpending ws
    ORDER BY ws.Tuan ASC;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_BaoCao_GetThuChiTheoThoiGian]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_BaoCao_GetThuChiTheoThoiGian]
    @MaNguoiDung INT,
    @TuNgay DATETIME,
    @DenNgay DATETIME,
    @MaTaiKhoan INT = NULL,
    @GroupBy VARCHAR(10) = 'AUTO'
AS
BEGIN
    SET NOCOUNT ON;
    SET DATEFIRST 7; -- Đảm bảo Chủ nhật = 1, Thứ 2 = 2 ... Thứ 7 = 7 không phụ thuộc ngôn ngữ Server

    DECLARE @SoNgay INT = DATEDIFF(DAY, @TuNgay, @DenNgay) + 1;

    IF @GroupBy = 'AUTO'
    BEGIN
        IF @SoNgay <= 35
            SET @GroupBy = 'NGAY';
        ELSE
            SET @GroupBy = 'THANG';
    END

    IF @GroupBy = 'NGAY'
    BEGIN
        ;WITH DateRange AS (
            SELECT CAST(@TuNgay AS DATE) AS Ngay
            UNION ALL
            SELECT DATEADD(DAY, 1, Ngay)
            FROM DateRange
            WHERE Ngay < CAST(@DenNgay AS DATE)
        ),
        AggregatedData AS (
            SELECT 
                CAST(NgayGiaoDich AS DATE) AS Ngay,
                ISNULL(SUM(CASE WHEN LoaiGiaoDich = 'THU' THEN SoTien ELSE 0 END), 0) AS TongThu,
                ISNULL(SUM(CASE WHEN LoaiGiaoDich = 'CHI' THEN SoTien ELSE 0 END), 0) AS TongChi
            FROM dbo.GiaoDich
            WHERE MaNguoiDung = @MaNguoiDung
              AND TrangThai = 1
              AND NgayGiaoDich >= @TuNgay
              AND NgayGiaoDich <= @DenNgay
              AND (@MaTaiKhoan IS NULL OR @MaTaiKhoan = 0 OR MaTaiKhoan = @MaTaiKhoan)
            GROUP BY CAST(NgayGiaoDich AS DATE)
        )
        SELECT 
            CAST(d.Ngay AS DATETIME) AS MocThoiGian,
            RIGHT('0' + CAST(DAY(d.Ngay) AS VARCHAR(2)), 2) + '/' + RIGHT('0' + CAST(MONTH(d.Ngay) AS VARCHAR(2)), 2) AS NhanThoiGian,
            ISNULL(a.TongThu, 0) AS TongThu,
            ISNULL(a.TongChi, 0) AS TongChi,
            (ISNULL(a.TongThu, 0) - ISNULL(a.TongChi, 0)) AS TietKiem,
            CASE DATEPART(WEEKDAY, d.Ngay)
                WHEN 1 THEN N'CN'
                WHEN 2 THEN N'T2'
                WHEN 3 THEN N'T3'
                WHEN 4 THEN N'T4'
                WHEN 5 THEN N'T5'
                WHEN 6 THEN N'T6'
                WHEN 7 THEN N'T7'
            END AS ThuTrongTuan
        FROM DateRange d
        LEFT JOIN AggregatedData a ON d.Ngay = a.Ngay
        ORDER BY d.Ngay ASC
        OPTION (MAXRECURSION 400);
    END
    ELSE
    BEGIN
        DECLARE @StartMonth DATE = DATEFROMPARTS(YEAR(@TuNgay), MONTH(@TuNgay), 1);
        DECLARE @EndMonth DATE = DATEFROMPARTS(YEAR(@DenNgay), MONTH(@DenNgay), 1);

        ;WITH MonthRange AS (
            SELECT @StartMonth AS ThangBatDau
            UNION ALL
            SELECT DATEADD(MONTH, 1, ThangBatDau)
            FROM MonthRange
            WHERE ThangBatDau < @EndMonth
        ),
        AggregatedData AS (
            SELECT 
                DATEFROMPARTS(YEAR(NgayGiaoDich), MONTH(NgayGiaoDich), 1) AS ThangBatDau,
                ISNULL(SUM(CASE WHEN LoaiGiaoDich = 'THU' THEN SoTien ELSE 0 END), 0) AS TongThu,
                ISNULL(SUM(CASE WHEN LoaiGiaoDich = 'CHI' THEN SoTien ELSE 0 END), 0) AS TongChi
            FROM dbo.GiaoDich
            WHERE MaNguoiDung = @MaNguoiDung
              AND TrangThai = 1
              AND NgayGiaoDich >= @TuNgay
              AND NgayGiaoDich <= @DenNgay
              AND (@MaTaiKhoan IS NULL OR @MaTaiKhoan = 0 OR MaTaiKhoan = @MaTaiKhoan)
            GROUP BY DATEFROMPARTS(YEAR(NgayGiaoDich), MONTH(NgayGiaoDich), 1)
        )
        SELECT 
            CAST(m.ThangBatDau AS DATETIME) AS MocThoiGian,
            'T' + CAST(MONTH(m.ThangBatDau) AS VARCHAR(2)) AS NhanThoiGian,
            ISNULL(a.TongThu, 0) AS TongThu,
            ISNULL(a.TongChi, 0) AS TongChi,
            (ISNULL(a.TongThu, 0) - ISNULL(a.TongChi, 0)) AS TietKiem,
            '' AS ThuTrongTuan
        FROM MonthRange m
        LEFT JOIN AggregatedData a ON m.ThangBatDau = a.ThangBatDau
        ORDER BY m.ThangBatDau ASC
        OPTION (MAXRECURSION 120);
    END
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_BaoCao_GetTongQuan]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_BaoCao_GetTongQuan]
    @MaNguoiDung INT,
    @TuNgay DATETIME,
    @DenNgay DATETIME,
    @MaTaiKhoan INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @TuNgay IS NULL SET @TuNgay = DATEADD(DAY, 1 - DAY(GETDATE()), CAST(GETDATE() AS DATE));
    IF @DenNgay IS NULL SET @DenNgay = GETDATE();

    DECLARE @TongThu DECIMAL(18, 2) = 0;
    DECLARE @SoGiaoDichThu INT = 0;
    DECLARE @TongChi DECIMAL(18, 2) = 0;
    DECLARE @SoGiaoDichChi INT = 0;

    SELECT 
        @TongThu = ISNULL(SUM(CASE WHEN LoaiGiaoDich = 'THU' THEN SoTien ELSE 0 END), 0),
        @SoGiaoDichThu = COUNT(CASE WHEN LoaiGiaoDich = 'THU' THEN 1 END),
        @TongChi = ISNULL(SUM(CASE WHEN LoaiGiaoDich = 'CHI' THEN SoTien ELSE 0 END), 0),
        @SoGiaoDichChi = COUNT(CASE WHEN LoaiGiaoDich = 'CHI' THEN 1 END)
    FROM dbo.GiaoDich
    WHERE MaNguoiDung = @MaNguoiDung
      AND TrangThai = 1
      AND NgayGiaoDich >= @TuNgay
      AND NgayGiaoDich <= @DenNgay
      AND (@MaTaiKhoan IS NULL OR @MaTaiKhoan = 0 OR MaTaiKhoan = @MaTaiKhoan);

    DECLARE @DanhMucChiNhieuNhat NVARCHAR(100) = N'';
    DECLARE @SoTienChiNhieuNhat DECIMAL(18, 2) = 0;

    SELECT TOP 1
        @DanhMucChiNhieuNhat = ISNULL(d.TenDanhMuc, N'Khác'),
        @SoTienChiNhieuNhat = SUM(g.SoTien)
    FROM dbo.GiaoDich g
    LEFT JOIN dbo.DanhMuc d ON g.MaDanhMuc = d.MaDanhMuc
    WHERE g.MaNguoiDung = @MaNguoiDung
      AND g.TrangThai = 1
      AND g.LoaiGiaoDich = 'CHI'
      AND g.NgayGiaoDich >= @TuNgay
      AND g.NgayGiaoDich <= @DenNgay
      AND (@MaTaiKhoan IS NULL OR @MaTaiKhoan = 0 OR g.MaTaiKhoan = @MaTaiKhoan)
    GROUP BY d.TenDanhMuc
    ORDER BY SUM(g.SoTien) DESC;

    DECLARE @SoNgay INT = DATEDIFF(DAY, @TuNgay, @DenNgay) + 1;
    IF @SoNgay < 1 SET @SoNgay = 1;

    DECLARE @TuNgayKyTruoc DATETIME = DATEADD(DAY, -@SoNgay, @TuNgay);
    DECLARE @DenNgayKyTruoc DATETIME = DATEADD(MILLISECOND, -3, @TuNgay);

    DECLARE @TongThuKyTruoc DECIMAL(18, 2) = 0;
    DECLARE @TongChiKyTruoc DECIMAL(18, 2) = 0;

    SELECT 
        @TongThuKyTruoc = ISNULL(SUM(CASE WHEN LoaiGiaoDich = 'THU' THEN SoTien ELSE 0 END), 0),
        @TongChiKyTruoc = ISNULL(SUM(CASE WHEN LoaiGiaoDich = 'CHI' THEN SoTien ELSE 0 END), 0)
    FROM dbo.GiaoDich
    WHERE MaNguoiDung = @MaNguoiDung
      AND TrangThai = 1
      AND NgayGiaoDich >= @TuNgayKyTruoc
      AND NgayGiaoDich <= @DenNgayKyTruoc
      AND (@MaTaiKhoan IS NULL OR @MaTaiKhoan = 0 OR MaTaiKhoan = @MaTaiKhoan);

    SELECT 
        @TongThu AS TongThu,
        @SoGiaoDichThu AS SoGiaoDichThu,
        @TongChi AS TongChi,
        @SoGiaoDichChi AS SoGiaoDichChi,
        (@TongThu - @TongChi) AS ChenhLech,
        @DanhMucChiNhieuNhat AS DanhMucChiNhieuNhat,
        @SoTienChiNhieuNhat AS SoTienChiNhieuNhat,
        @TongThuKyTruoc AS TongThuKyTruoc,
        @TongChiKyTruoc AS TongChiKyTruoc,
        (@TongThuKyTruoc - @TongChiKyTruoc) AS ChenhLechKyTruoc;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_ChuyenTien_GetAccounts]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_ChuyenTien_GetAccounts]
    @MaNguoiDung INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        MaTaiKhoan,
        MaNguoiDung,
        TenTaiKhoan,
        LoaiTaiKhoan,
        TenNganHang,
        SoTaiKhoan,
        SoDu,
        LoaiTien,
        NgayTao,
        TrangThai
    FROM dbo.TaiKhoanTaiChinh
    WHERE MaNguoiDung = @MaNguoiDung
      AND TrangThai = 1
      AND LOWER(LoaiTaiKhoan) NOT LIKE '%tien mat%'
      AND LOWER(LoaiTaiKhoan) NOT LIKE N'%tiền mặt%'
    ORDER BY TenTaiKhoan ASC;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_ChuyenTien_GetByUser]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_ChuyenTien_GetByUser]
    @MaNguoiDung INT,
    @Top INT = 20
AS
BEGIN
    SET NOCOUNT ON;

    IF @Top IS NULL OR @Top <= 0 SET @Top = 20;
    IF @Top > 200 SET @Top = 200;

    SELECT TOP (@Top)
        c.MaChuyenTien,
        c.MaNguoiDung,
        c.TaiKhoanNguon,
        tNguon.TenTaiKhoan AS TenTaiKhoanNguon,
        tNguon.LoaiTaiKhoan AS LoaiTaiKhoanNguon,
        c.TaiKhoanDich,
        tDich.TenTaiKhoan AS TenTaiKhoanDich,
        tDich.LoaiTaiKhoan AS LoaiTaiKhoanDich,
        c.SoTien,
        c.NgayChuyen,
        c.NoiDung,
        c.NgayTao
    FROM dbo.ChuyenTien c
    INNER JOIN dbo.TaiKhoanTaiChinh tNguon ON c.TaiKhoanNguon = tNguon.MaTaiKhoan
    INNER JOIN dbo.TaiKhoanTaiChinh tDich ON c.TaiKhoanDich = tDich.MaTaiKhoan
    WHERE c.MaNguoiDung = @MaNguoiDung
    ORDER BY c.NgayChuyen DESC, c.MaChuyenTien DESC;
END
GO
IF NOT EXISTS
(
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID(N'dbo.ChuyenTien')
      AND name = N'IX_ChuyenTien_MaNguoiDung_NgayChuyen'
)
BEGIN
    CREATE INDEX IX_ChuyenTien_MaNguoiDung_NgayChuyen
        ON dbo.ChuyenTien (MaNguoiDung, NgayChuyen DESC, MaChuyenTien DESC)
        INCLUDE (TaiKhoanNguon, TaiKhoanDich, SoTien, NoiDung, NgayTao);
END
GO
/****** Object:  StoredProcedure [dbo].[sp_ChuyenTien_ThucHien]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_ChuyenTien_ThucHien]
    @MaNguoiDung INT,
    @TaiKhoanNguon INT,
    @TaiKhoanDich INT,
    @SoTien DECIMAL(18, 2),
    @NgayChuyen DATETIME = NULL,
    @NoiDung NVARCHAR(255) = NULL,
    @MaChuyenTienMoi BIGINT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    -- 1. Kiểm tra tham số cơ bản
    IF @MaNguoiDung IS NULL OR @MaNguoiDung <= 0
    BEGIN
        RAISERROR(N'Mã người dùng không hợp lệ.', 16, 1);
        RETURN;
    END

    IF @TaiKhoanNguon IS NULL OR @TaiKhoanNguon <= 0
    BEGIN
        RAISERROR(N'Vui lòng chọn tài khoản nguồn.', 16, 1);
        RETURN;
    END

    IF @TaiKhoanDich IS NULL OR @TaiKhoanDich <= 0
    BEGIN
        RAISERROR(N'Vui lòng chọn tài khoản đích.', 16, 1);
        RETURN;
    END

    IF @TaiKhoanNguon = @TaiKhoanDich
    BEGIN
        RAISERROR(N'Tài khoản nguồn và tài khoản đích không được trùng nhau.', 16, 1);
        RETURN;
    END

    IF @SoTien IS NULL OR @SoTien <= 0
    BEGIN
        RAISERROR(N'Số tiền chuyển phải lớn hơn 0.', 16, 1);
        RETURN;
    END

    IF @NgayChuyen IS NULL
    BEGIN
        SET @NgayChuyen = GETDATE();
    END

    -- BẮT ĐẦU TRANSACTION NGUYÊN TỬ
    BEGIN TRANSACTION;

    BEGIN TRY
        -- 2. Kiểm tra tài khoản nguồn thuộc người dùng và đang hoạt động (kèm khóa UPDLOCK, ROWLOCK)
        DECLARE @SoDuNguonHienTai DECIMAL(18, 2);
        DECLARE @TrangThaiNguon BIT;
        DECLARE @LoaiNguon NVARCHAR(50);

        DECLARE @SoDuDichHienTai DECIMAL(18, 2);
        DECLARE @TrangThaiDich BIT;
        DECLARE @LoaiDich NVARCHAR(50);

        -- Khóa theo thứ tự ID cố định để tránh deadlock khi chuyển ngược chiều.
        IF @TaiKhoanNguon < @TaiKhoanDich
        BEGIN
            SELECT @SoDuNguonHienTai = SoDu, @TrangThaiNguon = TrangThai, @LoaiNguon = LoaiTaiKhoan
            FROM dbo.TaiKhoanTaiChinh WITH (UPDLOCK, ROWLOCK)
            WHERE MaTaiKhoan = @TaiKhoanNguon AND MaNguoiDung = @MaNguoiDung;

            SELECT @SoDuDichHienTai = SoDu, @TrangThaiDich = TrangThai, @LoaiDich = LoaiTaiKhoan
            FROM dbo.TaiKhoanTaiChinh WITH (UPDLOCK, ROWLOCK)
            WHERE MaTaiKhoan = @TaiKhoanDich AND MaNguoiDung = @MaNguoiDung;
        END
        ELSE
        BEGIN
            SELECT @SoDuDichHienTai = SoDu, @TrangThaiDich = TrangThai, @LoaiDich = LoaiTaiKhoan
            FROM dbo.TaiKhoanTaiChinh WITH (UPDLOCK, ROWLOCK)
            WHERE MaTaiKhoan = @TaiKhoanDich AND MaNguoiDung = @MaNguoiDung;

            SELECT @SoDuNguonHienTai = SoDu, @TrangThaiNguon = TrangThai, @LoaiNguon = LoaiTaiKhoan
            FROM dbo.TaiKhoanTaiChinh WITH (UPDLOCK, ROWLOCK)
            WHERE MaTaiKhoan = @TaiKhoanNguon AND MaNguoiDung = @MaNguoiDung;
        END

        IF @SoDuNguonHienTai IS NULL
            RAISERROR(N'Tài khoản nguồn không tồn tại hoặc bạn không có quyền thao tác.', 16, 1);

        IF @TrangThaiNguon = 0
            RAISERROR(N'Tài khoản nguồn hiện đang bị khóa.', 16, 1);

        IF LOWER(@LoaiNguon) LIKE '%tien mat%' OR LOWER(@LoaiNguon) LIKE N'%tiền mặt%'
            RAISERROR(N'Tài khoản Tiền mặt không hỗ trợ chuyển tiền nội bộ.', 16, 1);

        IF @SoDuDichHienTai IS NULL
        BEGIN
            RAISERROR(N'Tài khoản đích không tồn tại hoặc bạn không có quyền thao tác.', 16, 1);
        END

        IF @TrangThaiDich = 0
        BEGIN
            RAISERROR(N'Tài khoản đích hiện đang bị khóa.', 16, 1);
        END

        -- Kiểm tra đích không phải Tiền mặt
        IF LOWER(@LoaiDich) LIKE '%tien mat%' OR LOWER(@LoaiDich) LIKE N'%tiền mặt%'
        BEGIN
            RAISERROR(N'Tài khoản Tiền mặt không hỗ trợ chuyển tiền nội bộ.', 16, 1);
        END

        -- 4. Kiểm tra số dư tài khoản nguồn có đủ để chuyển hay không
        IF @SoDuNguonHienTai < @SoTien
        BEGIN
            RAISERROR(N'Số dư tài khoản nguồn không đủ để thực hiện chuyển tiền.', 16, 1);
        END

        -- 5. Cập nhật số dư: TRỪ TÀI KHOẢN NGUỒN
        UPDATE dbo.TaiKhoanTaiChinh
        SET SoDu = SoDu - @SoTien
        WHERE MaTaiKhoan = @TaiKhoanNguon
          AND MaNguoiDung = @MaNguoiDung;

        -- 6. Cập nhật số dư: CỘNG TÀI KHOẢN ĐÍCH
        UPDATE dbo.TaiKhoanTaiChinh
        SET SoDu = SoDu + @SoTien
        WHERE MaTaiKhoan = @TaiKhoanDich
          AND MaNguoiDung = @MaNguoiDung;

        -- 7. Ghi nhận lịch sử chuyển tiền
        INSERT INTO dbo.ChuyenTien (
            MaNguoiDung,
            TaiKhoanNguon,
            TaiKhoanDich,
            SoTien,
            NgayChuyen,
            NoiDung,
            NgayTao
        )
        VALUES (
            @MaNguoiDung,
            @TaiKhoanNguon,
            @TaiKhoanDich,
            @SoTien,
            @NgayChuyen,
            @NoiDung,
            GETDATE()
        );

        SET @MaChuyenTienMoi = SCOPE_IDENTITY();

        -- COMMIT TRANSACTION
        COMMIT TRANSACTION;

        -- Trả về kết quả
        SELECT 
            @MaChuyenTienMoi AS MaChuyenTien,
            (@SoDuNguonHienTai - @SoTien) AS SoDuNguonMoi,
            (@SoDuDichHienTai + @SoTien) AS SoDuDichMoi;

    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrorSeverity INT = ERROR_SEVERITY();
        DECLARE @ErrorState INT = ERROR_STATE();

        RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState);
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[sp_DanhMuc_Delete]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =========================================================================================
-- PHẦN 2: MODULE DANH MỤC (DANH MUC) - CÁC STORE BỊ LỖI MÃ HÓA
-- =========================================================================================

-- 2.1. dbo.sp_DanhMuc_Delete
CREATE   PROCEDURE [dbo].[sp_DanhMuc_Delete]
    @MaDanhMuc INT,
    @MaNguoiDung INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @OwnerId INT;
    SELECT @OwnerId = MaNguoiDung
    FROM dbo.DanhMuc
    WHERE MaDanhMuc = @MaDanhMuc;

    IF @OwnerId IS NULL AND NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaDanhMuc = @MaDanhMuc)
    BEGIN
        RAISERROR(N'Danh mục không tồn tại.', 16, 1);
        RETURN;
    END

    IF @OwnerId IS NULL
    BEGIN
        RAISERROR(N'Không thể xóa danh mục mặc định của hệ thống.', 16, 1);
        RETURN;
    END

    IF @OwnerId <> @MaNguoiDung
    BEGIN
        RAISERROR(N'Bạn không có quyền xóa danh mục này.', 16, 1);
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM dbo.GiaoDich WHERE MaDanhMuc = @MaDanhMuc)
    BEGIN
        RAISERROR(N'Không thể xóa danh mục vì đang có giao dịch sử dụng danh mục này.', 16, 1);
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM dbo.GiaoDichDinhKy WHERE MaDanhMuc = @MaDanhMuc)
    BEGIN
        RAISERROR(N'Không thể xóa danh mục vì đang có giao dịch định kỳ sử dụng danh mục này.', 16, 1);
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM dbo.ChiTietNganSach WHERE MaDanhMuc = @MaDanhMuc)
    BEGIN
        RAISERROR(N'Không thể xóa danh mục vì đang có ngân sách sử dụng danh mục này.', 16, 1);
        RETURN;
    END

    DELETE FROM dbo.DanhMuc
    WHERE MaDanhMuc = @MaDanhMuc AND MaNguoiDung = @MaNguoiDung;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_DanhMuc_GetById]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- 2. SP: sp_DanhMuc_GetById
CREATE   PROCEDURE [dbo].[sp_DanhMuc_GetById]
    @MaDanhMuc INT,
    @MaNguoiDung INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        d.MaDanhMuc,
        d.MaNguoiDung,
        d.TenDanhMuc,
        d.NhomDanhMuc,
        d.BieuTuong,
        d.TrangThai,
        ISNULL(COUNT(g.MaGiaoDich), 0) AS SoGiaoDich,
        ISNULL(SUM(g.SoTien), 0) AS TongTien
    FROM dbo.DanhMuc d
    LEFT JOIN dbo.GiaoDich g 
        ON d.MaDanhMuc = g.MaDanhMuc 
       AND (g.TrangThai = 1 OR g.TrangThai IS NULL) 
       AND g.MaNguoiDung = @MaNguoiDung
    WHERE d.MaDanhMuc = @MaDanhMuc 
      AND (d.MaNguoiDung = @MaNguoiDung OR d.MaNguoiDung IS NULL)
    GROUP BY 
        d.MaDanhMuc,
        d.MaNguoiDung,
        d.TenDanhMuc,
        d.NhomDanhMuc,
        d.BieuTuong,
        d.TrangThai;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_DanhMuc_GetByUser]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- 1. SP: sp_DanhMuc_GetByUser
CREATE   PROCEDURE [dbo].[sp_DanhMuc_GetByUser]
    @MaNguoiDung INT,
    @NhomDanhMuc VARCHAR(20) = NULL,   -- 'CO_DINH', 'KHAC', hoặc NULL (Tất cả)
    @TrangThai BIT = NULL,             -- 1, 0, hoặc NULL (Tất cả)
    @Keyword NVARCHAR(100) = NULL,     -- Tìm kiếm theo tên
    @SortBy VARCHAR(50) = NULL         -- 'A_Z', 'NHOM', 'NHIEU_DUNG_NHAT', 'SO_TIEN_CAO_NHAT'
AS
BEGIN
    SET NOCOUNT ON;

    IF @NhomDanhMuc = 'ALL' SET @NhomDanhMuc = NULL;

    SELECT 
        d.MaDanhMuc,
        d.MaNguoiDung,
        d.TenDanhMuc,
        d.NhomDanhMuc,
        d.BieuTuong,
        d.TrangThai,
        ISNULL(COUNT(g.MaGiaoDich), 0) AS SoGiaoDich,
        ISNULL(SUM(g.SoTien), 0) AS TongTien
    FROM dbo.DanhMuc d
    LEFT JOIN dbo.GiaoDich g 
        ON d.MaDanhMuc = g.MaDanhMuc 
       AND (g.TrangThai = 1 OR g.TrangThai IS NULL) 
       AND g.MaNguoiDung = @MaNguoiDung
    WHERE (d.MaNguoiDung = @MaNguoiDung OR d.MaNguoiDung IS NULL)
      AND (@NhomDanhMuc IS NULL OR d.NhomDanhMuc = @NhomDanhMuc)
      AND (@TrangThai IS NULL OR d.TrangThai = @TrangThai)
      AND (@Keyword IS NULL OR LTRIM(RTRIM(@Keyword)) = '' OR d.TenDanhMuc LIKE N'%' + LTRIM(RTRIM(@Keyword)) + N'%')
    GROUP BY 
        d.MaDanhMuc,
        d.MaNguoiDung,
        d.TenDanhMuc,
        d.NhomDanhMuc,
        d.BieuTuong,
        d.TrangThai
    ORDER BY
        CASE WHEN @SortBy = 'A_Z' THEN d.TenDanhMuc END ASC,
        CASE WHEN @SortBy = 'NHOM' THEN d.NhomDanhMuc END ASC,
        CASE WHEN @SortBy = 'NHIEU_DUNG_NHAT' THEN COUNT(g.MaGiaoDich) END DESC,
        CASE WHEN @SortBy = 'SO_TIEN_CAO_NHAT' THEN SUM(g.SoTien) END DESC,
        d.NhomDanhMuc ASC,
        d.TenDanhMuc ASC;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_DanhMuc_GetStatistics]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- 7. LẤY THỐNG KÊ TỔNG QUAN DANH MỤC (STAT CARDS)
CREATE   PROCEDURE [dbo].[sp_DanhMuc_GetStatistics]
    @MaNguoiDung INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        COUNT(*) AS TongDanhMuc,
        COUNT(CASE WHEN TrangThai = 1 THEN 1 END) AS DangHoatDong,
        COUNT(CASE WHEN NhomDanhMuc = 'CO_DINH' THEN 1 END) AS DanhMucCoDinh,
        COUNT(CASE WHEN NhomDanhMuc = 'KHAC' THEN 1 END) AS DanhMucKhac
    FROM dbo.DanhMuc
    WHERE (MaNguoiDung = @MaNguoiDung OR MaNguoiDung IS NULL);
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_DanhMuc_Insert]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- 3. SP: sp_DanhMuc_Insert
CREATE   PROCEDURE [dbo].[sp_DanhMuc_Insert]
    @MaNguoiDung INT,
    @TenDanhMuc NVARCHAR(100),
    @NhomDanhMuc VARCHAR(20),
    @BieuTuong VARCHAR(100) = NULL,
    @TrangThai BIT = 1,
    @NewMaDanhMuc INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF @MaNguoiDung IS NULL OR @MaNguoiDung <= 0
    BEGIN
        RAISERROR(N'Mã người dùng không hợp lệ.', 16, 1);
        RETURN;
    END

    IF @TenDanhMuc IS NULL OR LTRIM(RTRIM(@TenDanhMuc)) = ''
    BEGIN
        RAISERROR(N'Tên danh mục không được để trống.', 16, 1);
        RETURN;
    END

    SET @TenDanhMuc = LTRIM(RTRIM(@TenDanhMuc));

    IF LEN(@TenDanhMuc) > 100
    BEGIN
        RAISERROR(N'Tên danh mục không được vượt quá 100 ký tự.', 16, 1);
        RETURN;
    END

    IF @NhomDanhMuc NOT IN ('CO_DINH', 'KHAC')
    BEGIN
        RAISERROR(N'Nhóm danh mục phải là CO_DINH hoặc KHAC.', 16, 1);
        RETURN;
    END

    IF EXISTS (
        SELECT 1 
        FROM dbo.DanhMuc 
        WHERE (MaNguoiDung = @MaNguoiDung OR MaNguoiDung IS NULL)
          AND LOWER(LTRIM(RTRIM(TenDanhMuc))) = LOWER(@TenDanhMuc)
    )
    BEGIN
        RAISERROR(N'Danh mục này đã tồn tại.', 16, 1);
        RETURN;
    END

    INSERT INTO dbo.DanhMuc (
        MaNguoiDung,
        TenDanhMuc,
        NhomDanhMuc,
        BieuTuong,
        TrangThai
    )
    VALUES (
        @MaNguoiDung,
        @TenDanhMuc,
        @NhomDanhMuc,
        @BieuTuong,
        ISNULL(@TrangThai, 1)
    );

    SET @NewMaDanhMuc = SCOPE_IDENTITY();
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_DanhMuc_ToggleStatus]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- 2.2. dbo.sp_DanhMuc_ToggleStatus
CREATE   PROCEDURE [dbo].[sp_DanhMuc_ToggleStatus]
    @MaDanhMuc INT,
    @MaNguoiDung INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @CurrentStatus BIT;
    DECLARE @OwnerId INT;

    SELECT @CurrentStatus = TrangThai, @OwnerId = MaNguoiDung
    FROM dbo.DanhMuc
    WHERE MaDanhMuc = @MaDanhMuc;

    IF @CurrentStatus IS NULL
    BEGIN
        RAISERROR(N'Danh mục không tồn tại.', 16, 1);
        RETURN;
    END

    IF @OwnerId IS NOT NULL AND @OwnerId <> @MaNguoiDung
    BEGIN
        RAISERROR(N'Bạn không có quyền thay đổi trạng thái danh mục này.', 16, 1);
        RETURN;
    END

    UPDATE dbo.DanhMuc
    SET TrangThai = CASE WHEN @CurrentStatus = 1 THEN 0 ELSE 1 END
    WHERE MaDanhMuc = @MaDanhMuc;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_DanhMuc_Update]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- 4. SP: sp_DanhMuc_Update
CREATE   PROCEDURE [dbo].[sp_DanhMuc_Update]
    @MaDanhMuc INT,
    @MaNguoiDung INT,
    @TenDanhMuc NVARCHAR(100),
    @NhomDanhMuc VARCHAR(20),
    @BieuTuong VARCHAR(100) = NULL,
    @TrangThai BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @OwnerId INT;
    SELECT @OwnerId = MaNguoiDung
    FROM dbo.DanhMuc
    WHERE MaDanhMuc = @MaDanhMuc;

    IF @OwnerId IS NULL AND NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaDanhMuc = @MaDanhMuc)
    BEGIN
        RAISERROR(N'Danh mục không tồn tại.', 16, 1);
        RETURN;
    END

    IF @OwnerId IS NULL
    BEGIN
        RAISERROR(N'Không thể chỉnh sửa danh mục mặc định của hệ thống.', 16, 1);
        RETURN;
    END

    IF @OwnerId <> @MaNguoiDung
    BEGIN
        RAISERROR(N'Bạn không có quyền chỉnh sửa danh mục này.', 16, 1);
        RETURN;
    END

    IF @TenDanhMuc IS NULL OR LTRIM(RTRIM(@TenDanhMuc)) = ''
    BEGIN
        RAISERROR(N'Tên danh mục không được để trống.', 16, 1);
        RETURN;
    END

    SET @TenDanhMuc = LTRIM(RTRIM(@TenDanhMuc));

    IF LEN(@TenDanhMuc) > 100
    BEGIN
        RAISERROR(N'Tên danh mục không được vượt quá 100 ký tự.', 16, 1);
        RETURN;
    END

    IF @NhomDanhMuc NOT IN ('CO_DINH', 'KHAC')
    BEGIN
        RAISERROR(N'Nhóm danh mục phải là CO_DINH hoặc KHAC.', 16, 1);
        RETURN;
    END

    IF EXISTS (
        SELECT 1 
        FROM dbo.DanhMuc 
        WHERE (MaNguoiDung = @MaNguoiDung OR MaNguoiDung IS NULL)
          AND LOWER(LTRIM(RTRIM(TenDanhMuc))) = LOWER(@TenDanhMuc)
          AND MaDanhMuc <> @MaDanhMuc
    )
    BEGIN
        RAISERROR(N'Danh mục này đã tồn tại.', 16, 1);
        RETURN;
    END

    SET NOCOUNT OFF;

    UPDATE dbo.DanhMuc
    SET TenDanhMuc = @TenDanhMuc,
        NhomDanhMuc = @NhomDanhMuc,
        BieuTuong = @BieuTuong,
        TrangThai = ISNULL(@TrangThai, 1)
    WHERE MaDanhMuc = @MaDanhMuc AND MaNguoiDung = @MaNguoiDung;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_Dashboard_ChiTieuTheoDanhMuc]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =========================================================================================
-- PHẦN 6: MODULE DASHBOARD - CÁC STORE BỊ LỖI MÃ HÓA
-- =========================================================================================

-- 6.1. dbo.sp_Dashboard_ChiTieuTheoDanhMuc
CREATE   PROCEDURE [dbo].[sp_Dashboard_ChiTieuTheoDanhMuc]
    @MaNguoiDung INT,
    @Thang INT = NULL,
    @Nam INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @Thang IS NULL SET @Thang = MONTH(GETDATE());
    IF @Nam IS NULL SET @Nam = YEAR(GETDATE());

    SELECT 
        ISNULL(d.TenDanhMuc, N'Khác') AS TenDanhMuc,
        ISNULL(d.BieuTuong, '📦') AS BieuTuong,
        SUM(g.SoTien) AS TongTien
    FROM dbo.GiaoDich g
    LEFT JOIN dbo.DanhMuc d ON g.MaDanhMuc = d.MaDanhMuc
    WHERE g.MaNguoiDung = @MaNguoiDung
      AND g.TrangThai = 1
      AND g.LoaiGiaoDich = 'CHI'
      AND MONTH(g.NgayGiaoDich) = @Thang
      AND YEAR(g.NgayGiaoDich) = @Nam
    GROUP BY ISNULL(d.TenDanhMuc, N'Khác'), ISNULL(d.BieuTuong, '📦')
    ORDER BY TongTien DESC;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_Dashboard_ChiTieuTheoNgay]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =====================================================================
-- 5. SP: sp_Dashboard_ChiTieuTheoNgay
-- Má»¥c Ä‘Ã­ch: Láº¥y chi tiÃªu theo tá»«ng ngÃ y trong tuáº§n (T2 -> CN).
--           Äáº£m báº£o cÃ¡c ngÃ y khÃ´ng cÃ³ giao dá»‹ch váº«n tráº£ vá» 0.
-- =====================================================================
CREATE   PROCEDURE [dbo].[sp_Dashboard_ChiTieuTheoNgay]
    @MaNguoiDung INT,
    @NgayBatDau DATE = NULL,
    @NgayKetThuc DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- Náº¿u khÃ´ng truyá»n, máº·c Ä‘á»‹nh láº¥y tuáº§n hiá»‡n táº¡i (Thá»© 2 Ä‘áº¿n Chá»§ nháº­t)
    IF @NgayBatDau IS NULL
    BEGIN
        DECLARE @Today DATE = CAST(GETDATE() AS DATE);
        -- TÃ­nh Thá»© 2 cá»§a tuáº§n hiá»‡n táº¡i
        SET @NgayBatDau = DATEADD(DAY, -((DATEPART(WEEKDAY, @Today) + @@DATEFIRST - 2) % 7), @Today);
    END

    IF @NgayKetThuc IS NULL
    BEGIN
        SET @NgayKetThuc = DATEADD(DAY, 6, @NgayBatDau);
    END

    ;WITH DaySeries AS (
        SELECT 0 AS DayOffset, @NgayBatDau AS Ngay
        UNION ALL
        SELECT DayOffset + 1, DATEADD(DAY, 1, Ngay)
        FROM DaySeries
        WHERE DayOffset + 1 <= DATEDIFF(DAY, @NgayBatDau, @NgayKetThuc)
    )
    SELECT 
        d.Ngay,
        CASE ((DATEPART(WEEKDAY, d.Ngay) + @@DATEFIRST - 1) % 7)
            WHEN 1 THEN 'T2'
            WHEN 2 THEN 'T3'
            WHEN 3 THEN 'T4'
            WHEN 4 THEN 'T5'
            WHEN 5 THEN 'T6'
            WHEN 6 THEN 'T7'
            WHEN 0 THEN 'CN'
        END AS ThuTrongTuan,
        ISNULL(SUM(g.SoTien), 0) AS TongChi
    FROM DaySeries d
    LEFT JOIN dbo.GiaoDich g ON g.MaNguoiDung = @MaNguoiDung
        AND g.LoaiGiaoDich = 'CHI'
        AND g.TrangThai = 1
        AND CAST(g.NgayGiaoDich AS DATE) = d.Ngay
    GROUP BY d.Ngay
    ORDER BY d.Ngay ASC
    OPTION (MAXRECURSION 10);
END
GO
/****** Object:  StoredProcedure [dbo].[sp_Dashboard_DanhSachMucTieu]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =====================================================================
-- 7. SP: sp_Dashboard_DanhSachMucTieu
-- Má»¥c Ä‘Ã­ch: Láº¥y danh sÃ¡ch cÃ¡c má»¥c tiÃªu tiáº¿t kiá»‡m Ä‘ang thá»±c hiá»‡n (card Má»¥c tiÃªu)
-- =====================================================================
CREATE   PROCEDURE [dbo].[sp_Dashboard_DanhSachMucTieu]
    @MaNguoiDung INT,
    @SoLuong INT = 3
AS
BEGIN
    SET NOCOUNT ON;

    IF @SoLuong IS NULL OR @SoLuong <= 0 SET @SoLuong = 3;

    SELECT TOP (@SoLuong)
        m.MaMucTieu,
        m.TenMucTieu,
        m.SoTienMucTieu,
        m.SoTienHienTai,
        m.HanHoanThanh,
        m.TrangThai
    FROM dbo.MucTieuTaiChinh m
    WHERE m.MaNguoiDung = @MaNguoiDung
    ORDER BY 
        CASE WHEN m.TrangThai = 'DANG_THUC_HIEN' THEN 0 ELSE 1 END,
        m.HanHoanThanh ASC,
        m.MaMucTieu DESC;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_Dashboard_DinhKySapDenHan]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER OFF
GO
CREATE   PROCEDURE [dbo].[sp_Dashboard_DinhKySapDenHan] @MaNguoiDung INT, @SoLuong INT = 4 AS BEGIN SET NOCOUNT ON; IF @SoLuong IS NULL OR @SoLuong <= 0 SET @SoLuong = 4; SELECT TOP (@SoLuong) g.MaDinhKy, g.TenGiaoDich, g.SoTien, g.NgayTiepTheo, DATEDIFF(DAY, CAST(GETDATE() AS DATE), g.NgayTiepTheo) AS SoNgayConLai, ISNULL(d.BieuTuong, CASE WHEN g.Loai = 'CHUYEN_TIEN' THEN '🔁' WHEN g.Loai = 'THU' THEN '💰' ELSE '📅' END) AS BieuTuong, ISNULL(d.TenDanhMuc, CASE WHEN g.Loai = 'CHUYEN_TIEN' THEN N'Chuyển tiền' ELSE N'Định kỳ' END) AS TenDanhMuc FROM dbo.GiaoDichDinhKy g LEFT JOIN dbo.DanhMuc d ON g.MaDanhMuc = d.MaDanhMuc WHERE g.MaNguoiDung = @MaNguoiDung AND g.TrangThai = 1 AND g.TrangThaiText = 'HOAT_DONG' ORDER BY g.NgayTiepTheo ASC, g.MaDinhKy ASC; END
GO
/****** Object:  StoredProcedure [dbo].[sp_Dashboard_GiaoDichGanDay]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- 6.2. dbo.sp_Dashboard_GiaoDichGanDay
CREATE   PROCEDURE [dbo].[sp_Dashboard_GiaoDichGanDay]
    @MaNguoiDung INT,
    @SoLuong INT = 5
AS
BEGIN
    SET NOCOUNT ON;

    IF @SoLuong IS NULL OR @SoLuong <= 0 SET @SoLuong = 5;

    SELECT TOP (@SoLuong)
        g.MaGiaoDich,
        ISNULL(g.NoiDung, d.TenDanhMuc) AS NoiDung,
        g.SoTien,
        g.LoaiGiaoDich,
        g.NgayGiaoDich,
        ISNULL(d.TenDanhMuc, N'Khác') AS TenDanhMuc,
        ISNULL(d.BieuTuong, '💵') AS BieuTuong,
        ISNULL(t.TenTaiKhoan, N'Tài khoản') AS TenTaiKhoan,
        g.Nguon
    FROM dbo.GiaoDich g
    LEFT JOIN dbo.DanhMuc d ON g.MaDanhMuc = d.MaDanhMuc
    LEFT JOIN dbo.TaiKhoanTaiChinh t ON g.MaTaiKhoan = t.MaTaiKhoan
    WHERE g.MaNguoiDung = @MaNguoiDung
      AND g.TrangThai = 1
    ORDER BY g.NgayGiaoDich DESC, g.MaGiaoDich DESC;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_Dashboard_MucTieuTieuBieu]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

        CREATE   PROCEDURE [dbo].[sp_Dashboard_MucTieuTieuBieu]
            @MaNguoiDung INT
        AS
        BEGIN
            SET NOCOUNT ON;

            SELECT TOP 1
                m.MaMucTieu,
                m.TenMucTieu,
                m.SoTienMucTieu,
                m.SoTienHienTai,
                m.HanHoanThanh,
                m.TrangThai
            FROM dbo.MucTieuTaiChinh m
            WHERE m.MaNguoiDung = @MaNguoiDung
              AND m.TrangThai <> 'DA_HOAN_THANH'
            ORDER BY m.HanHoanThanh ASC, m.MaMucTieu DESC;
        END
    
GO
/****** Object:  StoredProcedure [dbo].[sp_Dashboard_NganSachHienTai]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =====================================================================
-- 8. SP: sp_Dashboard_NganSachHienTai
-- Má»¥c Ä‘Ã­ch: Láº¥y danh sÃ¡ch ngÃ¢n sÃ¡ch thÃ¡ng nÃ y kÃ¨m sá»‘ tiá»n Ä‘Ã£ chi thá»±c táº¿ theo danh má»¥c
-- =====================================================================
CREATE   PROCEDURE [dbo].[sp_Dashboard_NganSachHienTai]
    @MaNguoiDung INT,
    @Thang INT = NULL,
    @Nam INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @Thang IS NULL SET @Thang = MONTH(GETDATE());
    IF @Nam IS NULL SET @Nam = YEAR(GETDATE());

    SELECT 
        c.MaChiTiet,
        d.TenDanhMuc,
        ISNULL(d.BieuTuong, 'ðŸŽ¯') AS BieuTuong,
        c.HanMuc,
        ISNULL(chi.DaChi, 0) AS DaChi
    FROM dbo.NganSach n
    JOIN dbo.ChiTietNganSach c ON n.MaNganSach = c.MaNganSach
    JOIN dbo.DanhMuc d ON c.MaDanhMuc = d.MaDanhMuc
    OUTER APPLY (
        SELECT SUM(g.SoTien) AS DaChi
        FROM dbo.GiaoDich g
        WHERE g.MaNguoiDung = @MaNguoiDung
          AND g.MaDanhMuc = c.MaDanhMuc
          AND g.LoaiGiaoDich = 'CHI'
          AND g.TrangThai = 1
          AND MONTH(g.NgayGiaoDich) = @Thang
          AND YEAR(g.NgayGiaoDich) = @Nam
    ) chi
    WHERE n.MaNguoiDung = @MaNguoiDung
      AND n.TrangThai = 1
      AND (
          (MONTH(n.NgayBatDau) <= @Thang AND MONTH(n.NgayKetThuc) >= @Thang AND YEAR(n.NgayBatDau) <= @Nam AND YEAR(n.NgayKetThuc) >= @Nam)
          OR (n.NgayBatDau <= DATEFROMPARTS(@Nam, @Thang, 28) AND n.NgayKetThuc >= DATEFROMPARTS(@Nam, @Thang, 1))
      )
    ORDER BY (ISNULL(chi.DaChi, 0) / NULLIF(c.HanMuc, 0)) DESC;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_Dashboard_ThongKeTongQuan]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =====================================================================
-- 1. SP: sp_Dashboard_ThongKeTongQuan
-- Má»¥c Ä‘Ã­ch: Láº¥y 4 chá»‰ sá»‘ KPI chÃ­nh (Tá»•ng sá»‘ dÆ°, Thu nháº­p thÃ¡ng, Chi tiÃªu thÃ¡ng, Tiáº¿t kiá»‡m thÃ¡ng)
--           kÃ¨m sá»‘ liá»‡u ká»³ trÆ°á»›c Ä‘á»ƒ tÃ­nh % thay Ä‘á»•i.
-- =====================================================================
CREATE   PROCEDURE [dbo].[sp_Dashboard_ThongKeTongQuan]
    @MaNguoiDung INT,
    @Thang INT = NULL,
    @Nam INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @Thang IS NULL SET @Thang = MONTH(GETDATE());
    IF @Nam IS NULL SET @Nam = YEAR(GETDATE());

    DECLARE @ThangTruoc INT, @NamTruoc INT;
    IF @Thang = 1
    BEGIN
        SET @ThangTruoc = 12;
        SET @NamTruoc = @Nam - 1;
    END
    ELSE
    BEGIN
        SET @ThangTruoc = @Thang - 1;
        SET @NamTruoc = @Nam;
    END

    -- 1. Tá»•ng sá»‘ dÆ° hiá»‡n táº¡i cá»§a táº¥t cáº£ tÃ i khoáº£n Ä‘ang hoáº¡t Ä‘á»™ng
    DECLARE @TongSoDu DECIMAL(18, 2);
    SELECT @TongSoDu = ISNULL(SUM(SoDu), 0)
    FROM dbo.TaiKhoanTaiChinh
    WHERE MaNguoiDung = @MaNguoiDung AND TrangThai = 1;

    -- 2. Thu nháº­p thÃ¡ng hiá»‡n táº¡i
    DECLARE @TongThu DECIMAL(18, 2);
    SELECT @TongThu = ISNULL(SUM(SoTien), 0)
    FROM dbo.GiaoDich
    WHERE MaNguoiDung = @MaNguoiDung
      AND LoaiGiaoDich = 'THU'
      AND TrangThai = 1
      AND MONTH(NgayGiaoDich) = @Thang
      AND YEAR(NgayGiaoDich) = @Nam;

    -- 3. Chi tiÃªu thÃ¡ng hiá»‡n táº¡i
    DECLARE @TongChi DECIMAL(18, 2);
    SELECT @TongChi = ISNULL(SUM(SoTien), 0)
    FROM dbo.GiaoDich
    WHERE MaNguoiDung = @MaNguoiDung
      AND LoaiGiaoDich = 'CHI'
      AND TrangThai = 1
      AND MONTH(NgayGiaoDich) = @Thang
      AND YEAR(NgayGiaoDich) = @Nam;

    -- 4. Tiáº¿t kiá»‡m thÃ¡ng hiá»‡n táº¡i
    DECLARE @TietKiem DECIMAL(18, 2);
    SET @TietKiem = @TongThu - @TongChi;

    -- 5. Thu nháº­p thÃ¡ng trÆ°á»›c
    DECLARE @TongThuKyTruoc DECIMAL(18, 2);
    SELECT @TongThuKyTruoc = ISNULL(SUM(SoTien), 0)
    FROM dbo.GiaoDich
    WHERE MaNguoiDung = @MaNguoiDung
      AND LoaiGiaoDich = 'THU'
      AND TrangThai = 1
      AND MONTH(NgayGiaoDich) = @ThangTruoc
      AND YEAR(NgayGiaoDich) = @NamTruoc;

    -- 6. Chi tiÃªu thÃ¡ng trÆ°á»›c
    DECLARE @TongChiKyTruoc DECIMAL(18, 2);
    SELECT @TongChiKyTruoc = ISNULL(SUM(SoTien), 0)
    FROM dbo.GiaoDich
    WHERE MaNguoiDung = @MaNguoiDung
      AND LoaiGiaoDich = 'CHI'
      AND TrangThai = 1
      AND MONTH(NgayGiaoDich) = @ThangTruoc
      AND YEAR(NgayGiaoDich) = @NamTruoc;

    -- 7. Tiáº¿t kiá»‡m thÃ¡ng trÆ°á»›c
    DECLARE @TietKiemKyTruoc DECIMAL(18, 2);
    SET @TietKiemKyTruoc = @TongThuKyTruoc - @TongChiKyTruoc;

    -- 8. Tá»•ng sá»‘ dÆ° Æ°á»›c tÃ­nh ká»³ trÆ°á»›c (Sá»‘ dÆ° hiá»‡n táº¡i trá»« Ä‘i chÃªnh lá»‡ch thu chi thÃ¡ng nÃ y)
    DECLARE @TongSoDuKyTruoc DECIMAL(18, 2);
    SET @TongSoDuKyTruoc = @TongSoDu - (@TongThu - @TongChi);

    SELECT 
        @TongSoDu AS TongSoDu,
        @TongSoDuKyTruoc AS TongSoDuKyTruoc,
        @TongThu AS TongThu,
        @TongThuKyTruoc AS TongThuKyTruoc,
        @TongChi AS TongChi,
        @TongChiKyTruoc AS TongChiKyTruoc,
        @TietKiem AS TietKiem,
        @TietKiemKyTruoc AS TietKiemKyTruoc;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_Dashboard_ThuChiTheoThang]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =====================================================================
-- 2. SP: sp_Dashboard_ThuChiTheoThang
-- Má»¥c Ä‘Ã­ch: Láº¥y dá»¯ liá»‡u biá»ƒu Ä‘á»“ Thu nháº­p & Chi tiÃªu cho N thÃ¡ng gáº§n nháº¥t (3T, 6T, 12T)
--           Äáº£m báº£o thÃ¡ng khÃ´ng cÃ³ giao dá»‹ch váº«n tráº£ vá» 0.
-- =====================================================================
CREATE   PROCEDURE [dbo].[sp_Dashboard_ThuChiTheoThang]
    @MaNguoiDung INT,
    @SoThang INT = 6
AS
BEGIN
    SET NOCOUNT ON;

    IF @SoThang IS NULL OR @SoThang <= 0 SET @SoThang = 6;
    IF @SoThang > 24 SET @SoThang = 24;

    ;WITH MonthSeries AS (
        SELECT 
            0 AS Offset,
            DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1) AS ThangDau
        UNION ALL
        SELECT 
            Offset + 1,
            DATEADD(month, -1, ThangDau)
        FROM MonthSeries
        WHERE Offset + 1 < @SoThang
    )
    SELECT 
        YEAR(m.ThangDau) AS Nam,
        MONTH(m.ThangDau) AS Thang,
        N'T' + CAST(MONTH(m.ThangDau) AS NVARCHAR(2)) AS NhanThang,
        ISNULL(SUM(CASE WHEN g.LoaiGiaoDich = 'THU' THEN g.SoTien ELSE 0 END), 0) AS TongThu,
        ISNULL(SUM(CASE WHEN g.LoaiGiaoDich = 'CHI' THEN g.SoTien ELSE 0 END), 0) AS TongChi
    FROM MonthSeries m
    LEFT JOIN dbo.GiaoDich g ON g.MaNguoiDung = @MaNguoiDung
        AND g.TrangThai = 1
        AND YEAR(g.NgayGiaoDich) = YEAR(m.ThangDau)
        AND MONTH(g.NgayGiaoDich) = MONTH(m.ThangDau)
    GROUP BY YEAR(m.ThangDau), MONTH(m.ThangDau)
    ORDER BY YEAR(m.ThangDau) ASC, MONTH(m.ThangDau) ASC
    OPTION (MAXRECURSION 100);
END
GO
/****** Object:  StoredProcedure [dbo].[sp_DinhKy_CapNhatTrangThai]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =========================================================================
-- 7. STORED PROCEDURE: sp_DinhKy_CapNhatTrangThai
-- Tạm dừng, tiếp tục hoặc kết thúc lịch định kỳ
-- =========================================================================
CREATE   PROCEDURE [dbo].[sp_DinhKy_CapNhatTrangThai]
    @MaNguoiDung INT,
    @MaDinhKy INT,
    @TrangThaiText VARCHAR(20) -- 'HOAT_DONG', 'TAM_DUNG', 'DA_KET_THUC'
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.GiaoDichDinhKy WHERE MaDinhKy = @MaDinhKy AND MaNguoiDung = @MaNguoiDung)
    BEGIN
        THROW 50130, N'Lịch định kỳ không tồn tại hoặc không thuộc người dùng.', 1;
        RETURN;
    END

    IF @TrangThaiText NOT IN ('HOAT_DONG', 'TAM_DUNG', 'DA_KET_THUC')
    BEGIN
        THROW 50131, N'Trạng thái không hợp lệ.', 1;
        RETURN;
    END

    DECLARE @BitTrangThai BIT = CASE WHEN @TrangThaiText = 'HOAT_DONG' THEN 1 ELSE 0 END;

    -- Nếu kích hoạt lại (HOAT_DONG) mà NgayTiepTheo đã qua trong quá khứ,
    -- cập nhật NgayTiepTheo lên ngày hiện tại để tránh chạy bù dồn toa ngoài ý muốn.
    IF @TrangThaiText = 'HOAT_DONG'
    BEGIN
        UPDATE dbo.GiaoDichDinhKy
        SET TrangThaiText = 'HOAT_DONG',
            TrangThai = 1,
            NgayTiepTheo = CASE 
                WHEN NgayTiepTheo < CAST(GETDATE() AS DATE) THEN CAST(GETDATE() AS DATE)
                ELSE NgayTiepTheo
            END
        WHERE MaDinhKy = @MaDinhKy AND MaNguoiDung = @MaNguoiDung;
    END
    ELSE
    BEGIN
        UPDATE dbo.GiaoDichDinhKy
        SET TrangThaiText = @TrangThaiText,
            TrangThai = @BitTrangThai
        WHERE MaDinhKy = @MaDinhKy AND MaNguoiDung = @MaNguoiDung;
    END

    SELECT 1 AS KetQua;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_DinhKy_Delete]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =========================================================================
-- 8. STORED PROCEDURE: sp_DinhKy_Delete
-- Xóa lịch định kỳ (bảo vệ lịch sử tài chính đã phát sinh)
-- =========================================================================
CREATE   PROCEDURE [dbo].[sp_DinhKy_Delete]
    @MaNguoiDung INT,
    @MaDinhKy INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.GiaoDichDinhKy WHERE MaDinhKy = @MaDinhKy AND MaNguoiDung = @MaNguoiDung)
    BEGIN
        THROW 50140, N'Lịch định kỳ không tồn tại hoặc đã bị xóa.', 1;
        RETURN;
    END

    -- Xóa bản ghi lịch định kỳ. Bảng LichSuThucHienDinhKy sẽ cascade delete.
    -- Các bản ghi GiaoDich và ChuyenTien đã phát sinh trước đây KHÔNG BỊ XÓA (đảm bảo tính toàn vẹn tài chính).
    DELETE FROM dbo.GiaoDichDinhKy
    WHERE MaDinhKy = @MaDinhKy AND MaNguoiDung = @MaNguoiDung;

    SELECT 1 AS KetQua;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_DinhKy_GetById]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =========================================================================
-- 3. STORED PROCEDURE: sp_DinhKy_GetById
-- Lấy chi tiết một lịch định kỳ theo ID và bảo mật quyền sở hữu người dùng
-- =========================================================================
CREATE   PROCEDURE [dbo].[sp_DinhKy_GetById]
    @MaNguoiDung INT,
    @MaDinhKy INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        g.MaDinhKy,
        g.MaNguoiDung,
        g.MaTaiKhoan AS TaiKhoanNguon,
        ISNULL(tNguon.TenTaiKhoan, N'Tài khoản nguồn') AS TenTaiKhoanNguon,
        ISNULL(tNguon.LoaiTaiKhoan, N'TIEN_MAT') AS LoaiTaiKhoanNguon,
        tNguon.SoDu AS SoDuNguon,
        g.TaiKhoanDich,
        ISNULL(tDich.TenTaiKhoan, N'') AS TenTaiKhoanDich,
        ISNULL(tDich.LoaiTaiKhoan, N'') AS LoaiTaiKhoanDich,
        g.MaDanhMuc,
        ISNULL(d.TenDanhMuc, CASE WHEN g.Loai = 'CHUYEN_TIEN' THEN N'Chuyển tiền nội bộ' ELSE N'Chung' END) AS TenDanhMuc,
        ISNULL(d.BieuTuong, CASE 
            WHEN g.Loai = 'CHUYEN_TIEN' THEN '🔁'
            WHEN g.Loai = 'THU' THEN '💰'
            ELSE '💸' END) AS BieuTuongDanhMuc,
        g.TenGiaoDich,
        g.SoTien,
        g.Loai,
        g.TanSuat,
        g.NgayBatDau,
        g.NgayTiepTheo,
        g.NgayKetThuc,
        g.SoLanDaThucHien,
        g.TongSoLanLap,
        ISNULL(g.GhiChu, '') AS GhiChu,
        g.TrangThaiText,
        g.TrangThai,
        DATEDIFF(DAY, CAST(GETDATE() AS DATE), g.NgayTiepTheo) AS SoNgayConLai,
        (SELECT COUNT(1) FROM dbo.LichSuThucHienDinhKy ls 
         WHERE ls.MaDinhKy = g.MaDinhKy AND ls.TrangThai = 'THAT_BAI') AS SoLanThatBai
    FROM dbo.GiaoDichDinhKy g
    LEFT JOIN dbo.TaiKhoanTaiChinh tNguon ON g.MaTaiKhoan = tNguon.MaTaiKhoan
    LEFT JOIN dbo.TaiKhoanTaiChinh tDich ON g.TaiKhoanDich = tDich.MaTaiKhoan
    LEFT JOIN dbo.DanhMuc d ON g.MaDanhMuc = d.MaDanhMuc
    WHERE g.MaDinhKy = @MaDinhKy AND g.MaNguoiDung = @MaNguoiDung;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_DinhKy_GetByUser]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =========================================================================
-- 2. STORED PROCEDURE: sp_DinhKy_GetByUser
-- Lấy danh sách lịch định kỳ của người dùng có hỗ trợ tìm kiếm và lọc
-- =========================================================================
CREATE   PROCEDURE [dbo].[sp_DinhKy_GetByUser]
    @MaNguoiDung INT,
    @Keyword NVARCHAR(100) = NULL,
    @Loai VARCHAR(20) = NULL,             -- 'THU', 'CHI', 'CHUYEN_TIEN', hoặc 'ALL'/NULL
    @TrangThaiText VARCHAR(20) = NULL,     -- 'HOAT_DONG', 'TAM_DUNG', 'DA_KET_THUC', hoặc 'ALL'/NULL
    @TanSuat VARCHAR(30) = NULL            -- 'HANG_NGAY', 'HANG_TUAN', 'HANG_THANG', 'HANG_NAM', hoặc 'ALL'/NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @Loai = 'ALL' OR @Loai = '' SET @Loai = NULL;
    IF @TrangThaiText = 'ALL' OR @TrangThaiText = '' SET @TrangThaiText = NULL;
    IF @TanSuat = 'ALL' OR @TanSuat = '' SET @TanSuat = NULL;
    IF @Keyword IS NOT NULL SET @Keyword = RTRIM(LTRIM(@Keyword));
    IF @Keyword = '' SET @Keyword = NULL;

    SELECT 
        g.MaDinhKy,
        g.MaNguoiDung,
        g.MaTaiKhoan AS TaiKhoanNguon,
        ISNULL(tNguon.TenTaiKhoan, N'Tài khoản nguồn') AS TenTaiKhoanNguon,
        ISNULL(tNguon.LoaiTaiKhoan, N'TIEN_MAT') AS LoaiTaiKhoanNguon,
        tNguon.SoDu AS SoDuNguon,
        g.TaiKhoanDich,
        ISNULL(tDich.TenTaiKhoan, N'') AS TenTaiKhoanDich,
        ISNULL(tDich.LoaiTaiKhoan, N'') AS LoaiTaiKhoanDich,
        g.MaDanhMuc,
        ISNULL(d.TenDanhMuc, CASE WHEN g.Loai = 'CHUYEN_TIEN' THEN N'Chuyển tiền nội bộ' ELSE N'Chung' END) AS TenDanhMuc,
        ISNULL(d.BieuTuong, CASE 
            WHEN g.Loai = 'CHUYEN_TIEN' THEN '🔁'
            WHEN g.Loai = 'THU' THEN '💰'
            ELSE '💸' END) AS BieuTuongDanhMuc,
        g.TenGiaoDich,
        g.SoTien,
        g.Loai,
        g.TanSuat,
        g.NgayBatDau,
        g.NgayTiepTheo,
        g.NgayKetThuc,
        g.SoLanDaThucHien,
        g.TongSoLanLap,
        ISNULL(g.GhiChu, '') AS GhiChu,
        g.TrangThaiText,
        g.TrangThai,
        DATEDIFF(DAY, CAST(GETDATE() AS DATE), g.NgayTiepTheo) AS SoNgayConLai,
        (SELECT COUNT(1) FROM dbo.LichSuThucHienDinhKy ls 
         WHERE ls.MaDinhKy = g.MaDinhKy AND ls.TrangThai = 'THAT_BAI') AS SoLanThatBai
    FROM dbo.GiaoDichDinhKy g
    LEFT JOIN dbo.TaiKhoanTaiChinh tNguon ON g.MaTaiKhoan = tNguon.MaTaiKhoan
    LEFT JOIN dbo.TaiKhoanTaiChinh tDich ON g.TaiKhoanDich = tDich.MaTaiKhoan
    LEFT JOIN dbo.DanhMuc d ON g.MaDanhMuc = d.MaDanhMuc
    WHERE g.MaNguoiDung = @MaNguoiDung
      AND (@Loai IS NULL OR g.Loai = @Loai)
      AND (@TrangThaiText IS NULL OR g.TrangThaiText = @TrangThaiText)
      AND (@TanSuat IS NULL OR g.TanSuat = @TanSuat)
      AND (@Keyword IS NULL OR (
            g.TenGiaoDich LIKE N'%' + @Keyword + N'%' OR
            ISNULL(g.GhiChu, '') LIKE N'%' + @Keyword + N'%' OR
            tNguon.TenTaiKhoan LIKE N'%' + @Keyword + N'%' OR
            ISNULL(tDich.TenTaiKhoan, '') LIKE N'%' + @Keyword + N'%' OR
            ISNULL(d.TenDanhMuc, '') LIKE N'%' + @Keyword + N'%'
          ))
    ORDER BY 
        CASE g.TrangThaiText 
            WHEN 'HOAT_DONG' THEN 1 
            WHEN 'TAM_DUNG' THEN 2 
            ELSE 3 
        END ASC,
        g.NgayTiepTheo ASC,
        g.MaDinhKy DESC;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_DinhKy_GetDanhSachDenHan]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =========================================================================
-- 10. STORED PROCEDURE: sp_DinhKy_GetDanhSachDenHan
-- Lấy danh sách các lịch định kỳ đã đến hạn cần thực thi
-- =========================================================================
CREATE   PROCEDURE [dbo].[sp_DinhKy_GetDanhSachDenHan]
    @MaNguoiDung INT = NULL -- NULL = lấy tất cả người dùng (cho background service)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        g.MaDinhKy,
        g.MaNguoiDung,
        g.MaTaiKhoan AS TaiKhoanNguon,
        g.TaiKhoanDich,
        g.MaDanhMuc,
        g.TenGiaoDich,
        g.SoTien,
        g.Loai,
        g.TanSuat,
        g.NgayBatDau,
        g.NgayTiepTheo,
        g.NgayKetThuc,
        g.SoLanDaThucHien,
        g.TongSoLanLap,
        ISNULL(g.GhiChu, '') AS GhiChu,
        g.TrangThaiText
    FROM dbo.GiaoDichDinhKy g
    WHERE (@MaNguoiDung IS NULL OR g.MaNguoiDung = @MaNguoiDung)
      AND g.TrangThaiText = 'HOAT_DONG'
      AND g.NgayTiepTheo <= CAST(GETDATE() AS DATE)
    ORDER BY g.NgayTiepTheo ASC, g.MaDinhKy ASC;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_DinhKy_GetLichSuThucHien]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =========================================================================
-- 9. STORED PROCEDURE: sp_DinhKy_GetLichSuThucHien
-- Lấy lịch sử các lần chạy của lịch định kỳ
-- =========================================================================
CREATE   PROCEDURE [dbo].[sp_DinhKy_GetLichSuThucHien]
    @MaNguoiDung INT,
    @MaDinhKy INT,
    @Top INT = 50
AS
BEGIN
    SET NOCOUNT ON;

    IF @Top IS NULL OR @Top <= 0 SET @Top = 50;

    SELECT TOP (@Top)
        ls.MaLichSu,
        ls.MaDinhKy,
        ls.MaGiaoDich,
        ls.MaChuyenTien,
        ls.NgayThucHien,
        ls.KyThucHien,
        ls.SoTien,
        ls.TrangThai,
        ls.GhiChuLoi
    FROM dbo.LichSuThucHienDinhKy ls
    INNER JOIN dbo.GiaoDichDinhKy g ON ls.MaDinhKy = g.MaDinhKy
    WHERE ls.MaDinhKy = @MaDinhKy AND g.MaNguoiDung = @MaNguoiDung
    ORDER BY ls.NgayThucHien DESC, ls.MaLichSu DESC;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_DinhKy_GetThongKe]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =========================================================================
-- 4. STORED PROCEDURE: sp_DinhKy_GetThongKe
-- Lấy số liệu tổng hợp định kỳ theo tháng (quy đổi tương đương 1 tháng)
-- =========================================================================
CREATE   PROCEDURE [dbo].[sp_DinhKy_GetThongKe]
    @MaNguoiDung INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @TongChiThang DECIMAL(18,2) = 0;
    DECLARE @TongThuThang DECIMAL(18,2) = 0;
    DECLARE @SoLichHoatDong INT = 0;
    DECLARE @SoLichSapDenHan INT = 0;
    DECLARE @SoLichTamDung INT = 0;
    DECLARE @SoLichDaKetThuc INT = 0;

    -- Tính chi phí quy đổi theo tháng cho các lịch đang hoạt động
    SELECT @TongChiThang = ISNULL(SUM(
        CASE g.TanSuat
            WHEN 'HANG_NGAY' THEN g.SoTien * 30.0
            WHEN 'HANG_TUAN' THEN g.SoTien * 4.33
            WHEN 'HANG_THANG' THEN g.SoTien
            WHEN 'HANG_NAM' THEN g.SoTien / 12.0
            ELSE g.SoTien
        END
    ), 0)
    FROM dbo.GiaoDichDinhKy g
    WHERE g.MaNguoiDung = @MaNguoiDung 
      AND g.Loai = 'CHI' 
      AND g.TrangThaiText = 'HOAT_DONG';

    -- Tính thu nhập quy đổi theo tháng cho các lịch đang hoạt động
    SELECT @TongThuThang = ISNULL(SUM(
        CASE g.TanSuat
            WHEN 'HANG_NGAY' THEN g.SoTien * 30.0
            WHEN 'HANG_TUAN' THEN g.SoTien * 4.33
            WHEN 'HANG_THANG' THEN g.SoTien
            WHEN 'HANG_NAM' THEN g.SoTien / 12.0
            ELSE g.SoTien
        END
    ), 0)
    FROM dbo.GiaoDichDinhKy g
    WHERE g.MaNguoiDung = @MaNguoiDung 
      AND g.Loai = 'THU' 
      AND g.TrangThaiText = 'HOAT_DONG';

    -- Đếm số lịch theo từng nhóm trạng thái
    SELECT 
        @SoLichHoatDong = COUNT(CASE WHEN TrangThaiText = 'HOAT_DONG' THEN 1 END),
        @SoLichTamDung = COUNT(CASE WHEN TrangThaiText = 'TAM_DUNG' THEN 1 END),
        @SoLichDaKetThuc = COUNT(CASE WHEN TrangThaiText = 'DA_KET_THUC' THEN 1 END),
        @SoLichSapDenHan = COUNT(CASE WHEN TrangThaiText = 'HOAT_DONG' AND NgayTiepTheo <= DATEADD(DAY, 7, CAST(GETDATE() AS DATE)) THEN 1 END)
    FROM dbo.GiaoDichDinhKy
    WHERE MaNguoiDung = @MaNguoiDung;

    SELECT 
        @TongChiThang AS TongChiThang,
        @TongThuThang AS TongThuThang,
        @SoLichHoatDong AS SoLichHoatDong,
        @SoLichSapDenHan AS SoLichSapDenHan,
        @SoLichTamDung AS SoLichTamDung,
        @SoLichDaKetThuc AS SoLichDaKetThuc;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_DinhKy_Insert]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =========================================================================
-- 5. STORED PROCEDURE: sp_DinhKy_Insert
-- Thêm mới lịch định kỳ
-- =========================================================================
CREATE   PROCEDURE [dbo].[sp_DinhKy_Insert]
    @MaNguoiDung INT,
    @TenGiaoDich NVARCHAR(100),
    @Loai VARCHAR(20),
    @SoTien DECIMAL(18, 2),
    @MaTaiKhoan INT,
    @TaiKhoanDich INT = NULL,
    @MaDanhMuc INT = NULL,
    @TanSuat VARCHAR(30),
    @NgayBatDau DATE,
    @NgayTiepTheo DATE = NULL,
    @NgayKetThuc DATE = NULL,
    @TongSoLanLap INT = NULL,
    @GhiChu NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- 1. Validation
    IF @MaNguoiDung IS NULL OR NOT EXISTS (SELECT 1 FROM dbo.NguoiDung WHERE MaNguoiDung = @MaNguoiDung)
    BEGIN
        THROW 50101, N'Người dùng không tồn tại hoặc không hợp lệ.', 1;
        RETURN;
    END

    IF @TenGiaoDich IS NULL OR LTRIM(RTRIM(@TenGiaoDich)) = ''
    BEGIN
        THROW 50102, N'Tên lịch định kỳ không được để trống.', 1;
        RETURN;
    END

    IF @SoTien IS NULL OR @SoTien <= 0
    BEGIN
        THROW 50103, N'Số tiền định kỳ phải lớn hơn 0.', 1;
        RETURN;
    END

    IF @Loai NOT IN ('THU', 'CHI', 'CHUYEN_TIEN')
    BEGIN
        THROW 50104, N'Loại giao dịch không hợp lệ (THU, CHI, hoặc CHUYEN_TIEN).', 1;
        RETURN;
    END

    IF @TanSuat NOT IN ('HANG_NGAY', 'HANG_TUAN', 'HANG_THANG', 'HANG_NAM')
    BEGIN
        THROW 50105, N'Tần suất lặp lại không hợp lệ.', 1;
        RETURN;
    END

    -- Kiểm tra tài khoản nguồn
    IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung AND TrangThai = 1)
    BEGIN
        THROW 50106, N'Tài khoản thanh toán không tồn tại hoặc không thuộc người dùng.', 1;
        RETURN;
    END

    -- Nếu là chuyển tiền, kiểm tra tài khoản đích
    IF @Loai = 'CHUYEN_TIEN'
    BEGIN
        IF @TaiKhoanDich IS NULL OR @TaiKhoanDich <= 0
        BEGIN
            THROW 50107, N'Vui lòng chọn tài khoản nhận tiền.', 1;
            RETURN;
        END

        IF @TaiKhoanDich = @MaTaiKhoan
        BEGIN
            THROW 50108, N'Tài khoản nguồn và tài khoản nhận không được trùng nhau.', 1;
            RETURN;
        END

        IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan = @TaiKhoanDich AND MaNguoiDung = @MaNguoiDung AND TrangThai = 1)
        BEGIN
            THROW 50109, N'Tài khoản nhận tiền không hợp lệ hoặc đã bị khóa.', 1;
            RETURN;
        END
    END
    ELSE
    BEGIN
        -- Nếu là Thu/Chi, kiểm tra danh mục
        IF @MaDanhMuc IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaDanhMuc = @MaDanhMuc AND (MaNguoiDung = @MaNguoiDung OR MaNguoiDung IS NULL))
        BEGIN
            THROW 50110, N'Danh mục được chọn không hợp lệ.', 1;
            RETURN;
        END
    END

    -- Kiểm tra ngày
    IF @NgayBatDau IS NULL SET @NgayBatDau = CAST(GETDATE() AS DATE);
    IF @NgayTiepTheo IS NULL SET @NgayTiepTheo = @NgayBatDau;

    IF @NgayKetThuc IS NOT NULL AND @NgayKetThuc < @NgayBatDau
    BEGIN
        THROW 50111, N'Ngày kết thúc không được sớm hơn ngày bắt đầu.', 1;
        RETURN;
    END

    -- Insert
    INSERT INTO dbo.GiaoDichDinhKy
    (
        MaNguoiDung,
        MaTaiKhoan,
        TaiKhoanDich,
        MaDanhMuc,
        TenGiaoDich,
        SoTien,
        Loai,
        TanSuat,
        NgayBatDau,
        NgayTiepTheo,
        NgayKetThuc,
        TongSoLanLap,
        SoLanDaThucHien,
        GhiChu,
        TrangThaiText,
        TrangThai
    )
    VALUES
    (
        @MaNguoiDung,
        @MaTaiKhoan,
        CASE WHEN @Loai = 'CHUYEN_TIEN' THEN @TaiKhoanDich ELSE NULL END,
        CASE WHEN @Loai = 'CHUYEN_TIEN' THEN NULL ELSE @MaDanhMuc END,
        LTRIM(RTRIM(@TenGiaoDich)),
        @SoTien,
        @Loai,
        @TanSuat,
        @NgayBatDau,
        @NgayTiepTheo,
        @NgayKetThuc,
        @TongSoLanLap,
        0,
        @GhiChu,
        'HOAT_DONG',
        1
    );

    DECLARE @NewMaDinhKy INT = SCOPE_IDENTITY();
    EXEC dbo.sp_DinhKy_GetById @MaNguoiDung = @MaNguoiDung, @MaDinhKy = @NewMaDinhKy;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_DinhKy_ThucThiLich]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =========================================================================
-- 11. STORED PROCEDURE: sp_DinhKy_ThucThiLich
-- Thực thi một lịch định kỳ: Idempotent, Atomic Transaction, Cập nhật số dư & Lịch sử
-- =========================================================================
CREATE   PROCEDURE [dbo].[sp_DinhKy_ThucThiLich]
    @MaNguoiDung INT,
    @MaDinhKy INT,
    @KyThucHien DATE = NULL,
    @MaLichSuOutput BIGINT OUTPUT,
    @TrangThaiKetQua VARCHAR(30) OUTPUT, -- 'THANH_CONG', 'THAT_BAI', 'DA_THUC_HIEN'
    @ThongBaoKetQua NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    -- 1. Kiểm tra tồn tại lịch
    DECLARE @Loai VARCHAR(20), @SoTien DECIMAL(18,2), @MaTaiKhoan INT, @TaiKhoanDich INT, @MaDanhMuc INT;
    DECLARE @TenGiaoDich NVARCHAR(100), @TanSuat VARCHAR(30), @NgayTiepTheo DATE, @NgayKetThuc DATE;
    DECLARE @SoLanDaThucHien INT, @TongSoLanLap INT, @TrangThaiText VARCHAR(20);

    SELECT 
        @Loai = g.Loai,
        @SoTien = g.SoTien,
        @MaTaiKhoan = g.MaTaiKhoan,
        @TaiKhoanDich = g.TaiKhoanDich,
        @MaDanhMuc = g.MaDanhMuc,
        @TenGiaoDich = g.TenGiaoDich,
        @TanSuat = g.TanSuat,
        @NgayTiepTheo = g.NgayTiepTheo,
        @NgayKetThuc = g.NgayKetThuc,
        @SoLanDaThucHien = g.SoLanDaThucHien,
        @TongSoLanLap = g.TongSoLanLap,
        @TrangThaiText = g.TrangThaiText
    FROM dbo.GiaoDichDinhKy g
    WHERE g.MaDinhKy = @MaDinhKy AND g.MaNguoiDung = @MaNguoiDung;

    IF @Loai IS NULL
    BEGIN
        SET @TrangThaiKetQua = 'THAT_BAI';
        SET @ThongBaoKetQua = N'Lịch định kỳ không tồn tại hoặc không thuộc người dùng.';
        RETURN;
    END

    IF @TrangThaiText <> 'HOAT_DONG'
    BEGIN
        SET @TrangThaiKetQua = 'THAT_BAI';
        SET @ThongBaoKetQua = N'Lịch định kỳ đang ở trạng thái ' + @TrangThaiText + N', không thể thực thi.';
        RETURN;
    END

    IF @KyThucHien IS NULL
        SET @KyThucHien = @NgayTiepTheo;

    -- 2. CHỐNG TẠO TRÙNG (IDEMPOTENCY CHECK)
    IF EXISTS (
        SELECT 1 FROM dbo.LichSuThucHienDinhKy 
        WHERE MaDinhKy = @MaDinhKy AND KyThucHien = @KyThucHien AND TrangThai = 'THANH_CONG'
    )
    BEGIN
        SET @TrangThaiKetQua = 'DA_THUC_HIEN';
        SET @ThongBaoKetQua = N'Kỳ ' + CONVERT(VARCHAR(10), @KyThucHien, 103) + N' của lịch này đã được thực thi thành công trước đó.';
        RETURN;
    END

    -- 3. KIỂM TRA SỐ DƯ TÀI KHOẢN (ĐỐI VỚI CHI HOẶC CHUYỂN TIỀN)
    DECLARE @SoDuHienTai DECIMAL(18,2) = 0;
    SELECT @SoDuHienTai = SoDu FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan = @MaTaiKhoan;

    IF (@Loai = 'CHI' OR @Loai = 'CHUYEN_TIEN') AND (@SoDuHienTai < @SoTien)
    BEGIN
        -- Ghi log thất bại do thiếu số dư, KHÔNG TĂNG ngày tiếp theo để người dùng xử lý lại
        INSERT INTO dbo.LichSuThucHienDinhKy (MaDinhKy, NgayThucHien, KyThucHien, SoTien, TrangThai, GhiChuLoi)
        VALUES (@MaDinhKy, GETDATE(), @KyThucHien, @SoTien, 'THAT_BAI', 
                N'Số dư không đủ. Cần: ' + FORMAT(@SoTien, 'N0') + N' đ, Hiện có: ' + FORMAT(@SoDuHienTai, 'N0') + N' đ');

        SET @MaLichSuOutput = SCOPE_IDENTITY();
        SET @TrangThaiKetQua = 'THAT_BAI';
        SET @ThongBaoKetQua = N'Tài khoản nguồn không đủ số dư để thực hiện giao dịch (Thiếu ' + FORMAT(@SoTien - @SoDuHienTai, 'N0') + N' đ).';
        RETURN;
    END

    -- 4. THỰC THI GIAO DỊCH TRONG TRANSACTION NGUYÊN TỬ
    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @MaGiaoDichMoi BIGINT = NULL;
        DECLARE @MaChuyenTienMoi BIGINT = NULL;

        -- 4.1 Tạo giao dịch hoặc chuyển tiền tương ứng
        IF @Loai = 'CHI' OR @Loai = 'THU'
        BEGIN
            INSERT INTO dbo.GiaoDich
            (
                MaNguoiDung, MaTaiKhoan, MaDanhMuc, SoTien, LoaiGiaoDich, 
                NoiDung, NgayGiaoDich, Nguon, NgayTao, TrangThai
            )
            VALUES
            (
                @MaNguoiDung, @MaTaiKhoan, @MaDanhMuc, @SoTien, @Loai,
                N'[Định kỳ] ' + @TenGiaoDich, GETDATE(), 'API', GETDATE(), 1
            );
            SET @MaGiaoDichMoi = SCOPE_IDENTITY();

            -- Cập nhật số dư tài khoản
            IF @Loai = 'THU'
                UPDATE dbo.TaiKhoanTaiChinh SET SoDu = SoDu + @SoTien WHERE MaTaiKhoan = @MaTaiKhoan;
            ELSE
                UPDATE dbo.TaiKhoanTaiChinh SET SoDu = SoDu - @SoTien WHERE MaTaiKhoan = @MaTaiKhoan;
        END
        ELSE IF @Loai = 'CHUYEN_TIEN'
        BEGIN
            INSERT INTO dbo.ChuyenTien
            (
                MaNguoiDung, TaiKhoanNguon, TaiKhoanDich, SoTien, 
                NgayChuyen, NoiDung, NgayTao
            )
            VALUES
            (
                @MaNguoiDung, @MaTaiKhoan, @TaiKhoanDich, @SoTien,
                GETDATE(), N'[Định kỳ] ' + @TenGiaoDich, GETDATE()
            );
            SET @MaChuyenTienMoi = SCOPE_IDENTITY();

            -- Trừ tài khoản nguồn, cộng tài khoản đích
            UPDATE dbo.TaiKhoanTaiChinh SET SoDu = SoDu - @SoTien WHERE MaTaiKhoan = @MaTaiKhoan;
            UPDATE dbo.TaiKhoanTaiChinh SET SoDu = SoDu + @SoTien WHERE MaTaiKhoan = @TaiKhoanDich;
        END

        -- 4.2 Ghi nhận lịch sử thực hiện thành công
        INSERT INTO dbo.LichSuThucHienDinhKy
        (
            MaDinhKy, MaGiaoDich, MaChuyenTien, NgayThucHien, KyThucHien, SoTien, TrangThai, GhiChuLoi
        )
        VALUES
        (
            @MaDinhKy, @MaGiaoDichMoi, @MaChuyenTienMoi, GETDATE(), @KyThucHien, @SoTien, 'THANH_CONG', NULL
        );
        SET @MaLichSuOutput = SCOPE_IDENTITY();

        -- 4.3 Tính ngày tiếp theo dựa trên tần suất
        DECLARE @NgayKeTiep DATE;
        IF @TanSuat = 'HANG_NGAY'
            SET @NgayKeTiep = DATEADD(DAY, 1, @KyThucHien);
        ELSE IF @TanSuat = 'HANG_TUAN'
            SET @NgayKeTiep = DATEADD(DAY, 7, @KyThucHien);
        ELSE IF @TanSuat = 'HANG_THANG'
            SET @NgayKeTiep = DATEADD(MONTH, 1, @KyThucHien);
        ELSE IF @TanSuat = 'HANG_NAM'
            SET @NgayKeTiep = DATEADD(YEAR, 1, @KyThucHien);
        ELSE
            SET @NgayKeTiep = DATEADD(MONTH, 1, @KyThucHien);

        -- Tăng số lần đã thực hiện
        DECLARE @SoLanMoi INT = @SoLanDaThucHien + 1;
        DECLARE @NewTrangThaiText VARCHAR(20) = 'HOAT_DONG';
        DECLARE @NewTrangThaiBit BIT = 1;

        -- Kiểm tra nếu đã chạm giới hạn lặp hoặc ngày kết thúc
        IF (@TongSoLanLap IS NOT NULL AND @SoLanMoi >= @TongSoLanLap)
           OR (@NgayKetThuc IS NOT NULL AND @NgayKeTiep > @NgayKetThuc)
        BEGIN
            SET @NewTrangThaiText = 'DA_KET_THUC';
            SET @NewTrangThaiBit = 0;
        END

        UPDATE dbo.GiaoDichDinhKy
        SET NgayTiepTheo = @NgayKeTiep,
            SoLanDaThucHien = @SoLanMoi,
            TrangThaiText = @NewTrangThaiText,
            TrangThai = @NewTrangThaiBit
        WHERE MaDinhKy = @MaDinhKy;

        COMMIT TRANSACTION;

        SET @TrangThaiKetQua = 'THANH_CONG';
        SET @ThongBaoKetQua = N'Thực thi lịch định kỳ thành công. Kỳ tiếp theo: ' + CONVERT(VARCHAR(10), @NgayKeTiep, 103);
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        SET @TrangThaiKetQua = 'THAT_BAI';
        SET @ThongBaoKetQua = ERROR_MESSAGE();

        -- Ghi log lỗi ngoại lệ nếu có thể
        BEGIN TRY
            INSERT INTO dbo.LichSuThucHienDinhKy (MaDinhKy, NgayThucHien, KyThucHien, SoTien, TrangThai, GhiChuLoi)
            VALUES (@MaDinhKy, GETDATE(), @KyThucHien, @SoTien, 'THAT_BAI', ERROR_MESSAGE());
        END TRY
        BEGIN CATCH
        END CATCH
    END CATCH
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_DinhKy_Update]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =========================================================================
-- 6. STORED PROCEDURE: sp_DinhKy_Update
-- Cập nhật cấu hình lịch định kỳ
-- =========================================================================
CREATE   PROCEDURE [dbo].[sp_DinhKy_Update]
    @MaNguoiDung INT,
    @MaDinhKy INT,
    @TenGiaoDich NVARCHAR(100),
    @Loai VARCHAR(20),
    @SoTien DECIMAL(18, 2),
    @MaTaiKhoan INT,
    @TaiKhoanDich INT = NULL,
    @MaDanhMuc INT = NULL,
    @TanSuat VARCHAR(30),
    @NgayBatDau DATE,
    @NgayTiepTheo DATE,
    @NgayKetThuc DATE = NULL,
    @TongSoLanLap INT = NULL,
    @GhiChu NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- Kiểm tra tồn tại và quyền sở hữu
    IF NOT EXISTS (SELECT 1 FROM dbo.GiaoDichDinhKy WHERE MaDinhKy = @MaDinhKy AND MaNguoiDung = @MaNguoiDung)
    BEGIN
        THROW 50120, N'Lịch định kỳ không tồn tại hoặc bạn không có quyền chỉnh sửa.', 1;
        RETURN;
    END

    -- Validation cơ bản
    IF @TenGiaoDich IS NULL OR LTRIM(RTRIM(@TenGiaoDich)) = ''
    BEGIN
        THROW 50102, N'Tên lịch định kỳ không được để trống.', 1;
        RETURN;
    END

    IF @SoTien IS NULL OR @SoTien <= 0
    BEGIN
        THROW 50103, N'Số tiền định kỳ phải lớn hơn 0.', 1;
        RETURN;
    END

    IF @Loai NOT IN ('THU', 'CHI', 'CHUYEN_TIEN')
    BEGIN
        THROW 50104, N'Loại giao dịch không hợp lệ.', 1;
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung)
    BEGIN
        THROW 50106, N'Tài khoản nguồn không hợp lệ.', 1;
        RETURN;
    END

    IF @Loai = 'CHUYEN_TIEN'
    BEGIN
        IF @TaiKhoanDich IS NULL OR @TaiKhoanDich <= 0 OR @TaiKhoanDich = @MaTaiKhoan
        BEGIN
            THROW 50108, N'Tài khoản nhận tiền không được trùng tài khoản nguồn.', 1;
            RETURN;
        END

        IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan = @TaiKhoanDich AND MaNguoiDung = @MaNguoiDung)
        BEGIN
            THROW 50109, N'Tài khoản nhận tiền không hợp lệ.', 1;
            RETURN;
        END
    END

    IF @NgayKetThuc IS NOT NULL AND @NgayKetThuc < @NgayBatDau
    BEGIN
        THROW 50111, N'Ngày kết thúc không được trước ngày bắt đầu.', 1;
        RETURN;
    END

    UPDATE dbo.GiaoDichDinhKy
    SET TenGiaoDich = LTRIM(RTRIM(@TenGiaoDich)),
        Loai = @Loai,
        SoTien = @SoTien,
        MaTaiKhoan = @MaTaiKhoan,
        TaiKhoanDich = CASE WHEN @Loai = 'CHUYEN_TIEN' THEN @TaiKhoanDich ELSE NULL END,
        MaDanhMuc = CASE WHEN @Loai = 'CHUYEN_TIEN' THEN NULL ELSE @MaDanhMuc END,
        TanSuat = @TanSuat,
        NgayBatDau = @NgayBatDau,
        NgayTiepTheo = @NgayTiepTheo,
        NgayKetThuc = @NgayKetThuc,
        TongSoLanLap = @TongSoLanLap,
        GhiChu = @GhiChu
    WHERE MaDinhKy = @MaDinhKy AND MaNguoiDung = @MaNguoiDung;

    EXEC dbo.sp_DinhKy_GetById @MaNguoiDung = @MaNguoiDung, @MaDinhKy = @MaDinhKy;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_GiaoDich_Delete]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_GiaoDich_Delete]
    @MaNguoiDung INT,
    @MaGiaoDich BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @MaTaiKhoan INT;
    DECLARE @SoTien DECIMAL(18, 2);
    DECLARE @LoaiGiaoDich VARCHAR(20);
    DECLARE @TrangThai BIT;

    SELECT 
        @MaTaiKhoan = MaTaiKhoan,
        @SoTien = SoTien,
        @LoaiGiaoDich = LoaiGiaoDich,
        @TrangThai = TrangThai
    FROM dbo.GiaoDich WITH (UPDLOCK, ROWLOCK)
    WHERE MaGiaoDich = @MaGiaoDich AND MaNguoiDung = @MaNguoiDung;

    IF @MaTaiKhoan IS NULL
    BEGIN
        THROW 50011, N'Giao dịch không tồn tại hoặc bạn không có quyền xóa.', 1;
        RETURN;
    END

    IF @TrangThai = 0
    BEGIN
        THROW 50012, N'Giao dịch này đã được hủy trước đó.', 1;
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        -- Hoàn tác số dư tài khoản
        IF @LoaiGiaoDich = 'THU'
        BEGIN
            UPDATE dbo.TaiKhoanTaiChinh
            SET SoDu = SoDu - @SoTien
            WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;
        END
        ELSE IF @LoaiGiaoDich = 'CHI'
        BEGIN
            UPDATE dbo.TaiKhoanTaiChinh
            SET SoDu = SoDu + @SoTien
            WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;
        END

        -- Chuyển trạng thái sang đã hủy (soft delete)
        UPDATE dbo.GiaoDich
        SET TrangThai = 0,
            NgayCapNhat = GETDATE()
        WHERE MaGiaoDich = @MaGiaoDich AND MaNguoiDung = @MaNguoiDung;

        COMMIT TRANSACTION;

        SELECT 1 AS Success;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_GiaoDich_GetById]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_GiaoDich_GetById]
    @MaNguoiDung INT,
    @MaGiaoDich BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        g.MaGiaoDich,
        g.MaNguoiDung,
        g.MaTaiKhoan,
        g.MaDanhMuc,
        g.SoTien,
        g.LoaiGiaoDich,
        ISNULL(g.NoiDung, d.TenDanhMuc) AS NoiDung,
        g.NgayGiaoDich,
        g.Nguon,
        g.NgayTao,
        g.NgayCapNhat,
        g.TrangThai,
        ISNULL(d.TenDanhMuc, N'Chung') AS TenDanhMuc,
        ISNULL(d.BieuTuong, CASE WHEN g.LoaiGiaoDich = 'THU' THEN N'💰' ELSE N'💸' END) AS BieuTuongDanhMuc,
        ISNULL(t.TenTaiKhoan, N'Tài khoản') AS TenTaiKhoan
    FROM dbo.GiaoDich g
    LEFT JOIN dbo.DanhMuc d ON g.MaDanhMuc = d.MaDanhMuc
    LEFT JOIN dbo.TaiKhoanTaiChinh t ON g.MaTaiKhoan = t.MaTaiKhoan
    WHERE g.MaGiaoDich = @MaGiaoDich AND g.MaNguoiDung = @MaNguoiDung;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_GiaoDich_GetByUser]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_GiaoDich_GetByUser]
    @MaNguoiDung INT,
    @Keyword NVARCHAR(100) = NULL,
    @LoaiGiaoDich VARCHAR(20) = NULL,        -- 'THU', 'CHI', hoặc NULL/ALL
    @MaTaiKhoan INT = NULL,
    @MaDanhMuc INT = NULL,
    @TuNgay DATETIME = NULL,
    @DenNgay DATETIME = NULL,
    @Page INT = 1,
    @PageSize INT = 10,
    @TotalRecords INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF @Page IS NULL OR @Page < 1 SET @Page = 1;
    IF @PageSize IS NULL OR @PageSize < 1 SET @PageSize = 10;
    IF @LoaiGiaoDich = 'ALL' OR @LoaiGiaoDich = '' SET @LoaiGiaoDich = NULL;
    IF @Keyword IS NOT NULL SET @Keyword = RTRIM(LTRIM(@Keyword));
    IF @Keyword = '' SET @Keyword = NULL;

    -- Đếm tổng số bản ghi phù hợp
    SELECT @TotalRecords = COUNT(1)
    FROM dbo.GiaoDich g
    LEFT JOIN dbo.DanhMuc d ON g.MaDanhMuc = d.MaDanhMuc
    LEFT JOIN dbo.TaiKhoanTaiChinh t ON g.MaTaiKhoan = t.MaTaiKhoan
    WHERE g.MaNguoiDung = @MaNguoiDung
      AND g.TrangThai = 1
      AND (@LoaiGiaoDich IS NULL OR g.LoaiGiaoDich = @LoaiGiaoDich)
      AND (@MaTaiKhoan IS NULL OR @MaTaiKhoan = 0 OR g.MaTaiKhoan = @MaTaiKhoan)
      AND (@MaDanhMuc IS NULL OR @MaDanhMuc = 0 OR g.MaDanhMuc = @MaDanhMuc)
      AND (@TuNgay IS NULL OR g.NgayGiaoDich >= CAST(@TuNgay AS DATE))
      AND (@DenNgay IS NULL OR g.NgayGiaoDich < DATEADD(DAY, 1, CAST(@DenNgay AS DATE)))
      AND (@Keyword IS NULL OR (
            g.NoiDung LIKE N'%' + @Keyword + N'%' OR
            d.TenDanhMuc LIKE N'%' + @Keyword + N'%' OR
            t.TenTaiKhoan LIKE N'%' + @Keyword + N'%'
          ));

    -- Trả về dữ liệu trang hiện tại
    SELECT 
        g.MaGiaoDich,
        g.MaNguoiDung,
        g.MaTaiKhoan,
        g.MaDanhMuc,
        g.SoTien,
        g.LoaiGiaoDich,
        ISNULL(g.NoiDung, d.TenDanhMuc) AS NoiDung,
        g.NgayGiaoDich,
        g.Nguon,
        g.NgayTao,
        g.NgayCapNhat,
        g.TrangThai,
        ISNULL(d.TenDanhMuc, N'Chung') AS TenDanhMuc,
        ISNULL(d.BieuTuong, CASE WHEN g.LoaiGiaoDich = 'THU' THEN N'💰' ELSE N'💸' END) AS BieuTuongDanhMuc,
        ISNULL(t.TenTaiKhoan, N'Tài khoản') AS TenTaiKhoan
    FROM dbo.GiaoDich g
    LEFT JOIN dbo.DanhMuc d ON g.MaDanhMuc = d.MaDanhMuc
    LEFT JOIN dbo.TaiKhoanTaiChinh t ON g.MaTaiKhoan = t.MaTaiKhoan
    WHERE g.MaNguoiDung = @MaNguoiDung
      AND g.TrangThai = 1
      AND (@LoaiGiaoDich IS NULL OR g.LoaiGiaoDich = @LoaiGiaoDich)
      AND (@MaTaiKhoan IS NULL OR @MaTaiKhoan = 0 OR g.MaTaiKhoan = @MaTaiKhoan)
      AND (@MaDanhMuc IS NULL OR @MaDanhMuc = 0 OR g.MaDanhMuc = @MaDanhMuc)
      AND (@TuNgay IS NULL OR g.NgayGiaoDich >= CAST(@TuNgay AS DATE))
      AND (@DenNgay IS NULL OR g.NgayGiaoDich < DATEADD(DAY, 1, CAST(@DenNgay AS DATE)))
      AND (@Keyword IS NULL OR (
            g.NoiDung LIKE N'%' + @Keyword + N'%' OR
            d.TenDanhMuc LIKE N'%' + @Keyword + N'%' OR
            t.TenTaiKhoan LIKE N'%' + @Keyword + N'%'
          ))
    ORDER BY g.NgayGiaoDich DESC, g.MaGiaoDich DESC
    OFFSET (@Page - 1) * @PageSize ROWS
    FETCH NEXT @PageSize ROWS ONLY;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_GiaoDich_GetOverview]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_GiaoDich_GetOverview]
    @MaNguoiDung INT,
    @Thang INT = NULL,
    @Nam INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @Thang IS NULL SET @Thang = MONTH(GETDATE());
    IF @Nam IS NULL SET @Nam = YEAR(GETDATE());

    DECLARE @TongThu DECIMAL(18, 2) = 0;
    DECLARE @SoGiaoDichThu INT = 0;
    DECLARE @TongChi DECIMAL(18, 2) = 0;
    DECLARE @SoGiaoDichChi INT = 0;

    SELECT 
        @TongThu = ISNULL(SUM(CASE WHEN LoaiGiaoDich = 'THU' THEN SoTien ELSE 0 END), 0),
        @SoGiaoDichThu = COUNT(CASE WHEN LoaiGiaoDich = 'THU' THEN 1 END),
        @TongChi = ISNULL(SUM(CASE WHEN LoaiGiaoDich = 'CHI' THEN SoTien ELSE 0 END), 0),
        @SoGiaoDichChi = COUNT(CASE WHEN LoaiGiaoDich = 'CHI' THEN 1 END)
    FROM dbo.GiaoDich
    WHERE MaNguoiDung = @MaNguoiDung
      AND TrangThai = 1
      AND (@Thang = 0 OR MONTH(NgayGiaoDich) = @Thang)
      AND (@Nam = 0 OR YEAR(NgayGiaoDich) = @Nam);

    SELECT 
        @TongThu AS TongThu,
        @SoGiaoDichThu AS SoGiaoDichThu,
        @TongChi AS TongChi,
        @SoGiaoDichChi AS SoGiaoDichChi,
        (@TongThu - @TongChi) AS ChenhLech;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_GiaoDich_Insert]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROCEDURE [dbo].[sp_GiaoDich_Insert]
    @MaNguoiDung INT,
    @MaTaiKhoan INT,
    @MaDanhMuc INT,
    @SoTien DECIMAL(18, 2),
    @LoaiGiaoDich VARCHAR(20),
    @NoiDung NVARCHAR(255) = NULL,
    @GhiChu NVARCHAR(255) = NULL,
    @NgayGiaoDich DATETIME = NULL,
    @Nguon VARCHAR(20) = 'NHAP_TAY'
AS
BEGIN
    SET NOCOUNT ON;

    -- Đồng bộ hai chiều giữa @NoiDung và @GhiChu để tương thích 100% mọi phiên bản gọi
    IF @NoiDung IS NULL AND @GhiChu IS NOT NULL SET @NoiDung = @GhiChu;
    IF @GhiChu IS NULL AND @NoiDung IS NOT NULL SET @GhiChu = @NoiDung;
    IF @NoiDung IS NULL OR LTRIM(RTRIM(@NoiDung)) = '' SET @NoiDung = N'Giao dịch ' + @LoaiGiaoDich;

    IF NOT EXISTS (SELECT 1 FROM dbo.NguoiDung WHERE MaNguoiDung = @MaNguoiDung)
    BEGIN
        THROW 50001, N'Người dùng không tồn tại.', 1;
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung AND TrangThai = 1)
    BEGIN
        THROW 50002, N'Tài khoản tài chính không hợp lệ hoặc đã bị khóa.', 1;
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaDanhMuc = @MaDanhMuc AND (MaNguoiDung = @MaNguoiDung OR MaNguoiDung IS NULL) AND TrangThai = 1)
    BEGIN
        THROW 50003, N'Danh mục không tồn tại hoặc không hợp lệ.', 1;
        RETURN;
    END

    IF @SoTien IS NULL OR @SoTien <= 0
    BEGIN
        THROW 50004, N'Số tiền giao dịch phải lớn hơn 0.', 1;
        RETURN;
    END

    IF @LoaiGiaoDich NOT IN ('THU', 'CHI')
    BEGIN
        THROW 50005, N'Loại giao dịch không hợp lệ (chỉ chấp nhận THU hoặc CHI).', 1;
        RETURN;
    END

    IF @NgayGiaoDich IS NULL SET @NgayGiaoDich = GETDATE();
    IF @Nguon IS NULL OR @Nguon NOT IN ('API', 'NHAP_TAY') SET @Nguon = 'NHAP_TAY';

    BEGIN TRY
        BEGIN TRANSACTION;

        INSERT INTO dbo.GiaoDich
        (
            MaNguoiDung,
            MaTaiKhoan,
            MaDanhMuc,
            SoTien,
            LoaiGiaoDich,
            NoiDung,
            NgayGiaoDich,
            Nguon,
            NgayTao,
            TrangThai
        )
        VALUES
        (
            @MaNguoiDung,
            @MaTaiKhoan,
            @MaDanhMuc,
            @SoTien,
            @LoaiGiaoDich,
            @NoiDung,
            @NgayGiaoDich,
            @Nguon,
            GETDATE(),
            1
        );

        DECLARE @NewMaGiaoDich BIGINT = SCOPE_IDENTITY();

        IF @LoaiGiaoDich = 'THU'
        BEGIN
            UPDATE dbo.TaiKhoanTaiChinh
            SET SoDu = SoDu + @SoTien
            WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;
        END
        ELSE IF @LoaiGiaoDich = 'CHI'
        BEGIN
            DECLARE @SoDuKhaDung DECIMAL(18, 2);
            SELECT @SoDuKhaDung = SoDu
            FROM dbo.TaiKhoanTaiChinh WITH (UPDLOCK, ROWLOCK)
            WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;

            IF @SoDuKhaDung < @SoTien
            BEGIN
                THROW 50016, N'Số dư tài khoản không đủ để thực hiện giao dịch chi tiêu.', 1;
            END

            UPDATE dbo.TaiKhoanTaiChinh
            SET SoDu = SoDu - @SoTien
            WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;
        END

        COMMIT TRANSACTION;

        EXEC dbo.sp_GiaoDich_GetById @MaNguoiDung = @MaNguoiDung, @MaGiaoDich = @NewMaGiaoDich;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_GiaoDich_Update]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROCEDURE [dbo].[sp_GiaoDich_Update]
    @MaNguoiDung INT,
    @MaGiaoDich BIGINT,
    @MaTaiKhoan INT,
    @MaDanhMuc INT,
    @SoTien DECIMAL(18, 2),
    @LoaiGiaoDich VARCHAR(20),
    @NoiDung NVARCHAR(255) = NULL,
    @GhiChu NVARCHAR(255) = NULL,
    @NgayGiaoDich DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- Đồng bộ hai chiều giữa @NoiDung và @GhiChu để tương thích 100% mọi phiên bản gọi
    IF @NoiDung IS NULL AND @GhiChu IS NOT NULL SET @NoiDung = @GhiChu;
    IF @GhiChu IS NULL AND @NoiDung IS NOT NULL SET @GhiChu = @NoiDung;
    IF @NoiDung IS NULL OR LTRIM(RTRIM(@NoiDung)) = '' SET @NoiDung = N'Giao dịch ' + @LoaiGiaoDich;

    DECLARE @OldMaTaiKhoan INT;
    DECLARE @OldSoTien DECIMAL(18, 2);
    DECLARE @OldLoai VARCHAR(20);

    SELECT 
        @OldMaTaiKhoan = MaTaiKhoan,
        @OldSoTien = SoTien,
        @OldLoai = LoaiGiaoDich
    FROM dbo.GiaoDich WITH (UPDLOCK, ROWLOCK)
    WHERE MaGiaoDich = @MaGiaoDich AND MaNguoiDung = @MaNguoiDung AND TrangThai = 1;

    IF @OldMaTaiKhoan IS NULL
    BEGIN
        THROW 50006, N'Giao dịch không tồn tại hoặc bạn không có quyền chỉnh sửa.', 1;
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung AND TrangThai = 1)
    BEGIN
        THROW 50007, N'Tài khoản tài chính không hợp lệ.', 1;
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaDanhMuc = @MaDanhMuc AND (MaNguoiDung = @MaNguoiDung OR MaNguoiDung IS NULL) AND TrangThai = 1)
    BEGIN
        THROW 50008, N'Danh mục không hợp lệ.', 1;
        RETURN;
    END

    IF @SoTien IS NULL OR @SoTien <= 0
    BEGIN
        THROW 50009, N'Số tiền giao dịch phải lớn hơn 0.', 1;
        RETURN;
    END

    IF @LoaiGiaoDich NOT IN ('THU', 'CHI')
    BEGIN
        THROW 50010, N'Loại giao dịch không hợp lệ.', 1;
        RETURN;
    END

    IF @NgayGiaoDich IS NULL SET @NgayGiaoDich = GETDATE();

    BEGIN TRY
        BEGIN TRANSACTION;

        -- 1. Hoàn tác số dư của giao dịch cũ
        IF @OldLoai = 'THU'
        BEGIN
            UPDATE dbo.TaiKhoanTaiChinh
            SET SoDu = SoDu - @OldSoTien
            WHERE MaTaiKhoan = @OldMaTaiKhoan AND MaNguoiDung = @MaNguoiDung;
        END
        ELSE IF @OldLoai = 'CHI'
        BEGIN
            UPDATE dbo.TaiKhoanTaiChinh
            SET SoDu = SoDu + @OldSoTien
            WHERE MaTaiKhoan = @OldMaTaiKhoan AND MaNguoiDung = @MaNguoiDung;
        END

        -- 2. Kiểm tra số dư tài khoản mới nếu là giao dịch CHI
        IF @LoaiGiaoDich = 'CHI'
        BEGIN
            DECLARE @SoDuHienCo DECIMAL(18, 2);
            SELECT @SoDuHienCo = SoDu
            FROM dbo.TaiKhoanTaiChinh WITH (UPDLOCK, ROWLOCK)
            WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;

            IF @SoDuHienCo < @SoTien
            BEGIN
                THROW 50016, N'Số dư tài khoản không đủ để thực hiện giao dịch chi tiêu.', 1;
            END

            UPDATE dbo.TaiKhoanTaiChinh
            SET SoDu = SoDu - @SoTien
            WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;
        END
        ELSE IF @LoaiGiaoDich = 'THU'
        BEGIN
            UPDATE dbo.TaiKhoanTaiChinh
            SET SoDu = SoDu + @SoTien
            WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;
        END

        -- 3. Cập nhật thông tin giao dịch
        UPDATE dbo.GiaoDich
        SET 
            MaTaiKhoan = @MaTaiKhoan,
            MaDanhMuc = @MaDanhMuc,
            SoTien = @SoTien,
            LoaiGiaoDich = @LoaiGiaoDich,
            NoiDung = @NoiDung,
            NgayGiaoDich = @NgayGiaoDich,
            NgayCapNhat = GETDATE()
        WHERE MaGiaoDich = @MaGiaoDich AND MaNguoiDung = @MaNguoiDung;

        COMMIT TRANSACTION;

        EXEC dbo.sp_GiaoDich_GetById @MaNguoiDung = @MaNguoiDung, @MaGiaoDich = @MaGiaoDich;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_MucTieu_CapNhatTrangThai]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =====================================================================
-- 11. SP: sp_MucTieu_CapNhatTrangThai
-- Cập nhật trực tiếp trạng thái của mục tiêu (DANG_THUC_HIEN, TAM_DUNG, HOAN_THANH, DA_HUY)
-- =====================================================================
CREATE   PROCEDURE [dbo].[sp_MucTieu_CapNhatTrangThai]
    @MaNguoiDung INT,
    @MaMucTieu INT,
    @TrangThaiMoi VARCHAR(30)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.MucTieuTaiChinh WHERE MaMucTieu = @MaMucTieu AND MaNguoiDung = @MaNguoiDung)
    BEGIN
        RAISERROR(N'Mục tiêu không tồn tại hoặc không thuộc quyền sở hữu của bạn.', 16, 1);
        RETURN;
    END

    UPDATE dbo.MucTieuTaiChinh
    SET TrangThai = @TrangThaiMoi
    WHERE MaMucTieu = @MaMucTieu AND MaNguoiDung = @MaNguoiDung;

    SELECT @@ROWCOUNT AS RowsAffected;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_MucTieu_Delete]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =====================================================================
-- 8. SP: sp_MucTieu_Delete
-- Xóa mục tiêu: Nếu chưa có lịch sử nạp -> xóa hẳn; Nếu đã có lịch sử -> chuyển sang 'DA_HUY'
-- =====================================================================
CREATE   PROCEDURE [dbo].[sp_MucTieu_Delete]
    @MaNguoiDung INT,
    @MaMucTieu INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.MucTieuTaiChinh WHERE MaMucTieu = @MaMucTieu AND MaNguoiDung = @MaNguoiDung)
    BEGIN
        RAISERROR(N'Mục tiêu không tồn tại hoặc không thuộc quyền sở hữu của bạn.', 16, 1);
        RETURN;
    END

    DECLARE @LichSuCount INT = 0;
    SELECT @LichSuCount = COUNT(1) FROM dbo.LichSuNapTienMucTieu WHERE MaMucTieu = @MaMucTieu;

    IF @LichSuCount > 0
    BEGIN
        -- Có lịch sử nạp tiền: Chuyển trạng thái sang DA_HUY để bảo toàn dữ liệu lịch sử tài chính
        UPDATE dbo.MucTieuTaiChinh
        SET TrangThai = 'DA_HUY'
        WHERE MaMucTieu = @MaMucTieu AND MaNguoiDung = @MaNguoiDung;

        SELECT 'ARCHIVED_DA_HUY' AS KetQua, N'Mục tiêu đã có lịch sử nạp tiền nên đã được chuyển sang trạng thái Đã hủy để bảo lưu số liệu.' AS ThongBao;
    END
    ELSE
    BEGIN
        -- Chưa có lịch sử: Có thể xóa vĩnh viễn
        DELETE FROM dbo.MucTieuTaiChinh
        WHERE MaMucTieu = @MaMucTieu AND MaNguoiDung = @MaNguoiDung;

        SELECT 'DELETED' AS KetQua, N'Đã xóa mục tiêu thành công.' AS ThongBao;
    END
END
GO
/****** Object:  StoredProcedure [dbo].[sp_MucTieu_GetById]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =====================================================================
-- 4. SP: sp_MucTieu_GetById
-- Lấy thông tin chi tiết một mục tiêu theo ID và kiểm tra quyền sở hữu
-- =====================================================================
CREATE   PROCEDURE [dbo].[sp_MucTieu_GetById]
    @MaNguoiDung INT,
    @MaMucTieu INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        m.MaMucTieu,
        m.MaNguoiDung,
        m.TenMucTieu,
        m.MoTa,
        m.SoTienMucTieu,
        m.SoTienHienTai,
        m.NgayBatDau,
        m.HanHoanThanh,
        m.TrangThai,
        m.NgayTao,
        m.MauSac,
        m.MucDoUuTien,
        m.SoTienMoiThang,
        CASE 
            WHEN m.SoTienMucTieu > 0 THEN ROUND((m.SoTienHienTai / m.SoTienMucTieu) * 100.0, 1)
            ELSE 0.0 
        END AS PhanTramHoanThanh,
        CASE 
            WHEN m.SoTienMucTieu > m.SoTienHienTai THEN m.SoTienMucTieu - m.SoTienHienTai
            ELSE 0.0 
        END AS SoTienConThieu,
        CASE 
            WHEN m.HanHoanThanh >= CAST(GETDATE() AS DATE) THEN DATEDIFF(DAY, CAST(GETDATE() AS DATE), m.HanHoanThanh)
            ELSE 0 
        END AS SoNgayConLai,
        (SELECT COUNT(1) FROM dbo.LichSuNapTienMucTieu ls WHERE ls.MaMucTieu = m.MaMucTieu) AS SoLanNapTien
    FROM dbo.MucTieuTaiChinh m
    WHERE m.MaMucTieu = @MaMucTieu AND m.MaNguoiDung = @MaNguoiDung;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_MucTieu_GetByUser]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =====================================================================
-- 3. SP: sp_MucTieu_GetByUser
-- Lấy danh sách mục tiêu của người dùng, hỗ trợ lọc theo trạng thái và tìm kiếm theo tên
-- =====================================================================
CREATE   PROCEDURE [dbo].[sp_MucTieu_GetByUser]
    @MaNguoiDung INT,
    @TrangThai VARCHAR(30) = NULL,
    @TuKhoa NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        m.MaMucTieu,
        m.MaNguoiDung,
        m.TenMucTieu,
        m.MoTa,
        m.SoTienMucTieu,
        m.SoTienHienTai,
        m.NgayBatDau,
        m.HanHoanThanh,
        m.TrangThai,
        m.NgayTao,
        m.MauSac,
        m.MucDoUuTien,
        m.SoTienMoiThang,
        CASE 
            WHEN m.SoTienMucTieu > 0 THEN ROUND((m.SoTienHienTai / m.SoTienMucTieu) * 100.0, 1)
            ELSE 0.0 
        END AS PhanTramHoanThanh,
        CASE 
            WHEN m.SoTienMucTieu > m.SoTienHienTai THEN m.SoTienMucTieu - m.SoTienHienTai
            ELSE 0.0 
        END AS SoTienConThieu,
        CASE 
            WHEN m.HanHoanThanh >= CAST(GETDATE() AS DATE) THEN DATEDIFF(DAY, CAST(GETDATE() AS DATE), m.HanHoanThanh)
            ELSE 0 
        END AS SoNgayConLai,
        (SELECT COUNT(1) FROM dbo.LichSuNapTienMucTieu ls WHERE ls.MaMucTieu = m.MaMucTieu) AS SoLanNapTien
    FROM dbo.MucTieuTaiChinh m
    WHERE m.MaNguoiDung = @MaNguoiDung
      AND (@TrangThai IS NULL OR @TrangThai = 'ALL' OR m.TrangThai = @TrangThai)
      AND (@TuKhoa IS NULL OR LTRIM(RTRIM(@TuKhoa)) = '' OR m.TenMucTieu LIKE N'%' + LTRIM(RTRIM(@TuKhoa)) + N'%')
    ORDER BY 
        CASE 
            WHEN m.TrangThai = 'DANG_THUC_HIEN' THEN 0 
            WHEN m.TrangThai = 'TAM_DUNG' THEN 1 
            WHEN m.TrangThai = 'HOAN_THANH' THEN 2 
            ELSE 3 
        END,
        m.HanHoanThanh ASC,
        m.MaMucTieu DESC;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_MucTieu_GetLichSuNapTien]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =====================================================================
-- 10. SP: sp_MucTieu_GetLichSuNapTien
-- Lấy lịch sử các lần nạp tiền của một mục tiêu, sắp xếp theo ngày nạp mới nhất
-- =====================================================================
CREATE   PROCEDURE [dbo].[sp_MucTieu_GetLichSuNapTien]
    @MaNguoiDung INT,
    @MaMucTieu INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.MucTieuTaiChinh WHERE MaMucTieu = @MaMucTieu AND MaNguoiDung = @MaNguoiDung)
    BEGIN
        RAISERROR(N'Mục tiêu không tồn tại hoặc không thuộc quyền sở hữu của bạn.', 16, 1);
        RETURN;
    END

    SELECT 
        ls.MaLichSu,
        ls.MaMucTieu,
        ls.MaNguoiDung,
        ls.SoTienNap,
        ls.NgayNap,
        ls.GhiChu
    FROM dbo.LichSuNapTienMucTieu ls
    WHERE ls.MaMucTieu = @MaMucTieu AND ls.MaNguoiDung = @MaNguoiDung
    ORDER BY ls.NgayNap DESC, ls.MaLichSu DESC;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_MucTieu_GetThongKe]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =====================================================================
-- 5. SP: sp_MucTieu_GetThongKe
-- Lấy 4 chỉ số KPI tổng quan mục tiêu của người dùng
-- =====================================================================
CREATE   PROCEDURE [dbo].[sp_MucTieu_GetThongKe]
    @MaNguoiDung INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @TongMucTieu INT = 0;
    DECLARE @DangThucHien INT = 0;
    DECLARE @DaHoanThanh INT = 0;
    DECLARE @TamDung INT = 0;
    DECLARE @DaHuy INT = 0;
    DECLARE @TongTienDaTichLuy DECIMAL(18,2) = 0;
    DECLARE @TongTienMucTieu DECIMAL(18,2) = 0;
    DECLARE @TienDoTongThe FLOAT = 0;

    SELECT 
        @TongMucTieu = COUNT(1),
        @DangThucHien = SUM(CASE WHEN TrangThai = 'DANG_THUC_HIEN' THEN 1 ELSE 0 END),
        @DaHoanThanh = SUM(CASE WHEN TrangThai = 'HOAN_THANH' THEN 1 ELSE 0 END),
        @TamDung = SUM(CASE WHEN TrangThai = 'TAM_DUNG' THEN 1 ELSE 0 END),
        @DaHuy = SUM(CASE WHEN TrangThai = 'DA_HUY' THEN 1 ELSE 0 END),
        -- Chỉ thống kê tổng tích lũy và tổng mục tiêu cho các mục tiêu không bị hủy
        @TongTienDaTichLuy = ISNULL(SUM(CASE WHEN TrangThai <> 'DA_HUY' THEN SoTienHienTai ELSE 0 END), 0),
        @TongTienMucTieu = ISNULL(SUM(CASE WHEN TrangThai <> 'DA_HUY' THEN SoTienMucTieu ELSE 0 END), 0)
    FROM dbo.MucTieuTaiChinh
    WHERE MaNguoiDung = @MaNguoiDung;

    IF @TongTienMucTieu > 0
    BEGIN
        SET @TienDoTongThe = ROUND((CAST(@TongTienDaTichLuy AS FLOAT) / CAST(@TongTienMucTieu AS FLOAT)) * 100.0, 1);
        IF @TienDoTongThe > 100.0 SET @TienDoTongThe = 100.0;
    END

    SELECT 
        ISNULL(@TongMucTieu, 0) AS TongMucTieu,
        ISNULL(@DangThucHien, 0) AS DangThucHien,
        ISNULL(@DaHoanThanh, 0) AS DaHoanThanh,
        ISNULL(@TamDung, 0) AS TamDung,
        ISNULL(@DaHuy, 0) AS DaHuy,
        ISNULL(@TongTienDaTichLuy, 0) AS TongTienDaTichLuy,
        ISNULL(@TongTienMucTieu, 0) AS TongTienMucTieu,
        ISNULL(@TienDoTongThe, 0) AS TienDoTongThe;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_MucTieu_Insert]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =====================================================================
-- 6. SP: sp_MucTieu_Insert
-- Thêm mới một mục tiêu tài chính và ghi lịch sử nếu có số tiền tích lũy ban đầu
-- =====================================================================
CREATE   PROCEDURE [dbo].[sp_MucTieu_Insert]
    @MaNguoiDung INT,
    @TenMucTieu NVARCHAR(100),
    @MoTa NVARCHAR(255) = NULL,
    @SoTienMucTieu DECIMAL(18,2),
    @SoTienHienTai DECIMAL(18,2) = 0,
    @NgayBatDau DATE = NULL,
    @HanHoanThanh DATE = NULL,
    @MauSac VARCHAR(20) = '#E8472A',
    @MucDoUuTien NVARCHAR(30) = N'Trung bình',
    @SoTienMoiThang DECIMAL(18,2) = 0
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.NguoiDung WHERE MaNguoiDung = @MaNguoiDung)
    BEGIN
        RAISERROR(N'Người dùng không tồn tại.', 16, 1);
        RETURN;
    END

    IF @TenMucTieu IS NULL OR LTRIM(RTRIM(@TenMucTieu)) = ''
    BEGIN
        RAISERROR(N'Tên mục tiêu không được để trống.', 16, 1);
        RETURN;
    END

    IF @SoTienMucTieu <= 0
    BEGIN
        RAISERROR(N'Số tiền mục tiêu phải lớn hơn 0.', 16, 1);
        RETURN;
    END

    IF @SoTienHienTai < 0
    BEGIN
        RAISERROR(N'Số tiền đã tích lũy không được âm.', 16, 1);
        RETURN;
    END

    IF @SoTienHienTai > @SoTienMucTieu
    BEGIN
        RAISERROR(N'Số tiền đã tích lũy ban đầu không được vượt quá số tiền mục tiêu.', 16, 1);
        RETURN;
    END

    IF @NgayBatDau IS NULL SET @NgayBatDau = CAST(GETDATE() AS DATE);
    IF @HanHoanThanh IS NULL SET @HanHoanThanh = DATEADD(MONTH, 6, @NgayBatDau);
    IF @MauSac IS NULL OR LTRIM(RTRIM(@MauSac)) = '' SET @MauSac = '#E8472A';
    IF @MucDoUuTien IS NULL OR LTRIM(RTRIM(@MucDoUuTien)) = '' SET @MucDoUuTien = N'Trung bình';
    IF @SoTienMoiThang < 0 SET @SoTienMoiThang = 0;

    DECLARE @TrangThai VARCHAR(30) = 'DANG_THUC_HIEN';
    IF @SoTienHienTai >= @SoTienMucTieu
    BEGIN
        SET @TrangThai = 'HOAN_THANH';
    END

    BEGIN TRANSACTION;
    BEGIN TRY
        INSERT INTO dbo.MucTieuTaiChinh (
            MaNguoiDung, TenMucTieu, MoTa, SoTienMucTieu, SoTienHienTai,
            NgayBatDau, HanHoanThanh, TrangThai, NgayTao, MauSac, MucDoUuTien, SoTienMoiThang
        )
        VALUES (
            @MaNguoiDung, LTRIM(RTRIM(@TenMucTieu)), @MoTa, @SoTienMucTieu, @SoTienHienTai,
            @NgayBatDau, @HanHoanThanh, @TrangThai, GETDATE(), @MauSac, @MucDoUuTien, @SoTienMoiThang
        );

        DECLARE @NewId INT = SCOPE_IDENTITY();

        -- Nếu có số tiền tích lũy ban đầu, tự động ghi 1 dòng lịch sử nạp tiền
        IF @SoTienHienTai > 0
        BEGIN
            INSERT INTO dbo.LichSuNapTienMucTieu (MaMucTieu, MaNguoiDung, SoTienNap, NgayNap, GhiChu)
            VALUES (@NewId, @MaNguoiDung, @SoTienHienTai, GETDATE(), N'Khoản tiết kiệm tích lũy ban đầu');
        END

        COMMIT TRANSACTION;

        SELECT @NewId AS MaMucTieu;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[sp_MucTieu_NapTien]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =====================================================================
-- 9. SP: sp_MucTieu_NapTien
-- Thực hiện nạp tiền vào mục tiêu với SQL Transaction
-- Tự động chuyển trạng thái sang HOAN_THANH nếu đạt đủ số tiền
-- =====================================================================
CREATE   PROCEDURE [dbo].[sp_MucTieu_NapTien]
    @MaNguoiDung INT,
    @MaMucTieu INT,
    @SoTienNap DECIMAL(18,2),
    @GhiChu NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.MucTieuTaiChinh WHERE MaMucTieu = @MaMucTieu AND MaNguoiDung = @MaNguoiDung)
    BEGIN
        RAISERROR(N'Mục tiêu không tồn tại hoặc không thuộc quyền sở hữu của bạn.', 16, 1);
        RETURN;
    END

    IF @SoTienNap <= 0
    BEGIN
        RAISERROR(N'Số tiền nạp phải lớn hơn 0.', 16, 1);
        RETURN;
    END

    DECLARE @TrangThaiHienTai VARCHAR(30);
    DECLARE @SoTienHienTai DECIMAL(18,2);
    DECLARE @SoTienMucTieu DECIMAL(18,2);

    SELECT 
        @TrangThaiHienTai = TrangThai,
        @SoTienHienTai = SoTienHienTai,
        @SoTienMucTieu = SoTienMucTieu
    FROM dbo.MucTieuTaiChinh
    WHERE MaMucTieu = @MaMucTieu AND MaNguoiDung = @MaNguoiDung;

    IF @TrangThaiHienTai = 'DA_HUY'
    BEGIN
        RAISERROR(N'Mục tiêu này đã bị hủy, không thể nạp thêm tiền.', 16, 1);
        RETURN;
    END

    IF @TrangThaiHienTai = 'TAM_DUNG'
    BEGIN
        RAISERROR(N'Mục tiêu này đang tạm dừng. Vui lòng kích hoạt lại mục tiêu trước khi nạp tiền.', 16, 1);
        RETURN;
    END

    IF @TrangThaiHienTai = 'HOAN_THANH' OR @TrangThaiHienTai = 'DA_HOAN_THANH'
    BEGIN
        RAISERROR(N'Mục tiêu này đã hoàn thành 100%, không cần nạp thêm.', 16, 1);
        RETURN;
    END

    DECLARE @SoTienMoi DECIMAL(18,2) = @SoTienHienTai + @SoTienNap;
    DECLARE @TrangThaiMoi VARCHAR(30) = @TrangThaiHienTai;

    IF @SoTienMoi > @SoTienMucTieu
    BEGIN
        RAISERROR(N'Số tiền nạp vượt quá số tiền còn thiếu để hoàn thành mục tiêu.', 16, 1);
        RETURN;
    END

    IF @SoTienMoi >= @SoTienMucTieu
    BEGIN
        SET @TrangThaiMoi = 'HOAN_THANH';
    END

    BEGIN TRANSACTION;
    BEGIN TRY
        -- 1. Cập nhật số tiền tích lũy và trạng thái mục tiêu
        UPDATE dbo.MucTieuTaiChinh
        SET 
            SoTienHienTai = @SoTienMoi,
            TrangThai = @TrangThaiMoi
        WHERE MaMucTieu = @MaMucTieu AND MaNguoiDung = @MaNguoiDung;

        -- 2. Ghi bản ghi vào lịch sử nạp tiền
        INSERT INTO dbo.LichSuNapTienMucTieu (MaMucTieu, MaNguoiDung, SoTienNap, NgayNap, GhiChu)
        VALUES (@MaMucTieu, @MaNguoiDung, @SoTienNap, GETDATE(), @GhiChu);

        COMMIT TRANSACTION;

        -- 3. Trả về thông tin mục tiêu sau nạp tiền
        EXEC dbo.sp_MucTieu_GetById @MaNguoiDung = @MaNguoiDung, @MaMucTieu = @MaMucTieu;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[sp_MucTieu_Update]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =====================================================================
-- 7. SP: sp_MucTieu_Update
-- Cập nhật mục tiêu tài chính
-- =====================================================================
CREATE   PROCEDURE [dbo].[sp_MucTieu_Update]
    @MaNguoiDung INT,
    @MaMucTieu INT,
    @TenMucTieu NVARCHAR(100),
    @MoTa NVARCHAR(255) = NULL,
    @SoTienMucTieu DECIMAL(18,2),
    @HanHoanThanh DATE = NULL,
    @MauSac VARCHAR(20) = '#E8472A',
    @MucDoUuTien NVARCHAR(30) = N'Trung bình',
    @SoTienMoiThang DECIMAL(18,2) = 0,
    @TrangThai VARCHAR(30) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.MucTieuTaiChinh WHERE MaMucTieu = @MaMucTieu AND MaNguoiDung = @MaNguoiDung)
    BEGIN
        RAISERROR(N'Mục tiêu không tồn tại hoặc không thuộc quyền sở hữu của bạn.', 16, 1);
        RETURN;
    END

    IF @TenMucTieu IS NULL OR LTRIM(RTRIM(@TenMucTieu)) = ''
    BEGIN
        RAISERROR(N'Tên mục tiêu không được để trống.', 16, 1);
        RETURN;
    END

    IF @SoTienMucTieu <= 0
    BEGIN
        RAISERROR(N'Số tiền mục tiêu phải lớn hơn 0.', 16, 1);
        RETURN;
    END

    DECLARE @CurrentSaved DECIMAL(18,2);
    SELECT @CurrentSaved = SoTienHienTai FROM dbo.MucTieuTaiChinh WHERE MaMucTieu = @MaMucTieu;

    IF @SoTienMucTieu < @CurrentSaved
    BEGIN
        RAISERROR(N'Số tiền mục tiêu mới không được nhỏ hơn số tiền đã tích lũy hiện tại.', 16, 1);
        RETURN;
    END

    DECLARE @NewTrangThai VARCHAR(30);
    IF @TrangThai IS NOT NULL AND LTRIM(RTRIM(@TrangThai)) <> ''
    BEGIN
        SET @NewTrangThai = @TrangThai;
    END
    ELSE
    BEGIN
        SELECT @NewTrangThai = TrangThai FROM dbo.MucTieuTaiChinh WHERE MaMucTieu = @MaMucTieu;
        IF @CurrentSaved >= @SoTienMucTieu AND @NewTrangThai <> 'DA_HUY'
        BEGIN
            SET @NewTrangThai = 'HOAN_THANH';
        END
    END

    UPDATE dbo.MucTieuTaiChinh
    SET 
        TenMucTieu = LTRIM(RTRIM(@TenMucTieu)),
        MoTa = @MoTa,
        SoTienMucTieu = @SoTienMucTieu,
        HanHoanThanh = ISNULL(@HanHoanThanh, HanHoanThanh),
        MauSac = ISNULL(@MauSac, MauSac),
        MucDoUuTien = ISNULL(@MucDoUuTien, MucDoUuTien),
        SoTienMoiThang = ISNULL(@SoTienMoiThang, SoTienMoiThang),
        TrangThai = @NewTrangThai
    WHERE MaMucTieu = @MaMucTieu AND MaNguoiDung = @MaNguoiDung;

    SELECT @@ROWCOUNT AS RowsAffected;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_NganSach_Delete]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- 5. XÓA NGÂN SÁCH (CÓ TRANSACTION)
CREATE   PROCEDURE [dbo].[sp_NganSach_Delete]
    @MaNganSach INT,
    @MaNguoiDung INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.NganSach WHERE MaNganSach = @MaNganSach AND MaNguoiDung = @MaNguoiDung AND TrangThai = 1)
    BEGIN
        RAISERROR(N'Ngân sách không tồn tại hoặc bạn không có quyền xóa.', 16, 1);
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        DELETE FROM dbo.ChiTietNganSach
        WHERE MaNganSach = @MaNganSach;

        DELETE FROM dbo.NganSach
        WHERE MaNganSach = @MaNganSach AND MaNguoiDung = @MaNguoiDung;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_NganSach_GetById]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- 2. LẤY CHI TIẾT NGÂN SÁCH THEO ID
CREATE   PROCEDURE [dbo].[sp_NganSach_GetById]
    @MaNganSach INT,
    @MaNguoiDung INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        n.MaNganSach,
        c.MaChiTiet,
        n.MaNguoiDung,
        n.TenNganSach,
        c.MaDanhMuc,
        d.TenDanhMuc,
        ISNULL(d.BieuTuong, '🎯') AS BieuTuong,
        n.NgayBatDau,
        n.NgayKetThuc,
        c.HanMuc AS TongNganSach,
        ISNULL(chi.DaChi, 0) AS DaChiTieu,
        n.TrangThai,
        n.NgayTao
    FROM dbo.NganSach n
    JOIN dbo.ChiTietNganSach c ON n.MaNganSach = c.MaNganSach
    JOIN dbo.DanhMuc d ON c.MaDanhMuc = d.MaDanhMuc
    OUTER APPLY (
        SELECT SUM(g.SoTien) AS DaChi
        FROM dbo.GiaoDich g
        WHERE g.MaNguoiDung = @MaNguoiDung
          AND g.MaDanhMuc = c.MaDanhMuc
          AND g.LoaiGiaoDich = 'CHI'
          AND g.TrangThai = 1
          AND g.NgayGiaoDich >= CAST(n.NgayBatDau AS DATETIME)
          AND g.NgayGiaoDich < DATEADD(DAY, 1, CAST(n.NgayKetThuc AS DATETIME))
    ) chi
    WHERE n.MaNganSach = @MaNganSach
      AND n.MaNguoiDung = @MaNguoiDung
      AND n.TrangThai = 1;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_NganSach_GetCategoryBreakdown]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- 7. LẤY CƠ CẤU CHI TIÊU THEO DANH MỤC TRONG KỲ
CREATE   PROCEDURE [dbo].[sp_NganSach_GetCategoryBreakdown]
    @MaNguoiDung INT,
    @Thang INT = NULL,
    @Nam INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        d.TenDanhMuc,
        ISNULL(d.BieuTuong, '🎯') AS BieuTuong,
        SUM(c.HanMuc) AS HanMuc,
        SUM(ISNULL(chi.DaChi, 0)) AS DaChi
    FROM dbo.NganSach n
    JOIN dbo.ChiTietNganSach c ON n.MaNganSach = c.MaNganSach
    JOIN dbo.DanhMuc d ON c.MaDanhMuc = d.MaDanhMuc
    OUTER APPLY (
        SELECT SUM(g.SoTien) AS DaChi
        FROM dbo.GiaoDich g
        WHERE g.MaNguoiDung = @MaNguoiDung
          AND g.MaDanhMuc = c.MaDanhMuc
          AND g.LoaiGiaoDich = 'CHI'
          AND g.TrangThai = 1
          AND g.NgayGiaoDich >= CAST(n.NgayBatDau AS DATETIME)
          AND g.NgayGiaoDich < DATEADD(DAY, 1, CAST(n.NgayKetThuc AS DATETIME))
    ) chi
    WHERE n.MaNguoiDung = @MaNguoiDung
      AND n.TrangThai = 1
      AND (
          @Thang IS NULL OR @Nam IS NULL OR (
              n.NgayBatDau <= EOMONTH(DATEFROMPARTS(@Nam, @Thang, 1))
              AND n.NgayKetThuc >= DATEFROMPARTS(@Nam, @Thang, 1)
          )
      )
    GROUP BY d.MaDanhMuc, d.TenDanhMuc, d.BieuTuong
    ORDER BY SUM(ISNULL(chi.DaChi, 0)) DESC, SUM(c.HanMuc) DESC;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_NganSach_GetList]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- 1. LẤY DANH SÁCH NGÂN SÁCH CÓ TÍNH TOÁN CHI TIÊU THỰC TẾ
CREATE   PROCEDURE [dbo].[sp_NganSach_GetList]
    @MaNguoiDung INT,
    @Keyword NVARCHAR(100) = NULL,
    @StatusFilter VARCHAR(20) = NULL,     -- 'TAT_CA', 'BINH_THUONG', 'SAP_VUOT', 'DA_VUOT'
    @CycleFilter VARCHAR(20) = NULL,      -- 'TAT_CA', 'THANG', 'QUY', 'NAM'
    @Thang INT = NULL,
    @Nam INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        n.MaNganSach,
        c.MaChiTiet,
        n.MaNguoiDung,
        n.TenNganSach,
        c.MaDanhMuc,
        d.TenDanhMuc,
        ISNULL(d.BieuTuong, '🎯') AS BieuTuong,
        n.NgayBatDau,
        n.NgayKetThuc,
        c.HanMuc AS TongNganSach,
        ISNULL(chi.DaChi, 0) AS DaChiTieu,
        n.TrangThai,
        n.NgayTao
    FROM dbo.NganSach n
    JOIN dbo.ChiTietNganSach c ON n.MaNganSach = c.MaNganSach
    JOIN dbo.DanhMuc d ON c.MaDanhMuc = d.MaDanhMuc
    OUTER APPLY (
        SELECT SUM(g.SoTien) AS DaChi
        FROM dbo.GiaoDich g
        WHERE g.MaNguoiDung = @MaNguoiDung
          AND g.MaDanhMuc = c.MaDanhMuc
          AND g.LoaiGiaoDich = 'CHI'
          AND g.TrangThai = 1
          AND g.NgayGiaoDich >= CAST(n.NgayBatDau AS DATETIME)
          AND g.NgayGiaoDich < DATEADD(DAY, 1, CAST(n.NgayKetThuc AS DATETIME))
    ) chi
    WHERE n.MaNguoiDung = @MaNguoiDung
      AND n.TrangThai = 1
      AND (@Keyword IS NULL OR LTRIM(RTRIM(@Keyword)) = '' 
           OR n.TenNganSach LIKE N'%' + LTRIM(RTRIM(@Keyword)) + N'%' 
           OR d.TenDanhMuc LIKE N'%' + LTRIM(RTRIM(@Keyword)) + N'%')
      AND (
          @StatusFilter IS NULL OR @StatusFilter = 'TAT_CA' OR
          (@StatusFilter = 'DA_VUOT' AND ISNULL(chi.DaChi, 0) > c.HanMuc) OR
          (@StatusFilter = 'SAP_VUOT' AND c.HanMuc > 0 AND (ISNULL(chi.DaChi, 0) / NULLIF(c.HanMuc, 0)) >= 0.8 AND ISNULL(chi.DaChi, 0) <= c.HanMuc) OR
          (@StatusFilter = 'BINH_THUONG' AND (c.HanMuc = 0 OR (ISNULL(chi.DaChi, 0) / NULLIF(c.HanMuc, 0)) < 0.8))
      )
      AND (
          @CycleFilter IS NULL OR @CycleFilter = 'TAT_CA' OR
          (@CycleFilter = 'THANG' AND DATEDIFF(DAY, n.NgayBatDau, n.NgayKetThuc) BETWEEN 27 AND 32) OR
          (@CycleFilter = 'QUY' AND DATEDIFF(DAY, n.NgayBatDau, n.NgayKetThuc) BETWEEN 85 AND 95) OR
          (@CycleFilter = 'NAM' AND DATEDIFF(DAY, n.NgayBatDau, n.NgayKetThuc) >= 350)
      )
      AND (
          @Thang IS NULL OR @Nam IS NULL OR (
              n.NgayBatDau <= EOMONTH(DATEFROMPARTS(@Nam, @Thang, 1))
              AND n.NgayKetThuc >= DATEFROMPARTS(@Nam, @Thang, 1)
          )
      )
    ORDER BY 
        (ISNULL(chi.DaChi, 0) / NULLIF(c.HanMuc, 0)) DESC,
        n.NgayKetThuc ASC,
        n.MaNganSach DESC;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_NganSach_GetStatistics]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- 6. THỐNG KÊ NGÂN SÁCH TỔNG QUAN (STAT CARDS)
CREATE   PROCEDURE [dbo].[sp_NganSach_GetStatistics]
    @MaNguoiDung INT,
    @Thang INT = NULL,
    @Nam INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        ISNULL(SUM(c.HanMuc), 0) AS TongNganSach,
        ISNULL(SUM(chi.DaChi), 0) AS TongDaChi,
        ISNULL(SUM(CASE WHEN c.HanMuc > ISNULL(chi.DaChi, 0) THEN c.HanMuc - ISNULL(chi.DaChi, 0) ELSE 0 END), 0) AS TongConLai,
        COUNT(CASE WHEN ISNULL(chi.DaChi, 0) > c.HanMuc THEN 1 END) AS SoNganSachVuot,
        COUNT(CASE WHEN c.HanMuc > 0 AND (ISNULL(chi.DaChi, 0) / NULLIF(c.HanMuc, 0)) >= 0.8 AND ISNULL(chi.DaChi, 0) <= c.HanMuc THEN 1 END) AS SoNganSachSapVuot,
        COUNT(*) AS TongSoNganSach
    FROM dbo.NganSach n
    JOIN dbo.ChiTietNganSach c ON n.MaNganSach = c.MaNganSach
    OUTER APPLY (
        SELECT SUM(g.SoTien) AS DaChi
        FROM dbo.GiaoDich g
        WHERE g.MaNguoiDung = @MaNguoiDung
          AND g.MaDanhMuc = c.MaDanhMuc
          AND g.LoaiGiaoDich = 'CHI'
          AND g.TrangThai = 1
          AND g.NgayGiaoDich >= CAST(n.NgayBatDau AS DATETIME)
          AND g.NgayGiaoDich < DATEADD(DAY, 1, CAST(n.NgayKetThuc AS DATETIME))
    ) chi
    WHERE n.MaNguoiDung = @MaNguoiDung
      AND n.TrangThai = 1
      AND (
          @Thang IS NULL OR @Nam IS NULL OR (
              n.NgayBatDau <= EOMONTH(DATEFROMPARTS(@Nam, @Thang, 1))
              AND n.NgayKetThuc >= DATEFROMPARTS(@Nam, @Thang, 1)
          )
      );
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_NganSach_Insert]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- 3. TẠO NGÂN SÁCH MỚI (CÓ TRANSACTION)
CREATE   PROCEDURE [dbo].[sp_NganSach_Insert]
    @MaNguoiDung INT,
    @TenNganSach NVARCHAR(100),
    @MaDanhMuc INT,
    @NgayBatDau DATE,
    @NgayKetThuc DATE,
    @HanMuc DECIMAL(18,2),
    @NewMaNganSach INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF @MaNguoiDung <= 0 OR NOT EXISTS (SELECT 1 FROM dbo.NguoiDung WHERE MaNguoiDung = @MaNguoiDung)
    BEGIN
        RAISERROR(N'Người dùng không hợp lệ hoặc không tồn tại.', 16, 1);
        RETURN;
    END

    IF @TenNganSach IS NULL OR LTRIM(RTRIM(@TenNganSach)) = ''
    BEGIN
        RAISERROR(N'Tên ngân sách không được để trống.', 16, 1);
        RETURN;
    END

    SET @TenNganSach = LTRIM(RTRIM(@TenNganSach));

    IF @HanMuc <= 0
    BEGIN
        RAISERROR(N'Hạn mức ngân sách phải lớn hơn 0.', 16, 1);
        RETURN;
    END

    IF @NgayBatDau > @NgayKetThuc
    BEGIN
        RAISERROR(N'Ngày bắt đầu không được sau ngày kết thúc.', 16, 1);
        RETURN;
    END

    IF @MaDanhMuc <= 0 OR NOT EXISTS (
        SELECT 1 FROM dbo.DanhMuc 
        WHERE MaDanhMuc = @MaDanhMuc 
          AND (MaNguoiDung = @MaNguoiDung OR MaNguoiDung IS NULL)
          AND TrangThai = 1
    )
    BEGIN
        RAISERROR(N'Danh mục chi tiêu không tồn tại hoặc đã bị vô hiệu hóa.', 16, 1);
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        IF EXISTS (
            SELECT 1 
            FROM dbo.NganSach n WITH (UPDLOCK, HOLDLOCK)
            JOIN dbo.ChiTietNganSach c ON n.MaNganSach = c.MaNganSach
            WHERE n.MaNguoiDung = @MaNguoiDung
              AND c.MaDanhMuc = @MaDanhMuc
              AND n.TrangThai = 1
              AND n.NgayBatDau <= @NgayKetThuc
              AND n.NgayKetThuc >= @NgayBatDau
        )
        BEGIN
            RAISERROR(N'Đã tồn tại ngân sách cho danh mục này trong khoảng thời gian trùng lặp.', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        INSERT INTO dbo.NganSach (
            MaNguoiDung,
            TenNganSach,
            NgayBatDau,
            NgayKetThuc,
            TongNganSach,
            NgayTao,
            TrangThai
        )
        VALUES (
            @MaNguoiDung,
            @TenNganSach,
            @NgayBatDau,
            @NgayKetThuc,
            @HanMuc,
            GETDATE(),
            1
        );

        SET @NewMaNganSach = SCOPE_IDENTITY();

        INSERT INTO dbo.ChiTietNganSach (
            MaNganSach,
            MaDanhMuc,
            HanMuc
        )
        VALUES (
            @NewMaNganSach,
            @MaDanhMuc,
            @HanMuc
        );

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_NganSach_Update]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- 4. CẬP NHẬT NGÂN SÁCH (CÓ TRANSACTION)
CREATE   PROCEDURE [dbo].[sp_NganSach_Update]
    @MaNganSach INT,
    @MaNguoiDung INT,
    @TenNganSach NVARCHAR(100),
    @MaDanhMuc INT,
    @NgayBatDau DATE,
    @NgayKetThuc DATE,
    @HanMuc DECIMAL(18,2)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.NganSach WHERE MaNganSach = @MaNganSach AND MaNguoiDung = @MaNguoiDung AND TrangThai = 1)
    BEGIN
        RAISERROR(N'Ngân sách không tồn tại hoặc bạn không có quyền chỉnh sửa.', 16, 1);
        RETURN;
    END

    IF @TenNganSach IS NULL OR LTRIM(RTRIM(@TenNganSach)) = ''
    BEGIN
        RAISERROR(N'Tên ngân sách không được để trống.', 16, 1);
        RETURN;
    END

    SET @TenNganSach = LTRIM(RTRIM(@TenNganSach));

    IF @HanMuc <= 0
    BEGIN
        RAISERROR(N'Hạn mức ngân sách phải lớn hơn 0.', 16, 1);
        RETURN;
    END

    IF @NgayBatDau > @NgayKetThuc
    BEGIN
        RAISERROR(N'Ngày bắt đầu không được sau ngày kết thúc.', 16, 1);
        RETURN;
    END

    IF @MaDanhMuc <= 0 OR NOT EXISTS (
        SELECT 1 FROM dbo.DanhMuc 
        WHERE MaDanhMuc = @MaDanhMuc 
          AND (MaNguoiDung = @MaNguoiDung OR MaNguoiDung IS NULL)
          AND TrangThai = 1
    )
    BEGIN
        RAISERROR(N'Danh mục chi tiêu không tồn tại hoặc đã bị vô hiệu hóa.', 16, 1);
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        IF EXISTS (
            SELECT 1 
            FROM dbo.NganSach n WITH (UPDLOCK, HOLDLOCK)
            JOIN dbo.ChiTietNganSach c ON n.MaNganSach = c.MaNganSach
            WHERE n.MaNguoiDung = @MaNguoiDung
              AND n.MaNganSach <> @MaNganSach
              AND c.MaDanhMuc = @MaDanhMuc
              AND n.TrangThai = 1
              AND n.NgayBatDau <= @NgayKetThuc
              AND n.NgayKetThuc >= @NgayBatDau
        )
        BEGIN
            RAISERROR(N'Đã tồn tại ngân sách khác cho danh mục này trong khoảng thời gian trùng lặp.', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        UPDATE dbo.NganSach
        SET TenNganSach = @TenNganSach,
            NgayBatDau = @NgayBatDau,
            NgayKetThuc = @NgayKetThuc,
            TongNganSach = @HanMuc
        WHERE MaNganSach = @MaNganSach AND MaNguoiDung = @MaNguoiDung;

        IF EXISTS (SELECT 1 FROM dbo.ChiTietNganSach WHERE MaNganSach = @MaNganSach)
        BEGIN
            UPDATE dbo.ChiTietNganSach
            SET MaDanhMuc = @MaDanhMuc,
                HanMuc = @HanMuc
            WHERE MaNganSach = @MaNganSach;
        END
        ELSE
        BEGIN
            INSERT INTO dbo.ChiTietNganSach (MaNganSach, MaDanhMuc, HanMuc)
            VALUES (@MaNganSach, @MaDanhMuc, @HanMuc);
        END

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_NguoiDung_CapNhatThongTin]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_NguoiDung_CapNhatThongTin] @MaNguoiDung INT, @HoTen NVARCHAR(100), @Email VARCHAR(100), @SoDienThoai VARCHAR(20) = NULL AS BEGIN SET NOCOUNT ON; IF EXISTS(SELECT 1 FROM dbo.NguoiDung WHERE Email = @Email AND MaNguoiDung <> @MaNguoiDung) BEGIN SELECT 0 AS Success, N'Email đã được sử dụng bởi một tài khoản khác.' AS Message; RETURN; END; UPDATE dbo.NguoiDung SET HoTen = @HoTen, Email = @Email, SoDienThoai = @SoDienThoai WHERE MaNguoiDung = @MaNguoiDung; SELECT 1 AS Success, N'Cập nhật thông tin thành công.' AS Message; END;
GO
/****** Object:  StoredProcedure [dbo].[sp_NguoiDung_DangKy]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================================
-- 3. STORED PROCEDURE: dbo.sp_NguoiDung_DangKy
-- Nghiệp vụ: Kiểm tra trùng email, tạo tài khoản mới với IDENTITY tự tăng
-- ======================================================================================
CREATE   PROCEDURE [dbo].[sp_NguoiDung_DangKy]
    @HoTen NVARCHAR(100),
    @Email VARCHAR(100),
    @MatKhau VARCHAR(255),
    @SoDienThoai VARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        -- Kiểm tra email đã được đăng ký chưa
        IF EXISTS (SELECT 1 FROM dbo.NguoiDung WHERE Email = @Email)
        BEGIN
            SELECT 
                0 AS Success,
                N'Email đã được sử dụng bởi một tài khoản khác.' AS Message,
                CAST(0 AS INT) AS MaNguoiDung;
            RETURN;
        END

        -- Chèn người dùng mới với TrangThai = 1 và NgayTao = GETDATE()
        INSERT INTO dbo.NguoiDung (HoTen, Email, MatKhau, SoDienThoai, NgayTao, TrangThai)
        VALUES (@HoTen, @Email, @MatKhau, @SoDienThoai, GETDATE(), 1);

        DECLARE @NewId INT = SCOPE_IDENTITY();

        SELECT 
            1 AS Success,
            N'Đăng ký tài khoản thành công.' AS Message,
            @NewId AS MaNguoiDung;
    END TRY
    BEGIN CATCH
        SELECT 
            0 AS Success,
            ERROR_MESSAGE() AS Message,
            CAST(0 AS INT) AS MaNguoiDung;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[sp_NguoiDung_DangNhap]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================================
-- 2. STORED PROCEDURE: dbo.sp_NguoiDung_DangNhap
-- Nghiệp vụ: Kiểm tra email, trạng thái tài khoản và trả về thông tin người dùng
-- ======================================================================================
CREATE   PROCEDURE [dbo].[sp_NguoiDung_DangNhap]
    @Email VARCHAR(100),
    @MatKhau VARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        -- 1. Kiểm tra email có tồn tại không
        IF NOT EXISTS (SELECT 1 FROM dbo.NguoiDung WHERE Email = @Email)
        BEGIN
            SELECT 
                0 AS Success,
                N'Email không tồn tại trong hệ thống.' AS Message,
                CAST(0 AS INT) AS MaNguoiDung,
                CAST('' AS NVARCHAR(100)) AS HoTen,
                CAST('' AS VARCHAR(100)) AS Email,
                CAST('' AS VARCHAR(255)) AS MatKhau,
                CAST('' AS VARCHAR(20)) AS SoDienThoai,
                CAST(0 AS BIT) AS TrangThai;
            RETURN;
        END

        -- 2. Trả về thông tin người dùng để tầng BUS xác thực hash mật khẩu an toàn
        SELECT 
            1 AS Success,
            N'Tìm thấy thông tin tài khoản.' AS Message,
            MaNguoiDung,
            HoTen,
            Email,
            MatKhau,
            SoDienThoai,
            TrangThai
        FROM dbo.NguoiDung
        WHERE Email = @Email;
    END TRY
    BEGIN CATCH
        SELECT 
            0 AS Success,
            ERROR_MESSAGE() AS Message,
            CAST(0 AS INT) AS MaNguoiDung,
            CAST('' AS NVARCHAR(100)) AS HoTen,
            CAST('' AS VARCHAR(100)) AS Email,
            CAST('' AS VARCHAR(255)) AS MatKhau,
            CAST('' AS VARCHAR(20)) AS SoDienThoai,
            CAST(0 AS BIT) AS TrangThai;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[sp_NguoiDung_DatLaiMatKhau]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================================
-- 7. STORED PROCEDURE: dbo.sp_NguoiDung_DatLaiMatKhau
-- Nghiệp vụ: Kiểm tra OTP hợp lệ và đổi mật khẩu trong Transaction
-- ======================================================================================
CREATE   PROCEDURE [dbo].[sp_NguoiDung_DatLaiMatKhau]
    @Email VARCHAR(100),
    @OTPHash VARCHAR(128),
    @MatKhauMoi VARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        DECLARE @MaNguoiDung INT;
        DECLARE @MaToken INT;
        DECLARE @DbOTPHash VARCHAR(128);
        DECLARE @ThoiGianHetHan DATETIME;
        DECLARE @DaSuDung BIT;

        SELECT @MaNguoiDung = MaNguoiDung 
        FROM dbo.NguoiDung 
        WHERE Email = @Email;

        IF @MaNguoiDung IS NULL
        BEGIN
            SELECT 0 AS Success, N'Email không tồn tại trong hệ thống.' AS Message;
            RETURN;
        END

        SELECT TOP 1 
            @MaToken = MaToken,
            @DbOTPHash = OTPHash,
            @ThoiGianHetHan = ThoiGianHetHan,
            @DaSuDung = DaSuDung
        FROM dbo.PasswordResetToken
        WHERE MaNguoiDung = @MaNguoiDung
        ORDER BY ThoiGianTao DESC;

        IF @MaToken IS NULL OR @DaSuDung = 1 OR @DbOTPHash <> @OTPHash OR @ThoiGianHetHan < GETDATE()
        BEGIN
            SELECT 0 AS Success, N'Yêu cầu đặt lại mật khẩu không hợp lệ hoặc đã hết hạn.' AS Message;
            RETURN;
        END

        BEGIN TRANSACTION;

        -- Cập nhật mật khẩu mới
        UPDATE dbo.NguoiDung
        SET MatKhau = @MatKhauMoi
        WHERE MaNguoiDung = @MaNguoiDung;

        -- Đánh dấu OTP đã sử dụng để không cho phép dùng lại
        UPDATE dbo.PasswordResetToken
        SET DaSuDung = 1
        WHERE MaToken = @MaToken;

        COMMIT TRANSACTION;

        SELECT 1 AS Success, N'Đặt lại mật khẩu thành công.' AS Message;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        SELECT 0 AS Success, ERROR_MESSAGE() AS Message;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[sp_NguoiDung_DoiMatKhau]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_NguoiDung_DoiMatKhau] @MaNguoiDung INT, @MatKhauMoi VARCHAR(255) AS BEGIN SET NOCOUNT ON; UPDATE dbo.NguoiDung SET MatKhau = @MatKhauMoi WHERE MaNguoiDung = @MaNguoiDung; SELECT 1 AS Success, N'Đổi mật khẩu thành công.' AS Message; END;
GO
/****** Object:  StoredProcedure [dbo].[sp_NguoiDung_KiemTraEmail]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================================
-- 4. STORED PROCEDURE: dbo.sp_NguoiDung_KiemTraEmail
-- Nghiệp vụ: Kiểm tra email có tồn tại và đang hoạt động hay không
-- ======================================================================================
CREATE   PROCEDURE [dbo].[sp_NguoiDung_KiemTraEmail]
    @Email VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.NguoiDung WHERE Email = @Email)
    BEGIN
        SELECT 
            1 AS ExistsUser,
            MaNguoiDung,
            HoTen,
            Email,
            TrangThai
        FROM dbo.NguoiDung
        WHERE Email = @Email;
    END
    ELSE
    BEGIN
        SELECT 
            0 AS ExistsUser,
            CAST(0 AS INT) AS MaNguoiDung,
            CAST('' AS NVARCHAR(100)) AS HoTen,
            CAST('' AS VARCHAR(100)) AS Email,
            CAST(0 AS BIT) AS TrangThai;
    END
END
GO
/****** Object:  StoredProcedure [dbo].[sp_NguoiDung_LayThongTin]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_NguoiDung_LayThongTin] @MaNguoiDung INT AS SELECT 1 AS Success, N'OK' AS Message, MaNguoiDung, HoTen, Email, MatKhau, SoDienThoai, NgayTao, TrangThai FROM dbo.NguoiDung WHERE MaNguoiDung = @MaNguoiDung;
GO
/****** Object:  StoredProcedure [dbo].[sp_NguoiDung_TaoMaDatLaiMatKhau]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================================
-- 5. STORED PROCEDURE: dbo.sp_NguoiDung_TaoMaDatLaiMatKhau
-- Nghiệp vụ: Vô hiệu hóa OTP cũ và lưu mã băm OTP mới cùng thời gian hết hạn
-- ======================================================================================
CREATE   PROCEDURE [dbo].[sp_NguoiDung_TaoMaDatLaiMatKhau]
    @MaNguoiDung INT,
    @OTPHash VARCHAR(128),
    @ThoiGianHetHan DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        -- Hủy các OTP chưa dùng trước đó của người dùng
        UPDATE dbo.PasswordResetToken
        SET DaSuDung = 1
        WHERE MaNguoiDung = @MaNguoiDung AND DaSuDung = 0;

        -- Tạo bản ghi token mới
        INSERT INTO dbo.PasswordResetToken (
            MaNguoiDung,
            OTPHash,
            ThoiGianTao,
            ThoiGianHetHan,
            DaSuDung,
            SoLanNhap
        )
        VALUES (
            @MaNguoiDung,
            @OTPHash,
            GETDATE(),
            @ThoiGianHetHan,
            0,
            0
        );

        COMMIT TRANSACTION;

        SELECT 1 AS Success, N'Tạo mã xác thực OTP thành công.' AS Message;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        SELECT 0 AS Success, ERROR_MESSAGE() AS Message;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[sp_NguoiDung_XacThucOTP]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================================
-- 6. STORED PROCEDURE: dbo.sp_NguoiDung_XacThucOTP
-- Nghiệp vụ: So khớp mã OTP băm, kiểm tra thời hạn và số lần thử
-- ======================================================================================
CREATE   PROCEDURE [dbo].[sp_NguoiDung_XacThucOTP]
    @Email VARCHAR(100),
    @OTPHash VARCHAR(128)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        DECLARE @MaNguoiDung INT;
        DECLARE @MaToken INT;
        DECLARE @DbOTPHash VARCHAR(128);
        DECLARE @ThoiGianHetHan DATETIME;
        DECLARE @DaSuDung BIT;
        DECLARE @SoLanNhap INT;

        SELECT @MaNguoiDung = MaNguoiDung 
        FROM dbo.NguoiDung 
        WHERE Email = @Email;

        IF @MaNguoiDung IS NULL
        BEGIN
            SELECT 0 AS Success, N'Email không tồn tại trong hệ thống.' AS Message;
            RETURN;
        END

        -- Lấy mã OTP mới nhất
        SELECT TOP 1 
            @MaToken = MaToken,
            @DbOTPHash = OTPHash,
            @ThoiGianHetHan = ThoiGianHetHan,
            @DaSuDung = DaSuDung,
            @SoLanNhap = SoLanNhap
        FROM dbo.PasswordResetToken
        WHERE MaNguoiDung = @MaNguoiDung
        ORDER BY ThoiGianTao DESC;

        IF @MaToken IS NULL
        BEGIN
            SELECT 0 AS Success, N'Chưa có yêu cầu mã OTP nào cho tài khoản này.' AS Message;
            RETURN;
        END

        IF @DaSuDung = 1
        BEGIN
            SELECT 0 AS Success, N'Mã OTP này đã được sử dụng. Vui lòng yêu cầu mã mới.' AS Message;
            RETURN;
        END

        IF @ThoiGianHetHan < GETDATE()
        BEGIN
            SELECT 0 AS Success, N'Mã OTP đã hết hạn. Vui lòng yêu cầu mã mới.' AS Message;
            RETURN;
        END

        IF @SoLanNhap >= 5
        BEGIN
            SELECT 0 AS Success, N'Mã OTP đã bị khóa do nhập sai quá 5 lần. Vui lòng yêu cầu mã mới.' AS Message;
            RETURN;
        END

        -- Tăng số lần thử
        UPDATE dbo.PasswordResetToken
        SET SoLanNhap = SoLanNhap + 1
        WHERE MaToken = @MaToken;

        -- So khớp mã băm
        IF @DbOTPHash <> @OTPHash
        BEGIN
            SELECT 0 AS Success, N'Mã OTP không chính xác. Vui lòng kiểm tra lại.' AS Message;
            RETURN;
        END

        -- Hợp lệ
        SELECT 1 AS Success, N'Xác thực mã OTP thành công.' AS Message;
    END TRY
    BEGIN CATCH
        SELECT 0 AS Success, ERROR_MESSAGE() AS Message;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[sp_NguoiDung_XoaTaiKhoan]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_NguoiDung_XoaTaiKhoan] @MaNguoiDung INT AS BEGIN SET NOCOUNT ON; UPDATE dbo.NguoiDung SET TrangThai = 0 WHERE MaNguoiDung = @MaNguoiDung; SELECT 1 AS Success, N'Vô hiệu hóa tài khoản thành công.' AS Message; END;
GO
/****** Object:  StoredProcedure [dbo].[sp_TaiKhoan_Delete]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_TaiKhoan_Delete]
    @MaNguoiDung INT,
    @MaTaiKhoan INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Kiểm tra tồn tại và quyền sở hữu
    IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung)
    BEGIN
        THROW 50006, N'Tài khoản không tồn tại hoặc bạn không có quyền xóa.', 1;
        RETURN;
    END

    -- Kiểm tra ràng buộc GiaoDich
    IF EXISTS (SELECT 1 FROM dbo.GiaoDich WHERE MaTaiKhoan = @MaTaiKhoan)
    BEGIN
        THROW 50007, N'Không thể xóa tài khoản đã có lịch sử giao dịch. Bạn có thể chọn khóa tài khoản thay thế.', 1;
        RETURN;
    END

    -- Kiểm tra ràng buộc ChuyenTien
    IF EXISTS (SELECT 1 FROM dbo.ChuyenTien WHERE TaiKhoanNguon = @MaTaiKhoan OR TaiKhoanDich = @MaTaiKhoan)
    BEGIN
        THROW 50008, N'Không thể xóa tài khoản đã có dữ liệu chuyển tiền liên quan.', 1;
        RETURN;
    END

    -- Kiểm tra ràng buộc GiaoDichDinhKy
    IF EXISTS (SELECT 1 FROM dbo.GiaoDichDinhKy WHERE MaTaiKhoan = @MaTaiKhoan)
    BEGIN
        THROW 50009, N'Không thể xóa tài khoản đang được sử dụng trong giao dịch định kỳ.', 1;
        RETURN;
    END

    -- Thực hiện xóa
    DELETE FROM dbo.TaiKhoanTaiChinh
    WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;

    SELECT 1 AS KetQua;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_TaiKhoan_GetById]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_TaiKhoan_GetById]
    @MaNguoiDung INT,
    @MaTaiKhoan INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        MaTaiKhoan,
        MaNguoiDung,
        TenTaiKhoan,
        LoaiTaiKhoan,
        TenNganHang,
        SoTaiKhoan,
        SoDu,
        LoaiTien,
        NgayTao,
        TrangThai
    FROM dbo.TaiKhoanTaiChinh
    WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_TaiKhoan_GetByUser]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_TaiKhoan_GetByUser]
    @MaNguoiDung INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        MaTaiKhoan,
        MaNguoiDung,
        TenTaiKhoan,
        LoaiTaiKhoan,
        TenNganHang,
        SoTaiKhoan,
        SoDu,
        LoaiTien,
        NgayTao,
        TrangThai
    FROM dbo.TaiKhoanTaiChinh
    WHERE MaNguoiDung = @MaNguoiDung
    ORDER BY TrangThai DESC, NgayTao DESC;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_TaiKhoan_GetTongSoDu]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_TaiKhoan_GetTongSoDu]
    @MaNguoiDung INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        ISNULL(SUM(CASE WHEN TrangThai = 1 THEN SoDu ELSE 0 END), 0) AS TongSoDu,
        COUNT(CASE WHEN TrangThai = 1 THEN 1 END) AS SoTaiKhoan,
        ISNULL(SUM(CASE WHEN TrangThai = 1 AND (LoaiTaiKhoan = N'Tien mat' OR LoaiTaiKhoan = N'Tiền mặt') THEN SoDu ELSE 0 END), 0) AS SoDuTienMat,
        ISNULL(SUM(CASE WHEN TrangThai = 1 AND (LoaiTaiKhoan = N'Ngan hang' OR LoaiTaiKhoan = N'Ngân hàng') THEN SoDu ELSE 0 END), 0) AS SoDuNganHang,
        ISNULL(SUM(CASE WHEN TrangThai = 1 AND (LoaiTaiKhoan = N'Vi dien tu' OR LoaiTaiKhoan = N'Ví điện tử') THEN SoDu ELSE 0 END), 0) AS SoDuViDienTu
    FROM dbo.TaiKhoanTaiChinh
    WHERE MaNguoiDung = @MaNguoiDung;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_TaiKhoan_Insert]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_TaiKhoan_Insert]
    @MaNguoiDung INT,
    @TenTaiKhoan NVARCHAR(100),
    @LoaiTaiKhoan NVARCHAR(50),
    @TenNganHang NVARCHAR(100) = NULL,
    @SoTaiKhoan VARCHAR(30) = NULL,
    @SoDu DECIMAL(18, 2) = 0,
    @LoaiTien VARCHAR(10) = 'VND',
    @TrangThai BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    -- Kiểm tra người dùng
    IF NOT EXISTS (SELECT 1 FROM dbo.NguoiDung WHERE MaNguoiDung = @MaNguoiDung)
    BEGIN
        THROW 50001, N'Người dùng không tồn tại.', 1;
        RETURN;
    END

    -- Kiểm tra tên tài khoản
    IF @TenTaiKhoan IS NULL OR RTRIM(LTRIM(@TenTaiKhoan)) = ''
    BEGIN
        THROW 50002, N'Tên tài khoản không được để trống.', 1;
        RETURN;
    END

    -- Kiểm tra số dư ban đầu
    IF @SoDu < 0
    BEGIN
        THROW 50003, N'Số dư ban đầu không được nhỏ hơn 0.', 1;
        RETURN;
    END

    -- Chuẩn hóa tên ngân hàng / số tài khoản nếu là tiền mặt
    IF @LoaiTaiKhoan IN (N'Tien mat', N'Tiền mặt')
    BEGIN
        SET @TenNganHang = NULL;
        SET @SoTaiKhoan = NULL;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        -- Thêm tài khoản
        INSERT INTO dbo.TaiKhoanTaiChinh
        (
            MaNguoiDung,
            TenTaiKhoan,
            LoaiTaiKhoan,
            TenNganHang,
            SoTaiKhoan,
            SoDu,
            LoaiTien,
            NgayTao,
            TrangThai
        )
        VALUES
        (
            @MaNguoiDung,
            LTRIM(RTRIM(@TenTaiKhoan)),
            @LoaiTaiKhoan,
            @TenNganHang,
            @SoTaiKhoan,
            @SoDu,
            ISNULL(@LoaiTien, 'VND'),
            GETDATE(),
            ISNULL(@TrangThai, 1)
        );

        DECLARE @NewMaTaiKhoan INT = SCOPE_IDENTITY();

        -- Nếu số dư ban đầu > 0, ghi nhận 1 giao dịch THU ban đầu
        IF @SoDu > 0
        BEGIN
            DECLARE @MaDanhMucThu INT = NULL;

            -- Tìm danh mục thu có sẵn của user
            SELECT TOP 1 @MaDanhMucThu = MaDanhMuc
            FROM dbo.DanhMuc
            WHERE MaNguoiDung = @MaNguoiDung AND Loai = 'THU' AND TrangThai = 1
            ORDER BY MaDanhMuc ASC;

            -- Nếu chưa có, tạo danh mục 'Số dư ban đầu'
            IF @MaDanhMucThu IS NULL
            BEGIN
                INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, Loai, NhomDanhMuc, BieuTuong, TrangThai)
                VALUES (@MaNguoiDung, N'Số dư ban đầu', 'THU', 'KHAC', 'SO_DU', 1);

                SET @MaDanhMucThu = SCOPE_IDENTITY();
            END

            INSERT INTO dbo.GiaoDich
            (
                MaNguoiDung,
                MaTaiKhoan,
                MaDanhMuc,
                SoTien,
                LoaiGiaoDich,
                NoiDung,
                NgayGiaoDich,
                Nguon,
                NgayTao,
                TrangThai
            )
            VALUES
            (
                @MaNguoiDung,
                @NewMaTaiKhoan,
                @MaDanhMucThu,
                @SoDu,
                'THU',
                N'Số dư ban đầu khi khởi tạo tài khoản ' + @TenTaiKhoan,
                GETDATE(),
                'NHAP_TAY',
                GETDATE(),
                1
            );
        END

        COMMIT TRANSACTION;

        -- Trả về tài khoản vừa tạo
        SELECT 
            MaTaiKhoan,
            MaNguoiDung,
            TenTaiKhoan,
            LoaiTaiKhoan,
            TenNganHang,
            SoTaiKhoan,
            SoDu,
            LoaiTien,
            NgayTao,
            TrangThai
        FROM dbo.TaiKhoanTaiChinh
        WHERE MaTaiKhoan = @NewMaTaiKhoan;

    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_TaiKhoan_NapTien]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_TaiKhoan_NapTien]
    @MaNguoiDung INT,
    @MaTaiKhoan INT,
    @SoTien DECIMAL(18, 2),
    @GhiChu NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- Validation
    IF @SoTien IS NULL OR @SoTien <= 0
    BEGIN
        THROW 50010, N'Số tiền nạp phải lớn hơn 0.', 1;
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung)
    BEGIN
        THROW 50011, N'Tài khoản không tồn tại hoặc bạn không có quyền nạp tiền vào tài khoản này.', 1;
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan = @MaTaiKhoan AND TrangThai = 0)
    BEGIN
        THROW 50012, N'Tài khoản hiện đang bị khóa, không thể thực hiện giao dịch nạp tiền.', 1;
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        -- 1. Cập nhật số dư tài khoản
        UPDATE dbo.TaiKhoanTaiChinh
        SET SoDu = SoDu + @SoTien
        WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;

        -- 2. Tìm danh mục thu thích hợp
        DECLARE @MaDanhMucThu INT = NULL;

        SELECT TOP 1 @MaDanhMucThu = MaDanhMuc
        FROM dbo.DanhMuc
        WHERE MaNguoiDung = @MaNguoiDung AND Loai = 'THU' AND TrangThai = 1
        ORDER BY CASE WHEN TenDanhMuc LIKE N'%Nạp tiền%' OR TenDanhMuc LIKE N'%Nap tien%' THEN 1 ELSE 2 END, MaDanhMuc ASC;

        IF @MaDanhMucThu IS NULL
        BEGIN
            INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, Loai, NhomDanhMuc, BieuTuong, TrangThai)
            VALUES (@MaNguoiDung, N'Nạp tiền', 'THU', 'KHAC', 'SO_DU', 1);

            SET @MaDanhMucThu = SCOPE_IDENTITY();
        END

        -- 3. Tạo bản ghi giao dịch
        INSERT INTO dbo.GiaoDich
        (
            MaNguoiDung,
            MaTaiKhoan,
            MaDanhMuc,
            SoTien,
            LoaiGiaoDich,
            NoiDung,
            NgayGiaoDich,
            Nguon,
            NgayTao,
            TrangThai
        )
        VALUES
        (
            @MaNguoiDung,
            @MaTaiKhoan,
            @MaDanhMucThu,
            @SoTien,
            'THU',
            ISNULL(@GhiChu, N'Nạp tiền vào tài khoản'),
            GETDATE(),
            'NHAP_TAY',
            GETDATE(),
            1
        );

        COMMIT TRANSACTION;

        -- Trả về số dư mới và thông tin tài khoản
        SELECT 
            MaTaiKhoan,
            MaNguoiDung,
            TenTaiKhoan,
            LoaiTaiKhoan,
            TenNganHang,
            SoTaiKhoan,
            SoDu,
            LoaiTien,
            NgayTao,
            TrangThai
        FROM dbo.TaiKhoanTaiChinh
        WHERE MaTaiKhoan = @MaTaiKhoan;

    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_TaiKhoan_RutTien]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_TaiKhoan_RutTien]
    @MaNguoiDung INT,
    @MaTaiKhoan INT,
    @SoTien DECIMAL(18, 2),
    @GhiChu NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- Validation
    IF @SoTien IS NULL OR @SoTien <= 0
    BEGIN
        THROW 50013, N'Số tiền rút phải lớn hơn 0.', 1;
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung)
    BEGIN
        THROW 50014, N'Tài khoản không tồn tại hoặc bạn không có quyền rút tiền từ tài khoản này.', 1;
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan = @MaTaiKhoan AND TrangThai = 0)
    BEGIN
        THROW 50015, N'Tài khoản hiện đang bị khóa, không thể thực hiện giao dịch rút tiền.', 1;
        RETURN;
    END

    -- Kiểm tra số dư đủ để rút
    DECLARE @SoDuHienTai DECIMAL(18, 2);
    SELECT @SoDuHienTai = SoDu 
    FROM dbo.TaiKhoanTaiChinh 
    WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;

    IF @SoDuHienTai < @SoTien
    BEGIN
        THROW 50016, N'Số dư tài khoản không đủ.', 1;
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        -- 1. Cập nhật giảm số dư
        UPDATE dbo.TaiKhoanTaiChinh
        SET SoDu = SoDu - @SoTien
        WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;

        -- 2. Tìm danh mục chi thích hợp
        DECLARE @MaDanhMucChi INT = NULL;

        SELECT TOP 1 @MaDanhMucChi = MaDanhMuc
        FROM dbo.DanhMuc
        WHERE MaNguoiDung = @MaNguoiDung AND Loai = 'CHI' AND TrangThai = 1
        ORDER BY CASE WHEN TenDanhMuc LIKE N'%Rút tiền%' OR TenDanhMuc LIKE N'%Rut tien%' THEN 1 ELSE 2 END, MaDanhMuc ASC;

        IF @MaDanhMucChi IS NULL
        BEGIN
            INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, Loai, NhomDanhMuc, BieuTuong, TrangThai)
            VALUES (@MaNguoiDung, N'Rút tiền', 'CHI', 'KHAC', 'RUT_TIEN', 1);

            SET @MaDanhMucChi = SCOPE_IDENTITY();
        END

        -- 3. Tạo bản ghi giao dịch
        INSERT INTO dbo.GiaoDich
        (
            MaNguoiDung,
            MaTaiKhoan,
            MaDanhMuc,
            SoTien,
            LoaiGiaoDich,
            NoiDung,
            NgayGiaoDich,
            Nguon,
            NgayTao,
            TrangThai
        )
        VALUES
        (
            @MaNguoiDung,
            @MaTaiKhoan,
            @MaDanhMucChi,
            @SoTien,
            'CHI',
            ISNULL(@GhiChu, N'Rút tiền từ tài khoản'),
            GETDATE(),
            'NHAP_TAY',
            GETDATE(),
            1
        );

        COMMIT TRANSACTION;

        -- Trả về số dư mới và thông tin tài khoản
        SELECT 
            MaTaiKhoan,
            MaNguoiDung,
            TenTaiKhoan,
            LoaiTaiKhoan,
            TenNganHang,
            SoTaiKhoan,
            SoDu,
            LoaiTien,
            NgayTao,
            TrangThai
        FROM dbo.TaiKhoanTaiChinh
        WHERE MaTaiKhoan = @MaTaiKhoan;

    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_TaiKhoan_Update]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_TaiKhoan_Update]
    @MaNguoiDung INT,
    @MaTaiKhoan INT,
    @TenTaiKhoan NVARCHAR(100),
    @LoaiTaiKhoan NVARCHAR(50),
    @TenNganHang NVARCHAR(100) = NULL,
    @SoTaiKhoan VARCHAR(30) = NULL,
    @TrangThai BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    -- Kiểm tra quyền sở hữu và tồn tại
    IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung)
    BEGIN
        THROW 50004, N'Tài khoản không tồn tại hoặc bạn không có quyền cập nhật.', 1;
        RETURN;
    END

    -- Kiểm tra tên
    IF @TenTaiKhoan IS NULL OR RTRIM(LTRIM(@TenTaiKhoan)) = ''
    BEGIN
        THROW 50005, N'Tên tài khoản không được để trống.', 1;
        RETURN;
    END

    -- Chuẩn hóa tên ngân hàng / số tài khoản nếu là tiền mặt
    IF @LoaiTaiKhoan IN (N'Tien mat', N'Tiền mặt')
    BEGIN
        SET @TenNganHang = NULL;
        SET @SoTaiKhoan = NULL;
    END

    UPDATE dbo.TaiKhoanTaiChinh
    SET 
        TenTaiKhoan = LTRIM(RTRIM(@TenTaiKhoan)),
        LoaiTaiKhoan = @LoaiTaiKhoan,
        TenNganHang = @TenNganHang,
        SoTaiKhoan = @SoTaiKhoan,
        TrangThai = ISNULL(@TrangThai, 1)
    WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;

    -- Trả về dữ liệu sau update
    SELECT 
        MaTaiKhoan,
        MaNguoiDung,
        TenTaiKhoan,
        LoaiTaiKhoan,
        TenNganHang,
        SoTaiKhoan,
        SoDu,
        LoaiTien,
        NgayTao,
        TrangThai
    FROM dbo.TaiKhoanTaiChinh
    WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_ThongBao_Delete]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_ThongBao_Delete]
    @MaThongBao BIGINT,
    @MaNguoiDung INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.ThongBao
    SET DaXoa = 1
    WHERE MaThongBao = @MaThongBao AND MaNguoiDung = @MaNguoiDung;
    SELECT @@ROWCOUNT AS RowsAffected;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_ThongBao_GetCounts]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_ThongBao_GetCounts]
    @MaNguoiDung INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        ISNULL(SUM(CASE WHEN DaDoc = 0 THEN 1 ELSE 0 END), 0) AS TongChuaDoc,
        ISNULL(SUM(CASE WHEN DaDoc = 0 AND LoaiThongBao = 'NGAN_SACH' THEN 1 ELSE 0 END), 0) AS ChuaDocNganSach,
        ISNULL(SUM(CASE WHEN DaDoc = 0 AND LoaiThongBao = 'MUC_TIEU' THEN 1 ELSE 0 END), 0) AS ChuaDocMucTieu,
        ISNULL(SUM(CASE WHEN DaDoc = 0 AND LoaiThongBao = 'DINH_KY' THEN 1 ELSE 0 END), 0) AS ChuaDocDinhKy,
        ISNULL(SUM(CASE WHEN DaDoc = 0 AND LoaiThongBao = 'GOI_Y_AI' THEN 1 ELSE 0 END), 0) AS ChuaDocGoiYAI,
        ISNULL(SUM(CASE WHEN DaDoc = 0 AND LoaiThongBao = 'CANH_BAO' THEN 1 ELSE 0 END), 0) AS ChuaDocCanhBao,
        ISNULL(SUM(CASE WHEN DaDoc = 0 AND LoaiThongBao = 'GIAO_DICH' THEN 1 ELSE 0 END), 0) AS ChuaDocGiaoDich,
        COUNT(*) AS TongTatCa
    FROM dbo.ThongBao
    WHERE MaNguoiDung = @MaNguoiDung AND DaXoa = 0;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_ThongBao_GetList]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_ThongBao_GetList]
    @MaNguoiDung INT,
    @LoaiThongBao VARCHAR(50) = NULL,
    @OnlyChuaDoc BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        MaThongBao, MaNguoiDung, TieuDe, NoiDung, LoaiThongBao,
        DaDoc, NgayTao, DaXoa, LienKetLoai, LienKetId, MaSuKien, MucDoUuTien
    FROM dbo.ThongBao
    WHERE MaNguoiDung = @MaNguoiDung
      AND DaXoa = 0
      AND (@OnlyChuaDoc = 0 OR DaDoc = 0)
      AND (
          @LoaiThongBao IS NULL 
          OR @LoaiThongBao = ''
          OR @LoaiThongBao = 'TAT_CA'
          OR (@LoaiThongBao = 'CHUA_DOC' AND DaDoc = 0)
          OR LoaiThongBao = @LoaiThongBao
      )
    ORDER BY NgayTao DESC, MaThongBao DESC;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_ThongBao_Insert]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_ThongBao_Insert]
    @MaNguoiDung INT,
    @TieuDe NVARCHAR(200),
    @NoiDung NVARCHAR(500),
    @LoaiThongBao VARCHAR(50),
    @LienKetLoai VARCHAR(50) = NULL,
    @LienKetId INT = NULL,
    @MaSuKien VARCHAR(150) = NULL,
    @MucDoUuTien VARCHAR(20) = 'THUONG'
AS
BEGIN
    SET NOCOUNT ON;
    IF @MaSuKien IS NOT NULL AND EXISTS (
        SELECT 1 FROM dbo.ThongBao 
        WHERE MaNguoiDung = @MaNguoiDung AND MaSuKien = @MaSuKien AND DaXoa = 0
    )
    BEGIN
        SELECT MaThongBao FROM dbo.ThongBao 
        WHERE MaNguoiDung = @MaNguoiDung AND MaSuKien = @MaSuKien;
        RETURN;
    END

    INSERT INTO dbo.ThongBao (
        MaNguoiDung, TieuDe, NoiDung, LoaiThongBao,
        DaDoc, NgayTao, DaXoa, LienKetLoai, LienKetId, MaSuKien, MucDoUuTien
    )
    VALUES (
        @MaNguoiDung, @TieuDe, @NoiDung, @LoaiThongBao,
        0, GETDATE(), 0, @LienKetLoai, @LienKetId, @MaSuKien, @MucDoUuTien
    );

    SELECT SCOPE_IDENTITY() AS MaThongBao;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_ThongBao_MarkAllAsRead]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_ThongBao_MarkAllAsRead]
    @MaNguoiDung INT,
    @LoaiThongBao VARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.ThongBao
    SET DaDoc = 1
    WHERE MaNguoiDung = @MaNguoiDung
      AND DaDoc = 0
      AND DaXoa = 0
      AND (
          @LoaiThongBao IS NULL 
          OR @LoaiThongBao = ''
          OR @LoaiThongBao = 'TAT_CA'
          OR LoaiThongBao = @LoaiThongBao
      );
    SELECT @@ROWCOUNT AS RowsAffected;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_ThongBao_MarkAsRead]    Script Date: 10/26/2026 07:32:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_ThongBao_MarkAsRead]
    @MaThongBao BIGINT,
    @MaNguoiDung INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.ThongBao
    SET DaDoc = 1
    WHERE MaThongBao = @MaThongBao AND MaNguoiDung = @MaNguoiDung;
    SELECT @@ROWCOUNT AS RowsAffected;
END;
GO
USE [master]
GO
ALTER DATABASE [QuanLyTaiChinhAI] SET  READ_WRITE 
GO
