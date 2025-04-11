using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyNhanSu
{
    public class ChamCongDAO
    {
        private static string connectionString = "Data Source=LAPTOP-EI5CLIKE;Initial Catalog=QuanLyNhanSu;Integrated Security=True";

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


        public static bool ThemChamCong(ChamCongDTO cc)
{
    using (SqlConnection conn = new SqlConnection(connectionString))
    {
        string sql = "INSERT INTO ChamCong VALUES (@MaChamCong, @MaNhanVien, @Ngay, @TrangThai, @GioVao, @GioRa, @TongGioLam, @GioTangCa, @GhiChu)";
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

    }
}
