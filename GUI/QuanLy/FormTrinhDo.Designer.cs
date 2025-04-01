namespace QuanLyNhanSu
{
    partial class FormTrinhDo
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
            this.tabTrinhDo = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.dgvTD = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btn_TimKiem1 = new System.Windows.Forms.Button();
            this.txtTrinhDo = new System.Windows.Forms.TextBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.dgvTDNN = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btn_TimKiem2 = new System.Windows.Forms.Button();
            this.txtTDNN = new System.Windows.Forms.TextBox();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.dgvTDTH = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btn_TimKiem3 = new System.Windows.Forms.Button();
            this.txtTDTH = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tabTrinhDo.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTD)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTDNN)).BeginInit();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTDTH)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabTrinhDo
            // 
            this.tabTrinhDo.Controls.Add(this.tabPage1);
            this.tabTrinhDo.Controls.Add(this.tabPage2);
            this.tabTrinhDo.Controls.Add(this.tabPage3);
            this.tabTrinhDo.Location = new System.Drawing.Point(11, 0);
            this.tabTrinhDo.Name = "tabTrinhDo";
            this.tabTrinhDo.SelectedIndex = 0;
            this.tabTrinhDo.Size = new System.Drawing.Size(542, 315);
            this.tabTrinhDo.TabIndex = 3;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.dgvTD);
            this.tabPage1.Controls.Add(this.btn_TimKiem1);
            this.tabPage1.Controls.Add(this.txtTrinhDo);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(534, 286);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Trình độ";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // dgvTD
            // 
            this.dgvTD.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dgvTD.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTD.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2});
            this.dgvTD.Location = new System.Drawing.Point(6, 69);
            this.dgvTD.Name = "dgvTD";
            this.dgvTD.RowHeadersWidth = 51;
            this.dgvTD.RowTemplate.Height = 24;
            this.dgvTD.Size = new System.Drawing.Size(353, 188);
            this.dgvTD.TabIndex = 4;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.HeaderText = "Mã trình độ";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.Width = 90;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.HeaderText = "Tên trình độ";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.Width = 125;
            // 
            // btn_TimKiem1
            // 
            this.btn_TimKiem1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_TimKiem1.FlatAppearance.BorderSize = 0;
            this.btn_TimKiem1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_TimKiem1.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_TimKiem1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btn_TimKiem1.Image = global::QuanLyNhanSu.Properties.Resources.research1;
            this.btn_TimKiem1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_TimKiem1.Location = new System.Drawing.Point(262, 17);
            this.btn_TimKiem1.Name = "btn_TimKiem1";
            this.btn_TimKiem1.Size = new System.Drawing.Size(138, 35);
            this.btn_TimKiem1.TabIndex = 5;
            this.btn_TimKiem1.Text = "     Tìm kiếm";
            this.btn_TimKiem1.UseVisualStyleBackColor = false;
            // 
            // txtTrinhDo
            // 
            this.txtTrinhDo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTrinhDo.Location = new System.Drawing.Point(6, 26);
            this.txtTrinhDo.Name = "txtTrinhDo";
            this.txtTrinhDo.Size = new System.Drawing.Size(250, 22);
            this.txtTrinhDo.TabIndex = 3;
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.Transparent;
            this.tabPage2.Controls.Add(this.dgvTDNN);
            this.tabPage2.Controls.Add(this.btn_TimKiem2);
            this.tabPage2.Controls.Add(this.txtTDNN);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(534, 286);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Trình độ ngoại ngữ";
            // 
            // dgvTDNN
            // 
            this.dgvTDNN.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dgvTDNN.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTDNN.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4});
            this.dgvTDNN.Location = new System.Drawing.Point(24, 77);
            this.dgvTDNN.Name = "dgvTDNN";
            this.dgvTDNN.RowHeadersWidth = 51;
            this.dgvTDNN.RowTemplate.Height = 24;
            this.dgvTDNN.Size = new System.Drawing.Size(430, 188);
            this.dgvTDNN.TabIndex = 7;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.HeaderText = "Mã trình độ ngoại ngữ";
            this.dataGridViewTextBoxColumn3.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.Width = 140;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.HeaderText = "Tên trình độ ngoại ngữ";
            this.dataGridViewTextBoxColumn4.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.Width = 140;
            // 
            // btn_TimKiem2
            // 
            this.btn_TimKiem2.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_TimKiem2.FlatAppearance.BorderSize = 0;
            this.btn_TimKiem2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_TimKiem2.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_TimKiem2.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btn_TimKiem2.Image = global::QuanLyNhanSu.Properties.Resources.research1;
            this.btn_TimKiem2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_TimKiem2.Location = new System.Drawing.Point(280, 24);
            this.btn_TimKiem2.Name = "btn_TimKiem2";
            this.btn_TimKiem2.Size = new System.Drawing.Size(138, 35);
            this.btn_TimKiem2.TabIndex = 8;
            this.btn_TimKiem2.Text = "     Tìm kiếm";
            this.btn_TimKiem2.UseVisualStyleBackColor = false;
            // 
            // txtTDNN
            // 
            this.txtTDNN.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTDNN.Location = new System.Drawing.Point(24, 33);
            this.txtTDNN.Name = "txtTDNN";
            this.txtTDNN.Size = new System.Drawing.Size(250, 22);
            this.txtTDNN.TabIndex = 6;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.dgvTDTH);
            this.tabPage3.Controls.Add(this.btn_TimKiem3);
            this.tabPage3.Controls.Add(this.txtTDTH);
            this.tabPage3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(534, 286);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Trình độ tin học";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // dgvTDTH
            // 
            this.dgvTDTH.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dgvTDTH.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTDTH.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6});
            this.dgvTDTH.Location = new System.Drawing.Point(6, 75);
            this.dgvTDTH.Name = "dgvTDTH";
            this.dgvTDTH.RowHeadersWidth = 51;
            this.dgvTDTH.RowTemplate.Height = 24;
            this.dgvTDTH.Size = new System.Drawing.Size(399, 188);
            this.dgvTDTH.TabIndex = 7;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.HeaderText = "Mã trình độ tin học";
            this.dataGridViewTextBoxColumn5.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.Width = 125;
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.HeaderText = "Tên trình độ tin học";
            this.dataGridViewTextBoxColumn6.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.Width = 125;
            // 
            // btn_TimKiem3
            // 
            this.btn_TimKiem3.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_TimKiem3.FlatAppearance.BorderSize = 0;
            this.btn_TimKiem3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_TimKiem3.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_TimKiem3.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btn_TimKiem3.Image = global::QuanLyNhanSu.Properties.Resources.research1;
            this.btn_TimKiem3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_TimKiem3.Location = new System.Drawing.Point(262, 24);
            this.btn_TimKiem3.Name = "btn_TimKiem3";
            this.btn_TimKiem3.Size = new System.Drawing.Size(138, 35);
            this.btn_TimKiem3.TabIndex = 8;
            this.btn_TimKiem3.Text = "     Tìm kiếm";
            this.btn_TimKiem3.UseVisualStyleBackColor = false;
            // 
            // txtTDTH
            // 
            this.txtTDTH.Location = new System.Drawing.Point(6, 32);
            this.txtTDTH.Name = "txtTDTH";
            this.txtTDTH.Size = new System.Drawing.Size(250, 22);
            this.txtTDTH.TabIndex = 6;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.tabTrinhDo);
            this.panel1.Location = new System.Drawing.Point(37, 22);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(581, 338);
            this.panel1.TabIndex = 4;
            // 
            // FormTrinhDo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(648, 391);
            this.ControlBox = false;
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormTrinhDo";
            this.Text = "Trình độ";
            this.tabTrinhDo.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTD)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTDNN)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTDTH)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabTrinhDo;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.DataGridView dgvTD;
        private System.Windows.Forms.Button btn_TimKiem1;
        private System.Windows.Forms.TextBox txtTrinhDo;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.DataGridView dgvTDNN;
        private System.Windows.Forms.Button btn_TimKiem2;
        private System.Windows.Forms.TextBox txtTDNN;
        private System.Windows.Forms.DataGridView dgvTDTH;
        private System.Windows.Forms.Button btn_TimKiem3;
        private System.Windows.Forms.TextBox txtTDTH;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
    }
}