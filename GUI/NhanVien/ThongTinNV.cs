using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyNhanSu
{
    public partial class ThongTinNV: Form
    {
        private string MaNhanVien; // Field lưu mã nhân viên

        public ThongTinNV(string maNhanVien)
        {
            InitializeComponent();
            this.MaNhanVien = maNhanVien; // Gán giá trị
            this.LoadThongTinNV();
        }

        private void LoadThongTinNV()
        {
            // Chuỗi kết nối đến SQL Server
            string connectionString = @"Data Source=LAPTOP-EI5CLIKE;Initial Catalog=QuanLyNhanSu;Integrated Security=True";

            // Truy vấn lấy thông tin nhân viên với các trường mới
            string query = @"SELECT 
            nv.MaNhanVien, 
            nv.HoTen, 
            nv.CCCD, 
            nv.NgaySinh, 
            nv.GioiTinh, 
            nv.SoDienThoai, 
            nv.Email, 
            nv.DiaChi, 
            pb.TenPhongBan, 
            td.TenTrinhDo, 
            hd.TenHopDong, 
            cv.TenChucVu, 
            bh.TenBaoHiem, 
            nv.NgayVaoLam,
            nv.MaTaiKhoan,  -- Thêm MaTaiKhoan
            nv.AnhNhanVien -- Thêm ảnh nhân viên (dạng byte[])
         FROM NhanVien nv
         LEFT JOIN PhongBan pb ON nv.MaPhongBan = pb.MaPhongBan
         LEFT JOIN TrinhDo td ON nv.MaTrinhDo = td.MaTrinhDo
         LEFT JOIN HopDong hd ON nv.MaHopDong = hd.MaHopDong
         LEFT JOIN ChucVu cv ON nv.MaChucVu = cv.MaChucVu
         LEFT JOIN BaoHiem bh ON nv.MaBaoHiem = bh.MaBaoHiem
         WHERE nv.MaNhanVien = @MaNhanVien;";
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open(); // Mở kết nối
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaNhanVien", MaNhanVien);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Gán dữ liệu vào TextBox
                                txtMaNhanVien.Text = reader["MaNhanVien"].ToString();
                                txtTenNhanVien.Text = reader["HoTen"].ToString();
                                txtCCCD.Text = reader["CCCD"].ToString();
                                dtNgaySinh.Text = Convert.ToDateTime(reader["NgaySinh"]).ToString("dd/MM/yyyy");
                                txtSoDienThoai.Text = reader["SoDienThoai"].ToString();
                                txtEmail.Text = reader["Email"].ToString();
                                txtDiaChi.Text = reader["DiaChi"].ToString();

                                txtPhongBan.Text = reader["TenPhongBan"].ToString();
                                txtTrinhDo.Text = reader["TenTrinhDo"].ToString();
                                txtTenHopDong.Text = reader["TenHopDong"].ToString();
                                txtChucVu.Text = reader["TenChucVu"].ToString();
                                txtTenBaoHiem.Text = reader["TenBaoHiem"].ToString();
                                txtNgayVaoLam.Text = Convert.ToDateTime(reader["NgayVaoLam"]).ToString("dd/MM/yyyy");

                                // Gán Mã Tài Khoản
                                txtMaTaiKhoan.Text = reader["MaTaiKhoan"].ToString();

                                // Gán ảnh nhân viên
                                byte[] imageBytes = reader["AnhNhanVien"] as byte[];

                                if (imageBytes != null && imageBytes.Length > 0)
                                {
                                    using (MemoryStream ms = new MemoryStream(imageBytes))
                                    {
                                        picAnhNhanVien.Image = Image.FromStream(ms); // Gán ảnh vào PictureBox
                                    }
                                }
                                else
                                {
                                    picAnhNhanVien.Image = null; // Không có ảnh, đặt ảnh mặc định
                                }

                                // Xử lý giá trị CheckBox Giới Tính
                                string gioiTinh = reader["GioiTinh"].ToString().Trim();

                                if (gioiTinh.Equals("Nam", StringComparison.OrdinalIgnoreCase))
                                {
                                    chkNam.Checked = true;
                                    chkNu.Checked = false;
                                }
                                else if (gioiTinh.Equals("Nữ", StringComparison.OrdinalIgnoreCase))
                                {
                                    chkNam.Checked = false;
                                    chkNu.Checked = true;
                                }
                                else
                                {
                                    chkNam.Checked = false;
                                    chkNu.Checked = false;
                                }
                            }
                            else
                            {
                                MessageBox.Show("Không tìm thấy thông tin nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message);
            }
        }

    }
}
