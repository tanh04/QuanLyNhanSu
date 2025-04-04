namespace QuanLyNhanSu.GUI.KeToan
{
    partial class TheoTuan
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
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.dgvTheoTuan = new System.Windows.Forms.DataGridView();
            this.MaNV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.t2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.t3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.t4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.t5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.t6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.t7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TongGioLam = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.button1 = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTheoTuan)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.textBox1);
            this.panel1.Controls.Add(this.dgvTheoTuan);
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1003, 535);
            this.panel1.TabIndex = 0;
            // 
            // textBox1
            // 
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox1.Location = new System.Drawing.Point(22, 104);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(348, 22);
            this.textBox1.TabIndex = 9;
            // 
            // dgvTheoTuan
            // 
            this.dgvTheoTuan.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTheoTuan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTheoTuan.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.MaNV,
            this.HoTen,
            this.t2,
            this.t3,
            this.t4,
            this.t5,
            this.t6,
            this.t7,
            this.cn,
            this.TongGioLam});
            this.dgvTheoTuan.Location = new System.Drawing.Point(22, 157);
            this.dgvTheoTuan.Name = "dgvTheoTuan";
            this.dgvTheoTuan.RowHeadersWidth = 51;
            this.dgvTheoTuan.RowTemplate.Height = 24;
            this.dgvTheoTuan.Size = new System.Drawing.Size(958, 283);
            this.dgvTheoTuan.TabIndex = 8;
            // 
            // MaNV
            // 
            this.MaNV.HeaderText = "Mã nhân viên";
            this.MaNV.MinimumWidth = 6;
            this.MaNV.Name = "MaNV";
            this.MaNV.Width = 125;
            // 
            // HoTen
            // 
            this.HoTen.HeaderText = "Nhân Viên";
            this.HoTen.MinimumWidth = 6;
            this.HoTen.Name = "HoTen";
            this.HoTen.Width = 125;
            // 
            // t2
            // 
            this.t2.HeaderText = "Thứ hai";
            this.t2.MinimumWidth = 6;
            this.t2.Name = "t2";
            this.t2.Width = 125;
            // 
            // t3
            // 
            this.t3.HeaderText = "Thứ ba";
            this.t3.MinimumWidth = 6;
            this.t3.Name = "t3";
            this.t3.Width = 125;
            // 
            // t4
            // 
            this.t4.HeaderText = "Thứ tư";
            this.t4.MinimumWidth = 6;
            this.t4.Name = "t4";
            this.t4.Width = 125;
            // 
            // t5
            // 
            this.t5.HeaderText = "Thứ năm";
            this.t5.MinimumWidth = 6;
            this.t5.Name = "t5";
            this.t5.Width = 125;
            // 
            // t6
            // 
            this.t6.HeaderText = "Thứ sáu";
            this.t6.MinimumWidth = 6;
            this.t6.Name = "t6";
            this.t6.Width = 125;
            // 
            // t7
            // 
            this.t7.HeaderText = "Thứ bảy";
            this.t7.MinimumWidth = 6;
            this.t7.Name = "t7";
            this.t7.Width = 125;
            // 
            // cn
            // 
            this.cn.HeaderText = "Chủ nhật";
            this.cn.MinimumWidth = 6;
            this.cn.Name = "cn";
            this.cn.Width = 125;
            // 
            // TongGioLam
            // 
            this.TongGioLam.HeaderText = "Tổng giờ làm";
            this.TongGioLam.MinimumWidth = 6;
            this.TongGioLam.Name = "TongGioLam";
            this.TongGioLam.Width = 125;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.DodgerBlue;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.button1.Image = global::QuanLyNhanSu.Properties.Resources.research1;
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.Location = new System.Drawing.Point(376, 95);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(131, 35);
            this.button1.TabIndex = 10;
            this.button1.Text = "     Tìm kiếm";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // TheoTuan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1027, 559);
            this.Controls.Add(this.panel1);
            this.Name = "TheoTuan";
            this.Text = "TheoTuan";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTheoTuan)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.DataGridView dgvTheoTuan;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaNV;
        private System.Windows.Forms.DataGridViewTextBoxColumn HoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn t2;
        private System.Windows.Forms.DataGridViewTextBoxColumn t3;
        private System.Windows.Forms.DataGridViewTextBoxColumn t4;
        private System.Windows.Forms.DataGridViewTextBoxColumn t5;
        private System.Windows.Forms.DataGridViewTextBoxColumn t6;
        private System.Windows.Forms.DataGridViewTextBoxColumn t7;
        private System.Windows.Forms.DataGridViewTextBoxColumn cn;
        private System.Windows.Forms.DataGridViewTextBoxColumn TongGioLam;
    }
}