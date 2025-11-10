using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace QuanLyNhanSu
{
    /// <summary>
    /// Base DAO class cung cấp các phương thức chung cho tất cả DAO
    /// </summary>
    public abstract class BaseDAO
    {
        protected readonly string connectionString;

        protected BaseDAO()
        {
            connectionString = Connection.ConnectionString;
        }

        /// <summary>
        /// Thực thi stored procedure và trả về DataTable
        /// </summary>
        /// <param name="procedureName">Tên stored procedure</param>
        /// <param name="parameters">Tham số</param>
        /// <returns>DataTable</returns>
        protected DataTable ExecuteStoredProcedure(string procedureName, params SqlParameter[] parameters)
        {
            DataTable dataTable = new DataTable();
            
            try
            {
                using (var connection = Connection.GetSqlConnection())
                {
                    using (var command = new SqlCommand(procedureName, connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandTimeout = 30;
                        
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                        }

                        connection.Open();
                        using (var adapter = new SqlDataAdapter(command))
                        {
                            adapter.Fill(dataTable);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogError($"Lỗi thực thi stored procedure {procedureName}: {ex.Message}");
                throw new DataException($"Lỗi truy vấn dữ liệu: {ex.Message}", ex);
            }

            return dataTable;
        }

        /// <summary>
        /// Thực thi stored procedure và trả về số dòng bị ảnh hưởng
        /// </summary>
        /// <param name="procedureName">Tên stored procedure</param>
        /// <param name="parameters">Tham số</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        protected int ExecuteNonQuery(string procedureName, params SqlParameter[] parameters)
        {
            try
            {
                using (var connection = Connection.GetSqlConnection())
                {
                    using (var command = new SqlCommand(procedureName, connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandTimeout = 30;
                        
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                        }

                        connection.Open();
                        return command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                LogError($"Lỗi thực thi stored procedure {procedureName}: {ex.Message}");
                throw new DataException($"Lỗi cập nhật dữ liệu: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Thực thi stored procedure và trả về giá trị scalar
        /// </summary>
        /// <param name="procedureName">Tên stored procedure</param>
        /// <param name="parameters">Tham số</param>
        /// <returns>Giá trị scalar</returns>
        protected object ExecuteScalar(string procedureName, params SqlParameter[] parameters)
        {
            try
            {
                using (var connection = Connection.GetSqlConnection())
                {
                    using (var command = new SqlCommand(procedureName, connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandTimeout = 30;
                        
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                        }

                        connection.Open();
                        return command.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                LogError($"Lỗi thực thi stored procedure {procedureName}: {ex.Message}");
                throw new DataException($"Lỗi truy vấn dữ liệu: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Thực thi SQL query và trả về DataTable
        /// </summary>
        /// <param name="query">SQL query</param>
        /// <param name="parameters">Tham số</param>
        /// <returns>DataTable</returns>
        protected DataTable ExecuteQuery(string query, params SqlParameter[] parameters)
        {
            DataTable dataTable = new DataTable();
            
            try
            {
                using (var connection = Connection.GetSqlConnection())
                {
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.CommandType = CommandType.Text;
                        command.CommandTimeout = 30;
                        
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                        }

                        connection.Open();
                        using (var adapter = new SqlDataAdapter(command))
                        {
                            adapter.Fill(dataTable);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogError($"Lỗi thực thi query: {ex.Message}");
                throw new DataException($"Lỗi truy vấn dữ liệu: {ex.Message}", ex);
            }

            return dataTable;
        }

        /// <summary>
        /// Tạo SqlParameter
        /// </summary>
        /// <param name="parameterName">Tên tham số</param>
        /// <param name="value">Giá trị</param>
        /// <param name="dbType">Kiểu dữ liệu</param>
        /// <returns>SqlParameter</returns>
        protected SqlParameter CreateParameter(string parameterName, object value, SqlDbType dbType = SqlDbType.NVarChar)
        {
            var parameter = new SqlParameter(parameterName, dbType);
            parameter.Value = value ?? DBNull.Value;
            return parameter;
        }

        /// <summary>
        /// Ghi log lỗi
        /// </summary>
        /// <param name="message">Thông điệp lỗi</param>
        protected void LogError(string message)
        {
            try
            {
                string logPath = ConfigurationManager.AppSettings["LogFilePath"] ?? "Logs";
                if (!System.IO.Directory.Exists(logPath))
                {
                    System.IO.Directory.CreateDirectory(logPath);
                }

                string logFile = System.IO.Path.Combine(logPath, $"Error_{DateTime.Now:yyyyMMdd}.log");
                string logMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{GetType().Name}] {message}{Environment.NewLine}";
                
                System.IO.File.AppendAllText(logFile, logMessage);
            }
            catch
            {
                // Nếu không ghi được log thì bỏ qua để tránh crash
            }
        }

        /// <summary>
        /// Kiểm tra kết nối database
        /// </summary>
        /// <returns>True nếu kết nối thành công</returns>
        protected bool TestConnection()
        {
            return Connection.TestConnection();
        }
    }
}

