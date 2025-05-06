using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhanSu
{
    //public class PhanQuyenChucNangBUS
    //{
    //    private PhanQuyenChucNangDAO dao = new PhanQuyenChucNangDAO();

    //    private PhanQuyenChucNangDAO phanQuyenDAO = new PhanQuyenChucNangDAO();
    //    private ChucNangDAO chucNangDAO = new ChucNangDAO();

    //    public List<ChucNangDTO> LayDanhSachTatCaChucNang()
    //    {
    //        return chucNangDAO.LayTatCaChucNang();
    //    }

    //    public List<int> LayDanhSachQuyenTheoTaiKhoan(int maTaiKhoan)
    //    {
    //        return phanQuyenDAO.LayDanhSachQuyenTheoTaiKhoan(maTaiKhoan);
    //    }

    //    public bool CapNhatQuyenChoTaiKhoan(int maTaiKhoan, List<int> danhSachQuyenMoi)
    //    {
    //        bool xoa = phanQuyenDAO.XoaTatCaQuyenTheoTaiKhoan(maTaiKhoan);
    //        if (!xoa) return false;

    //        foreach (int maChucNang in danhSachQuyenMoi)
    //        {
    //            if (!phanQuyenDAO.ThemQuyenChoTaiKhoan(maTaiKhoan, maChucNang))
    //                return false;
    //        }

    //        return true;
    //    }
    //}
}
