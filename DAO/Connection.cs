using System;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;

namespace QuanLyNhanSu
{
    /// <summary>
    /// Quản lý kết nối database với error handling và configuration
    /// </summary>
    public class Connection
    {
        private static string _connectionString;
        private static readonly object _lock = new object();

        /// <summary>
        /// Lấy connection string từ App.config với fallback
        /// </summary>
        public static string ConnectionString
        {
            get
            {
                if (string.IsNullOrEmpty(_connectionString))
                {
                    lock (_lock)
                    {
                        if (string.IsNullOrEmpty(_connectionString))
                        {
                            // Thử các connection string theo thứ tự ưu tiên
                            string[] connectionNames = {
                                "DefaultConnection",
                                "BackupConnection1", 
                                "BackupConnection2",
                                "BackupConnection3",
                                "BackupConnection4",
                                "BackupConnection5"
                            };

                            foreach (string connectionName in connectionNames)
                            {
                                string connStr = ConfigurationManager.ConnectionStrings[connectionName]?.ConnectionString;
                                if (!string.IsNullOrEmpty(connStr))
                                {
                                    // Test connection trước khi sử dụng
                                    if (TestConnectionString(connStr))
                                    {
                                        _connectionString = connStr;
                                        LogInfo($"Sử dụng connection string: {connectionName}");
                                        break;
                                    }
                                }
                            }
                            
                            if (string.IsNullOrEmpty(_connectionString))
                            {
                                throw new InvalidOperationException("Không tìm thấy connection string hợp lệ trong App.config");
                            }
                        }
                    }
                }
                return _connectionString;
            }
        }

        /// <summary>
        /// Tạo SqlConnection mới với error handling
        /// </summary>
        /// <returns>SqlConnection instance</returns>
        public static SqlConnection GetSqlConnection()
        {
            try
            {
                var connection = new SqlConnection(ConnectionString);
                return connection;
            }
            catch (Exception ex)
            {
                LogError($"Lỗi tạo kết nối database: {ex.Message}");
                throw new InvalidOperationException("Không thể tạo kết nối database", ex);
            }
        }

        /// <summary>
        /// Kiểm tra kết nối database
        /// </summary>
        /// <returns>True nếu kết nối thành công</returns>
        public static bool TestConnection()
        {
            try
            {
                using (var connection = GetSqlConnection())
                {
                    connection.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                LogError($"Lỗi kiểm tra kết nối: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Test connection string cụ thể
        /// </summary>
        /// <param name="connectionString">Connection string cần test</param>
        /// <returns>True nếu kết nối thành công</returns>
        private static bool TestConnectionString(string connectionString)
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Ghi log lỗi
        /// </summary>
        /// <param name="message">Thông điệp lỗi</param>
        private static void LogError(string message)
        {
            try
            {
                string logPath = ConfigurationManager.AppSettings["LogFilePath"] ?? "Logs";
                if (!Directory.Exists(logPath))
                {
                    Directory.CreateDirectory(logPath);
                }

                string logFile = Path.Combine(logPath, $"Error_{DateTime.Now:yyyyMMdd}.log");
                string logMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}";
                
                File.AppendAllText(logFile, logMessage);
            }
            catch
            {
                // Nếu không ghi được log thì bỏ qua để tránh crash
            }
        }

        /// <summary>
        /// Ghi log thông tin
        /// </summary>
        /// <param name="message">Thông điệp</param>
        private static void LogInfo(string message)
        {
            try
            {
                string logPath = ConfigurationManager.AppSettings["LogFilePath"] ?? "Logs";
                if (!Directory.Exists(logPath))
                {
                    Directory.CreateDirectory(logPath);
                }

                string logFile = Path.Combine(logPath, $"Info_{DateTime.Now:yyyyMMdd}.log");
                string logMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}";
                
                File.AppendAllText(logFile, logMessage);
            }
            catch
            {
                // Nếu không ghi được log thì bỏ qua để tránh crash
            }
        }
    }
}
