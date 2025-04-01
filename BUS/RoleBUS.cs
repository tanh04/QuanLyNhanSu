using System;
using System.Collections.Generic;

namespace QuanLyNhanSu
{
    public class RoleBUS
    {
        private RoleDAO roleDAO = new RoleDAO();

        // Lấy danh sách các vai trò cố định
        public List<RoleDTO> LayDanhSachQuyen()
        {
            return roleDAO.LayDanhSachQuyen();
        }

        // Không cung cấp chức năng thêm vai trò mới
        public bool ThemQuyen(string maVaiTro, string tenVaiTro)
        {
            throw new InvalidOperationException("Không thể thêm vai trò mới, các vai trò đã được cố định.");
        }
    }
}

