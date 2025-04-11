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
        public static DataTable LayDanhSachNhanVienNeuChuaCham(String maNhanVien)
        {
            return ChamCongDAO.LayDanhSachNhanVienNeuChuaCham(maNhanVien);
        }

    }
}

