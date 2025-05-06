using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyNhanSu
{
    public class ChamCongDAO
    {
        private static string connectionString = @"Data Source=LAPTOP-EI5CLIKE;Initial Catalog=QuanLyNhanSu;Integrated Security=True";
        public static List<ChamCongDTO> LayDanhSachChamCong()
        {
            List<ChamCongDTO> danhSach = new List<ChamCongDTO>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM ChamCong";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    ChamCongDTO cc = new ChamCongDTO
                    {
                        MaChamCong = reader["MaChamCong"].ToString(),
                        MaNhanVien = reader["MaNhanVien"].ToString(),
                        Ngay = Convert.ToDateTime(reader["Ngay"]),
                        GhiChu = reader["GhiChu"].ToString(),
                        GioTangCa = float.Parse(reader["GioTangCa"].ToString()),
                        GioVao = float.Parse(reader["GioVao"].ToString()),
                        GioRa = float.Parse(reader["GioRa"].ToString()),
                        TongGioLam = float.Parse(reader["TongGioLam"].ToString()),
                        TrangThai = reader["TrangThai"].ToString()
                    };

                    danhSach.Add(cc);
                }
            }

            return danhSach;
        }
        public static bool XoaChamCong(string maNhanVien, DateTime ngay)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"DELETE FROM ChamCong WHERE MaNhanVien = @maNhanVien AND Ngay = @ngay";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@maNhanVien", maNhanVien);
                cmd.Parameters.AddWithValue("@ngay", ngay);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static DataTable LayDanhSachNhanVienNeuChuaCham(string maNhanVien)
        {
            string query = @"
                SELECT MaNhanVien 
                FROM NhanVien 
                WHERE MaNhanVien NOT IN (
                    SELECT MaNhanVien FROM ChamCong WHERE MaNhanVien = @maNhanVien
                )";
            SqlParameter[] parameters = {
                new SqlParameter("@maNhanVien", maNhanVien)
            };
            return DataProvider.Instance.ExecuteQuery(query);
        }
        public static HashSet<int> LayNgayDaChamCong(string maNhanVien, int thang, int nam)
        {
            HashSet<int> danhSachNgay = new HashSet<int>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT DAY(Ngay) AS Ngay
            FROM ChamCong
            WHERE MaNhanVien = @maNhanVien AND MONTH(Ngay) = @thang AND YEAR(Ngay) = @nam";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@maNhanVien", maNhanVien);
                cmd.Parameters.AddWithValue("@thang", thang);
                cmd.Parameters.AddWithValue("@nam", nam);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    int ngay = Convert.ToInt32(reader["Ngay"]);
                    danhSachNgay.Add(ngay);
                }
            }

            return danhSachNgay;
        }
        public static string TimMaNhanVienTheoTen(string tenNhanVien)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT MaNhanVien FROM NhanVien WHERE TenNhanVien = @tenNhanVien";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@tenNhanVien", tenNhanVien);
                conn.Open();

                object result = cmd.ExecuteScalar();
                return result != null ? result.ToString() : null;
            }
        }


        public static bool ThemChamCong(ChamCongDTO cc)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"INSERT INTO ChamCong
(MaChamCong, MaNhanVien, Ngay, GhiChu, GioVao, GioRa, TongGioLam, GioTangCa, TrangThai)
VALUES 
(@MaChamCong, @MaNhanVien, @Ngay, @TrangThai, @GioVao, @GioRa, @TongGioLam, @GioTangCa, @GhiChu)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaChamCong", cc.MaChamCong);
                cmd.Parameters.AddWithValue("@MaNhanVien", cc.MaNhanVien);
                cmd.Parameters.AddWithValue("@Ngay", cc.Ngay);
                cmd.Parameters.AddWithValue("@TrangThai", cc.TrangThai);
                cmd.Parameters.AddWithValue("@GioVao", cc.GioVao);
                cmd.Parameters.AddWithValue("@GioRa", cc.GioRa);
                cmd.Parameters.AddWithValue("@TongGioLam", cc.TongGioLam);
                cmd.Parameters.AddWithValue("@GioTangCa", cc.GioTangCa);
                cmd.Parameters.AddWithValue("@GhiChu", cc.GhiChu ?? "");


                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        public static bool CapNhatChamCong(ChamCongDTO cc)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"UPDATE ChamCong SET
                             MaNhanVien = @MaNhanVien,
                             Ngay = @Ngay,
                             GhiChu = @GhiChu,
                             GioTangCa = @GioTangCa,
                             GioVao = @GioVao,
                             GioRa = @GioRa,
                             TongGioLam = @TongGioLam,
                             TrangThai = @TrangThai
                             WHERE MaChamCong = @MaChamCong";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaChamCong", cc.MaChamCong);
                cmd.Parameters.AddWithValue("@MaNhanVien", cc.MaNhanVien);
                cmd.Parameters.AddWithValue("@Ngay", cc.Ngay);
                cmd.Parameters.AddWithValue("@GhiChu", cc.GhiChu);
                cmd.Parameters.AddWithValue("@GioTangCa", cc.GioTangCa);
                cmd.Parameters.AddWithValue("@GioVao", cc.GioVao);
                cmd.Parameters.AddWithValue("@GioRa", cc.GioRa);
                cmd.Parameters.AddWithValue("@TongGioLam", cc.TongGioLam);
                cmd.Parameters.AddWithValue("@TrangThai", cc.TrangThai);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        public static DataTable LayBangTongHopTheoNhanVien(int thang, int nam)
        {
            DataTable dt = new DataTable();
            string connectionString = @"Data Source=DESKTOP-TJAADSE;Initial Catalog=QuanLyNhanSu;Integrated Security=True";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT 
                MaNhanVien,
                SUM(TongGioLam) AS TongGioLam,
                SUM(CASE WHEN GhiChu = 'Nghi' THEN 1 ELSE 0 END) AS SoBuoiNghi,
                SUM(CASE WHEN GhiChu = 'Tre' THEN 1 ELSE 0 END) AS SoBuoiTre,
                SUM(GioTangCa) AS GioTangCa
            FROM ChamCong
            WHERE MONTH(Ngay) = @Thang AND YEAR(Ngay) = @Nam
            GROUP BY MaNhanVien";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Thang", thang);
                cmd.Parameters.AddWithValue("@Nam", nam);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(dt);
            }

            return dt;
        }
        public static DataTable LayChiTietChamCongTheoNhanVien(string maNhanVien)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT 
                Ngay,  GhiChu 
            FROM ChamCong 
            WHERE MaNhanVien = @maNhanVien 
            ORDER BY Ngay ASC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@maNhanVien", maNhanVien);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        public static List<ChamCongDTO> LayChiTietTheoMaNV(string maNV, int thang, int nam)
        {
            List<ChamCongDTO> ds = new List<ChamCongDTO>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT Ngay, GhiChu FROM ChamCong WHERE MaNhanVien = @maNV AND MONTH(Ngay) = @thang AND YEAR(Ngay) = @nam";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@maNV", maNV);
                cmd.Parameters.AddWithValue("@thang", thang);
                cmd.Parameters.AddWithValue("@nam", nam);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    ChamCongDTO cc = new ChamCongDTO();
                    cc.Ngay = Convert.ToDateTime(reader["Ngay"]);
                    cc.GhiChu = reader["GhiChu"].ToString();
                    ds.Add(cc);
                }
            }

            return ds;
        }



    }
}
