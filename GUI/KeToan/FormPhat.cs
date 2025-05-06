using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyNhanSu;




namespace QuanLyNhanSu
{
    public partial class FormPhat : Form
    {
        public FormPhat()
        {
            InitializeComponent();
            this.Load += FormPhat_Load;

        }

        private void FormPhat_Load(object sender, EventArgs e)
        {
            dgvPhat.Columns.Add("MaPhat", "Mã Phạt");
            dgvPhat.Columns.Add("MaNhanVien", "Mã Nhân Viên");
            dgvPhat.Columns.Add("LyDo", "Lý Do");
            dgvPhat.Columns.Add("SoTien", "Số Tiền");
            dgvPhat.Columns.Add("NgayPhat", "Ngày Phạt");

            LoadComboBoxThangNam();
        }

        private void LoadComboBoxThangNam()
        {
            cboThang.Items.Clear();
            for (int i = 1; i <= 12; i++)
                cboThang.Items.Add(i);

            int year = DateTime.Now.Year;
            cboNam.Items.Clear();
            for (int i = year - 3; i <= year + 1; i++)
                cboNam.Items.Add(i);

            cboThang.SelectedItem = DateTime.Now.Month;
            cboNam.SelectedItem = DateTime.Now.Year;
        }
        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            int thang = Convert.ToInt32(cboThang.SelectedItem);
            int nam = Convert.ToInt32(cboNam.SelectedItem);

            var danhSachPhat = PhatBUS.TinhDanhSachPhat(thang, nam);

            dgvPhat.Rows.Clear();
            foreach (var p in danhSachPhat)
            {
                dgvPhat.Rows.Add(p.MaPhat, p.MaNhanVien, p.LyDo, p.SoTien, p.NgayPhat.ToShortDateString());
            }
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            int thang = Convert.ToInt32(cboThang.SelectedItem);
            int nam = Convert.ToInt32(cboNam.SelectedItem);

            // Lấy danh sách đã có trong CSDL để kiểm tra trùng
            var danhSachDaCo = PhatDAO.LayPhatTheoThangNam(thang, nam);

            foreach (DataGridViewRow row in dgvPhat.Rows)
            {
                if (row.IsNewRow) continue;

                PhatDTO phat = new PhatDTO
                {
                    MaPhat = row.Cells["MaPhat"].Value.ToString(),
                    MaNhanVien = row.Cells["MaNhanVien"].Value.ToString(),
                    LyDo = row.Cells["LyDo"].Value.ToString(),
                    SoTien = Convert.ToInt32(row.Cells["SoTien"].Value),
                    NgayPhat = Convert.ToDateTime(row.Cells["NgayPhat"].Value)
                };

                // Tránh thêm trùng: kiểm tra đã tồn tại trong DB chưa
                bool daTonTai = danhSachDaCo.Any(p =>
                    p.MaNhanVien == phat.MaNhanVien &&
                    p.LyDo == phat.LyDo &&
                    p.NgayPhat.Date == phat.NgayPhat.Date);

                if (!daTonTai)
                    PhatDAO.ThemPhat(phat);
            }

            MessageBox.Show("Đã lưu vào cơ sở dữ liệu (bỏ qua bản ghi trùng).");
        }
        private void btnDanhSach_Click(object sender, EventArgs e)
        {
            int thang = Convert.ToInt32(cboThang.SelectedItem);
            int nam = Convert.ToInt32(cboNam.SelectedItem);

            var danhSach = PhatDAO.LayPhatTheoThangNam(thang, nam);

            dgvPhat.Rows.Clear();
            foreach (var p in danhSach)
            {
                dgvPhat.Rows.Add(p.MaPhat, p.MaNhanVien, p.LyDo, p.SoTien, p.NgayPhat.ToShortDateString());
            }
        }
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim().ToLower();

            int thang = Convert.ToInt32(cboThang.SelectedItem);
            int nam = Convert.ToInt32(cboNam.SelectedItem);

            var danhSach = PhatDAO.LayPhatTheoThangNam(thang, nam);

            var ketQua = danhSach.Where(p =>
                p.MaNhanVien.ToLower().Contains(tuKhoa) ||
                p.MaPhat.ToLower().Contains(tuKhoa)
            ).ToList();

            dgvPhat.Rows.Clear();
            foreach (var p in ketQua)
            {
                dgvPhat.Rows.Add(p.MaPhat, p.MaNhanVien, p.LyDo, p.SoTien, p.NgayPhat.ToShortDateString());
            }

            if (ketQua.Count == 0)
                MessageBox.Show("Không tìm thấy kết quả phù hợp.");
        }


    }
}
