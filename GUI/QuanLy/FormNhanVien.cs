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
using System.IO;
//using OfficeOpenXml;
using Excel = Microsoft.Office.Interop.Excel;
namespace QuanLyNhanSu
{
    // private static string connectionString = @"Data Source=LAPTOP-EI5CLIKE;Initial Catalog=QuanLyNhanSu;Integrated Security=True";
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
            this.ControlBox = true;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.btn_Them.Click += new System.EventHandler(this.btn_Them_Click);
            this.btn_Sua.Click += new System.EventHandler(this.btn_Sua_Click);
            this.btn_Xoa.Click += new System.EventHandler(this.btn_Xoa_Click);
            this.btn_TimKiem.Click += new System.EventHandler(this.btn_TimKiem_Click);
            this.btn_Export.Click += new System.EventHandler(this.btn_Export_Click);
            this.btn_Reset.Click += new System.EventHandler(this.btn_Reset_Click);
            this.dgvNV.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNV_CellClick);

            this.Load += FormNhanVien_Load;

        }

        // Hàm này sẽ tự động gọi khi form được load (không cần gọi nữa)
        private void FormNhanVien_Load(object sender, EventArgs e)
        {
            LoadData();
            LoadComboBoxData();
        }
        public void LoadData()
        {
            // Tải dữ liệu cho ComboBox và DataGridView
            LoadDataNhanVien(); // Tải danh sách phòng ban vào DataGridView
        }

        private void LoadDataNhanVien()
        {
            //Lấy toàn bộ dữ liệu từ database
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
                dgvNV.Columns.Add("CCCD", "CCCD");
                dgvNV.Columns.Add("NgayVaoLam", "Ngày Vào Làm");
                dgvNV.Columns.Add("NgaySinh", "Ngày Sinh");
                dgvNV.Columns.Add("GioiTinh", "Giới Tính");
                dgvNV.Columns.Add("SoDienThoai", "Số Điện Thoại");
                dgvNV.Columns.Add("Email", "Email");
                dgvNV.Columns.Add("DiaChi", "Địa Chỉ");
                dgvNV.Columns.Add("TenPhongBan", "Phòng Ban");             // TenPhongBan
                dgvNV.Columns.Add("TenChucVu", "Chức Vụ");                 // TenChucVu
                dgvNV.Columns.Add("TenTrinhDo", "Trình Độ");            // TenTrinhDo
                dgvNV.Columns.Add("TenBaoHiem", "Bảo Hiểm");            // TenBaoHiem
                dgvNV.Columns.Add("TenHopDong", "Hợp Đồng");            // TenHopDong
                dgvNV.Columns.Add("AnhNhanVien", "Ảnh Nhân Viên");
                dgvNV.Columns.Add("MaTaiKhoan", "Mã Tài Khoản");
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
            dgvNV.Columns["TenPhongBan"].DataPropertyName = "TenPhongBan";
            dgvNV.Columns["TenChucVu"].DataPropertyName = "TenChucVu";
            dgvNV.Columns["TenTrinhDo"].DataPropertyName = "TenTrinhDo";
            dgvNV.Columns["TenBaoHiem"].DataPropertyName = "TenBaoHiem";
            dgvNV.Columns["TenHopDong"].DataPropertyName = "TenHopDong";
            dgvNV.Columns["AnhNhanVien"].DataPropertyName = "AnhNhanVien";
            dgvNV.Columns["MaTaiKhoan"].DataPropertyName = "MaTaiKhoan";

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

        private byte[] ChuyenAnhThanhMangByte(string path)
        {
            return File.ReadAllBytes(path);
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            //btn_Them.Enabled = false;
            if (!ValidateInput(out string error))
            {
                MessageBox.Show("Vui lòng kiểm tra lại thông tin:\n" + error, "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Kiểm tra mã nhân viên có trùng trong CSDL không
            if (NhanVienBUS.KiemTraTonTaiMaNhanVien(txtMaNhanVien.Text.Trim()))
            {
                MessageBox.Show("Mã nhân viên đã tồn tại! Vui lòng nhập mã khác.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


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
                MaHopDong = cbLoaiHopDong.SelectedValue?.ToString(),
                MaPhongBan = cbPhongBan.SelectedValue?.ToString(),
                MaChucVu = cbChucVu.SelectedValue?.ToString(),
                MaTrinhDo = cbTrinhDo.SelectedValue?.ToString(),
                MaBaoHiem = cbBaoHiem.SelectedValue?.ToString(),
                GioiTinh = chkNam.Checked ? "Nam" : "Nữ",
                MaTaiKhoan = txtMaTaiKhoan.Text
            };

            // Xử lý ảnh
            try
            {
                if (picAnhNhanVien.Image != null && !string.IsNullOrEmpty(txtMaNhanVien.Text))
                {
                    string folderPath = Path.Combine(Application.StartupPath, "Images");
                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    string filePath = Path.Combine(folderPath, txtMaNhanVien.Text + ".jpg");
                    picAnhNhanVien.Image.Save(filePath);
                    nv.AnhNhanVien = ChuyenAnhThanhMangByte(filePath);
                }
                else
                {
                    nv.AnhNhanVien = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xử lý ảnh: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                nv.AnhNhanVien = null;
            }

            try
            {
                bool success = nhanVienBUS.AddNhanVien(nv);
                if (success)
                {
                    LoadData();
                    MessageBox.Show("Thêm nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Thêm nhân viên thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm nhân viên:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btn_Sua_Click(object sender, EventArgs e)
        {
           // btn_Sua.Enabled = false;
            if (!ValidateInput(out string error))
            {
                MessageBox.Show("Vui lòng kiểm tra lại thông tin:\n" + error, "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtMaNhanVien.Text))
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Kiểm tra mã nhân viên có trùng trong CSDL không
            if (NhanVienBUS.KiemTraTonTaiMaNhanVien(txtMaNhanVien.Text.Trim()))
            {
                MessageBox.Show("Mã nhân viên đã tồn tại! Vui lòng nhập mã khác.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            NhanVienDTO nv = new NhanVienDTO()
            {
                MaNhanVien = txtMaNhanVien.Text,
                HoTen = txtHoTen.Text,
                CCCD = txtCCCD.Text,
                NgaySinh = dtNgaySinh.Value,
                GioiTinh = chkNam.Checked ? "Nam" : "Nữ",
                SoDienThoai = txtSoDienThoai.Text,
                Email = txtEmail.Text,
                DiaChi = txtDiaChi.Text,
                NgayVaoLam = dtNgayVaoLam.Value, // ✅ THÊM VÀO
                MaPhongBan = cbPhongBan.SelectedValue?.ToString(),
                MaChucVu = cbChucVu.SelectedValue?.ToString(),
                MaTrinhDo = cbTrinhDo.SelectedValue?.ToString(),
                MaBaoHiem = cbBaoHiem.SelectedValue?.ToString(),
                MaTaiKhoan = txtMaTaiKhoan.Text
            };

            // Xử lý ảnh
            try
            {
                if (picAnhNhanVien.Image != null && !string.IsNullOrEmpty(txtMaNhanVien.Text))
                {
                    string folderPath = Path.Combine(Application.StartupPath, "Images");
                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    string filePath = Path.Combine(folderPath, txtMaNhanVien.Text + ".jpg");
                    picAnhNhanVien.Image.Save(filePath);
                    nv.AnhNhanVien = ChuyenAnhThanhMangByte(filePath);
                }
                else
                {
                    nv.AnhNhanVien = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xử lý ảnh: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                nv.AnhNhanVien = null;
            }

            try
            {
                bool success = nhanVienBUS.UpdateNhanVien(nv);
                if (success)
                {
                    MessageBox.Show("Cập nhật nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Không thể cập nhật nhân viên. Kiểm tra lại dữ liệu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật nhân viên:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvNV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow selectedRow = dgvNV.Rows[e.RowIndex];

                txtMaNhanVien.Text = selectedRow.Cells["MaNhanVien"].Value.ToString();
                txtHoTen.Text = selectedRow.Cells["HoTen"].Value.ToString();
                txtCCCD.Text = selectedRow.Cells["CCCD"].Value.ToString();
                dtNgaySinh.Value = Convert.ToDateTime(selectedRow.Cells["NgaySinh"].Value);
                txtSoDienThoai.Text = selectedRow.Cells["SoDienThoai"].Value.ToString();
                txtEmail.Text = selectedRow.Cells["Email"].Value.ToString();
                txtDiaChi.Text = selectedRow.Cells["DiaChi"].Value.ToString();
                cbPhongBan.SelectedValue = selectedRow.Cells["TenPhongBan"].Value.ToString();
                cbChucVu.SelectedValue = selectedRow.Cells["TenChucVu"].Value.ToString();
                cbTrinhDo.SelectedValue = selectedRow.Cells["TenTrinhDo"].Value.ToString();
                cbBaoHiem.SelectedValue = selectedRow.Cells["TenBaoHiem"].Value.ToString();

                string gioiTinh = selectedRow.Cells["GioiTinh"].Value.ToString();
                chkNam.Checked = gioiTinh == "Nam";
                chkNu.Checked = gioiTinh == "Nữ";

                // Hiển thị ảnh
                if (selectedRow.Cells["AnhNhanVien"].Value != DBNull.Value)
                {
                    byte[] imageBytes = (byte[])selectedRow.Cells["AnhNhanVien"].Value;
                    using (MemoryStream ms = new MemoryStream(imageBytes))
                    {
                        picAnhNhanVien.Image = System.Drawing.Image.FromStream(ms); // Specify System.Drawing.Image explicitly
                        picAnhNhanVien.SizeMode = PictureBoxSizeMode.StretchImage;
                    }
                }
                else
                {
                    picAnhNhanVien.Image = null;
                }

                if (selectedRow.DataGridView.Columns.Contains("MaTaiKhoan") &&
                     selectedRow.Cells["MaTaiKhoan"].Value != DBNull.Value)
                {
                    txtMaTaiKhoan.Text = selectedRow.Cells["MaTaiKhoan"].Value.ToString();
                }

            }
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvNV.SelectedRows.Count > 0)
                {
                    string MaNhanVien = dgvNV.SelectedRows[0].Cells["MaNhanVien"].Value?.ToString();

                    if (string.IsNullOrEmpty(MaNhanVien))
                    {
                        MessageBox.Show("Không thể lấy mã nhân viên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    DialogResult dialogResult = MessageBox.Show("Bạn có chắc chắn muốn xóa nhân viên này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (dialogResult == DialogResult.Yes)
                    {
                        bool success = nhanVienBUS.DeleteNhanVien(MaNhanVien);

                        if (success)
                        {
                            MessageBox.Show("Xóa nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData();
                        }
                        else
                        {
                            MessageBox.Show("Không thể xóa nhân viên. Có thể nhân viên này đang được sử dụng ở bảng khác (ví dụ: Hợp đồng, Bảo hiểm...).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn một nhân viên để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_TimKiem_Click(object sender, EventArgs e)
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
            //picAnhNhanVien();
            txtMaNhanVien.Clear();
            txtHoTen.Clear();
            txtCCCD.Clear();
            txtSoDienThoai.Clear();
            txtEmail.Clear();
            txtDiaChi.Clear();
            txtMaTaiKhoan.Clear();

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

        private void btnAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files (*.jpg; *.jpeg; *.png)|*.jpg;*.jpeg;*.png";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string fileName = Path.GetFileName(ofd.FileName);
                string destPath = Path.Combine(Application.StartupPath, "Images", fileName);

                // Tạo thư mục "Images" nếu chưa tồn tại
                if (!Directory.Exists(Path.Combine(Application.StartupPath, "Images")))
                {
                    Directory.CreateDirectory(Path.Combine(Application.StartupPath, "Images"));
                }

                // Copy file nếu chưa có
                if (!File.Exists(destPath))
                {
                    File.Copy(ofd.FileName, destPath);
                }

                // Hiển thị ảnh
                picAnhNhanVien.Image = System.Drawing.Image.FromFile(destPath);  // Specify System.Drawing.Image explicitly
                picAnhNhanVien.SizeMode = PictureBoxSizeMode.StretchImage;

                // Lưu tên ảnh nếu cần
                //txtAnhNhanVien.Text = fileName;
            }
        }
        private void ExportExcel(string path)
        {
            if (dgvNV.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Excel.Application application = new Excel.Application();
            application.Application.Workbooks.Add(Type.Missing);

            // Ghi tiêu đề cột
            for (int i = 0; i < dgvNV.Columns.Count; i++)
            {
                application.Cells[1, i + 1] = dgvNV.Columns[i].HeaderText;
            }

            // Ghi dữ liệu
            for (int i = 0; i < dgvNV.Rows.Count; i++)
            {
                for (int j = 0; j < dgvNV.Columns.Count; j++)
                {
                    var cellValue = dgvNV.Rows[i].Cells[j].Value;
                    application.Cells[i + 2, j + 1] = cellValue != null ? cellValue.ToString() : "";
                }
            }

            application.Columns.AutoFit();
            application.ActiveWorkbook.SaveCopyAs(path);
            application.ActiveWorkbook.Saved = true;
            application.Quit();
        }

        //private void ImportExcel(string path)
        //{
           
        //    using (ExcelPackage excelPackage = new ExcelPackage(new FileInfo(path)))
        //    {
        //        ExcelWorksheet excelWorksheet = excelPackage.Workbook.Worksheets[0];
        //        DataTable dataTable = new DataTable();
        //        for (int i = excelWorksheet.Dimension.Start.Column; i <= excelWorksheet.Dimension.End.Column; i++)
        //        {
        //            dataTable.Columns.Add(excelWorksheet.Cells[1, i].Value.ToString());
        //        }
        //        for (int i = excelWorksheet.Dimension.Start.Row + 1; i <= excelWorksheet.Dimension.End.Row; i++)
        //        {
        //            List<string> listRows = new List<string>();
        //            for (int j = excelWorksheet.Dimension.Start.Column; j <= excelWorksheet.Dimension.End.Column; j++)
        //            {
        //                var cellValue = excelWorksheet.Cells[i, j].Value;
        //                listRows.Add(cellValue != null ? cellValue.ToString() : "");
        //            }
        //            dataTable.Rows.Add(listRows.ToArray());
        //        }

        //        dgvNV.DataSource = dataTable;
        //    }
        //}
        private void btn_Export_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Excel Files|*.xlsx";
            saveFileDialog.Title = "Export Excel";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    ExportExcel(saveFileDialog.FileName);
                    MessageBox.Show("Xuất file thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Có lỗi xảy ra khi xuất file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        //private void btn_Import_Click(object sender, EventArgs e)
        //{
        //    OpenFileDialog openFileDialog = new OpenFileDialog();
        //    openFileDialog.Filter = "Excel Files|*.xlsx";
        //    openFileDialog.Title = "Import Excel";
        //    if (openFileDialog.ShowDialog() == DialogResult.OK)
        //    {
        //        try
        //        {
        //            ImportExcel(openFileDialog.FileName);
        //            MessageBox.Show("Nhập file thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //        }
        //        catch (Exception ex)
        //        {
        //            MessageBox.Show("Có lỗi xảy ra khi nhập file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        }

        //    }
        //}
    }
}