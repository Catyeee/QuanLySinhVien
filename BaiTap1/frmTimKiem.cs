using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BaiTap1
{
    public partial class frmTimKiem : Form
    {
        public string MSSV => txtMSSV.Text.Trim();
        public string HoTenLot => txtHoTenLot.Text.Trim();
        public string Ten => txtTen.Text.Trim();
        public string NgaySinh => txtNgaySinh.Text.Trim();
        public string Lop => txtLop.Text.Trim();
        public string GioiTinh => cbGioiTinh.SelectedItem?.ToString() ?? "";
        public string CMND => txtCMND.Text.Trim();
        public string SDT => txtSDT.Text.Trim();
        public string DiaChi => txtDiaChi.Text.Trim();
        public string MonHoc => txtMonHoc.Text.Trim();
        public frmTimKiem()
        {
            InitializeComponent();
        }

        private void frmTimKiem_Load(object sender, EventArgs e)
        {

        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(MSSV) &&
                string.IsNullOrWhiteSpace(HoTenLot) &&
                string.IsNullOrWhiteSpace(Ten) &&
                string.IsNullOrWhiteSpace(NgaySinh) &&
                string.IsNullOrWhiteSpace(Lop) &&
                string.IsNullOrWhiteSpace(GioiTinh) &&
                string.IsNullOrWhiteSpace(CMND) &&
                string.IsNullOrWhiteSpace(SDT) &&
                string.IsNullOrWhiteSpace(DiaChi) &&
                string.IsNullOrWhiteSpace(MonHoc))
            {
                MessageBox.Show("Vui lòng nhập ít nhất một điều kiện tìm kiếm!", "Thông báo");
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}

