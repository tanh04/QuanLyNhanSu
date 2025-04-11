namespace QuanLyNhanSu
{
    partial class QuenMatKhau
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
            this.txtKetQua = new System.Windows.Forms.Label();
            this.btn_LayLai = new System.Windows.Forms.Button();
            this.txtEmaildky = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.ptavatar = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ptavatar)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.Controls.Add(this.txtKetQua);
            this.panel1.Controls.Add(this.btn_LayLai);
            this.panel1.Controls.Add(this.txtEmaildky);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.ptavatar);
            this.panel1.Location = new System.Drawing.Point(11, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(799, 321);
            this.panel1.TabIndex = 0;
            // 
            // txtKetQua
            // 
            this.txtKetQua.AutoSize = true;
            this.txtKetQua.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtKetQua.Location = new System.Drawing.Point(484, 210);
            this.txtKetQua.Name = "txtKetQua";
            this.txtKetQua.Size = new System.Drawing.Size(73, 23);
            this.txtKetQua.TabIndex = 4;
            this.txtKetQua.Text = "Kết quả:";
            // 
            // btn_LayLai
            // 
            this.btn_LayLai.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(37)))), ((int)(((byte)(14)))));
            this.btn_LayLai.FlatAppearance.BorderSize = 0;
            this.btn_LayLai.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_LayLai.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_LayLai.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_LayLai.Location = new System.Drawing.Point(550, 147);
            this.btn_LayLai.Name = "btn_LayLai";
            this.btn_LayLai.Size = new System.Drawing.Size(163, 35);
            this.btn_LayLai.TabIndex = 3;
            this.btn_LayLai.Text = "Lấy lại mật khẩu";
            this.btn_LayLai.UseVisualStyleBackColor = false;
            // 
            // txtEmaildky
            // 
            this.txtEmaildky.Location = new System.Drawing.Point(488, 99);
            this.txtEmaildky.Multiline = true;
            this.txtEmaildky.Name = "txtEmaildky";
            this.txtEmaildky.Size = new System.Drawing.Size(289, 30);
            this.txtEmaildky.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(534, 61);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(191, 23);
            this.label1.TabIndex = 1;
            this.label1.Text = "Nhập email đã đăng ký:";
            // 
            // ptavatar
            // 
            this.ptavatar.Dock = System.Windows.Forms.DockStyle.Left;
            this.ptavatar.Image = global::QuanLyNhanSu.Properties.Resources.download;
            this.ptavatar.Location = new System.Drawing.Point(0, 0);
            this.ptavatar.Name = "ptavatar";
            this.ptavatar.Size = new System.Drawing.Size(414, 321);
            this.ptavatar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.ptavatar.TabIndex = 0;
            this.ptavatar.TabStop = false;
            // 
            // QuenMatKhau
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(822, 345);
            this.Controls.Add(this.panel1);
            this.Name = "QuenMatKhau";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quên mật khẩu";
            this.Load += new System.EventHandler(this.QuenMatKhau_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ptavatar)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox ptavatar;
        private System.Windows.Forms.Button btn_LayLai;
        private System.Windows.Forms.TextBox txtEmaildky;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label txtKetQua;
    }
}