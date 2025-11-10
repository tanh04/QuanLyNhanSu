using System;
using System.Collections.Generic;
using System.Linq;

namespace QuanLyNhanSu
{
    /// <summary>
    /// Base BUS class cung cấp các phương thức chung cho tất cả BUS
    /// </summary>
    public abstract class BaseBUS
    {
        /// <summary>
        /// Kiểm tra string có null hoặc empty không
        /// </summary>
        /// <param name="value">Giá trị cần kiểm tra</param>
        /// <param name="fieldName">Tên field</param>
        /// <returns>True nếu hợp lệ</returns>
        protected bool ValidateRequiredString(string value, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException($"{fieldName} không được để trống");
            }
            return true;
        }

        /// <summary>
        /// Kiểm tra email có hợp lệ không
        /// </summary>
        /// <param name="email">Email cần kiểm tra</param>
        /// <returns>True nếu hợp lệ</returns>
        protected bool ValidateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return true; // Email có thể null

            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                throw new ArgumentException("Email không hợp lệ");
            }
        }

        /// <summary>
        /// Kiểm tra số điện thoại có hợp lệ không
        /// </summary>
        /// <param name="phone">Số điện thoại cần kiểm tra</param>
        /// <returns>True nếu hợp lệ</returns>
        protected bool ValidatePhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return true; // Phone có thể null

            // Kiểm tra số điện thoại Việt Nam (10-11 số, bắt đầu bằng 0)
            if (phone.Length >= 10 && phone.Length <= 11 && phone.StartsWith("0"))
            {
                return phone.All(char.IsDigit);
            }

            throw new ArgumentException("Số điện thoại không hợp lệ");
        }

        /// <summary>
        /// Kiểm tra CCCD có hợp lệ không
        /// </summary>
        /// <param name="cccd">CCCD cần kiểm tra</param>
        /// <returns>True nếu hợp lệ</returns>
        protected bool ValidateCCCD(string cccd)
        {
            if (string.IsNullOrWhiteSpace(cccd))
                return true; // CCCD có thể null

            // CCCD có 12 số
            if (cccd.Length == 12 && cccd.All(char.IsDigit))
            {
                return true;
            }

            throw new ArgumentException("CCCD phải có 12 chữ số");
        }

        /// <summary>
        /// Kiểm tra ngày sinh có hợp lệ không
        /// </summary>
        /// <param name="birthDate">Ngày sinh</param>
        /// <returns>True nếu hợp lệ</returns>
        protected bool ValidateBirthDate(DateTime birthDate)
        {
            var today = DateTime.Today;
            var age = today.Year - birthDate.Year;
            
            if (birthDate > today.AddYears(-age))
                age--;

            if (age < 18)
            {
                throw new ArgumentException("Nhân viên phải từ 18 tuổi trở lên");
            }

            if (age > 65)
            {
                throw new ArgumentException("Nhân viên không được quá 65 tuổi");
            }

            return true;
        }

        /// <summary>
        /// Kiểm tra ngày có hợp lệ không (không được trong tương lai)
        /// </summary>
        /// <param name="date">Ngày cần kiểm tra</param>
        /// <param name="fieldName">Tên field</param>
        /// <returns>True nếu hợp lệ</returns>
        protected bool ValidateDateNotFuture(DateTime date, string fieldName)
        {
            if (date > DateTime.Today)
            {
                throw new ArgumentException($"{fieldName} không được trong tương lai");
            }
            return true;
        }

        /// <summary>
        /// Kiểm tra số tiền có hợp lệ không
        /// </summary>
        /// <param name="amount">Số tiền</param>
        /// <param name="fieldName">Tên field</param>
        /// <returns>True nếu hợp lệ</returns>
        protected bool ValidateAmount(decimal amount, string fieldName)
        {
            if (amount < 0)
            {
                throw new ArgumentException($"{fieldName} không được âm");
            }
            return true;
        }

        /// <summary>
        /// Ghi log lỗi
        /// </summary>
        /// <param name="message">Thông điệp lỗi</param>
        protected void LogError(string message)
        {
            try
            {
                string logPath = System.Configuration.ConfigurationManager.AppSettings["LogFilePath"] ?? "Logs";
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
        /// Ghi log thông tin
        /// </summary>
        /// <param name="message">Thông điệp</param>
        protected void LogInfo(string message)
        {
            try
            {
                string logPath = System.Configuration.ConfigurationManager.AppSettings["LogFilePath"] ?? "Logs";
                if (!System.IO.Directory.Exists(logPath))
                {
                    System.IO.Directory.CreateDirectory(logPath);
                }

                string logFile = System.IO.Path.Combine(logPath, $"Info_{DateTime.Now:yyyyMMdd}.log");
                string logMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{GetType().Name}] {message}{Environment.NewLine}";
                
                System.IO.File.AppendAllText(logFile, logMessage);
            }
            catch
            {
                // Nếu không ghi được log thì bỏ qua để tránh crash
            }
        }
    }
}