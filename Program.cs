using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyNhanSu
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Enable visual styles
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Set unhandled exception handlers
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += Application_ThreadException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

            try
            {
                // Check database connection
                if (!Connection.TestConnection())
                {
                    MessageBox.Show("Không thể kết nối đến database. Vui lòng kiểm tra cấu hình kết nối.", 
                                  "Lỗi kết nối", 
                                  MessageBoxButtons.OK, 
                                  MessageBoxIcon.Error);
                    return;
                }

                // Show splash screen
                using (var splashForm = new FormChaoMung())
                {
                    splashForm.ShowDialog();
                }

                // Show login form
                Application.Run(new DangNhap());
            }
            catch (Exception ex)
            {
                HandleException(ex, "Lỗi khởi động ứng dụng");
            }
        }

        /// <summary>
        /// Handle thread exceptions
        /// </summary>
        private static void Application_ThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            HandleException(e.Exception, "Lỗi trong thread");
        }

        /// <summary>
        /// Handle unhandled exceptions
        /// </summary>
        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            HandleException(e.ExceptionObject as Exception, "Lỗi không xử lý được");
        }

        /// <summary>
        /// Handle exceptions with logging and user notification
        /// </summary>
        private static void HandleException(Exception ex, string context)
        {
            try
            {
                // Log error
                string logPath = ConfigurationManager.AppSettings["LogFilePath"] ?? "Logs";
                if (!System.IO.Directory.Exists(logPath))
                {
                    System.IO.Directory.CreateDirectory(logPath);
                }

                string logFile = System.IO.Path.Combine(logPath, $"Error_{DateTime.Now:yyyyMMdd}.log");
                string logMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{context}] {ex?.Message}{Environment.NewLine}{ex?.StackTrace}{Environment.NewLine}";
                
                System.IO.File.AppendAllText(logFile, logMessage);

                // Show user-friendly error message
                MessageBox.Show($"Đã xảy ra lỗi: {ex?.Message}\n\nVui lòng liên hệ quản trị viên để được hỗ trợ.", 
                              "Lỗi ứng dụng", 
                              MessageBoxButtons.OK, 
                              MessageBoxIcon.Error);
            }
            catch
            {
                // If logging fails, just show basic error
                MessageBox.Show("Đã xảy ra lỗi nghiêm trọng. Ứng dụng sẽ thoát.", 
                              "Lỗi nghiêm trọng", 
                              MessageBoxButtons.OK, 
                              MessageBoxIcon.Error);
            }
        }
    }
}
