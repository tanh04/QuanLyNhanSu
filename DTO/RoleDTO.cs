using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhanSu
{
    public class RoleDTO
    {
        public string MaVaiTro { get; set; }
        public string TenVaiTro { get; set; }

        public RoleDTO(string maVaiTro, string tenVaiTro)
        {
            MaVaiTro = maVaiTro;
            TenVaiTro = tenVaiTro;
        }
    }
}


