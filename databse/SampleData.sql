-- Script tạo dữ liệu mẫu cho hệ thống Quản lý Nhân sự
-- Chạy script này trong SQL Server Management Studio

USE [QuanLyNhanSu]
GO

-- 1. Tạo dữ liệu VaiTro
INSERT INTO VaiTro (MaVaiTro, TenVaiTro) VALUES 
('QL', 'Quản lý'),
('KT', 'Kế toán'),
('NV', 'Nhân viên')
GO

-- 2. Tạo dữ liệu PhongBan
INSERT INTO PhongBan (MaPhongBan, TenPhongBan) VALUES 
('PB001', 'Phòng Nhân sự'),
('PB002', 'Phòng Kế toán'),
('PB003', 'Phòng IT'),
('PB004', 'Phòng Marketing'),
('PB005', 'Phòng Kinh doanh')
GO

-- 3. Tạo dữ liệu ChucVu
INSERT INTO ChucVu (MaChucVu, TenChucVu) VALUES 
('CV001', 'Giám đốc'),
('CV002', 'Trưởng phòng'),
('CV003', 'Nhân viên'),
('CV004', 'Kế toán trưởng'),
('CV005', 'Nhân viên kế toán')
GO

-- 4. Tạo dữ liệu TrinhDo
INSERT INTO TrinhDo (MaTrinhDo, TenTrinhDo) VALUES 
('TD001', 'Đại học'),
('TD002', 'Cao đẳng'),
('TD003', 'Trung cấp'),
('TD004', 'Thạc sĩ'),
('TD005', 'Tiến sĩ')
GO

-- 5. Tạo dữ liệu ChucNang
INSERT INTO ChucNang (MaChucNang, TenChucNang) VALUES 
('QL_NV', 'Quản lý nhân viên'),
('QL_PB', 'Quản lý phòng ban'),
('QL_CV', 'Quản lý chức vụ'),
('QL_TD', 'Quản lý trình độ'),
('QL_HD', 'Quản lý hợp đồng'),
('QL_BH', 'Quản lý bảo hiểm'),
('KT_CC', 'Chấm công'),
('KT_LUONG', 'Tính lương'),
('KT_THUONG', 'Quản lý thưởng'),
('KT_PHAT', 'Quản lý phạt'),
('NV_XEM', 'Xem thông tin cá nhân'),
('NV_CC', 'Xem chấm công')
GO

-- 6. Tạo dữ liệu NhanVien
INSERT INTO NhanVien (MaNhanVien, HoTen, NgaySinh, GioiTinh, SoDienThoai, Email, DiaChi, MaPhongBan, MaChucVu, MaTrinhDo, ConLam) VALUES 
('NV001', 'Nguyễn Văn A', '1990-01-01', 'Nam', '0123456789', 'nva@company.com', 'Hà Nội', 'PB001', 'CV001', 'TD001', 1),
('NV002', 'Trần Thị B', '1985-05-15', 'Nữ', '0987654321', 'ttb@company.com', 'TP.HCM', 'PB002', 'CV002', 'TD002', 1),
('NV003', 'Lê Văn C', '1992-03-20', 'Nam', '0369258147', 'lvc@company.com', 'Đà Nẵng', 'PB003', 'CV003', 'TD001', 1),
('NV004', 'Phạm Thị D', '1988-07-10', 'Nữ', '0741852963', 'ptd@company.com', 'Hải Phòng', 'PB004', 'CV003', 'TD002', 1),
('NV005', 'Hoàng Văn E', '1995-12-25', 'Nam', '0527419638', 'hve@company.com', 'Cần Thơ', 'PB005', 'CV003', 'TD001', 1)
GO

-- 7. Tạo dữ liệu TaiKhoan
INSERT INTO TaiKhoan (MaTaiKhoan, TenTaiKhoan, MatKhau, MaVaiTro, MaNhanVien) VALUES 
('TK001', 'admin', 'admin123', 'QL', 'NV001'),
('TK002', 'ketoan', 'ketoan123', 'KT', 'NV002'),
('TK003', 'nhanvien01', 'nhanvien123', 'NV', 'NV003'),
('TK004', 'nhanvien02', 'nhanvien123', 'NV', 'NV004'),
('TK005', 'nhanvien03', 'nhanvien123', 'NV', 'NV005')
GO

-- 8. Tạo dữ liệu BaoHiem
INSERT INTO BaoHiem (MaBaoHiem, TenBaoHiem, MucDongBaoHiem, NgayBatDau, NgayKetThuc, TrangThai, MaNhanVien) VALUES 
('BH001', 'Bảo hiểm xã hội', 500000, '2024-01-01', '2024-12-31', 'Đang áp dụng', 'NV001'),
('BH002', 'Bảo hiểm xã hội', 450000, '2024-01-01', '2024-12-31', 'Đang áp dụng', 'NV002'),
('BH003', 'Bảo hiểm xã hội', 400000, '2024-01-01', '2024-12-31', 'Đang áp dụng', 'NV003'),
('BH004', 'Bảo hiểm xã hội', 400000, '2024-01-01', '2024-12-31', 'Đang áp dụng', 'NV004'),
('BH005', 'Bảo hiểm xã hội', 400000, '2024-01-01', '2024-12-31', 'Đang áp dụng', 'NV005')
GO

-- 9. Tạo dữ liệu HopDong
INSERT INTO HopDong (MaHopDong, TenHopDong, LuongCoBan, PhuCap, MaNhanVien, NgayBatDau, NgayKetThuc) VALUES 
('HD001', 'Hợp đồng lao động không xác định thời hạn', 15000000, 2000000, 'NV001', '2024-01-01', '2025-12-31'),
('HD002', 'Hợp đồng lao động không xác định thời hạn', 12000000, 1500000, 'NV002', '2024-01-01', '2025-12-31'),
('HD003', 'Hợp đồng lao động có thời hạn', 10000000, 1000000, 'NV003', '2024-01-01', '2024-12-31'),
('HD004', 'Hợp đồng lao động có thời hạn', 10000000, 1000000, 'NV004', '2024-01-01', '2024-12-31'),
('HD005', 'Hợp đồng lao động có thời hạn', 10000000, 1000000, 'NV005', '2024-01-01', '2024-12-31')
GO

-- 10. Tạo dữ liệu ChamCong (tháng hiện tại)
INSERT INTO ChamCong (MaChamCong, MaNhanVien, Ngay, GioVao, GioRa, TongGioLam, TrangThai) VALUES 
('CC001', 'NV001', '2024-10-01', 8.0, 17.0, 8.0, 'Đã chấm công'),
('CC002', 'NV001', '2024-10-02', 8.0, 17.0, 8.0, 'Đã chấm công'),
('CC003', 'NV002', '2024-10-01', 8.0, 17.0, 8.0, 'Đã chấm công'),
('CC004', 'NV002', '2024-10-02', 8.0, 17.0, 8.0, 'Đã chấm công'),
('CC005', 'NV003', '2024-10-01', 8.0, 17.0, 8.0, 'Đã chấm công')
GO

-- 11. Tạo dữ liệu Thuong
INSERT INTO Thuong (MaThuong, MaNhanVien, LyDo, SoTien, NgayThuong, MaChamCong) VALUES 
('TH001', 'NV001', 'Thưởng tháng 10/2024', 1000000, '2024-10-31', 'CC001'),
('TH002', 'NV002', 'Thưởng tháng 10/2024', 800000, '2024-10-31', 'CC003'),
('TH003', 'NV003', 'Thưởng tháng 10/2024', 500000, '2024-10-31', 'CC005')
GO

-- 12. Tạo dữ liệu Phat
INSERT INTO Phat (MaPhat, MaNhanVien, LyDoPhat, SoTienPhat, NgayPhat) VALUES 
('PH001', 'NV004', 'Đi muộn', 100000, '2024-10-15'),
('PH002', 'NV005', 'Nghỉ không phép', 200000, '2024-10-20')
GO

-- 13. Tạo dữ liệu ThongKe
INSERT INTO ThongKe (MaThongKe, MaNhanVien, TongThuong, TongPhat, TongBaoHiem) VALUES 
('TK001', 'NV001', 1000000, 0, 500000),
('TK002', 'NV002', 800000, 0, 450000),
('TK003', 'NV003', 500000, 0, 400000),
('TK004', 'NV004', 0, 100000, 400000),
('TK005', 'NV005', 0, 200000, 400000)
GO

-- 14. Tạo dữ liệu TinhLuong (tháng 10/2024)
INSERT INTO TinhLuong (MaNhanVien, LuongCoBan, MaChucVu, TongLuong, Thang, Nam, MaHopDong, NgayTinhLuong, MaThuong, MaPhat, MaBaoHiem, PhuCap) VALUES 
('NV001', 15000000, 'CV001', 16700000, 10, 2024, 'HD001', '2024-10-31', 'TH001', NULL, 'BH001', 2000000),
('NV002', 12000000, 'CV002', 13450000, 10, 2024, 'HD002', '2024-10-31', 'TH002', NULL, 'BH002', 1500000),
('NV003', 10000000, 'CV003', 11100000, 10, 2024, 'HD003', '2024-10-31', 'TH003', NULL, 'BH003', 1000000),
('NV004', 10000000, 'CV003', 10300000, 10, 2024, 'HD004', '2024-10-31', NULL, 'PH001', 'BH004', 1000000),
('NV005', 10000000, 'CV003', 10200000, 10, 2024, 'HD005', '2024-10-31', NULL, 'PH002', 'BH005', 1000000)
GO

-- 15. Tạo dữ liệu PhanQuyenChucNang
-- Quản lý có tất cả quyền
INSERT INTO PhanQuyenChucNang (MaTaiKhoan, MaChucNang, MaVaiTro) VALUES 
('TK001', 'QL_NV', 'QL'),
('TK001', 'QL_PB', 'QL'),
('TK001', 'QL_CV', 'QL'),
('TK001', 'QL_TD', 'QL'),
('TK001', 'QL_HD', 'QL'),
('TK001', 'QL_BH', 'QL'),
('TK001', 'KT_CC', 'QL'),
('TK001', 'KT_LUONG', 'QL'),
('TK001', 'KT_THUONG', 'QL'),
('TK001', 'KT_PHAT', 'QL'),
('TK001', 'NV_XEM', 'QL'),
('TK001', 'NV_CC', 'QL')
GO

-- Kế toán có quyền kế toán
INSERT INTO PhanQuyenChucNang (MaTaiKhoan, MaChucNang, MaVaiTro) VALUES 
('TK002', 'KT_CC', 'KT'),
('TK002', 'KT_LUONG', 'KT'),
('TK002', 'KT_THUONG', 'KT'),
('TK002', 'KT_PHAT', 'KT'),
('TK002', 'NV_XEM', 'KT'),
('TK002', 'NV_CC', 'KT')
GO

-- Nhân viên chỉ có quyền xem
INSERT INTO PhanQuyenChucNang (MaTaiKhoan, MaChucNang, MaVaiTro) VALUES 
('TK003', 'NV_XEM', 'NV'),
('TK003', 'NV_CC', 'NV'),
('TK004', 'NV_XEM', 'NV'),
('TK004', 'NV_CC', 'NV'),
('TK005', 'NV_XEM', 'NV'),
('TK005', 'NV_CC', 'NV')
GO

PRINT 'Đã tạo xong dữ liệu mẫu cho hệ thống Quản lý Nhân sự!'
PRINT 'Tài khoản đăng nhập:'
PRINT 'Admin: admin / admin123'
PRINT 'Kế toán: ketoan / ketoan123'
PRINT 'Nhân viên: nhanvien01 / nhanvien123'


