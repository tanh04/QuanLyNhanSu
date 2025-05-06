using System;
using System.Windows.Forms;

namespace QuanLyNhanSu
{
    public partial class FormChaoMung : Form
    {
        public FormChaoMung()
        {
             InitializeComponent(); // ← Thêm dòng này
        }

        public FormChaoMung(string tenNguoiDung)
        {
            InitializeComponent();
            label1.Text = $"🎉 Chào mừng {tenNguoiDung.ToUpper()} đến với hệ thống!";
        }
        private void btnNext_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
