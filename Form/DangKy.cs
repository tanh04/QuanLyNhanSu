using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace QuanLyNhanSu
{
    public partial class DangKy: Form
    {
        public DangKy()
        {
            InitializeComponent();
        }

        public bool checkAccount(string ac) //check tên tk và mật khẩu 
        {
            return Regex.IsMatch(ac, "^[a-zA-Z0-9]{6,24}$");
        }
        public bool checkEmail(string em)
        {
            return Regex.IsMatch(em, @"^[a-zA-Z0-9_.]{2,20}@gmail\.com(\.vn)?$");
        }


        private void chbNam_CheckedChanged(object sender, EventArgs e)
        {
            if (chbNam.Checked)
            {
                chbNu.Checked = false;
            }
        }

        private void chbNu_CheckedChanged(object sender, EventArgs e)
        {
            if (chbNu.Checked)
            {
                chbNam.Checked = false;
            }
        }
        Modify modify = new Modify();
        private void btn_DangKy_Click_1(object sender, EventArgs e)
        {

            string tenTaiKhoan = txtTenTaiKhoan.Text;
            string email = txtEmail.Text;
            string soDienThoai = txtSoDienThoai.Text;
            string diaChi = txtDiaChi.Text;
            string matKhau = txtMatKhau.Text;
            string xacNhan = txtXacNhan.Text;
            string ngaySinh = dtNgaySinh.Text;
            string gioiTinh = chbNam.Checked ? "Nam" : (chbNu.Checked ? "Nữ" : "Không xác định");


            if (!checkAccount(tenTaiKhoan))
            {
                MessageBox.Show("Vui lòng nhập tên tài khoản dài từ 6-24 ký tự với các ký tự số và chữ, chữ hoa và chữ thường!");
                return;
            }
            if (!checkAccount(matKhau))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu dài từ 6-24 ký tự với các ký tự số và chữ, chữ hoa và chữ thường!");
                return;
            }
            if (xacNhan != matKhau)
            {
                MessageBox.Show("Vui lòng nhập mật khẩu chính xác");
                return;
            }
            if (!checkEmail(email))
            {
                MessageBox.Show("Vui lòng nhập đúng định dạng email!");
                return;
            }
            if (modify.TaiKhoans("Select * From TaiKhoan where Email = '" + email + "'").Count != 0)
            {
                MessageBox.Show("Email này đã được sử dụng. Vui lòng nhập email khác!");
                return;
            }

            try
            {
                string query = "Insert into TaiKhoan values ('" + tenTaiKhoan + "', '" + matKhau + "', '" + email + "', '" + soDienThoai + "', '" + diaChi + "', '" + ngaySinh + "', '" + gioiTinh + "')";
                modify.Command(query);
                if (MessageBox.Show("Đăng ký thành công! Bạn có muốn đăng nhập luôn không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đăng ký: " + ex.Message);
                Console.WriteLine("Chi tiết lỗi: " + ex.ToString());
            }

        }
    }
}
