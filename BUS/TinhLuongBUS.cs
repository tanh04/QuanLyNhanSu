using QuanLyNhanSu;
using System;
using System.Collections.Generic;

namespace QuanLyNhanSu
{
    public class TinhLuongBUS
    {
        private static bool LaNgayCuoiThang(int thang, int nam)
        {
            return DateTime.Now.Day == DateTime.DaysInMonth(nam, thang);
        }

        public static List<TinhLuongDTO> LayTatCaTinhLuong()
        {
            return TinhLuongDAO.LayTatCaTinhLuong();
        }

        public static bool XoaTinhLuong(string maTinhLuong)
        {
            return TinhLuongDAO.XoaTinhLuong(maTinhLuong);
        }

        public static decimal TinhTongLuong(decimal luongCoBan, decimal phuCap, decimal tienPhat, decimal tienThuong, decimal tienBH)
        {
            return luongCoBan + phuCap + tienThuong - tienPhat - tienBH;
        }

        public static void TinhLuongChoThangNam(int thang, int nam)
        {
            // ✅ Chỉ cho phép tính lương vào NGÀY CUỐI THÁNG
            //if (thang == DateTime.Now.Month && nam == DateTime.Now.Year)
            //{
            //    if (DateTime.Now.Day != DateTime.DaysInMonth(nam, thang))
            //        return;
            //}

            // ✅ Chuyển tăng ca sang thưởng và tự động thêm phạt từ chấm công nếu cần
            ThuongDAO.ChuyenTangCaSangThuong(thang, nam);
            PhatDAO.ThemPhatTuChamCong();

            var danhSachNV = NhanVienDAO.LayTatCa();
            foreach (var nv in danhSachNV)
            {
                if (TinhLuongDAO.KiemTraDaTinhLuong(nv.MaNhanVien, thang, nam))
                    continue;

                var hopDong = HopDongDAO.LayHopDongTheoNhanVien(nv.MaNhanVien);
                if (hopDong == null)
                    continue;

                decimal luongCoBan = hopDong.LuongCoBan;
                decimal phuCap = hopDong.PhuCap;
                string maHopDong = hopDong.MaHopDong;
                string maChucVu = nv.MaChucVu;
                //string maBaoHiem = BaoHiemDAO.LayMaBaoHiemTheoNhanVien(nv.MaNhanVien);

                // ✅ Lấy TỔNG tiền thưởng và phạt trong tháng
                decimal tongTienThuong = ThuongDAO.LayTongTienThuongTheoNhanVien(nv.MaNhanVien, thang, nam);
                decimal tongTienPhat = PhatDAO.LayTongTienPhatTheoNhanVien(nv.MaNhanVien, thang, nam);

                decimal tienBH = BaoHiemBus.TinhTienBaoHiemNhanVien(nv.MaNhanVien);


                decimal tongLuong = TinhTongLuong(luongCoBan, phuCap, tongTienPhat, tongTienThuong, tienBH);

                var tinhLuong = new TinhLuongDTO
                {
                    MaNhanVien = nv.MaNhanVien,
                    MaChucVu = maChucVu,
                    LuongCoBan = luongCoBan,
                    TongLuong = tongLuong,
                    PhuCap = phuCap,
                    MaHopDong = maHopDong,
                   // MaBaoHiem = maBaoHiem,
                    MaThuong = null,
                    MaPhat = null,
                    Thang = thang,
                    Nam = nam,
                    NgayTinhLuong = DateTime.Now
                };

                TinhLuongDAO.ThemTinhLuong(tinhLuong);
            }
        }
    }
}
