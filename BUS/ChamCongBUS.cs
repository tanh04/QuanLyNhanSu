using System;
using System.Collections.Generic;
using System.Data;

namespace QuanLyNhanSu
{
    public class ChamCongBUS
    {
        public static List<ChamCongDTO> LayTatCa()
        {
            return ChamCongDAO.LayDanhSachChamCong();
        }
        public static bool Them(ChamCongDTO cc)
        {
            return ChamCongDAO.ThemChamCong(cc);
        }
        public static bool CapNhat(ChamCongDTO cc)
        {
            return ChamCongDAO.CapNhatChamCong(cc);
        }



        public static DataTable LayBangTongHopTheoNhanVien(int thang, int nam)
        {
            return ChamCongDAO.LayBangTongHopTheoNhanVien(thang, nam);
        }

        public static DataTable LayDanhSachNhanVienNeuChuaCham(String maNhanVien)
        {
            return ChamCongDAO.LayDanhSachNhanVienNeuChuaCham(maNhanVien);
        }
        public static List<ChamCongDTO> LayChiTietTheoMaNV(string maNV, int thang, int nam)
        {
            return ChamCongDAO.LayChiTietTheoMaNV(maNV, thang, nam);
        }
        //Lấy danh sách Phạt từ bảng chấm công
        public static DataTable LayDanhSachPhatTuChamCong()
        {
            return ChamCongDAO.LayDanhSachPhatTuChamCong();
        }

    }
}

