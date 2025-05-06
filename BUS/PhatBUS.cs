using System;
using System.Collections.Generic;
using System.Linq;

namespace QuanLyNhanSu
{
    public class PhatBUS
    {
        public static List<PhatDTO> TinhDanhSachPhat(int thang, int nam)
        {
            var danhSachPhat = new List<PhatDTO>();
            var chamCongs = ChamCongDAO.LayDanhSachChamCong();

            var chamTheoThangNam = chamCongs
                .Where(c => c.Ngay.Month == thang && c.Ngay.Year == nam)
                .GroupBy(c => c.MaNhanVien);

            // Lấy mã phạt mới nhất từ DB để bắt đầu tăng
            string maPhatCuoi = PhatDAO.LayMaPhatMoiNhat();
            int maTangDan = 1;
            if (!string.IsNullOrEmpty(maPhatCuoi) && maPhatCuoi.StartsWith("PHAT"))
            {
                int so = int.Parse(maPhatCuoi.Substring(4));
                maTangDan = so + 1;
            }

            foreach (var group in chamTheoThangNam)
            {
                string maNV = group.Key;

                // Xử lý đi trễ: mỗi lần là 1 dòng phạt
                foreach (var cham in group.Where(c => c.GhiChu == "Tre"))
                {
                    danhSachPhat.Add(new PhatDTO
                    {
                        MaPhat = $"PHAT{maTangDan++:0000}",
                        MaNhanVien = maNV,
                        LyDo = "Đi trễ",
                        SoTien = 10000,
                        NgayPhat = cham.Ngay
                    });
                }

                // Xử lý nghỉ vượt quá 3 buổi: mỗi buổi vượt là 1 dòng
                var nghis = group.Where(c => c.GhiChu == "Nghi").ToList();
                if (nghis.Count > 3)
                {
                    foreach (var cham in nghis.Skip(3))
                    {
                        danhSachPhat.Add(new PhatDTO
                        {
                            MaPhat = $"PHAT{maTangDan++:0000}",
                            MaNhanVien = maNV,
                            LyDo = "Nghỉ vượt giới hạn",
                            SoTien = 20000,
                            NgayPhat = cham.Ngay
                        });
                    }
                }
            }

            return danhSachPhat;
        }
    }
}
