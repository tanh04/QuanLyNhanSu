using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyNhanSu
{
    public partial class FormPhanQuyen : Form
    {
        private TaiKhoanDTO taiKhoanDangNhap;
        private string connectionString = @"Data Source=localhost;Initial Catalog=QuanLyNhanSu;Integrated Security=True";

        public FormPhanQuyen(TaiKhoanDTO taiKhoan)
        {
            InitializeComponent();
            taiKhoanDangNhap = taiKhoan;
        }

        private void FormPhanQuyen_Load(object sender, EventArgs e)
        {
            if (taiKhoanDangNhap == null || taiKhoanDangNhap.MaVaiTro != "QL")
            {
                MessageBox.Show("Bạn không có quyền truy cập chức năng này.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            this.BeginInvoke((MethodInvoker)delegate
            {
                LoadChucNang();
            });
        }

        private void LoadChucNang()
        {
            groupQuyen.Controls.Clear();
            List<ChucNangDTO> danhSach = new ChucNangDAO().LayDanhSachChucNang();
            int y = 20;

            foreach (var cn in danhSach)
            {
                CheckBox chk = new CheckBox
                {
                    Text = cn.TenChucNang,
                    Tag = cn.MaChucNang,
                    AutoSize = true,
                    Location = new Point(10, y)
                };

                groupQuyen.Controls.Add(chk);
                y += 30;
            }
        }

        private void LoadQuyenTheoTaiKhoan(string maTaiKhoan)
        {
            List<string> danhSachQuyen = new PhanQuyenChucNangDAO().LayDanhSachQuyenTheoTaiKhoan(maTaiKhoan);

            foreach (Control control in groupQuyen.Controls)
            {
                if (control is CheckBox chk)
                {
                    string maChucNang = chk.Tag.ToString();
                    chk.Checked = danhSachQuyen.Contains(maChucNang);
                }
            }
        }

        private void btn_TimKiem_Click(object sender, EventArgs e)
        {
            string tenTK = materialTenTaiKhoan.Text.Trim();
            if (string.IsNullOrEmpty(tenTK))
            {
                MessageBox.Show("Vui lòng nhập tên tài khoản cần tìm.", "Thông báo");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
            SELECT t.MaTaiKhoan, t.MaNhanVien, t.TenTaiKhoan, t.MaVaiTro, v.TenVaiTro
            FROM TaiKhoan t
            JOIN VaiTro v ON t.MaVaiTro = v.MaVaiTro
            WHERE t.TenTaiKhoan = @tenTK";
                    cmd.Parameters.AddWithValue("@tenTK", tenTK);

                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtMaTaiKhoan.Text = reader["MaTaiKhoan"].ToString();
                            txtMaNhanVien.Text = reader["MaNhanVien"].ToString();
                            txtTenTaiKhoan.Text = reader["TenTaiKhoan"].ToString();
                            txtVaiTro.Text = reader["TenVaiTro"].ToString();

                            taiKhoanDangNhap = new TaiKhoanDTO
                            {
                                MaTaiKhoan = reader["MaTaiKhoan"].ToString(),
                                MaNhanVien = reader["MaNhanVien"].ToString(),
                                TenTaiKhoan = reader["TenTaiKhoan"].ToString(),
                                MaVaiTro = reader["MaVaiTro"].ToString()
                            };

                            LoadChucNang();
                            LoadQuyenTheoTaiKhoan(taiKhoanDangNhap.MaTaiKhoan);
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy tài khoản.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }

        private void btn_CapNhat_Click(object sender, EventArgs e)
        {
            if (taiKhoanDangNhap == null)
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần phân quyền.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool daCapNhat = false;

            var danhSachQuyenHienTai = new PhanQuyenChucNangDAO().LayDanhSachQuyenTheoTaiKhoan(taiKhoanDangNhap.MaTaiKhoan);

            foreach (Control control in groupQuyen.Controls)
            {
                if (control is CheckBox chk)
                {
                    string maChucNang = chk.Tag.ToString();
                    bool dangChon = chk.Checked;
                    bool coTrongDB = danhSachQuyenHienTai.Contains(maChucNang);

                    if (dangChon && !coTrongDB)
                    {
                        new PhanQuyenChucNangDAO().ThemQuyen(taiKhoanDangNhap.MaTaiKhoan, maChucNang, taiKhoanDangNhap.MaVaiTro);
                        daCapNhat = true;
                    }
                    else if (!dangChon && coTrongDB)
                    {
                        new PhanQuyenChucNangDAO().XoaQuyen(taiKhoanDangNhap.MaTaiKhoan, maChucNang, taiKhoanDangNhap.MaVaiTro);
                        daCapNhat = true;
                    }
                }
            }

            if (daCapNhat)
            {
                MessageBox.Show("Cập nhật quyền thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Không có thay đổi quyền nào.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void btn_Reset_Click(object sender, EventArgs e)
        {
            // Xóa nội dung các TextBox
            txtMaTaiKhoan.Clear();
            txtMaNhanVien.Clear();
            txtTenTaiKhoan.Clear();
            materialTenTaiKhoan.Clear();
            txtVaiTro.Clear();

            // Bỏ chọn tất cả các quyền
            foreach (Control control in groupQuyen.Controls)
            {
                if (control is CheckBox chk)
                {
                    chk.Checked = false; // KHÔNG cần gỡ sự kiện CheckedChanged
                }
            }

            // Đặt lại tài khoản đang làm việc
            taiKhoanDangNhap = null;
        }

    }
}
