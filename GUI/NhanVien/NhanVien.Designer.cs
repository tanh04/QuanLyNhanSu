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
            this.components = new System.ComponentModel.Container();
            this.employeeTransition = new System.Windows.Forms.Timer(this.components);
            this.sidebarTransition = new System.Windows.Forms.Timer(this.components);
            this.clauseTransition = new System.Windows.Forms.Timer(this.components);
            this.manageTransition = new System.Windows.Forms.Timer(this.components);
            this.sidebar = new System.Windows.Forms.FlowLayoutPanel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.pn_thongKe = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_ThongTin = new System.Windows.Forms.Button();
            this.btn_cc = new System.Windows.Forms.Button();
            this.btn_DangXuat = new System.Windows.Forms.Button();
            this.btn_home = new System.Windows.Forms.PictureBox();
            this.sidebar.SuspendLayout();
            this.panel4.SuspendLayout();
            this.pn_thongKe.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btn_home)).BeginInit();
            this.SuspendLayout();
            // 
            // employeeTransition
            // 
            this.employeeTransition.Interval = 10;
            // 
            // sidebarTransition
            // 
            this.sidebarTransition.Interval = 10;
            // 
            // clauseTransition
            // 
            this.clauseTransition.Interval = 10;
            // 
            // manageTransition
            // 
            this.manageTransition.Interval = 10;
            // 
            // sidebar
            // 
            this.sidebar.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.sidebar.Controls.Add(this.panel4);
            this.sidebar.Controls.Add(this.pn_thongKe);
            this.sidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidebar.Location = new System.Drawing.Point(0, 47);
            this.sidebar.Margin = new System.Windows.Forms.Padding(0);
            this.sidebar.Name = "sidebar";
            this.sidebar.Size = new System.Drawing.Size(210, 403);
            this.sidebar.TabIndex = 3;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.btn_ThongTin);
            this.panel4.Location = new System.Drawing.Point(0, 0);
            this.panel4.Margin = new System.Windows.Forms.Padding(0);
            this.panel4.Name = "panel4";
            this.panel4.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.panel4.Size = new System.Drawing.Size(210, 55);
            this.panel4.TabIndex = 4;
            // 
            // pn_thongKe
            // 
            this.pn_thongKe.Controls.Add(this.btn_cc);
            this.pn_thongKe.Location = new System.Drawing.Point(0, 55);
            this.pn_thongKe.Margin = new System.Windows.Forms.Padding(0);
            this.pn_thongKe.Name = "pn_thongKe";
            this.pn_thongKe.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.pn_thongKe.Size = new System.Drawing.Size(210, 55);
            this.pn_thongKe.TabIndex = 9;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(216)))), ((int)(((byte)(252)))));
            this.panel1.Controls.Add(this.btn_DangXuat);
            this.panel1.Controls.Add(this.btn_home);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(800, 47);
            this.panel1.TabIndex = 2;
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
            this.btn_ThongTin.Size = new System.Drawing.Size(195, 35);
            this.btn_ThongTin.TabIndex = 3;
            this.btn_ThongTin.Text = "       Xem thông tin";
            this.btn_ThongTin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_ThongTin.UseVisualStyleBackColor = true;

            // 
            // btn_cc
            // 
            this.btn_cc.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_cc.FlatAppearance.BorderSize = 0;
            this.btn_cc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_cc.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_cc.Image = global::QuanLyNhanSu.Properties.Resources.report;
            this.btn_cc.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_cc.Location = new System.Drawing.Point(12, 12);
            this.btn_cc.Name = "btn_cc";
            this.btn_cc.Size = new System.Drawing.Size(172, 35);
            this.btn_cc.TabIndex = 3;
            this.btn_cc.Text = "       Chấm công";
            this.btn_cc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_cc.UseVisualStyleBackColor = true;
            // 
            // btn_DangXuat
            // 
            this.btn_DangXuat.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_DangXuat.FlatAppearance.BorderSize = 0;
            this.btn_DangXuat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_DangXuat.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_DangXuat.Image = global::QuanLyNhanSu.Properties.Resources.logout;
            this.btn_DangXuat.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_DangXuat.Location = new System.Drawing.Point(648, 3);
            this.btn_DangXuat.Name = "btn_DangXuat";
            this.btn_DangXuat.Size = new System.Drawing.Size(149, 40);
            this.btn_DangXuat.TabIndex = 4;
            this.btn_DangXuat.Text = "       Đăng xuất";
            this.btn_DangXuat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_DangXuat.UseVisualStyleBackColor = true;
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
            // NhanVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.sidebar);
            this.Controls.Add(this.panel1);
            this.Name = "NhanVien";
            this.Text = "Nhân viên";
            this.sidebar.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.pn_thongKe.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.btn_home)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btn_DangXuat;
        private System.Windows.Forms.Timer employeeTransition;
        private System.Windows.Forms.Timer sidebarTransition;
        private System.Windows.Forms.Button btn_ThongTin;
        private System.Windows.Forms.Timer clauseTransition;
        private System.Windows.Forms.Button btn_cc;
        private System.Windows.Forms.PictureBox btn_home;
        private System.Windows.Forms.Timer manageTransition;
        private System.Windows.Forms.FlowLayoutPanel sidebar;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel pn_thongKe;
        private System.Windows.Forms.Panel panel1;
    }
}