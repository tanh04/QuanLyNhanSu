using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace QuanLyNhanSu
{
    public partial class FormPhat : Form
    {
        private int currentPage = 1;
        private int pageSize = 20;
        private int totalRecords = 0;
        private int totalPages = 0;
        public FormPhat()
        {
            InitializeComponent();
            this.Load += FormPhat_Load;
        }
        // Tạo mã phạt kiểu MP001, MP002,...
        private string GenerateMaPhat(int index)
        {
            return $"MP{index.ToString("D3")}";
        }
        private void FormPhat_Load(object sender, EventArgs e)
        {
            LoadComboBoxThangNam();

            // Đảm bảo đã chọn tháng/năm mặc định
            cboThang.SelectedItem = DateTime.Now.Month;
            cboNam.SelectedItem = DateTime.Now.Year;
            cboThang.SelectedIndexChanged += (s, evt) => LoadDanhSachPhat();
            cboNam.SelectedIndexChanged += (s, evt) => LoadDanhSachPhat();
            LoadDanhSachPhat(); // Gọi sau khi có SelectedItem
        }
        private void LoadDanhSachPhat()
        {
            // BƯỚC 1: Tự động lưu dữ liệu phạt từ bảng ChamCong vào bảng Phat
            PhatDAO.ThemPhatTuChamCong();

            // BƯỚC 2: Lấy giá trị tháng/năm từ ComboBox
            int thang = Convert.ToInt32(cboThang.SelectedItem);
            int nam = Convert.ToInt32(cboNam.SelectedItem);

            // BƯỚC 3: Lấy dữ liệu phạt theo tháng năm đã chọn
            var danhSachPhat = PhatDAO.LayPhatTheoThangNam(thang, nam);

            // Cập nhật tổng số bản ghi và tính tổng trang
            totalRecords = danhSachPhat.Count;
            totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

            // Lấy danh sách phân trang theo trang hiện tại
            var danhSachPhatPhanTrang = danhSachPhat
                .Skip((currentPage - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Hiển thị lên DataGridView
            dgvPhat.Rows.Clear();
            foreach (var p in danhSachPhatPhanTrang)
            {
                dgvPhat.Rows.Add(p.MaPhat, p.MaNhanVien, p.LyDoPhat, p.SoTienPhat, p.NgayPhat.ToString("dd/MM/yyyy"));
            }

            // Cập nhật label trang
            lblTrang.Text = $"Trang {currentPage} / {totalPages}";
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
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim().ToLower();
            int thang = Convert.ToInt32(cboThang.SelectedItem);
            int nam = Convert.ToInt32(cboNam.SelectedItem);

            var danhSach = PhatDAO.LayPhatTheoThangNam(thang, nam);

            var ketQua = danhSach.Where(p =>
                p.MaNhanVien.ToLower().Contains(tuKhoa) ||
                p.MaPhat.ToLower().Contains(tuKhoa)).ToList();

            dgvPhat.Rows.Clear();
            foreach (var p in ketQua)
            {
                dgvPhat.Rows.Add(p.MaPhat, p.MaNhanVien, p.LyDoPhat, p.SoTienPhat, p.NgayPhat.ToShortDateString());
            }

            if (ketQua.Count == 0)
                MessageBox.Show("Không tìm thấy kết quả phù hợp.");
        }
        private void btnFirst_Click(object sender, EventArgs e)
        {
            currentPage = 1;
            LoadDanhSachPhat();
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                LoadDanhSachPhat();
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (currentPage < totalPages)
            {
                currentPage++;
                LoadDanhSachPhat();
            }
        }

        private void btnLast_Click(object sender, EventArgs e)
        {
            currentPage = totalPages;
            LoadDanhSachPhat();
        }
        private void btn_Reset_Click(object sender, EventArgs e)
        {
            // Đặt lại combobox về tháng/năm hiện tại
            cboThang.SelectedItem = DateTime.Now.Month;
            cboNam.SelectedItem = DateTime.Now.Year;

            // Xóa ô tìm kiếm
            txtTimKiem.Clear();

            // Tải lại dữ liệu danh sách phạt theo tháng/năm đã chọn
            int thang = DateTime.Now.Month;
            int nam = DateTime.Now.Year;

            var danhSach = PhatDAO.LayPhatTheoThangNam(thang, nam);

            dgvPhat.Rows.Clear();
            foreach (var p in danhSach)
            {
                dgvPhat.Rows.Add(p.MaPhat, p.MaNhanVien, p.LyDoPhat, p.SoTienPhat, p.NgayPhat.ToString("dd/MM/yyyy"));
            }
        }
    }
}
