using System;
using System.Collections.Generic;

namespace QuanLyNhanSu
{
    public class ThuongBUS
    {
        public List<ThuongDTO> TinhDanhSachThuong(int thang, int nam)
        {
            if (thang < 1 || thang > 12)
                throw new ArgumentException("Tháng phải trong khoảng từ 1 đến 12.");
            if (nam < 1900 || nam > DateTime.Now.Year)
                throw new ArgumentException("Năm không hợp lệ.");

            return ThuongDAO.TinhDanhSachThuong(thang, nam);
        }

        public bool ThemThuong(ThuongDTO thuong)
        {
            if (thuong == null)
                throw new ArgumentNullException(nameof(thuong));

            if (thuong.SoTien <= 0)
                throw new ArgumentException("Số tiền thưởng phải lớn hơn 0.");

            if (string.IsNullOrEmpty(thuong.MaNhanVien) || string.IsNullOrEmpty(thuong.LyDo))
                throw new ArgumentException("Mã nhân viên và lý do không được để trống.");

            return ThuongDAO.ThemThuong(thuong); // ✅ Trả về kết quả
        }

        public bool DeleteThuong(string maThuong)
        {
            return ThuongDAO.XoaThuong(maThuong);
        }
        public bool CapNhatThuong(ThuongDTO thuong)
        {
            return ThuongDAO.CapNhatThuong(thuong);
        }
        public static decimal LayTienThuongTheoMa(string maThuong)
        {
            // Nếu mã thưởng null hoặc rỗng thì trả về 0 luôn
            if (string.IsNullOrEmpty(maThuong))
                return 0;

            return ThuongDAO.LayTienThuongTheoMa(maThuong);
        }

    }
}
