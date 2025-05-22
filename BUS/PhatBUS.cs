using System;
using System.Collections.Generic;
using System.Linq;

namespace QuanLyNhanSu
{
    public class PhatBUS
    {
        // Thêm mới phạt
        public static bool ThemPhat(string maNV, string lyDo, decimal soTien, DateTime ngayPhat)
        {
            if (soTien <= 0)
                throw new ArgumentException("Số tiền phạt phải lớn hơn 0.");

            return PhatDAO.ThemPhat(maNV, lyDo, soTien, ngayPhat);
        }

        // Lấy danh sách phạt theo tháng và năm
        public static List<PhatDTO> LayPhatTheoThangNam(int thang, int nam)
        {
            if (thang < 1 || thang > 12)
            {
                throw new ArgumentException("Tháng phải nằm trong khoảng từ 1 đến 12.");
            }

            if (nam < 1)
            {
                throw new ArgumentException("Năm phải lớn hơn 0.");
            }

            return PhatDAO.LayPhatTheoThangNam(thang, nam);
        }

        // Lấy mã phạt mới nhất
        public static string LayMaPhatMoiNhat()
        {
            return PhatDAO.LayMaPhatMoiNhat();
        }

        // Sinh mã phạt mới tự động
        public static string TaoMaPhatMoi()
        {
            return PhatDAO.TaoMaPhatMoi();
        }

        public static List<PhatDTO> TinhDanhSachPhat(int thang, int nam)
        {
            // Call the PhatDAO to get the data
            return PhatDAO.LayPhatTheoThangNam(thang, nam);
        }
        public static void ThemPhatTuChamCong()
        {
            try
            {
                PhatDAO.ThemPhatTuChamCong();
            }
            catch (Exception ex)
            {
                throw new Exception("Không thể thêm phạt từ chấm công: " + ex.Message);
            }
        }
        public static decimal LayTienPhatTheoMa(string maPhat)
        {
            if (string.IsNullOrEmpty(maPhat))
                return 0;

            return PhatDAO.LayTienPhatTheoMa(maPhat);
        }
    }
}
