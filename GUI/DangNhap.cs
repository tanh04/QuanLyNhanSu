using System;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;

namespace QuanLyNhanSu
{
    public partial class DangNhap : MaterialSkin.Controls.MaterialForm
    {
        private TaiKhoanBUS taiKhoanBUS = new TaiKhoanBUS();

        public DangNhap()
        {
            InitializeComponent();
            this.materialQuenMatKhau.Click += MaterialQuenMatKhau_Click;
            this.materialChb_HienMatKhau.CheckedChanged += materialChb_HienMatKhau_CheckedChanged;

            // MaterialSkin setup
            var materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;

            materialSkinManager.ColorScheme = new ColorScheme(
                Primary.Blue600, Primary.Blue700,
                Primary.Blue200, Accent.LightBlue200,
                TextShade.WHITE
            );

            this.materialMatKhau.PasswordChar = '*';  // Ẩn mật khẩu
        }

        private void MaterialQuenMatKhau_Click(object sender, EventArgs e)
        {
            QuenMatKhau formQuen = new QuenMatKhau();
            formQuen.ShowDialog(); // Hiện form quên mật khẩu
        }

        private void materialDanhNhap_Click(object sender, EventArgs e)
        {
            string tenTaiKhoan = materialTenDangNhap.Text;
            string matKhau = materialMatKhau.Text;

            if (string.IsNullOrEmpty(tenTaiKhoan) || string.IsNullOrEmpty(matKhau))
            {
                MessageBox.Show("Vui lòng nhập tài khoản và mật khẩu!");
                return;
            }

            TaiKhoanDTO taiKhoan = taiKhoanBUS.DangNhap(tenTaiKhoan, matKhau);

            if (taiKhoan != null)
            {
                this.Hide(); // Ẩn form đăng nhập

                // Gọi form chào mừng
                FormChaoMung chaoMung = new FormChaoMung(taiKhoan.TenTaiKhoan);
                var result = chaoMung.ShowDialog();

                if (result == DialogResult.OK)
                {
                    switch (taiKhoan.MaVaiTro)
                    {
                        case "QL":
                            new QuanLy(taiKhoan).Show();
                            break;
                        case "KT":
                            new KeToan(taiKhoan).Show();
                            break;
                        case "NV":
                            new NhanVien(taiKhoan.MaNhanVien).Show();
                            break;
                        default:
                            MessageBox.Show("Vai trò không hợp lệ!");
                            Application.Exit();
                            break;
                    }
                }
                else
                {
                    // Người dùng không nhấn Next, thoát
                    Application.Exit();
                }
            }
            else
            {
                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!");
            }
        }

        private void materialChb_HienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            materialMatKhau.PasswordChar = materialChb_HienMatKhau.Checked ? '\0' : '*';
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có muốn thoát chương trình không?",
                                                  "Xác nhận thoát",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
            // Nếu chọn No thì không làm gì, tiếp tục chạy chương trình
        }

    }
}