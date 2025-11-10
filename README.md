# Hệ thống Quản lý Nhân sự

## Tổng quan
Hệ thống Quản lý Nhân sự là một ứng dụng Windows Forms được phát triển bằng C# .NET Framework 4.7.2, sử dụng kiến trúc 3-layer (DAO, BUS, DTO) và Material Design UI.

## Tính năng chính

### 🔐 Quản lý Tài khoản & Phân quyền
- Đăng nhập với phân quyền theo vai trò (Quản lý, Kế toán, Nhân viên)
- Quản lý tài khoản và phân quyền chức năng
- Bảo mật mật khẩu với mã hóa SHA256
- Giới hạn số lần đăng nhập sai

### 👥 Quản lý Nhân viên
- Thêm, sửa, xóa thông tin nhân viên
- Upload và quản lý ảnh nhân viên
- Quản lý hồ sơ nhân viên chi tiết
- Tìm kiếm và lọc nhân viên

### 🏢 Quản lý Tổ chức
- Quản lý phòng ban
- Quản lý chức vụ
- Quản lý trình độ học vấn
- Quản lý hợp đồng lao động

### ⏰ Chấm công & Tính lương
- Chấm công hàng ngày
- Quản lý giờ làm việc và tăng ca
- Tính lương tự động
- Quản lý thưởng và phạt

### 🛡️ Bảo hiểm & Phúc lợi
- Quản lý bảo hiểm xã hội
- Quản lý các loại phúc lợi
- Theo dõi trạng thái bảo hiểm

### 📊 Báo cáo & Thống kê
- Báo cáo lương
- Thống kê nhân sự
- Xuất báo cáo Excel/PDF

## Công nghệ sử dụng

### Backend
- **.NET Framework 4.7.2**
- **C# WinForms**
- **SQL Server** (Database)
- **Entity Framework** (ORM)

### Frontend
- **Material Design** (MaterialSkin)
- **Windows Forms**
- **Custom Controls**

### Libraries & Packages
- **EPPlus** - Xử lý Excel files
- **iTextSharp** - Tạo PDF reports
- **MaterialSkin** - Material Design UI
- **BouncyCastle** - Cryptography

## Cấu trúc Project

```
QuanLyNhanSu/
├── BUS/                    # Business Logic Layer
│   ├── BaseBUS.cs         # Base class cho tất cả BUS
│   ├── NhanVienBUS.cs     # Logic nghiệp vụ nhân viên
│   ├── TaiKhoanBUS.cs     # Logic nghiệp vụ tài khoản
│   └── ...
├── DAO/                    # Data Access Layer
│   ├── BaseDAO.cs         # Base class cho tất cả DAO
│   ├── Connection.cs      # Quản lý kết nối database
│   ├── NhanVienDAO.cs     # Truy cập dữ liệu nhân viên
│   └── ...
├── DTO/                    # Data Transfer Objects
│   ├── NhanVienDTO.cs     # Object nhân viên
│   ├── SecurityHelper.cs  # Utility bảo mật
│   ├── Helper.cs          # Utility functions
│   └── ...
├── GUI/                    # User Interface
│   ├── DangNhap.cs        # Form đăng nhập
│   ├── QuanLy/            # Forms cho quản lý
│   ├── KeToan/            # Forms cho kế toán
│   ├── NhanVien/          # Forms cho nhân viên
│   └── ...
├── Resources/              # Tài nguyên (ảnh, icons)
├── databse/               # Database scripts
└── Excel/                 # Excel templates
```

## Cài đặt và Chạy

### Yêu cầu hệ thống
- Windows 10/11
- Visual Studio 2022
- SQL Server 2019 trở lên
- .NET Framework 4.7.2

### Cài đặt Database
1. Mở SQL Server Management Studio
2. Tạo database mới tên `QuanLyNhanSu`
3. Chạy script `databse/qlns.sql` để tạo bảng và dữ liệu mẫu

### Cấu hình Connection String
1. Mở file `App.config`
2. Cập nhật connection string trong section `<connectionStrings>`:
```xml
<connectionStrings>
    <add name="DefaultConnection" 
         connectionString="Data Source=YOUR_SERVER;Initial Catalog=QuanLyNhanSu;Integrated Security=True;" 
         providerName="System.Data.SqlClient" />
</connectionStrings>
```

### Chạy ứng dụng
1. Mở solution `QuanLyNhanSu.sln` trong Visual Studio
2. Build solution (Ctrl+Shift+B)
3. Chạy ứng dụng (F5)

## Tài khoản mặc định

| Vai trò | Tên đăng nhập | Mật khẩu | Quyền |
|---------|---------------|----------|------|
| Quản lý | admin | admin123 | Toàn quyền |
| Kế toán | ketoan | ketoan123 | Quản lý lương, chấm công |
| Nhân viên | nhanvien | nhanvien123 | Xem thông tin cá nhân |

## Tính năng bảo mật

### 🔒 Mã hóa mật khẩu
- Sử dụng SHA256 để hash mật khẩu
- Không lưu mật khẩu dạng plain text

### 🛡️ Phân quyền chi tiết
- Phân quyền theo vai trò
- Kiểm soát truy cập từng chức năng
- Audit log các hoạt động

### 🔐 Bảo mật đăng nhập
- Giới hạn số lần đăng nhập sai
- Log các lần đăng nhập
- Session timeout

## Cấu hình ứng dụng

### App.config Settings
```xml
<appSettings>
    <!-- Application Settings -->
    <add key="ApplicationName" value="Hệ thống Quản lý Nhân sự" />
    <add key="Version" value="1.0.0" />
    
    <!-- Security Settings -->
    <add key="PasswordMinLength" value="6" />
    <add key="SessionTimeout" value="30" />
    <add key="MaxLoginAttempts" value="3" />
    
    <!-- File Upload Settings -->
    <add key="MaxFileSize" value="5242880" />
    <add key="AllowedImageTypes" value=".jpg,.jpeg,.png,.gif" />
</appSettings>
```

## Logging

Hệ thống tự động ghi log các hoạt động:
- **Error logs**: `Logs/Error_YYYYMMDD.log`
- **Login logs**: `Logs/Login_YYYYMMDD.log`
- **Info logs**: `Logs/Info_YYYYMMDD.log`

## Troubleshooting

### Lỗi kết nối Database
1. Kiểm tra SQL Server đang chạy
2. Kiểm tra connection string trong App.config
3. Kiểm tra quyền truy cập database

### Lỗi đăng nhập
1. Kiểm tra tài khoản có tồn tại
2. Kiểm tra mật khẩu đúng
3. Kiểm tra số lần đăng nhập sai

### Lỗi upload file
1. Kiểm tra quyền ghi thư mục
2. Kiểm tra kích thước file
3. Kiểm tra định dạng file

## Phát triển và Mở rộng

### Thêm chức năng mới
1. Tạo DTO cho entity mới
2. Tạo DAO để truy cập database
3. Tạo BUS để xử lý logic
4. Tạo Form để hiển thị UI

### Custom Validation
Sử dụng Data Annotations trong DTO:
```csharp
[Required(ErrorMessage = "Trường này không được để trống")]
[StringLength(255, ErrorMessage = "Không được quá 255 ký tự")]
public string TenField { get; set; }
```

## Liên hệ và Hỗ trợ

- **Developer**: Team Development
- **Email**: support@company.com
- **Version**: 1.0.0
- **Last Updated**: 2024

## License

© 2024 Company Name. All rights reserved.

