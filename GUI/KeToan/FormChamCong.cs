using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyNhanSu
{
    public partial class FormChamCong : Form
    {
        public FormChamCong()
        {
            InitializeComponent();
            this.Load += FormChamCong_Load;

            // Gán sự kiện khi click vào bảng chấm công
            dgvTheo.CellClick += dgvTheo_CellClick;
        }

        private void FormChamCong_Load(object sender, EventArgs e)
        {
            LoadComboBoxThangNam();
            LoadBangTongHop();
            cboThang.SelectedIndexChanged += cboThang_SelectedIndexChanged;
            cboNam.SelectedIndexChanged += cboNam_SelectedIndexChanged;


            pnlChitiet.Visible = false; // Ẩn panel chi tiết ban đầu

            lvChiTietChamCong.Columns.Clear();
            lvChiTietChamCong.View = View.Details;
            lvChiTietChamCong.Columns.Add("Ngày", 150);
            lvChiTietChamCong.Columns.Add("Ghi chú", 200);
        }

        
        private void LoadBangTongHop()
        {
            if (cboThang.SelectedItem == null || cboNam.SelectedItem == null) return;

            int thang = (int)cboThang.SelectedItem;
            int nam = (int)cboNam.SelectedItem;

            dgvTheo.Rows.Clear();
            DataTable dt = ChamCongBUS.LayBangTongHopTheoNhanVien(thang, nam);

            int stt = 1;
            foreach (DataRow row in dt.Rows)
            {
                dgvTheo.Rows.Add(
                    stt++,
                    "",
                    row["MaNhanVien"].ToString(),
                    $"{thang:D2}/{nam}",
                    row["TongGioLam"],
                    row["SoBuoiNghi"],
                    row["SoBuoiTre"],
                    row["GioTangCa"]
                );
            }
        }

        
        private void dgvTheo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Tránh lỗi nếu ô bị null (ví dụ dòng trống)
                if (dgvTheo.Rows[e.RowIndex].Cells[2].Value == null ||
                    dgvTheo.Rows[e.RowIndex].Cells[3].Value == null)
                    return;

                pnlChitiet.Visible = true;

                string maNV = dgvTheo.Rows[e.RowIndex].Cells[2].Value.ToString();
                string thangNam = dgvTheo.Rows[e.RowIndex].Cells[3].Value.ToString();

                int thang = int.Parse(thangNam.Split('/')[0]);
                int nam = int.Parse(thangNam.Split('/')[1]);

                List<ChamCongDTO> chiTiet = ChamCongBUS.LayChiTietTheoMaNV(maNV, thang, nam);

                lvChiTietChamCong.Items.Clear();
                foreach (var item in chiTiet)
                {
                    ListViewItem lvi = new ListViewItem(item.Ngay.ToString("dd/MM/yyyy"));
                    lvi.SubItems.Add(item.GhiChu);
                    lvChiTietChamCong.Items.Add(lvi);
                }
            }
        }

        
        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.ToLower();
            var ketQua = ChamCongBUS.LayTatCa().Where(c =>
                c.MaNhanVien.ToLower().Contains(tuKhoa) ||
                c.TrangThai.ToLower().Contains(tuKhoa) ||
                c.Ngay.ToString("MM/yyyy").Contains(tuKhoa)
            ).ToList();

            
        }

        
        private void btnOpenFormChiTiet_Click(object sender, EventArgs e)
        {
            FormChamCongChiTiet formChiTiet = new FormChamCongChiTiet();
            formChiTiet.DuLieuThayDoi += () =>
            {
                LoadBangTongHop();
            };

            formChiTiet.Show();
        }

        private void LoadComboBoxThangNam()
        {
            cboThang.Items.Clear();
            for (int i = 1; i <= 12; i++)
                cboThang.Items.Add(i);

            int currentYear = DateTime.Now.Year;
            cboNam.Items.Clear();
            for (int i = currentYear - 3; i <= currentYear + 1; i++)
                cboNam.Items.Add(i);

            cboThang.SelectedItem = DateTime.Now.Month;
            cboNam.SelectedItem = DateTime.Now.Year;
        }
        private void cboThang_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadBangTongHop();
        }

        private void cboNam_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadBangTongHop();
        }


    }
}
