using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Configuration;

namespace QuanLyNhanSu
{
    /// <summary>
    /// Utility class cho các chức năng hỗ trợ
    /// </summary>
    public static class Helper
    {
        /// <summary>
        /// Chuyển đổi Image thành byte array
        /// </summary>
        /// <param name="image">Image cần chuyển đổi</param>
        /// <returns>Byte array</returns>
        public static byte[] ImageToByteArray(Image image)
        {
            if (image == null)
                return null;

            using (MemoryStream ms = new MemoryStream())
            {
                image.Save(ms, ImageFormat.Jpeg);
                return ms.ToArray();
            }
        }

        /// <summary>
        /// Chuyển đổi byte array thành Image
        /// </summary>
        /// <param name="byteArray">Byte array cần chuyển đổi</param>
        /// <returns>Image</returns>
        public static Image ByteArrayToImage(byte[] byteArray)
        {
            if (byteArray == null || byteArray.Length == 0)
                return null;

            using (MemoryStream ms = new MemoryStream(byteArray))
            {
                return Image.FromStream(ms);
            }
        }

        /// <summary>
        /// Resize image với kích thước mới
        /// </summary>
        /// <param name="image">Image gốc</param>
        /// <param name="maxWidth">Chiều rộng tối đa</param>
        /// <param name="maxHeight">Chiều cao tối đa</param>
        /// <returns>Image đã resize</returns>
        public static Image ResizeImage(Image image, int maxWidth = 300, int maxHeight = 300)
        {
            if (image == null)
                return null;

            int newWidth = image.Width;
            int newHeight = image.Height;

            if (image.Width > maxWidth || image.Height > maxHeight)
            {
                double ratioX = (double)maxWidth / image.Width;
                double ratioY = (double)maxHeight / image.Height;
                double ratio = Math.Min(ratioX, ratioY);

                newWidth = (int)(image.Width * ratio);
                newHeight = (int)(image.Height * ratio);
            }

            Bitmap newImage = new Bitmap(newWidth, newHeight);
            using (Graphics graphics = Graphics.FromImage(newImage))
            {
                graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                graphics.DrawImage(image, 0, 0, newWidth, newHeight);
            }

            return newImage;
        }

        /// <summary>
        /// Kiểm tra file có phải là image không
        /// </summary>
        /// <param name="filePath">Đường dẫn file</param>
        /// <returns>True nếu là image</returns>
        public static bool IsImageFile(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
                return false;

            string extension = Path.GetExtension(filePath).ToLower();
            string allowedTypes = ConfigurationManager.AppSettings["AllowedImageTypes"] ?? ".jpg,.jpeg,.png,.gif";
            
            return allowedTypes.Contains(extension);
        }

        /// <summary>
        /// Kiểm tra kích thước file
        /// </summary>
        /// <param name="filePath">Đường dẫn file</param>
        /// <returns>True nếu file hợp lệ</returns>
        public static bool IsValidFileSize(string filePath)
        {
            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
                return false;

            long maxSize = long.Parse(ConfigurationManager.AppSettings["MaxFileSize"] ?? "5242880"); // 5MB
            FileInfo fileInfo = new FileInfo(filePath);
            
            return fileInfo.Length <= maxSize;
        }

        /// <summary>
        /// Format số tiền theo định dạng Việt Nam
        /// </summary>
        /// <param name="amount">Số tiền</param>
        /// <returns>Chuỗi đã format</returns>
        public static string FormatCurrency(decimal amount)
        {
            return amount.ToString("N0") + " VNĐ";
        }

        /// <summary>
        /// Format ngày tháng theo định dạng Việt Nam
        /// </summary>
        /// <param name="date">Ngày tháng</param>
        /// <returns>Chuỗi đã format</returns>
        public static string FormatDate(DateTime date)
        {
            return date.ToString("dd/MM/yyyy");
        }

        /// <summary>
        /// Format ngày giờ theo định dạng Việt Nam
        /// </summary>
        /// <param name="dateTime">Ngày giờ</param>
        /// <returns>Chuỗi đã format</returns>
        public static string FormatDateTime(DateTime dateTime)
        {
            return dateTime.ToString("dd/MM/yyyy HH:mm:ss");
        }

        /// <summary>
        /// Tạo mã tự động theo pattern
        /// </summary>
        /// <param name="prefix">Tiền tố</param>
        /// <param name="lastNumber">Số cuối cùng</param>
        /// <param name="length">Độ dài phần số</param>
        /// <returns>Mã mới</returns>
        public static string GenerateCode(string prefix, int lastNumber, int length = 3)
        {
            int nextNumber = lastNumber + 1;
            string numberPart = nextNumber.ToString().PadLeft(length, '0');
            return prefix + numberPart;
        }

        /// <summary>
        /// Kiểm tra chuỗi có chứa ký tự đặc biệt không
        /// </summary>
        /// <param name="input">Chuỗi cần kiểm tra</param>
        /// <returns>True nếu có ký tự đặc biệt</returns>
        public static bool ContainsSpecialCharacters(string input)
        {
            if (string.IsNullOrEmpty(input))
                return false;

            char[] specialChars = { '!', '@', '#', '$', '%', '^', '&', '*', '(', ')', '-', '_', '+', '=', '[', ']', '{', '}', '|', '\\', ':', ';', '"', '\'', '<', '>', ',', '.', '?', '/' };
            
            return input.Any(c => specialChars.Contains(c));
        }

        /// <summary>
        /// Làm sạch chuỗi input
        /// </summary>
        /// <param name="input">Chuỗi cần làm sạch</param>
        /// <returns>Chuỗi đã làm sạch</returns>
        public static string CleanString(string input)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            return input.Trim().Replace("'", "''");
        }

        /// <summary>
        /// Kiểm tra email có hợp lệ không
        /// </summary>
        /// <param name="email">Email cần kiểm tra</param>
        /// <returns>True nếu hợp lệ</returns>
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrEmpty(email))
                return false;

            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Kiểm tra số điện thoại Việt Nam
        /// </summary>
        /// <param name="phone">Số điện thoại</param>
        /// <returns>True nếu hợp lệ</returns>
        public static bool IsValidVietnamesePhone(string phone)
        {
            if (string.IsNullOrEmpty(phone))
                return false;

            // Loại bỏ khoảng trắng và ký tự đặc biệt
            phone = phone.Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "");

            // Kiểm tra độ dài và format
            if (phone.Length >= 10 && phone.Length <= 11 && phone.StartsWith("0"))
            {
                return phone.All(char.IsDigit);
            }

            return false;
        }
    }
}

