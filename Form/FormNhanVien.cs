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

        
    }
}
