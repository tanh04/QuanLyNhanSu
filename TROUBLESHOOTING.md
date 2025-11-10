# Hướng dẫn Troubleshooting Database Connection

## Vấn đề hiện tại
Bạn đang gặp lỗi kết nối database: `System.Data.SqlClient.SqlException` - "A network-related or instance-specific error occurred while establishing a connection to SQL Server"

## Các bước khắc phục

### 1. Kiểm tra SQL Server Service
```cmd
# Mở Command Prompt as Administrator và chạy:
net start MSSQLSERVER
# hoặc
net start MSSQL$SQLEXPRESS
```

### 2. Kiểm tra SQL Server Configuration Manager
1. Mở **SQL Server Configuration Manager**
2. Kiểm tra **SQL Server Services**:
   - SQL Server (MSSQLSERVER) - Status: Running
   - SQL Server Browser - Status: Running
3. Kiểm tra **SQL Server Network Configuration**:
   - TCP/IP - Enabled
   - Named Pipes - Enabled

### 3. Kiểm tra Windows Firewall
1. Mở **Windows Defender Firewall**
2. Click **Allow an app or feature through Windows Defender Firewall**
3. Tìm và enable **SQL Server** và **SQL Server Browser**

### 4. Test Connection với SQL Server Management Studio
1. Mở **SSMS**
2. Thử kết nối với các server name sau:
   - `DESKTOP-TJAADSE`
   - `DESKTOP-TJAADSE\SQLEXPRESS`
   - `localhost`
   - `(local)`
   - `.`

### 5. Kiểm tra SQL Server Authentication
1. Trong SSMS, right-click server name
2. Properties → Security
3. Đảm bảo **SQL Server and Windows Authentication mode** được chọn

### 6. Tạo Login cho Windows User
```sql
-- Chạy trong SSMS
USE [master]
GO
CREATE LOGIN [DESKTOP-TJAADSE\ADMIN] FROM WINDOWS WITH DEFAULT_DATABASE=[master]
GO
USE [QuanLyNhanSu]
GO
CREATE USER [DESKTOP-TJAADSE\ADMIN] FOR LOGIN [DESKTOP-TJAADSE\ADMIN]
GO
ALTER ROLE [db_owner] ADD MEMBER [DESKTOP-TJAADSE\ADMIN]
GO
```

## Connection Strings đã được cấu hình

### App.config hiện tại có 5 connection strings:
1. **DefaultConnection**: `DESKTOP-TJAADSE` (chính)
2. **BackupConnection1**: `localhost`
3. **BackupConnection2**: `(local)`
4. **BackupConnection3**: `.` (dot notation)
5. **BackupConnection4**: `DESKTOP-TJAADSE\SQLEXPRESS`

### Hệ thống sẽ tự động thử từng connection string theo thứ tự ưu tiên.

## Test Connection Form

Khi ứng dụng không thể kết nối, sẽ hiển thị **TestConnectionForm** với các tính năng:

### 1. Test Connection
- Test tất cả connection strings
- Hiển thị kết quả chi tiết
- Test query để đảm bảo database hoạt động

### 2. Test Instances
- Test các SQL Server instances khác nhau
- Kiểm tra SQLEXPRESS, MSSQLSERVER
- Test localhost và local

### 3. Show Server Info
- Hiển thị thông tin SQL Server
- Version, Server Name, Database Name

## Các lỗi thường gặp và cách khắc phục

### Lỗi 1: "Server was not found or was not accessible"
**Nguyên nhân**: SQL Server service không chạy
**Giải pháp**: 
```cmd
net start MSSQLSERVER
```

### Lỗi 2: "Login failed for user"
**Nguyên nhân**: User không có quyền truy cập database
**Giải pháp**: Tạo login và user như hướng dẫn trên

### Lỗi 3: "A network-related or instance-specific error"
**Nguyên nhân**: Network configuration hoặc firewall
**Giải pháp**: 
- Enable TCP/IP trong SQL Server Configuration Manager
- Allow SQL Server qua Windows Firewall

### Lỗi 4: "Named Pipes Provider, error: 40"
**Nguyên nhân**: Named Pipes không được enable
**Giải pháp**: Enable Named Pipes trong SQL Server Configuration Manager

## Kiểm tra nhanh

### 1. Command Line Test
```cmd
# Test kết nối với sqlcmd
sqlcmd -S DESKTOP-TJAADSE -E -Q "SELECT @@VERSION"
```

### 2. PowerShell Test
```powershell
# Test với PowerShell
Test-NetConnection -ComputerName DESKTOP-TJAADSE -Port 1433
```

### 3. Telnet Test
```cmd
telnet DESKTOP-TJAADSE 1433
```

## Log Files

Hệ thống sẽ tự động ghi log vào thư mục `Logs/`:
- `Error_YYYYMMDD.log` - Lỗi kết nối
- `Info_YYYYMMDD.log` - Thông tin kết nối thành công

## Liên hệ hỗ trợ

Nếu vẫn gặp vấn đề, hãy:
1. Chạy TestConnectionForm và gửi kết quả
2. Gửi log files từ thư mục Logs/
3. Chụp screenshot lỗi chi tiết


