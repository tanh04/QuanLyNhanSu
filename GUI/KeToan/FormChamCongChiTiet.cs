using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyNhanSu
{
    public partial class FormChamCongChiTiet : Form
    {
        private int ThangDuocChon => cboThang.SelectedItem != null ? (int)cboThang.SelectedItem : DateTime.Now.Month;
        private int NamDuocChon => cboNam.SelectedItem != null ? (int)cboNam.SelectedItem : DateTime.Now.Year;
        
        private Dictionary<int, string> ngayTrangThai = new Dictionary<int, string>();
        private Dictionary<int, int> gioTangCa = new Dictionary<int, int>();
        private int selectedDay = -1;
        private string selectedMaNV = "";
        private HashSet<int> ngayDaChamCong = new HashSet<int>();
        public event Action DuLieuThayDoi;  // Khai báo sự kiện

        public FormChamCongChiTiet()
        {
            InitializeComponent();
            this.dgvNhanVien.CellClick += dgvNhanVien_CellClick;
        }

        private void FormChamCongChiTiet_Load(object sender, EventArgs e)
        {

            DataTable dt = NhanVienBUS.LayTatCaNhanVien();
            dgvNhanVien.DataSource = dt;
            for (int i = 1; i <= 12; i++) cboThang.Items.Add(i);
            int year = DateTime.Now.Year;
            for (int i = year - 3; i <= year + 1; i++) cboNam.Items.Add(i);

            cboThang.SelectedItem = DateTime.Now.Month;
            cboNam.SelectedItem = DateTime.Now.Year;
            cboThang.SelectedIndexChanged += cboThang_SelectedIndexChanged;
            cboNam.SelectedIndexChanged += cboNam_SelectedIndexChanged;


            foreach (DataGridViewRow row in dgvNhanVien.Rows)
            {
                if (row.IsNewRow || row.Cells["Column1"].Value == null) continue;
                string maNV = row.Cells["Column1"].Value.ToString();
                var ngayCC = ChamCongDAO.LayNgayDaChamCong(maNV, DateTime.Now.Month, DateTime.Now.Year);
                row.Cells["Column3"].Value = ngayCC.Count > 0 ? "Đã chấm công" : "Chưa chấm công";
            }

            LoadLich(DateTime.Now.Month, DateTime.Now.Year);
        }

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvNhanVien.Rows[e.RowIndex];
                if (row.Cells["MaNhanVien"].Value != null)
                {
                    selectedMaNV = row.Cells["MaNhanVien"].Value.ToString();
                    int thang = ThangDuocChon;
                    int nam = NamDuocChon;


                    ngayDaChamCong = ChamCongDAO.LayNgayDaChamCong(selectedMaNV, thang, nam);
                    LoadLich(thang, nam);
                }
            }
        }

        private void LoadLich(int thang, int nam)
        {
            tableLayoutPanel1.Controls.Clear();
            tableLayoutPanel1.ColumnStyles.Clear();
            tableLayoutPanel1.RowStyles.Clear();
            tableLayoutPanel1.ColumnCount = 7;

            for (int i = 0; i < 7; i++)
                tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 7));

            DateTime firstDay = new DateTime(nam, thang, 1);
            int daysInMonth = DateTime.DaysInMonth(nam, thang);
            int startDay = (int)firstDay.DayOfWeek;
            int totalCells = daysInMonth + startDay;
            int rowCount = (int)Math.Ceiling(totalCells / 7.0);
            tableLayoutPanel1.RowCount = rowCount;

            for (int i = 0; i < rowCount; i++)
                tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / rowCount));

            int day = 1;
            for (int row = 0; row < rowCount; row++)
            {
                for (int col = 0; col < 7; col++)
                {
                    if (row == 0 && col < startDay)
                    {
                        tableLayoutPanel1.Controls.Add(new Label(), col, row);
                    }
                    else if (day <= daysInMonth)
                    {
                        Label lblDay = new Label
                        {
                            Text = day.ToString(),
                            Dock = DockStyle.Fill,
                            TextAlign = ContentAlignment.MiddleCenter,
                            BorderStyle = BorderStyle.FixedSingle,
                            Margin = new Padding(1),
                            Tag = day,
                            Cursor = Cursors.Hand
                        };

                        if (ngayDaChamCong.Contains(day))
                        {
                            lblDay.BackColor = Color.LightGreen;
                            lblDay.Text += "\nĐã CC";
                        }
                        else
                        {
                            lblDay.BackColor = Color.LightCoral;
                            lblDay.Text += "\nChưa CC";
                        }

                        lblDay.Click += lblNgay_Click;
                        tableLayoutPanel1.Controls.Add(lblDay, col, row);
                        day++;
                    }
                }
            }
        }

        private void lblNgay_Click(object sender, EventArgs e)
        {
            Label lbl = sender as Label;
            if (lbl == null) return;

            selectedDay = Convert.ToInt32(lbl.Tag);

            foreach (Control control in tableLayoutPanel1.Controls)
            {
                if (control is Label label && label.Tag != null)
                {
                    int ngay = Convert.ToInt32(label.Tag);
                    if (ngayTrangThai.ContainsKey(ngay))
                    {
                        UpdateNgayUI(ngay);
                    }
                    else
                    {
                        label.BackColor = ngayDaChamCong.Contains(ngay) ? Color.LightGreen : Color.LightCoral;
                    }
                }
            }

            lbl.BackColor = Color.LightBlue;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedMaNV))
            {
                MessageBox.Show("Vui lòng chọn nhân viên trước khi lưu chấm công.");
                return;
            }

            if (ngayTrangThai.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ngày và cập nhật trạng thái ít nhất 1 ngày.");
                return;
            }

            int thang = ThangDuocChon;
            int nam = NamDuocChon;


            foreach (var kvp in ngayTrangThai)
            {
                int ngay = kvp.Key;
                string trangThai = kvp.Value;
                float gioLamChinh = trangThai == "Nghi" ? 0f : 8f;              
                float gioTang = gioTangCa.ContainsKey(ngay) ? gioTangCa[ngay] : 0f;
                ChamCongDTO cc = new ChamCongDTO
                {
                    MaChamCong = Guid.NewGuid().ToString().Substring(0, 10),
                    MaNhanVien = selectedMaNV,
                    Ngay = new DateTime(nam, thang, ngay),
                    TrangThai = kvp.Value,
                    GioTangCa = gioTang,
                    GioVao = trangThai == "Nghi" ? 0f : 8f,
                    GioRa = trangThai == "Nghi" ? 0f : 16 + gioTang,
                    TongGioLam = gioLamChinh + gioTang, 
                    

                };

                ChamCongDAO.ThemChamCong(cc);
            }
            DuLieuThayDoi?.Invoke();  // Báo cho form cha biết là đã có thay đổi

            MessageBox.Show("Lưu thành công!");

            ngayDaChamCong = ChamCongDAO.LayNgayDaChamCong(selectedMaNV, thang, nam);
            LoadLich(thang, nam);

            foreach (DataGridViewRow row in dgvNhanVien.Rows)
            {
                if (row.Cells["Column1"].Value != null && row.Cells["Column1"].Value.ToString() == selectedMaNV)
                {
                    row.Cells["Column3"].Value = "Đã chấm công";
                }
            }

            ngayTrangThai.Clear();
            gioTangCa.Clear();
            selectedDay = -1;
        }
        private void btnNghi_Click(object sender, EventArgs e)
        {
            if (selectedDay == -1)
            {
                MessageBox.Show("Vui lòng chọn ngày trong lịch trước.");
                return;
            }

            ngayTrangThai[selectedDay] = "Nghi";
            UpdateNgayUI(selectedDay);
        }

        private void btnTre_Click(object sender, EventArgs e)
        {
            if (selectedDay == -1)
            {
                MessageBox.Show("Vui lòng chọn ngày trong lịch trước.");
                return;
            }

            ngayTrangThai[selectedDay] = "Tre";
            UpdateNgayUI(selectedDay);
        }

        private void btnTangCa_Click(object sender, EventArgs e)
        {
            if (selectedDay == -1)
            {
                MessageBox.Show("Vui lòng chọn ngày trong lịch trước.");
                return;
            }

            int gio = GetGioTangCa();
            ngayTrangThai[selectedDay] = "TangCa";
            gioTangCa[selectedDay] = gio;
            UpdateNgayUI(selectedDay);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (selectedDay == -1)
            {
                MessageBox.Show("Vui lòng chọn ngày để xóa trạng thái.");
                return;
            }

            if (string.IsNullOrEmpty(selectedMaNV))
            {
                MessageBox.Show("Vui lòng chọn nhân viên.");
                return;
            }

            DateTime ngayCanXoa = new DateTime(NamDuocChon, ThangDuocChon, selectedDay);
            bool ketQua = ChamCongDAO.XoaChamCong(selectedMaNV, ngayCanXoa);

            if (ketQua)
            {
                MessageBox.Show($"Đã xóa chấm công ngày {ngayCanXoa:dd/MM/yyyy}.");
                ngayDaChamCong.Remove(selectedDay);
                ngayTrangThai.Remove(selectedDay);
                gioTangCa.Remove(selectedDay);
                UpdateNgayUI(selectedDay);
                DuLieuThayDoi?.Invoke(); // Báo về form cha nếu cần cập nhật
            }
            else
            {
                MessageBox.Show("Không tìm thấy dữ liệu để xóa.");
            }

            selectedDay = -1;

        }

        private int GetGioTangCa()
        {
            if (rdo1h.Checked) return 1;
            if (rdo2h.Checked) return 2;
            if (rdo4h.Checked) return 4;
            return 0;
        }

        private void UpdateNgayUI(int ngay)
        {
            foreach (Control control in tableLayoutPanel1.Controls)
            {
                if (control is Label lbl && Convert.ToInt32(lbl.Tag) == ngay)
                {
                    if (!ngayTrangThai.ContainsKey(ngay))
                    {
                        lbl.Text = ngayDaChamCong.Contains(ngay) ? $"{ngay}\nĐã CC" : $"{ngay}\nChưa CC";
                        lbl.BackColor = ngayDaChamCong.Contains(ngay) ? Color.LightGreen : Color.LightCoral;
                    }
                    else
                    {
                        string tt = ngayTrangThai[ngay];
                        switch (tt)
                        {
                            case "Nghi":
                                lbl.BackColor = Color.Red;
                                lbl.Text = $"{ngay}\nNGHỈ";
                                break;
                            case "Tre":
                                lbl.BackColor = Color.Gold;
                                lbl.Text = $"{ngay}\nTRỄ";
                                break;
                            case "TangCa":
                                lbl.BackColor = Color.LightGreen;
                                int gio = gioTangCa.ContainsKey(ngay) ? gioTangCa[ngay] : 0;
                                lbl.Text = $"{ngay}\nTĂNG CA\n{gio} Giờ";
                                break;
                        }
                    }
                }
            }
        }
        private void cboThang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(selectedMaNV))
            {
                ngayDaChamCong = ChamCongDAO.LayNgayDaChamCong(selectedMaNV, ThangDuocChon, NamDuocChon);
            }
            else
            {
                ngayDaChamCong.Clear();
            }
            LoadLich(ThangDuocChon, NamDuocChon);
        }

        private void cboNam_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(selectedMaNV))
            {
                ngayDaChamCong = ChamCongDAO.LayNgayDaChamCong(selectedMaNV, ThangDuocChon, NamDuocChon);
            }
            else
            {
                ngayDaChamCong.Clear();
            }
            LoadLich(ThangDuocChon, NamDuocChon);
        }

        private void btnDu_Click(object sender, EventArgs e)
        {
            if (selectedDay == -1)
            {
                MessageBox.Show("Vui lòng chọn ngày.");
                return;
            }

            ngayTrangThai[selectedDay] = "BinhThuong";
            gioTangCa[selectedDay] = 0;
            UpdateNgayUI(selectedDay);
        }

    }
}
