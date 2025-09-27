using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using System.IO;
using System.Security.Cryptography;
using Microsoft.VisualBasic.Logging;

namespace BaiTap1
{
    public partial class frmChinh : Form
    {
        QuanLySinhVien qlsv;
        public frmChinh()
        {
            InitializeComponent();
        }

        private void frmChinh_Load(object sender, EventArgs e)
        {
            qlsv = new QuanLySinhVien();
            cbLoaiTapTin.SelectedIndex = 0; 
            string loai = cbLoaiTapTin.SelectedItem.ToString();
            qlsv.DocTuFile(loai);
            LoadMonHoc();
            LoadListView();
        }

        //Them thong tin sinh vien vao ListView, ListView khong co gioi tinh va mon dky
        private void ThemSV(SinhVien sv)
        {
            ListViewItem lvitem = new ListViewItem(sv.MSSV);
            lvitem.SubItems.Add(sv.HoTenLot);
            lvitem.SubItems.Add(sv.Ten);
            lvitem.SubItems.Add(sv.NgaySinh.ToShortDateString());
            lvitem.SubItems.Add(sv.Lop);
            lvitem.SubItems.Add(sv.CMND);
            lvitem.SubItems.Add(sv.SDT);
            lvitem.SubItems.Add(sv.DiaChi);
            this.lvDSSV.Items.Add(lvitem);
        }

        // Load toan bo danh sach
        private void LoadListView()
        {
            this.lvDSSV.Items.Clear();
            foreach (SinhVien sv in qlsv.ds)
            {
                ThemSV(sv);
            }

        }
        // Load danh sach theo ket qua tim kiem
        private void LoadListItem(List<SinhVien> dssv)
        {
            this.lvDSSV.Items.Clear();
            foreach (SinhVien sv in dssv)
            {
                ThemSV(sv);
            }

        }

        //Lay thong tin sinh vien tu thong tin nhap tren control
        private SinhVien GetSinhVien()
        {
            SinhVien sv = new SinhVien();
            bool gt = true;
            sv.MSSV = this.txtMSSV.Text;
            sv.HoTenLot = this.txtHoTenLot.Text;
            sv.Ten = this.txtTen.Text;
            sv.NgaySinh = this.dtpNgaySinh.Value;
            sv.Lop = this.cbLop.Text;
            if (rdNu.Checked)
                gt = false;
            sv.GioiTinh = gt;
            sv.CMND = this.txtCMND.Text;
            sv.SDT = this.mtbSDT.Text;
            sv.DiaChi = this.txtDiaChi.Text;
            List<string> mh = new List<string>();
            for (int i = 0; i < this.clbMonHocDK.Items.Count; i++)
            {
                if (clbMonHocDK.GetItemChecked(i))
                    mh.Add(clbMonHocDK.Items[i].ToString());
            }
            sv.MonHoc = mh;
            return sv;
        }

        //Lay thong tin sinh vien tu danh sach hien len from
        private void GetSinhVienTuDS(SinhVien sv)
        {
            if (sv == null)
                return;

            txtMSSV.Text = sv.MSSV;
            txtHoTenLot.Text = sv.HoTenLot;
            txtTen.Text = sv.Ten;
            dtpNgaySinh.Value = sv.NgaySinh;
            cbLop.Text = sv.Lop;
            txtCMND.Text = sv.CMND;
            mtbSDT.Text = sv.SDT;
            txtDiaChi.Text = sv.DiaChi;
            rdNam.Checked = sv.GioiTinh;
            rdNu.Checked = !sv.GioiTinh;
            
            for (int i = 0; i < clbMonHocDK.Items.Count; i++)
            {
                clbMonHocDK.SetItemChecked(i, false);
            }
            foreach (string mh in sv.MonHoc)
            {
                for (int i = 0; i < clbMonHocDK.Items.Count; i++)
                {
                    if (clbMonHocDK.Items[i].ToString() == mh)
                        clbMonHocDK.SetItemChecked(i, true);
                }
            }
        }

        //Lay thang thong tin tu ds
        private void lvDSSV_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvDSSV.SelectedItems.Count > 0)
            {
                string mssv = lvDSSV.SelectedItems[0].SubItems[0].Text;
                SinhVien sv = qlsv.ds.FirstOrDefault(s => s.MSSV == mssv);
                GetSinhVienTuDS(sv);
            }
        }


        private bool KiemTraThongTin(bool isUpdate = false, string mssvHienTai = "")
        {
            string mssv = txtMSSV.Text.Trim();
            string hoTenLot = txtHoTenLot.Text.Trim();
            string ten = txtTen.Text.Trim();
            string lop = cbLop.Text.Trim();
            string cmnd = txtCMND.Text.Trim();
            string sdt = mtbSDT.Text.Trim();
            string diaChi = txtDiaChi.Text.Trim();

            if (string.IsNullOrWhiteSpace(mssv) || string.IsNullOrWhiteSpace(hoTenLot) ||
                string.IsNullOrWhiteSpace(ten) || string.IsNullOrWhiteSpace(lop) ||
                string.IsNullOrWhiteSpace(cmnd) || string.IsNullOrWhiteSpace(sdt) ||
                string.IsNullOrWhiteSpace(diaChi))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Lỗi");
                return false;
            }

            if (!rdNam.Checked && !rdNu.Checked)
            {
                MessageBox.Show("Vui lòng chọn giới tính (Nam hoặc Nữ).", "Lỗi");
                return false;
            }            

            // Kiểm tra MSSV có dạng AABBCCC (BB = 10)
            string nam2So = mssv.Substring(0, 2);  // AA
            string bb = mssv.Substring(2, 2);      // BB
            string ccc = mssv.Substring(4);        // CCC

            if (bb != "10")
            {
                MessageBox.Show("MSSV phải có dạng AABBCCC với BB = 10!", "Lỗi");
                return false;
            }

            if (!lop.StartsWith("CTK"))
            {
                MessageBox.Show("Tên lớp phải có dạng CTKxx!", "Lỗi");
                return false;
            }

            string namLop = lop.Substring(3, 2); // lấy xx trong CTKxx
            if (namLop != nam2So)
            {
                MessageBox.Show("Hai số cuối của lớp phải trùng với hai số đầu MSSV!", "Lỗi");
                return false;
            }

            // Kiểm tra trùng MSSV, CMND, SDT
            foreach (var sv in qlsv.ds)
            {
                if (isUpdate && sv.MSSV == mssvHienTai)
                    continue;

                if (sv.MSSV == mssv)
                {
                    MessageBox.Show("MSSV đã tồn tại!", "Lỗi");
                    return false;
                }
                if (sv.CMND == cmnd)
                {
                    MessageBox.Show("CMND đã tồn tại!", "Lỗi");
                    return false;
                }
                if (sv.SDT == sdt)
                {
                    MessageBox.Show("Số điện thoại đã tồn tại!", "Lỗi");
                    return false;
                }
            }

            return true;
        }


        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            if (!KiemTraThongTin())
                return;
            SinhVien sv = GetSinhVien();
            string loai = cbLoaiTapTin.SelectedItem.ToString();
            if (qlsv.KiemTraTrungMSSV(sv.MSSV, qlsv.SoSanhTheoMSSV) != null)
            {
                MessageBox.Show("Mã số sinh viên đã tồn tại!", "Lỗi");
                return;
            }

            qlsv.Them(sv, loai);
            qlsv.GhiXuongFile(loai);
            MessageBox.Show("Thêm sinh viên thành công!", "Thông báo");
            LoadListView();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (lvDSSV.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần cập nhật!", "Thông báo");
                return;
            }

            string mssvCu = lvDSSV.SelectedItems[0].SubItems[0].Text;
           
            if (!KiemTraThongTin(isUpdate: true, mssvHienTai: mssvCu))
                return;

            SinhVien svMoi = GetSinhVien();
            svMoi.MSSV = mssvCu;

            string loai = cbLoaiTapTin.SelectedItem.ToString();

            bool capnhat = qlsv.CapNhat(svMoi, mssvCu, qlsv.SoSanhTheoMSSV, loai);
            if (capnhat)
            {
                MessageBox.Show("Cập nhật thành công!", "Thông báo");
                LoadListView();
            }
            else
            {
                MessageBox.Show("Không tìm thấy sinh viên để cập nhật!", "Lỗi");
            }
        }

        //Tim kiem sinh vien theo mot hoac nhieu dieu kien
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            frmTimKiem frm = new frmTimKiem();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                var ketQua = qlsv.TimKiemNhieuDieuKien(
                    frm.MSSV,
                    frm.HoTenLot,
                    frm.Ten,
                    frm.NgaySinh,
                    frm.Lop,
                    frm.GioiTinh,
                    frm.CMND,
                    frm.SDT,
                    frm.DiaChi,
                    frm.MonHoc
                );

                if (ketQua.Count > 0)
                {
                    LoadListItem(ketQua);
                }
                else
                {
                    MessageBox.Show("Không tìm thấy sinh viên nào!", "Thông báo");
                }
            }

        }

        // Môn đăng ký: cho phép nhấp chuột phải để mở ContextMenu cho phép xóa hoặc thêm môn
        private void LoadMonHoc()
        {

            if (File.Exists("monhoc.txt"))
            {
                clbMonHocDK.Items.Clear();
                foreach (var line in File.ReadAllLines("monhoc.txt"))
                {
                    clbMonHocDK.Items.Add(line);
                }
            }
        }
        private void LuuMonHoc()
        {
            using (StreamWriter sw = new StreamWriter("monhoc.txt", false)) // false = ghi đè
            {
                foreach (var item in clbMonHocDK.Items)
                {
                    sw.WriteLine(item.ToString());
                }
            }
        }
        private void toolStripMenuXoaMon_Click(object sender, EventArgs e)
        {
            if (clbMonHocDK.SelectedItem != null)
            {
                string monXoa = clbMonHocDK.SelectedItem.ToString();

                var result = MessageBox.Show(
                    $"Bạn có chắc chắn muốn xóa môn học \"{monXoa}\" không?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    clbMonHocDK.Items.Remove(monXoa);
                    LuuMonHoc();
                    MessageBox.Show("Xóa môn học thành công!", "Thông báo");
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn môn học cần xóa.", "Thông báo");
            }
        }

        private void toolStripMenuThemMon_Click(object sender, EventArgs e)
        {
            string monMoi = Microsoft.VisualBasic.Interaction.InputBox("Nhập tên môn học mới:", "Thêm môn học", "");

            if (!string.IsNullOrWhiteSpace(monMoi))
            {
                clbMonHocDK.Items.Add(monMoi);
                LuuMonHoc(); // lưu lại
            }
        }

        private void toolStripMenu_XoaSV_Click(object sender, EventArgs e)
        {
            string loai = cbLoaiTapTin.SelectedItem.ToString();
            var dsMSSV = lvDSSV.Items.Cast<ListViewItem>()
                   .Where(item => item.Checked)
                   .Select(item => item.SubItems[0].Text)
                   .ToList();

            // Nếu chưa check thì lấy dòng đang chọn
            if (dsMSSV.Count == 0 && lvDSSV.SelectedItems.Count > 0)
            {
                dsMSSV.Add(lvDSSV.SelectedItems[0].SubItems[0].Text);
            }

            if (dsMSSV.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa!", "Thông báo");
                return;
            }

            var result = MessageBox.Show(
                $"Bạn có chắc muốn xóa {dsMSSV.Count} sinh viên?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                qlsv.Xoa(dsMSSV, loai);
                LoadListView();
                MessageBox.Show("Đã xóa thành công!", "Thông báo");
            }
        }
        // Hoi truoc khi thoat
        private void btnThoat_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
               "Bạn có chắc chắn muốn thoát chương trình không?",
               "Xác nhận thoát",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Question
           );
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            string loai = cbLoaiTapTin.SelectedItem.ToString();
            qlsv.DocTuFile(loai); // đọc lại dữ liệu từ file
            LoadListView();
        }

        private void cbLoaiTapTin_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbLoaiTapTin.SelectedItem == null) return;

            string loai = cbLoaiTapTin.SelectedItem.ToString();
            try
            {
                qlsv.DocTuFile(loai);
                LoadListView();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đọc tập tin: " + ex.Message, "Lỗi");
            }
        }
    }
}


