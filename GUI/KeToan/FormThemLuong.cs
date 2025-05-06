using System;
using System.Windows.Forms;

namespace QuanLyNhanSu
{
    public partial class FormThemLuong : Form
    {
        public FormThemLuong()
        {
            InitializeComponent();
            LoadMaNhanVien();
            cboMaNhanVien.SelectedIndexChanged += cboMaNhanVien_SelectedIndexChanged;
            btnLuu.Click += btnLuu_Click;
        }

        private void LoadMaNhanVien()
        {
            var ds = NhanVienBUS.LayTatCa();
            cboMaNhanVien.DataSource = ds;
            cboMaNhanVien.DisplayMember = "MaNhanVien";
            cboMaNhanVien.ValueMember = "MaNhanVien";
        }

        private void cboMaNhanVien_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMaNhanVien.SelectedValue != null)
            {
                string maNV = cboMaNhanVien.SelectedValue.ToString();
                var nv = NhanVienBUS.LayThongTin(maNV);
                if (nv != null)
                {
                    txtMaChucVu.Text = nv.MaChucVu;
                    //txtTenChucVu.Text = nv.TenChucVu;
                }

                // Thêm đoạn kiểm tra lương cơ bản
                int thang = DateTime.Now.Month;
                int nam = DateTime.Now.Year;

                if (TinhLuongBUS.KiemTraTonTai(maNV, thang, nam))
                {
                    // Đã có lương cơ bản => lấy ra để sửa
                    var danhSach = TinhLuongBUS.LayTatCaLuongCoBan();
                    var luongCoBan = danhSach.Find(x => x.MaNhanVien == maNV && x.Thang == thang && x.Nam == nam);
                    if (luongCoBan != null)
                    {
                        txtLuongCoBan.Text = luongCoBan.LuongCoBan.ToString();
                        btnLuu.Text = "Cập nhật";
                    }
                }
                else
                {
                    txtLuongCoBan.Text = "";
                    btnLuu.Text = "Lưu";
                }
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                string maNV = cboMaNhanVien.SelectedValue.ToString(); // 🔧 bổ sung dòng này
                decimal luongMoi = decimal.Parse(txtLuongCoBan.Text);

                if (TinhLuongDAO.TonTaiLuongCoBan(maNV))
                {
                    TinhLuongDAO.CapNhatLuongCoBan(maNV, luongMoi);
                    MessageBox.Show("Đã cập nhật lương cơ bản.");
                }
                else
                {
                    var dto = new TinhLuongDTO
                    {
                        MaNhanVien = maNV,
                        MaChucVu = txtMaChucVu.Text,
                        ChucVu = txtTenChucVu.Text,
                        LuongCoBan = luongMoi,
                        Thang = DateTime.Now.Month,
                        Nam = DateTime.Now.Year
                    };
                    TinhLuongDAO.Them(dto); // 🔧 thêm dòng gọi để lưu dữ liệu
                    MessageBox.Show("Đã thêm lương cơ bản.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
    }
}
