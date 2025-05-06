namespace QuanLyNhanSu
{
    partial class NhanVien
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
            this.sidebar = new System.Windows.Forms.FlowLayoutPanel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.btn_ThongTin = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btn_ChamCong = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnDangXuat = new System.Windows.Forms.Button();
            this.btn_home = new System.Windows.Forms.PictureBox();
            this.btn_XemChamCong = new System.Windows.Forms.Button();
            this.btn_DangXuat = new System.Windows.Forms.Button();
            this.sidebar.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btn_home)).BeginInit();
            this.SuspendLayout();
            // 
            // sidebar
            // 
            this.sidebar.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.sidebar.Controls.Add(this.panel4);
            this.sidebar.Controls.Add(this.panel2);
            this.sidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidebar.Location = new System.Drawing.Point(0, 47);
            this.sidebar.Margin = new System.Windows.Forms.Padding(0);
            this.sidebar.Name = "sidebar";
            this.sidebar.Size = new System.Drawing.Size(255, 511);
            this.sidebar.TabIndex = 3;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.btn_ThongTin);
            this.panel4.Location = new System.Drawing.Point(0, 0);
            this.panel4.Margin = new System.Windows.Forms.Padding(0);
            this.panel4.Name = "panel4";
            this.panel4.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.panel4.Size = new System.Drawing.Size(255, 55);
            this.panel4.TabIndex = 4;
            // 
            // btn_ThongTin
            // 
            this.btn_ThongTin.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_ThongTin.FlatAppearance.BorderSize = 0;
            this.btn_ThongTin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ThongTin.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ThongTin.Image = global::QuanLyNhanSu.Properties.Resources.user1;
            this.btn_ThongTin.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_ThongTin.Location = new System.Drawing.Point(12, 17);
            this.btn_ThongTin.Name = "btn_ThongTin";
            this.btn_ThongTin.Size = new System.Drawing.Size(240, 35);
            this.btn_ThongTin.TabIndex = 3;
            this.btn_ThongTin.Text = "       Hồ sơ nhân viên";
            this.btn_ThongTin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_ThongTin.UseVisualStyleBackColor = true;
            this.btn_ThongTin.Click += new System.EventHandler(this.btn_ThongTin_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.btn_ChamCong);
            this.panel2.Location = new System.Drawing.Point(0, 55);
            this.panel2.Margin = new System.Windows.Forms.Padding(0);
            this.panel2.Name = "panel2";
            this.panel2.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.panel2.Size = new System.Drawing.Size(255, 55);
            this.panel2.TabIndex = 5;
            // 
            // btn_ChamCong
            // 
            this.btn_ChamCong.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_ChamCong.FlatAppearance.BorderSize = 0;
            this.btn_ChamCong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ChamCong.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ChamCong.Image = global::QuanLyNhanSu.Properties.Resources.business1;
            this.btn_ChamCong.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_ChamCong.Location = new System.Drawing.Point(12, 17);
            this.btn_ChamCong.Name = "btn_ChamCong";
            this.btn_ChamCong.Size = new System.Drawing.Size(240, 35);
            this.btn_ChamCong.TabIndex = 3;
            this.btn_ChamCong.Text = "       Xem chấm công";
            this.btn_ChamCong.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_ChamCong.UseVisualStyleBackColor = true;
            this.btn_ChamCong.Click += new System.EventHandler(this.btn_ChamCong_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Blue;
            this.panel1.Controls.Add(this.btnDangXuat);
            this.panel1.Controls.Add(this.btn_home);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(954, 47);
            this.panel1.TabIndex = 4;
            // 
            // btnDangXuat
            // 
            this.btnDangXuat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDangXuat.FlatAppearance.BorderSize = 0;
            this.btnDangXuat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDangXuat.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDangXuat.Image = global::QuanLyNhanSu.Properties.Resources.logout;
            this.btnDangXuat.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDangXuat.Location = new System.Drawing.Point(784, 4);
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.Size = new System.Drawing.Size(167, 40);
            this.btnDangXuat.TabIndex = 4;
            this.btnDangXuat.Text = "       Đăng xuất";
            this.btnDangXuat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDangXuat.UseVisualStyleBackColor = true;
            this.btnDangXuat.Click += new System.EventHandler(this.btnDangXuat_Click);
            // 
            // btn_home
            // 
            this.btn_home.Image = global::QuanLyNhanSu.Properties.Resources.menu1;
            this.btn_home.Location = new System.Drawing.Point(12, 7);
            this.btn_home.Name = "btn_home";
            this.btn_home.Size = new System.Drawing.Size(35, 30);
            this.btn_home.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.btn_home.TabIndex = 0;
            this.btn_home.TabStop = false;
            // 
            // btn_XemChamCong
            // 
            this.btn_XemChamCong.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_XemChamCong.FlatAppearance.BorderSize = 0;
            this.btn_XemChamCong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_XemChamCong.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_XemChamCong.Image = global::QuanLyNhanSu.Properties.Resources.report;
            this.btn_XemChamCong.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_XemChamCong.Location = new System.Drawing.Point(37, 12);
            this.btn_XemChamCong.Name = "btn_XemChamCong";
            this.btn_XemChamCong.Size = new System.Drawing.Size(247, 0);
            this.btn_XemChamCong.TabIndex = 3;
            this.btn_XemChamCong.Text = "       Chấm công";
            this.btn_XemChamCong.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_XemChamCong.UseVisualStyleBackColor = true;
            // 
            // btn_DangXuat
            // 
            this.btn_DangXuat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_DangXuat.FlatAppearance.BorderSize = 0;
            this.btn_DangXuat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_DangXuat.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_DangXuat.Image = global::QuanLyNhanSu.Properties.Resources.logout;
            this.btn_DangXuat.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_DangXuat.Location = new System.Drawing.Point(788, 4);
            this.btn_DangXuat.Name = "btn_DangXuat";
            this.btn_DangXuat.Size = new System.Drawing.Size(154, 40);
            this.btn_DangXuat.TabIndex = 4;
            this.btn_DangXuat.Text = "       Đăng xuất";
            this.btn_DangXuat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_DangXuat.UseVisualStyleBackColor = true;
            // 
            // NhanVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(954, 558);
            this.Controls.Add(this.sidebar);
            this.Controls.Add(this.panel1);
            this.Name = "NhanVien";
            this.Text = "Nhân viên";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.NhanVien_Load);
            this.sidebar.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.btn_home)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel sidebar;
        private System.Windows.Forms.Button btn_DangXuat;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox btn_home;
        private System.Windows.Forms.Button btn_ThongTin;
        private System.Windows.Forms.Button btn_XemChamCong;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Button btnDangXuat;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btn_ChamCong;
    }
}