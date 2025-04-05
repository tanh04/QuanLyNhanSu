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
            this.pn_thongKe = new System.Windows.Forms.Panel();
            this.btn_XemChamCong = new System.Windows.Forms.Button();
            this.btn_DangXuat = new System.Windows.Forms.Button();
            this.sidebar.SuspendLayout();
            this.panel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // sidebar
            // 
            this.sidebar.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.sidebar.Controls.Add(this.panel4);
            this.sidebar.Controls.Add(this.pn_thongKe);
            this.sidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidebar.Location = new System.Drawing.Point(0, 0);
            this.sidebar.Margin = new System.Windows.Forms.Padding(0);
            this.sidebar.Name = "sidebar";
            this.sidebar.Size = new System.Drawing.Size(255, 558);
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
            // pn_thongKe
            // 
            this.pn_thongKe.Controls.Add(this.btn_XemChamCong);
            this.pn_thongKe.Location = new System.Drawing.Point(0, 55);
            this.pn_thongKe.Margin = new System.Windows.Forms.Padding(0);
            this.pn_thongKe.Name = "pn_thongKe";
            this.pn_thongKe.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.pn_thongKe.Size = new System.Drawing.Size(255, 55);
            this.pn_thongKe.TabIndex = 9;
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
            this.btn_XemChamCong.Location = new System.Drawing.Point(12, 12);
            this.btn_XemChamCong.Name = "btn_XemChamCong";
            this.btn_XemChamCong.Size = new System.Drawing.Size(217, 35);
            this.btn_XemChamCong.TabIndex = 3;
            this.btn_XemChamCong.Text = "       Chấm công";
            this.btn_XemChamCong.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_XemChamCong.UseVisualStyleBackColor = true;
            this.btn_XemChamCong.Click += new System.EventHandler(this.btn_XemChamCong_Click_1);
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
            this.Name = "NhanVien";
            this.Text = "Nhân viên";
            this.sidebar.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btn_DangXuat;
        private System.Windows.Forms.Button btn_ThongTin;
        private System.Windows.Forms.Button btn_XemChamCong;
        private System.Windows.Forms.FlowLayoutPanel sidebar;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel pn_thongKe;
    }
}