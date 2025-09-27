using System;
using System.Collections.Generic;
using System.Linq;

namespace BaiTap1
{
    public delegate int SoSanh(object obj1, object obj2);

    public class QuanLySinhVien
    {
        public List<SinhVien> ds;
        private DocGhiFile docghiFile;

        public QuanLySinhVien()
        {
            ds = new List<SinhVien>();
            docghiFile = new DocGhiFile(); // KHỞI TẠO Ở ĐÂY
        }

        public SinhVien this[int index]
        {
            get { return ds[index]; }
            set { ds[index] = value; }
        }

        // ================== THÊM ==================
        public void Them(SinhVien sv, string loai)
        {
            ds.Add(sv);
            GhiXuongFile(loai);
        }

        // ================== XÓA ==================
        public void Xoa(List<string> dsMSSV, string loai)
        {
            for (int i = ds.Count - 1; i >= 0; i--)
            {
                if (dsMSSV.Contains(ds[i].MSSV))
                    ds.RemoveAt(i);
            }
            GhiXuongFile(loai);
        }

        // ================== KIỂM TRA TRÙNG MSSV ==================
        public SinhVien KiemTraTrungMSSV(object obj, SoSanh ss)
        {
            foreach (SinhVien sv in ds)
            {
                if (ss(obj, sv) == 0)
                    return sv;
            }
            return null;
        }

        public int SoSanhTheoMSSV(object sv1, object sv2)
        {
            SinhVien sv = sv2 as SinhVien;
            return sv.MSSV.CompareTo(sv1);
        }

        // ================== CẬP NHẬT ==================
        public bool CapNhat(SinhVien svmoi, object obj, SoSanh ss, string loai)
        {
            bool kq = false;
            for (int i = 0; i < ds.Count; i++)
            {
                if (ss(obj, ds[i]) == 0)
                {
                    ds[i] = svmoi;
                    kq = true;
                    break;
                }
            }
            if (kq) GhiXuongFile(loai);
            return kq;
        }

        // ================== TÌM KIẾM ==================
        public List<SinhVien> TimKiemNhieuDieuKien(
            string mssv = "", string hoTenLot = "", string ten = "", string ngaySinh = "",
            string lop = "", string gioiTinh = "", string cmnd = "", string sdt = "", string diaChi = "", string monHoc = "")
        {
            var ketQua = ds.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(mssv))
                ketQua = ketQua.Where(sv => sv.MSSV.Contains(mssv));

            if (!string.IsNullOrWhiteSpace(hoTenLot))
                ketQua = ketQua.Where(sv => sv.HoTenLot.ToLower().Contains(hoTenLot.ToLower()));

            if (!string.IsNullOrWhiteSpace(ten))
                ketQua = ketQua.Where(sv => sv.Ten.ToLower().Contains(ten.ToLower()));

            if (!string.IsNullOrWhiteSpace(ngaySinh))
                ketQua = ketQua.Where(sv => sv.NgaySinh.ToString("dd/MM/yyyy").Contains(ngaySinh)
                                         || sv.NgaySinh.Year.ToString() == ngaySinh);

            if (!string.IsNullOrWhiteSpace(lop))
                ketQua = ketQua.Where(sv => sv.Lop.ToLower().Contains(lop.ToLower()));

            if (!string.IsNullOrWhiteSpace(gioiTinh))
                ketQua = ketQua.Where(sv => (sv.GioiTinh ? "nam" : "nữ") == gioiTinh.ToLower());

            if (!string.IsNullOrWhiteSpace(cmnd))
                ketQua = ketQua.Where(sv => sv.CMND.Contains(cmnd));

            if (!string.IsNullOrWhiteSpace(sdt))
                ketQua = ketQua.Where(sv => sv.SDT.Contains(sdt));

            if (!string.IsNullOrWhiteSpace(diaChi))
                ketQua = ketQua.Where(sv => sv.DiaChi.ToLower().Contains(diaChi.ToLower()));

            if (!string.IsNullOrWhiteSpace(monHoc))
                ketQua = ketQua.Where(sv => sv.MonHoc.Any(mh => mh.ToLower().Contains(monHoc.ToLower())));

            return ketQua.ToList();
        }

        // ================== ĐỌC FILE ==================
        public void DocTuFile(string loai)
        {
            switch (loai.ToLower())
            {
                case "txt":
                    ds = docghiFile.DocTuFileTxt();
                    break;
                case "xml":
                    ds = docghiFile.DocTuFileXml();
                    break;
                case "json":
                    ds = docghiFile.DocTuFileJson();
                    break;
                default:
                    throw new Exception("Định dạng không hỗ trợ!");
            }
        }

        // ================== GHI FILE ==================
        public void GhiXuongFile(string loai)
        {
            switch (loai.ToLower())
            {
                case "txt":
                    docghiFile.GhiXuongFileTxt(ds);
                    break;
                case "xml":
                    docghiFile.GhiXuongFileXml(ds);
                    break;
                case "json":
                    docghiFile.GhiXuongFileJson(ds);
                    break;
                default:
                    throw new Exception("Định dạng không hỗ trợ!");
            }
        }
    }
}
