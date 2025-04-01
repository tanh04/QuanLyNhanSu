using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyNhanSu
{
    public partial class FromChucVu: Form
    {
        public FromChucVu()
        {
            InitializeComponent();
        }

        private void FromChucVu_Load(object sender, InputLanguageChangingEventArgs e)
        {
            this.ControlBox = false;
        }
    }
}
