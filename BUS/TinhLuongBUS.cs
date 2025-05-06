using QuanLyNhanSu;
using System;
using System.Collections.Generic;
using System.Data;

public class TinhLuongBUS
{

    public static void ThemLuongCoBan(TinhLuongDTO dto)
    {
        TinhLuongDAO.Them(dto);
    }

    public static bool KiemTraTonTai(string maNV, int thang, int nam)
    {
        return TinhLuongDAO.TonTai(maNV, thang, nam);
    }
    public static List<TinhLuongDTO> LayTatCaLuongCoBan()
    {
        return TinhLuongDAO.LayTatCaLuongCoBan();
    }
    public static List<TinhLuongDTO> GetAll()
    {
        return TinhLuongDAO.GetAll();
    }

    public static void Insert(TinhLuongDTO dto)
    {
        TinhLuongDAO.Insert(dto);
    }

    public static void Delete(int maTinhLuong)
    {
        TinhLuongDAO.Delete(maTinhLuong);
    }
    public static List<TinhLuongDTO> LayDanhSachChuaTinh(int thang, int nam)
    {
        return TinhLuongDAO.LayDanhSachCanCapNhat(thang, nam);
    }

    public static List<TinhLuongDTO> LayDanhSachDaTinh(int thang, int nam)
    {
        return TinhLuongDAO.GetByThangNam(thang, nam);
    }

    public static void TinhVaLuuLuong(List<TinhLuongDTO> danhSach)
    {
        foreach (var dto in danhSach)
        {
            dto.TongLuong = dto.LuongCoBan + dto.Thuong - dto.Phat;
            dto.NgayTinhLuong = DateTime.Now;
            TinhLuongDAO.Insert(dto);
        }
    }

    public static void XoaLuong(int maTinhLuong)
    {
        TinhLuongDAO.Delete(maTinhLuong);
    }

    public static bool KiemTraDaTinh(string maNhanVien, int thang, int nam)
    {
        return TinhLuongDAO.TonTai(maNhanVien, thang, nam);
    }
}





