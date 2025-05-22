using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhanSu
{
    public class PhanQuyenChucNangBUS
    {
        private static PhanQuyenChucNangDAO dao = new PhanQuyenChucNangDAO();

        //public static List<string> LayDanhSachMaChucNangTheoTaiKhoan(string maTaiKhoan)
        //{
        //    return dao.LayDanhSachQuyenTheoTaiKhoan(maTaiKhoan);
        //}
        public static List<string> LayDanhSachMaChucNangTheoVaiTro(string maVaiTro)
        {
            return dao.LayDanhSachQuyenTheoVaiTro(maVaiTro);
        }
    }
}
