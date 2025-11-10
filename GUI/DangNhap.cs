using System;
using System.Configuration;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;

namespace QuanLyNhanSu
{
    public partial class DangNhap : MaterialSkin.Controls.MaterialForm
    {
        private TaiKhoanBUS taiKhoanBUS = new TaiKhoanBUS();
        private int loginAttempts = 0;
        private readonly int maxLoginAttempts;

        public DangNhap()
        {
            InitializeComponent();
            
            // Get max login attempts from config
            maxLoginAttempts = int.Parse(ConfigurationManager.AppSettings["MaxLoginAttempts"] ?? "3");
            
            // Event handlers
            this.materialQuenMatKhau.Click += MaterialQuenMatKhau_Click;
            this.materialChb_HienMatKhau.CheckedChanged += materialChb_HienMatKhau_CheckedChanged;
            this.materialDanhNhap.Click += MaterialDanhNhap_Click;
            this.btnClose.Click += BtnClose_Click;

            // MaterialSkin setup
            SetupMaterialSkin();

            // Initialize form
            InitializeForm();
        }

        private void SetupMaterialSkin()
        {
            var materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;

            materialSkinManager.ColorScheme = new ColorScheme(
                Primary.Blue600, Primary.Blue700,
                Primary.Blue200, Accent.LightBlue200,
                TextShade.WHITE
            );
        }

        private void InitializeForm()
        {
            this.materialMatKhau.PasswordChar = '*';
            this.materialTenDangNhap.Text = "";
            this.materialMatKhau.Text = "";
            
            // Set form properties
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
        }

        private void MaterialQuenMatKhau_Click(object sender, EventArgs e)
        {
            try
            {
                QuenMatKhau formQuen = new QuenMatKhau();
                formQuen.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi mở form quên mật khẩu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MaterialDanhNhap_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate input
                if (!ValidateLoginInput())
                    return;

                // Check login attempts
                if (loginAttempts >= maxLoginAttempts)
                {
                    MessageBox.Show($"Bạn đã nhập sai quá {maxLoginAttempts} lần. Tài khoản đã bị khóa tạm thời.", 
                                  "Tài khoản bị khóa", 
                                  MessageBoxButtons.OK, 
                                  MessageBoxIcon.Warning);
                    return;
                }

                string tenTaiKhoan = materialTenDangNhap.Text.Trim();
                string matKhau = materialMatKhau.Text;

                // Attempt login
                TaiKhoanDTO taiKhoan = taiKhoanBUS.DangNhap(tenTaiKhoan, matKhau);

                if (taiKhoan != null)
                {
                    // Reset login attempts on successful login
                    loginAttempts = 0;
                    
                    // Log successful login
                    LogLoginAttempt(tenTaiKhoan, true);

                    this.Hide();

                    // Show welcome form
                    FormChaoMung chaoMung = new FormChaoMung(taiKhoan.TenTaiKhoan);
                    var result = chaoMung.ShowDialog();

                    if (result == DialogResult.OK)
                    {
                        // Navigate to appropriate form based on role
                        NavigateToMainForm(taiKhoan);
                    }
                    else
                    {
                        Application.Exit();
                    }
                }
                else
                {
                    loginAttempts++;
                    LogLoginAttempt(tenTaiKhoan, false);
                    
                    string message = $"Sai tên đăng nhập hoặc mật khẩu!\nSố lần thử còn lại: {maxLoginAttempts - loginAttempts}";
                    MessageBox.Show(message, "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi đăng nhập: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateLoginInput()
        {
            string tenTaiKhoan = materialTenDangNhap.Text?.Trim();
            string matKhau = materialMatKhau.Text;

            if (string.IsNullOrEmpty(tenTaiKhoan))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                materialTenDangNhap.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(matKhau))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                materialMatKhau.Focus();
                return false;
            }

            return true;
        }

        private void NavigateToMainForm(TaiKhoanDTO taiKhoan)
        {
            try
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
                        MessageBox.Show("Vai trò không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        Application.Exit();
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi mở form chính: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
            }
        }

        private void LogLoginAttempt(string username, bool success)
        {
            try
            {
                string logPath = ConfigurationManager.AppSettings["LogFilePath"] ?? "Logs";
                if (!System.IO.Directory.Exists(logPath))
                {
                    System.IO.Directory.CreateDirectory(logPath);
                }

                string logFile = System.IO.Path.Combine(logPath, $"Login_{DateTime.Now:yyyyMMdd}.log");
                string status = success ? "SUCCESS" : "FAILED";
                string logMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] LOGIN {status} - User: {username}{Environment.NewLine}";
                
                System.IO.File.AppendAllText(logFile, logMessage);
            }
            catch
            {
                // Ignore logging errors
            }
        }

        private void materialChb_HienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            materialMatKhau.PasswordChar = materialChb_HienMatKhau.Checked ? '\0' : '*';
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show("Bạn có muốn thoát chương trình không?",
                                                      "Xác nhận thoát",
                                                      MessageBoxButtons.YesNo,
                                                      MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    Application.Exit();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi thoát ứng dụng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}