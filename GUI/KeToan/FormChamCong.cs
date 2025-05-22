using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyNhanSu
{
    public partial class FormChamCong : Form
    {
        private int currentPage = 1;
        private int pageSize = 20;
        private int totalRecords = 0;
        private int totalPages = 0;
        public FormChamCong()
        {
            InitializeComponent();
            this.Load += FormChamCong_Load;

            // Gán sự kiện khi click vào bảng chấm công
            dgvTheo.CellClick += dgvTheo_CellClick;
            if (dgvTheo.Columns.Contains("Mã Bảng Chấm Công"))
                dgvTheo.Columns["Mã Bảng Chấm Công"].Visible = false;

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
            if (dgvTheo.Columns.Contains("dataGridViewTextBoxColumn11"))
                dgvTheo.Columns["dataGridViewTextBoxColumn11"].Visible = false;
        }
        private void LoadBangTongHop()
        {
            if (cboThang.SelectedItem == null || cboNam.SelectedItem == null) return;

            int thang = (int)cboThang.SelectedItem;
            int nam = (int)cboNam.SelectedItem;

            DataTable dt = ChamCongBUS.LayBangTongHopTheoNhanVien(thang, nam);

            totalRecords = dt.Rows.Count;
            totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

            dgvTheo.Rows.Clear();

            int startIndex = (currentPage - 1) * pageSize;
            int endIndex = Math.Min(startIndex + pageSize, totalRecords);

            int stt = startIndex + 1;

            for (int i = startIndex; i < endIndex; i++)
            {
                DataRow row = dt.Rows[i];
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

            //string[] cotCanAn = { "Mã Bảng Chấm Công", "Tổng giờ làm" };
            //foreach (string tenCot in cotCanAn)
            //{
            //    if (dgvTheo.Columns.Contains(tenCot))
            //        dgvTheo.Columns[tenCot].Visible = false;
            //}

            // Cập nhật label hiển thị trang (nếu bạn có)
            lblTrang.Text = $"Trang {currentPage} / {totalPages}";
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

                // Sắp xếp giảm dần theo ngày
                chiTiet = chiTiet.OrderByDescending(c => c.Ngay).ToList();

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

        private void btnFirst_Click(object sender, EventArgs e)
        {
            currentPage = 1;
            LoadBangTongHop();
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                LoadBangTongHop();
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (currentPage < totalPages)
            {
                currentPage++;
                LoadBangTongHop();
            }
        }

        private void btnLast_Click(object sender, EventArgs e)
        {
            currentPage = totalPages;
            LoadBangTongHop();
        }
    }
}
