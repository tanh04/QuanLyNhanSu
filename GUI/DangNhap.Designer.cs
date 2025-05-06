using System.Windows.Forms;

namespace QuanLyNhanSu
{
    partial class DangNhap
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.materialTenDangNhap = new MaterialSkin.Controls.MaterialSingleLineTextField();
            this.materialMatKhau = new MaterialSkin.Controls.MaterialSingleLineTextField();
            this.panel2 = new System.Windows.Forms.Panel();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.materialQuenMatKhau = new MaterialSkin.Controls.MaterialRaisedButton();
            this.materialDanhNhap = new MaterialSkin.Controls.MaterialRaisedButton();
            this.materialChb_HienMatKhau = new MaterialSkin.Controls.MaterialCheckBox();
            this.panel4 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.materialTenDangNhap);
            this.panel1.Controls.Add(this.materialMatKhau);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(952, 516);
            this.panel1.TabIndex = 0;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.RoyalBlue;
            this.panel3.Controls.Add(this.btnClose);
            this.panel3.Controls.Add(this.label1);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(952, 61);
            this.panel3.TabIndex = 9;
            // 
            // btnClose
            // 
            this.btnClose.Image = global::QuanLyNhanSu.Properties.Resources.close1;
            this.btnClose.Location = new System.Drawing.Point(9, 7);
            this.btnClose.Margin = new System.Windows.Forms.Padding(0);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 40);
            this.btnClose.TabIndex = 1;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(256, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(442, 38);
            this.label1.TabIndex = 0;
            this.label1.Text = "PHẦN MỀM QUẢN LÝ NHÂN SỰ";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // materialTenDangNhap
            // 
            this.materialTenDangNhap.Depth = 0;
            this.materialTenDangNhap.Hint = "Tên đăng nhập";
            this.materialTenDangNhap.Location = new System.Drawing.Point(601, 117);
            this.materialTenDangNhap.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialTenDangNhap.Name = "materialTenDangNhap";
            this.materialTenDangNhap.PasswordChar = '\0';
            this.materialTenDangNhap.SelectedText = "";
            this.materialTenDangNhap.SelectionLength = 0;
            this.materialTenDangNhap.SelectionStart = 0;
            this.materialTenDangNhap.Size = new System.Drawing.Size(300, 28);
            this.materialTenDangNhap.TabIndex = 3;
            this.materialTenDangNhap.UseSystemPasswordChar = false;
            // 
            // materialMatKhau
            // 
            this.materialMatKhau.Depth = 0;
            this.materialMatKhau.Hint = "Mật khẩu";
            this.materialMatKhau.Location = new System.Drawing.Point(601, 177);
            this.materialMatKhau.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialMatKhau.Name = "materialMatKhau";
            this.materialMatKhau.PasswordChar = '*';
            this.materialMatKhau.SelectedText = "";
            this.materialMatKhau.SelectionLength = 0;
            this.materialMatKhau.SelectionStart = 0;
            this.materialMatKhau.Size = new System.Drawing.Size(300, 28);
            this.materialMatKhau.TabIndex = 4;
            this.materialMatKhau.UseSystemPasswordChar = false;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.pictureBox3);
            this.panel2.Controls.Add(this.pictureBox2);
            this.panel2.Controls.Add(this.pictureBox1);
            this.panel2.Controls.Add(this.materialQuenMatKhau);
            this.panel2.Controls.Add(this.materialDanhNhap);
            this.panel2.Controls.Add(this.materialChb_HienMatKhau);
            this.panel2.Controls.Add(this.panel4);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(952, 516);
            this.panel2.TabIndex = 8;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = global::QuanLyNhanSu.Properties.Resources._lock;
            this.pictureBox3.Location = new System.Drawing.Point(551, 173);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(32, 32);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 2;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::QuanLyNhanSu.Properties.Resources.user;
            this.pictureBox2.Location = new System.Drawing.Point(551, 113);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(32, 32);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 1;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Left;
            this.pictureBox1.Image = global::QuanLyNhanSu.Properties.Resources.download;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(493, 516);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // materialQuenMatKhau
            // 
            this.materialQuenMatKhau.Depth = 0;
            this.materialQuenMatKhau.Location = new System.Drawing.Point(638, 348);
            this.materialQuenMatKhau.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialQuenMatKhau.Name = "materialQuenMatKhau";
            this.materialQuenMatKhau.Primary = true;
            this.materialQuenMatKhau.Size = new System.Drawing.Size(173, 42);
            this.materialQuenMatKhau.TabIndex = 7;
            this.materialQuenMatKhau.Text = "QUÊN MẬT KHẨU";
            this.materialQuenMatKhau.Click += new System.EventHandler(this.MaterialQuenMatKhau_Click);
            // 
            // materialDanhNhap
            // 
            this.materialDanhNhap.Depth = 0;
            this.materialDanhNhap.Location = new System.Drawing.Point(549, 287);
            this.materialDanhNhap.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialDanhNhap.Name = "materialDanhNhap";
            this.materialDanhNhap.Primary = true;
            this.materialDanhNhap.Size = new System.Drawing.Size(340, 42);
            this.materialDanhNhap.TabIndex = 6;
            this.materialDanhNhap.Text = "ĐĂNG NHẬP";
            this.materialDanhNhap.Click += new System.EventHandler(this.materialDanhNhap_Click);
            // 
            // materialChb_HienMatKhau
            // 
            this.materialChb_HienMatKhau.Depth = 0;
            this.materialChb_HienMatKhau.Font = new System.Drawing.Font("Roboto", 10F);
            this.materialChb_HienMatKhau.Location = new System.Drawing.Point(549, 232);
            this.materialChb_HienMatKhau.Margin = new System.Windows.Forms.Padding(0);
            this.materialChb_HienMatKhau.MouseLocation = new System.Drawing.Point(-1, -1);
            this.materialChb_HienMatKhau.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialChb_HienMatKhau.Name = "materialChb_HienMatKhau";
            this.materialChb_HienMatKhau.Ripple = true;
            this.materialChb_HienMatKhau.Size = new System.Drawing.Size(139, 24);
            this.materialChb_HienMatKhau.TabIndex = 5;
            this.materialChb_HienMatKhau.Text = "Hiện mật khẩu";
            this.materialChb_HienMatKhau.CheckedChanged += new System.EventHandler(this.materialChb_HienMatKhau_CheckedChanged);
            // 
            // panel4
            // 
            this.panel4.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel4.Location = new System.Drawing.Point(518, 86);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(410, 399);
            this.panel4.TabIndex = 8;
            // 
            // DangNhap
            // 
            this.ClientSize = new System.Drawing.Size(952, 516);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.Name = "DangNhap";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hệ Thống Quản Lý Nhân Sự";
            this.panel1.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }


        #endregion
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox2;
        private MaterialSkin.Controls.MaterialSingleLineTextField materialTenDangNhap;
        private MaterialSkin.Controls.MaterialSingleLineTextField materialMatKhau;
        private MaterialSkin.Controls.MaterialRaisedButton materialDanhNhap;
        private MaterialSkin.Controls.MaterialCheckBox materialChb_HienMatKhau;
        private MaterialSkin.Controls.MaterialRaisedButton materialQuenMatKhau;
        private System.Windows.Forms.Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private Label label1;
        private Button btnClose;
        private Panel panel4;
    }
}