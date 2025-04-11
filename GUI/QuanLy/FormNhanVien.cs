using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using MaterialSkin.Controls;

namespace QuanLyNhanSu
{
    //private static string connectionString = @"Data Source=LAPTOP-EI5CLIKE;Initial Catalog=QuanLyNhanSu;Integrated Security=True";
    public partial class FormNhanVien : Form
    {
        private int currentPage = 1;
        private int pageSize = 20;
        private int totalRecords = 0;
        private int totalPages = 0;

        private NhanVienBUS nhanVienBUS = new NhanVienBUS();

        public FormNhanVien()
        {
            InitializeComponent();
            // Đặt font chữ cho toàn bộ form
            this.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            this.ControlBox = true;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.btn_Sua.Click += new System.EventHandler(this.btn_Sua_Click);
            this.btn_Xoa.Click += new System.EventHandler(this.btn_Xoa_Click);
            this.btn_TimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            this.btn_Reset.Click += new System.EventHandler(this.btn_Reset_Click);
            this.dgvNV.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNV_CellClick);

            // Tải dữ liệu cho ComboBox và DataGridView khi người dùng nhấn nút Load
            LoadData(); // Tải danh sách nhân viên vào DataGridView
            LoadComboBoxData(); // Tải dữ liệu cho các ComboBox

        }

        // Hàm này sẽ tự động gọi khi form được load (không cần gọi nữa)
        private void FormNhanVien_Load(object sender, EventArgs e)
        {
            
        }
        public void LoadData()
        {
            // Tải dữ liệu cho ComboBox và DataGridView
            LoadDataNhanVien(); // Tải danh sách phòng ban vào DataGridView
        }
        private void LoadDataNhanVien()
        {
            DataTable allData = nhanVienBUS.GetAllNhanVien(); // chỉ gọi 1 lần
            totalRecords = allData.Rows.Count;
            totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

            int startRow = (currentPage - 1) * pageSize;
            DataTable pageData = allData.Clone();

            for (int i = startRow; i < startRow + pageSize && i < totalRecords; i++)
            {
                pageData.ImportRow(allData.Rows[i]);
            }

            dgvNV.AutoGenerateColumns = false;
            dgvNV.DataSource = pageData;
            // Đảm bảo rằng các cột đã được thêm vào với đúng tên cột
            if (dgvNV.Columns.Count == 0)
            {
                dgvNV.Columns.Add("MaNhanVien", "Mã Nhân Viên");
                dgvNV.Columns.Add("HoTen", "Họ Tên");
                dgvNV.Columns.Add("CCCD_CMND", "CCCD/CMND");
                dgvNV.Columns.Add("NgayVaoLam", "Ngày Vào Làm");
                dgvNV.Columns.Add("NgaySinh", "Ngày Sinh");
                dgvNV.Columns.Add("GioiTinh", "Giới Tính");
                dgvNV.Columns.Add("SoDienThoai", "Số Điện Thoại");
                dgvNV.Columns.Add("Email", "Email");
                dgvNV.Columns.Add("DiaChi", "Địa Chỉ");
                dgvNV.Columns.Add("MaPhongBan", "Mã Phòng Ban");
                dgvNV.Columns.Add("MaChucVu", "Mã Chức Vụ");
                dgvNV.Columns.Add("MaTrinhDo", "Mã Trình Độ");
                dgvNV.Columns.Add("MaBaoHiem", "Mã Bảo Hiểm");
                dgvNV.Columns.Add("MaHopDong", "Mã Hợp Đồng");
                dgvNV.Columns.Add("ConLam", "Còn Làm");
                dgvNV.Columns.Add("AnhNhanVien", "Ảnh Nhân Viên");
            }

            // Đảm bảo cột trong DataGridView tương ứng với cột trong cơ sở dữ liệu
            dgvNV.Columns["MaNhanVien"].DataPropertyName = "MaNhanVien";
            dgvNV.Columns["HoTen"].DataPropertyName = "HoTen";
            dgvNV.Columns["CCCD"].DataPropertyName = "CCCD";
            dgvNV.Columns["NgayVaoLam"].DataPropertyName = "NgayVaoLam";
            dgvNV.Columns["NgaySinh"].DataPropertyName = "NgaySinh";
            dgvNV.Columns["GioiTinh"].DataPropertyName = "GioiTinh";
            dgvNV.Columns["SoDienThoai"].DataPropertyName = "SoDienThoai";
            dgvNV.Columns["Email"].DataPropertyName = "Email";
            dgvNV.Columns["DiaChi"].DataPropertyName = "DiaChi";
            dgvNV.Columns["MaPhongBan"].DataPropertyName = "MaPhongBan";
            dgvNV.Columns["MaChucVu"].DataPropertyName = "MaChucVu";
            dgvNV.Columns["MaTrinhDo"].DataPropertyName = "MaTrinhDo";
            dgvNV.Columns["MaBaoHiem"].DataPropertyName = "MaBaoHiem";
            dgvNV.Columns["MaHopDong"].DataPropertyName = "MaHopDong";
            dgvNV.Columns["ConLam"].DataPropertyName = "ConLam";
            dgvNV.Columns["AnhNhanVien"].DataPropertyName = "AnhNhanVien";

            lblTrang.Text = $"Số trang: {currentPage} / {totalPages}";
        }


        private void LoadComboBoxData()
        {
            // Giả sử BUS có phương thức lấy danh sách hợp đồng
            cbLoaiHopDong.DataSource = nhanVienBUS.GetDanhSachHopDong();
            cbLoaiHopDong.DisplayMember = "TenHopDong";  // Hiển thị tên
            cbLoaiHopDong.ValueMember = "MaHopDong";  // Lấy mã khi chọn

            cbPhongBan.DataSource = nhanVienBUS.GetDanhSachPhongBan();
            cbPhongBan.DisplayMember = "TenPhongBan";
            cbPhongBan.ValueMember = "MaPhongBan";

            cbChucVu.DataSource = nhanVienBUS.GetDanhSachChucVu();
            cbChucVu.DisplayMember = "TenChucVu";
            cbChucVu.ValueMember = "MaChucVu";

            cbTrinhDo.DataSource = nhanVienBUS.GetDanhSachTrinhDo();
            cbTrinhDo.DisplayMember = "TenTrinhDo";
            cbTrinhDo.ValueMember = "MaTrinhDo";

            cbBaoHiem.DataSource = nhanVienBUS.GetDanhSachBaoHiem();
            cbBaoHiem.DisplayMember = "TenBaoHiem";
            cbBaoHiem.ValueMember = "MaBaoHiem";
        }


        private void btn_Sua_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out string error))
            {
                MessageBox.Show("Vui lòng kiểm tra lại thông tin:\n" + error, "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                // Kiểm tra nếu mã nhân viên trống
                if (string.IsNullOrEmpty(txtMaNhanVien.Text))
                {
                    MessageBox.Show("Vui lòng chọn nhân viên cần cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Tạo đối tượng NhanVienDTO với dữ liệu từ form
                NhanVienDTO nv = new NhanVienDTO()
                {
                    MaNhanVien = txtMaNhanVien.Text,
                    HoTen = txtHoTen.Text,
                    CCCD = txtCCCD.Text,
                    NgaySinh = dtNgaySinh.Value,
                    GioiTinh = (chkNam.Checked) ? "Nam" : "Nữ",
                    SoDienThoai = txtSoDienThoai.Text,
                    Email = txtEmail.Text,
                    DiaChi = txtDiaChi.Text,
                    MaPhongBan = cbPhongBan.SelectedValue?.ToString(),
                    MaChucVu = cbChucVu.SelectedValue?.ToString(),
                    MaTrinhDo = cbTrinhDo.SelectedValue?.ToString(),
                    MaBaoHiem = cbBaoHiem.SelectedValue?.ToString()
                };

                // Gọi phương thức cập nhật nhân viên từ BUS
                bool success = nhanVienBUS.UpdateNhanVien(nv);

                if (success)
                {
                    MessageBox.Show("Cập nhật nhân viên thành công!");
                    LoadData();  // Tải lại danh sách nhân viên
                }
                else
                {
                    MessageBox.Show("Không thể cập nhật nhân viên. Kiểm tra lại dữ liệu.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra xem có dòng nào được chọn trong DataGridView không
                if (dgvNV.SelectedRows.Count > 0)
                {
                    // Lấy mã nhân viên từ dòng đã chọn
                    string MaNhanVien = dgvNV.SelectedRows[0].Cells["MaNhanVien"].Value.ToString();

                    // Xác nhận với người dùng trước khi xóa
                    DialogResult dialogResult = MessageBox.Show("Bạn có chắc chắn muốn xóa nhân viên này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (dialogResult == DialogResult.Yes)
                    {
                        // Gọi phương thức xóa nhân viên từ BUS (hoặc DAO)
                        bool success = nhanVienBUS.DeleteNhanVien(MaNhanVien);

                        // Kiểm tra kết quả xóa
                        if (success)
                        {
                            MessageBox.Show("Xóa nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData();  // Tải lại dữ liệu sau khi xóa
                        }
                        else
                        {
                            MessageBox.Show("Xóa nhân viên thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message);
            }
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out string error))
            {
                MessageBox.Show("Vui lòng kiểm tra lại thông tin:\n" + error, "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Tạo đối tượng NhanVienDTO với các giá trị nhập từ form
            NhanVienDTO nv = new NhanVienDTO()
            {
                MaNhanVien = txtMaNhanVien.Text,
                HoTen = txtHoTen.Text,
                CCCD = txtCCCD.Text,
                NgaySinh = dtNgaySinh.Value,
                SoDienThoai = txtSoDienThoai.Text,
                Email = txtEmail.Text,
                DiaChi = txtDiaChi.Text,
                NgayVaoLam = dtNgayVaoLam.Value,
                MaHopDong = cbLoaiHopDong.SelectedValue.ToString(),  // Lấy mã hợp đồng thay vì tên
                MaPhongBan = cbPhongBan.SelectedValue.ToString(),
                MaChucVu = cbChucVu.SelectedValue.ToString(),
                MaTrinhDo = cbTrinhDo.SelectedValue.ToString(),
                MaBaoHiem = cbBaoHiem.SelectedValue.ToString(),
                GioiTinh = (chkNam.Checked) ? "Nam" : "Nữ"  
            };
           

            // Thêm nhân viên vào cơ sở dữ liệu thông qua bus
            bool success = nhanVienBUS.AddNhanVien(nv);

            // Kiểm tra xem việc thêm nhân viên có thành công hay không
            if (success)
            {
                // Cập nhật lại DataGridView với dữ liệu mới
                LoadData();  // Gọi lại hàm LoadData để làm mới danh sách nhân viên trong DataGridView

                MessageBox.Show("Thêm nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Thêm nhân viên thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string keyword = materialtxtTimKiem.Text.Trim(); // Lấy từ khóa tìm kiếm
            // Kiểm tra ràng buộc chuỗi tìm kiếm
            string pattern = @"^[a-zA-Z0-9\s]{1,50}$";
            if (!System.Text.RegularExpressions.Regex.IsMatch(keyword, pattern))
            {
                MessageBox.Show("Từ khóa tìm kiếm không hợp lệ (không quá 50 ký tự, không chứa ký tự đặc biệt).",
                                "Lỗi tìm kiếm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Tìm kiếm nhân viên theo từ khóa

            if (!string.IsNullOrEmpty(keyword))
            {
                // Gọi phương thức tìm kiếm trong BUS và nhận dữ liệu tìm được
                DataTable result = nhanVienBUS.TimKiemNhanVien(keyword);

                // Hiển thị kết quả tìm kiếm trong DataGridView
                dgvNV.DataSource = result;
            }
            else
            {
                // Nếu không có từ khóa tìm kiếm, tải lại dữ liệu
                LoadData();
            }
        }

        private void btn_Reset_Click(object sender, EventArgs e)
        {
            // Làm trống các TextBox
            txtMaNhanVien.Clear();
            txtHoTen.Clear();
            txtCCCD.Clear();
            txtSoDienThoai.Clear();
            txtEmail.Clear();
            txtDiaChi.Clear();

            // Đặt lại các ComboBox về giá trị mặc định (trống hoặc giá trị đầu tiên)
            cbPhongBan.SelectedIndex = -1;
            cbChucVu.SelectedIndex = -1;
            cbTrinhDo.SelectedIndex = -1;
            cbBaoHiem.SelectedIndex = -1;
            cbLoaiHopDong.SelectedIndex = -1;

            // Đặt lại các CheckBox
            chkNam.Checked = false;
            chkNu.Checked = false;

            // Đặt lại ngày tháng về giá trị mặc định (ngày hiện tại)
            dtNgaySinh.Value = DateTime.Now;
            dtNgayVaoLam.Value = DateTime.Now;
        }


        // Thêm vào sự kiện CellClick của DataGridView
        private void dgvNV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra nếu người dùng nhấp vào dòng hợp lệ (không phải header)
            if (e.RowIndex >= 0)
            {
                // Lấy dòng đã chọn
                DataGridViewRow selectedRow = dgvNV.Rows[e.RowIndex];

                // Điền giá trị vào các TextBox
                txtMaNhanVien.Text = selectedRow.Cells["MaNhanVien"].Value.ToString();
                txtHoTen.Text = selectedRow.Cells["HoTen"].Value.ToString();
                txtCCCD.Text = selectedRow.Cells["CCCD"].Value.ToString();
                dtNgaySinh.Value = Convert.ToDateTime(selectedRow.Cells["NgaySinh"].Value);
                txtSoDienThoai.Text = selectedRow.Cells["SoDienThoai"].Value.ToString();
                txtEmail.Text = selectedRow.Cells["Email"].Value.ToString();
                txtDiaChi.Text = selectedRow.Cells["DiaChi"].Value.ToString();

                // Các ComboBox
                cbPhongBan.SelectedValue = selectedRow.Cells["MaPhongBan"].Value.ToString();
                cbChucVu.SelectedValue = selectedRow.Cells["MaChucVu"].Value.ToString();
                cbTrinhDo.SelectedValue = selectedRow.Cells["MaTrinhDo"].Value.ToString();
                cbBaoHiem.SelectedValue = selectedRow.Cells["MaBaoHiem"].Value.ToString();

                // Xử lý giới tính (Nam/Nữ)
                if (selectedRow.Cells["GioiTinh"].Value.ToString() == "Nam")
                {
                    chkNam.Checked = true;
                    chkNu.Checked = false;
                }
                else
                {
                    chkNu.Checked = true;
                    chkNam.Checked = false;
                }
            }
        }

        private bool ValidateInput(out string error)
        {
            StringBuilder sb = new StringBuilder();
            error = "";
            string pattern = @"^[\p{L}\p{N}\s]{1,50}$"; // Cho phép chữ có dấu + số + khoảng trắng

            if (string.IsNullOrWhiteSpace(txtMaNhanVien.Text) || txtMaNhanVien.Text.Length > 50)
                sb.AppendLine("- Mã nhân viên không được để trống và tối đa 50 ký tự.");

            if (string.IsNullOrWhiteSpace(txtHoTen.Text) || txtHoTen.Text.Length > 50)
                sb.AppendLine("- Họ tên không được để trống và tối đa 50 ký tự.");

            if (string.IsNullOrWhiteSpace(txtDiaChi.Text) || txtDiaChi.Text.Length > 100)
                sb.AppendLine("- Địa chỉ không được để trống và tối đa 100 ký tự.");

            if (string.IsNullOrWhiteSpace(txtEmail.Text) || !System.Text.RegularExpressions.Regex.IsMatch(txtEmail.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                sb.AppendLine("- Email không hợp lệ.");

            if (string.IsNullOrWhiteSpace(txtSoDienThoai.Text) || !System.Text.RegularExpressions.Regex.IsMatch(txtSoDienThoai.Text, @"^\d{10}$"))
                sb.AppendLine("- Số điện thoại phải gồm đúng 10 chữ số.");

            if (string.IsNullOrWhiteSpace(txtCCCD.Text) || !System.Text.RegularExpressions.Regex.IsMatch(txtCCCD.Text, @"^\d{12}$"))
                sb.AppendLine("- CCCD phải gồm đúng 12 chữ số.");

            if (cbPhongBan.SelectedIndex == -1)
                sb.AppendLine("- Vui lòng chọn Phòng ban.");

            if (cbChucVu.SelectedIndex == -1)
                sb.AppendLine("- Vui lòng chọn Chức vụ.");

            if (cbTrinhDo.SelectedIndex == -1)
                sb.AppendLine("- Vui lòng chọn Trình độ.");

            if (cbBaoHiem.SelectedIndex == -1)
                sb.AppendLine("- Vui lòng chọn Bảo hiểm.");

            if (cbLoaiHopDong.SelectedIndex == -1)
                sb.AppendLine("- Vui lòng chọn Hợp đồng.");

            if (!chkNam.Checked && !chkNu.Checked)
                sb.AppendLine("- Vui lòng chọn Giới tính.");

            error = sb.ToString();
            return string.IsNullOrEmpty(error);
        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
            currentPage = 1;
            LoadDataNhanVien();
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                LoadDataNhanVien();
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (currentPage < totalPages)
            {
                currentPage++;
                LoadDataNhanVien();
            }
        }

        private void btnLast_Click(object sender, EventArgs e)
        {
            currentPage = totalPages;
            LoadDataNhanVien();
        }

    }
}
