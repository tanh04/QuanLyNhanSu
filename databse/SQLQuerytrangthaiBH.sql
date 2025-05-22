SELECT 
    MaBaoHiem,
    TenBaoHiem,
    MucDongBaoHiem,
    NgayBatDau,
    NgayKetThuc,
	MaNhanVien,
    CASE 
        WHEN NgayKetThuc >= GETDATE() THEN N'Còn hạn'
        ELSE N'Hết hạn'
    END AS TrangThai
FROM BaoHiem
