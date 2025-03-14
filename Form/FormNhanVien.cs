using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyNhanSu
{
    public partial class FormNhanVien: Form
    {
        FormThemNhanVien themNV;
        FormSuaNhanVien suaNV;
        public FormNhanVien()
        {
            InitializeComponent();
        }
        private void FormNhanVien_Load(object sender, EventArgs e)
        {
            // Hiển thị thanh cuộn ngang & dọc nếu dữ liệu quá nhiều
            dgvNhanVien.ScrollBars = ScrollBars.Both;

            // Căn giữa tiêu đề cột
            dgvNhanVien.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Đảm bảo tiêu đề cột tự động co giãn chiều cao
            dgvNhanVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            // Đảm bảo các cột không bị khuất, có thể cuộn nếu quá nhiều cột
            dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void dgvNhanVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {


        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            if (themNV == null)
            {
                themNV = new FormThemNhanVien();
                themNV.FormClosed += ThemNV_FormClosed;
                //themNV.MdiParent = this;
                themNV.Dock = DockStyle.Fill; // Form sẽ chiếm toàn bộ vùng làm việc
                themNV.Show();
            }
            else
            {
                themNV.Activate();
            }
        }

        private void ThemNV_FormClosed(object sender, FormClosedEventArgs e)
        {
            themNV = null;
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            if (suaNV == null)
            {
                suaNV = new FormSuaNhanVien();
                suaNV.FormClosed += SuaNV_FormClosed;
                //themNV.MdiParent = this;
                suaNV.Dock = DockStyle.Fill; // Form sẽ chiếm toàn bộ vùng làm việc
                suaNV.Show();
            }
            else
            {
                suaNV.Activate();
            }
        }

        private void SuaNV_FormClosed(object sender, FormClosedEventArgs e)
        {
            suaNV = null;
        }
    }
}
