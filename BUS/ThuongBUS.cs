
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhanSu
{
    public static class ThuongBUS
    {
        public static List<ThuongDTO> TinhDanhSachThuong(int thang, int nam)
        {
            var danhSach = new List<ThuongDTO>();

            DataTable dt = ChamCongBUS.LayBangTongHopTheoNhanVien(thang, nam);

            // Tạo mã thưởng tăng dần
            string maCuoi = ThuongDAO.LayMaThuongMoiNhat();
            int maTangDan = 1;
            if (!string.IsNullOrEmpty(maCuoi) && maCuoi.StartsWith("THUONG"))
            {
                int so = int.Parse(maCuoi.Substring(6));
                maTangDan = so + 1;
            }

            foreach (DataRow row in dt.Rows)
            {
                string maNV = row["MaNhanVien"].ToString();
                int gioTangCa = Convert.ToInt32(row["GioTangCa"]);

                if (gioTangCa > 0)
                {
                    danhSach.Add(new ThuongDTO
                    {
                        MaThuong = $"THUONG{maTangDan++:0000}",
                        MaNhanVien = maNV,
                        LyDo = $"Tăng ca: {gioTangCa} giờ",
                        SoTien = gioTangCa * 5000,
                        NgayThuong = new DateTime(nam, thang, 1) // hoặc để trùng ngày với ngày đầu tháng
                    });
                }
            }

            return danhSach;
        }
    }
}
