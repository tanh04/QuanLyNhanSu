using System.Data.SqlClient;
using System.Data;
using System;

public class DataProvider
{
    private static string connectionString = @"Data Source=LAPTOP-EI5CLIKE;Initial Catalog=QuanLyNhanSu;Integrated Security=True";
    private static DataProvider _instance;
    // Phương thức thực thi truy vấn trả về DataTable
    public static DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
    {
        DataTable result = new DataTable();

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            SqlCommand command = new SqlCommand(query, connection);

            // Thêm tham số nếu có
            if (parameters != null)
            {
                command.Parameters.AddRange(parameters);
            }

            SqlDataAdapter adapter = new SqlDataAdapter(command);
            adapter.Fill(result);
        }

        return result;
    }

    // Phương thức thực thi truy vấn trả về một giá trị đơn (Scalar)
    public static object ExecuteScalar(string query, SqlParameter[] parameters = null)
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            SqlCommand command = new SqlCommand(query, connection);

            if (parameters != null)
            {
                command.Parameters.AddRange(parameters);
            }

            try
            {
                connection.Open();
                return command.ExecuteScalar();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi thực hiện truy vấn: " + ex.Message);
                return null;
            }
        }

    }

    public static DataProvider Instance
    {
        get
        {
            if (_instance == null)
                _instance = new DataProvider();
            return _instance;
        }
    }

    public DataTable ExecuteQuery(string query)
    {
        DataTable dataTable = new DataTable();
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
            adapter.Fill(dataTable);
        }
        return dataTable;
    }
    public int ExecuteNonQuery(string query, object[] parameters = null)
    {
        int data = 0;

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            SqlCommand command = new SqlCommand(query, connection);

            if (parameters != null)
            {
                string[] listPara = query.Split(' ');
                int index = 0;
                foreach (string item in listPara)
                {
                    if (item.Contains("@"))
                    {
                        command.Parameters.AddWithValue(item, parameters[index]);
                        index++;
                    }
                }
            }

            data = command.ExecuteNonQuery();
            connection.Close();
        }

        return data;
    }
}
