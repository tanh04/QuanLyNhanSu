using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace QuanLyNhanSu
{
    public partial class FormThemNhanVien: Form
    {
        private string connectionString = "Data Source=LAPTOP-EI5CLIKE;Initial Catalog=QuanLyNhanSu;Integrated Security=True";
        private SqlConnection conn;
        public FormThemNhanVien()
        {

            InitializeComponent();
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            string maNhanVien = txtMaNV.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();
            DateTime ngaySinh = dtNgaySinh.Value;
            string soDienThoai = mktSDT.Text.Trim();
            string cccd_cmnd = txtCCCD.Text.Trim();
            string email = txtEmail.Text.Trim();
            string maTrinhDo = cbTrinhDo.SelectedItem?.ToString() ?? "";
            string trinhDoTinHoc = cbTDTH.SelectedItem?.ToString() ?? "";
            string trinhDoNgoaiNgu = cbTDNN.SelectedItem?.ToString() ?? "";
            string maHopDong = cbHopDong.SelectedItem?.ToString() ?? "";
            string maBaoHiem = cbBaoHiem.SelectedItem?.ToString() ?? "";
            string maPhongBan = cbBaoHiem.SelectedItem?.ToString() ?? "";
            string maChucVu = cbChucVu.SelectedItem?.ToString() ?? "";
            DateTime ngayVaoLam = dtNgayVaoLam.Value;


            // Kiểm tra dữ liệu đầu vào
            if (string.IsNullOrEmpty(maNhanVien) || string.IsNullOrEmpty(hoTen) || string.IsNullOrEmpty(soDienThoai) ||
                string.IsNullOrEmpty(cccd_cmnd) || string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"INSERT INTO NhanVien (MaNhanVien, HoTen, NgaySinh, SoDienThoai, CCCD_CMND, Email, MaTrinhDo, TrinhDoTinHoc, TrinhDoNgoaiNgu, MaHopDong, MaBaoHiem, MaPhongBan, MaChucVu, NgayVaoLam)
                                    VALUES (@MaNhanVien, @HoTen, @NgaySinh, @SoDienThoai, @CCCD_CMND, @Email, @MaTrinhDo, @TrinhDoTinHoc, @TrinhDoNgoaiNgu, @MaHopDong, @MaBaoHiem, @MaPhongBan, @MaChucVu, @NgayVaoLam)";


                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@MaNhanVien", maNhanVien);
                        command.Parameters.AddWithValue("@HoTen", hoTen);
                        command.Parameters.AddWithValue("@NgaySinh", ngaySinh);
                        command.Parameters.AddWithValue("@SoDienThoai", soDienThoai);
                        command.Parameters.AddWithValue("@CCCD_CMND", cccd_cmnd);
                        command.Parameters.AddWithValue("@Email", email);
                        command.Parameters.AddWithValue("@MaTrinhDo", maTrinhDo);
                        command.Parameters.AddWithValue("@TrinhDoTinHoc", trinhDoTinHoc);
                        command.Parameters.AddWithValue("@TrinhDoNgoaiNgu", trinhDoNgoaiNgu);
                        command.Parameters.AddWithValue("@MaHopDong", maHopDong);
                        command.Parameters.AddWithValue("@MaBaoHiem", maBaoHiem);
                        command.Parameters.AddWithValue("@MaPhongBan", maPhongBan);
                        command.Parameters.AddWithValue("@MaChucVu", maChucVu);
                        command.Parameters.AddWithValue("@NgayVaoLam", ngayVaoLam);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Nhân viên đã được thêm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Reset lại form sau khi thêm thành công
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm nhân viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetForm()
        {
            txtMaNV.Clear();
            txtHoTen.Clear();
            dtNgaySinh.Value = DateTime.Now;
            mktSDT.Clear();
            txtCCCD.Clear();
            txtEmail.Clear();
            cbTrinhDo.SelectedIndex = -1;
            cbTDTH.SelectedIndex = -1;
            cbTDNN.SelectedIndex = -1;
           
            cbHopDong.SelectedIndex = -1;
            cbBaoHiem.SelectedIndex = -1;
            cbPhongBan.SelectedIndex = -1;
            cbChucVu.SelectedIndex = -1;
            dtNgayVaoLam.Value = DateTime.Now;
        }
    }
}
                    