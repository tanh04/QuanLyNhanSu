using QuanLyNhanSu;
using System.Collections.Generic;
using System.Data;
using System;

using System.Data.SqlClient;

public static class TinhLuongDAO
{
    private static string connectionString = @"Data Source=EI5CLIKE;Initial Catalog=QuanLyNhanSu;Integrated Security=True";

    public static void Them(TinhLuongDTO dto)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand(@"
    INSERT INTO TinhLuong (MaNhanVien, MaChucVu, TenChucVu,  LuongCoBan)
    VALUES (@MaNV, @MaChucVu, @TenChucVu, @Luong)", conn);

            cmd.Parameters.AddWithValue("@MaNV", dto.MaNhanVien);
            cmd.Parameters.AddWithValue("@MaChucVu", dto.MaChucVu);
            cmd.Parameters.AddWithValue("@TenChucVu", dto.ChucVu);
            cmd.Parameters.AddWithValue("@Thang", dto.Thang);
            cmd.Parameters.AddWithValue("@Nam", dto.Nam);
            cmd.Parameters.AddWithValue("@Luong", dto.LuongCoBan);


            cmd.ExecuteNonQuery();
        }
    }

    public static bool TonTai(string maNV, int thang, int nam)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();
            string query = "SELECT COUNT(*) FROM TinhLuong WHERE MaNhanVien = @maNV";
            SqlCommand cmd = new SqlCommand(query, conn); // ✅ Đây là dòng cần sửa

            cmd.Parameters.AddWithValue("@MaNV", maNV);
            cmd.Parameters.AddWithValue("@Thang", thang);
            cmd.Parameters.AddWithValue("@Nam", nam);

            return (int)cmd.ExecuteScalar() > 0;
        }
    }
    public static bool TonTaiLuongCoBan(string maNV)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();
            string query = "SELECT COUNT(*) FROM TinhLuong WHERE MaNhanVien = @maNV";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@maNV", maNV);
            return (int)cmd.ExecuteScalar() > 0;
        }
    }
    public static void CapNhatLuongCoBan(string maNV, decimal luongMoi)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();
            string query = "UPDATE TinhLuong SET LuongCoBan = @luongMoi WHERE MaNhanVien = @maNV"; SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@maNV", maNV);
            cmd.Parameters.AddWithValue("@luongMoi", luongMoi);
            cmd.ExecuteNonQuery();
        }
    }





    //luongcoban
    public static List<TinhLuongDTO> LayTatCaLuongCoBan()
    {
        List<TinhLuongDTO> list = new List<TinhLuongDTO>();
        string query = @"
        SELECT 
            MaNhanVien,
            MaChucVu,
            TenChucVu,
            LuongCoBan
        FROM 
            TinhLuong";


        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new TinhLuongDTO
                {
                    MaNhanVien = reader["MaNhanVien"].ToString(),
                    MaChucVu = reader["MaChucVu"].ToString(),
                    ChucVu = reader["TenChucVu"].ToString(),
                    LuongCoBan = Convert.ToDecimal(reader["LuongCoBan"])
                });
            }
        }

        return list;

    }
    public static void CapNhatLuongCoBan(TinhLuongDTO dto)
    {
        string query = @"UPDATE TinhLuong 
                     SET LuongCoBan = @LuongCoBan
                     WHERE MaNhanVien = @MaNhanVien ";
        SqlParameter[] parameters = new SqlParameter[]
        {
        new SqlParameter("@LuongCoBan", dto.LuongCoBan),
        new SqlParameter("@MaNhanVien", dto.MaNhanVien),

        };
        DataProvider.Instance.ExecuteNonQuery(query, parameters);
    }


    // tinhluong
    public static List<TinhLuongDTO> GetAll()
    {
        List<TinhLuongDTO> list = new List<TinhLuongDTO>();
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("SELECT * FROM TinhLuongChiTiet", conn);
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new TinhLuongDTO
                {
                    MaTinhLuong = Convert.ToInt32(reader["MaTinhLuong"]),
                    MaNhanVien = reader["MaNhanVien"].ToString(),
                    Thang = Convert.ToInt32(reader["Thang"]),
                    Nam = Convert.ToInt32(reader["Nam"]),
                    LuongCoBan = Convert.ToDecimal(reader["LuongCoBan"]),
                    Thuong = Convert.ToDecimal(reader["Thuong"]),
                    Phat = Convert.ToDecimal(reader["Phat"]),
                    TongLuong = Convert.ToDecimal(reader["TongLuong"]),
                    NgayTinhLuong = Convert.ToDateTime(reader["NgayTinhLuong"])
                });
            }
        }
        return list;
    }

    public static void Insert(TinhLuongDTO dto)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand(@"
    INSERT INTO TinhLuongChiTiet (MaNhanVien, Thang, Nam, LuongCoBan, Thuong, Phat, NgayTinhLuong)
    VALUES (@MaNhanVien, @Thang, @Nam, @LuongCoBan, @Thuong, @Phat, @NgayTinhLuong)", conn);


            cmd.Parameters.AddWithValue("@MaNhanVien", dto.MaNhanVien);
            cmd.Parameters.AddWithValue("@Thang", dto.Thang);
            cmd.Parameters.AddWithValue("@Nam", dto.Nam);
            cmd.Parameters.AddWithValue("@LuongCoBan", dto.LuongCoBan);
            cmd.Parameters.AddWithValue("@Thuong", dto.Thuong);
            cmd.Parameters.AddWithValue("@Phat", dto.Phat);
            cmd.Parameters.AddWithValue("@TongLuong", dto.TongLuong);
            cmd.Parameters.AddWithValue("@NgayTinhLuong", dto.NgayTinhLuong);

            cmd.ExecuteNonQuery();
        }
    }

    public static void Delete(int maTinhLuong)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("DELETE FROM TinhLuongChiTiet WHERE MaTinhLuong = @MaTinhLuong", conn);
            cmd.Parameters.AddWithValue("@MaTinhLuong", maTinhLuong);
            cmd.ExecuteNonQuery();
        }
    }
    public static List<TinhLuongDTO> LayDanhSachCanCapNhat(int thang, int nam)
    {
        List<TinhLuongDTO> list = new List<TinhLuongDTO>();
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand(@"
            SELECT tl.MaNhanVien, 
                   tl.LuongCoBan,
                   ISNULL(tg.TongThuong, 0) AS Thuong,
                   ISNULL(pf.TongPhat, 0) AS Phat
            FROM TinhLuong tl
            LEFT JOIN (
                SELECT MaNhanVien, SUM(SoTien) AS TongThuong
                FROM Thuong
                WHERE MONTH(NgayThuong) = @Thang AND YEAR(NgayThuong) = @Nam
                GROUP BY MaNhanVien
            ) tg ON tl.MaNhanVien = tg.MaNhanVien
            LEFT JOIN (
                SELECT MaNhanVien, SUM(SoTien) AS TongPhat
                FROM Phat
                WHERE MONTH(NgayPhat) = @Thang AND YEAR(NgayPhat) = @Nam
                GROUP BY MaNhanVien
            ) pf ON tl.MaNhanVien = pf.MaNhanVien
            WHERE NOT EXISTS (
                SELECT 1 FROM TinhLuongChiTiet ct
                WHERE ct.MaNhanVien = tl.MaNhanVien
                AND ct.Thang = @Thang AND ct.Nam = @Nam
            )
        ", conn);

            cmd.Parameters.AddWithValue("@Thang", thang);
            cmd.Parameters.AddWithValue("@Nam", nam);

            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                decimal luongCB = Convert.ToDecimal(reader["LuongCoBan"]);
                decimal thuong = Convert.ToDecimal(reader["Thuong"]);
                decimal phat = Convert.ToDecimal(reader["Phat"]);

                list.Add(new TinhLuongDTO
                {
                    MaNhanVien = reader["MaNhanVien"].ToString(),
                    Thang = thang,
                    Nam = nam,
                    LuongCoBan = luongCB,
                    Thuong = thuong,
                    Phat = phat,
                    TongLuong = luongCB + thuong - phat,
                    NgayTinhLuong = DateTime.Now
                });
            }
        }
        return list;
    }
    public static List<TinhLuongDTO> GetByThangNam(int thang, int nam)
    {
        List<TinhLuongDTO> list = new List<TinhLuongDTO>();
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand(@"
                SELECT * FROM TinhLuongChiTiet
                WHERE Thang = @Thang AND Nam = @Nam", conn);
            cmd.Parameters.AddWithValue("@Thang", thang);
            cmd.Parameters.AddWithValue("@Nam", nam);

            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new TinhLuongDTO
                {
                    MaTinhLuong = Convert.ToInt32(reader["MaTinhLuong"]),
                    MaNhanVien = reader["MaNhanVien"].ToString(),
                    Thang = Convert.ToInt32(reader["Thang"]),
                    Nam = Convert.ToInt32(reader["Nam"]),
                    LuongCoBan = Convert.ToDecimal(reader["LuongCoBan"]),
                    Thuong = Convert.ToDecimal(reader["Thuong"]),
                    Phat = Convert.ToDecimal(reader["Phat"]),
                    TongLuong = Convert.ToDecimal(reader["TongLuong"]),
                    NgayTinhLuong = Convert.ToDateTime(reader["NgayTinhLuong"])
                });
            }
        }
        return list;
    }

    public static TinhLuongDTO GetById(int maTinhLuong)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("SELECT * FROM TinhLuongChiTiet WHERE MaTinhLuong = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", maTinhLuong);

            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new TinhLuongDTO
                {
                    MaTinhLuong = Convert.ToInt32(reader["MaTinhLuong"]),
                    MaNhanVien = reader["MaNhanVien"].ToString(),
                    Thang = Convert.ToInt32(reader["Thang"]),
                    Nam = Convert.ToInt32(reader["Nam"]),
                    LuongCoBan = Convert.ToDecimal(reader["LuongCoBan"]),
                    Thuong = Convert.ToDecimal(reader["Thuong"]),
                    Phat = Convert.ToDecimal(reader["Phat"]),
                    TongLuong = Convert.ToDecimal(reader["TongLuong"]),
                    NgayTinhLuong = Convert.ToDateTime(reader["NgayTinhLuong"])
                };
            }
        }
        return null;
    }


}

