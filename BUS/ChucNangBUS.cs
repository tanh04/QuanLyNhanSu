using System;
using System.Collections.Generic;

namespace QuanLyNhanSu
{
    public class ChucNangBUS
    {
        public static List<ChucNangDTO> LayDanhSachChucNangTheoTaiKhoan(string maTaiKhoan)
        {
            return new ChucNangDAO().LayDanhSachChucNangTheoTaiKhoan(maTaiKhoan);
        }

    }
}