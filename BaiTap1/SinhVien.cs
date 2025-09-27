using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace BaiTap1
{
    public class SinhVien
    {
        public string MSSV { get; set; }
        public string HoTenLot {  get; set; }
        public string Ten {  get; set; }
        public DateTime NgaySinh { get; set; }
        public string Lop { get; set; }
        public bool GioiTinh { get; set; }
        public string CMND { get; set; }
        public string SDT { get; set; }
        public string DiaChi {  get; set; }
        public List<string> MonHoc { get; set; }
        
        public SinhVien() 
        { 
            MonHoc = new List<string>();
        }
        public SinhVien(string ms, string hotenlot, string ten, DateTime nsinh, string lop, bool gt, string cmnd, string sdt, string diachi, List<string> mh)
        {
            MSSV = ms;
            HoTenLot =  hotenlot;
            Ten = ten;
            NgaySinh = nsinh;
            Lop = lop;
            GioiTinh = gt;
            CMND = cmnd;
            SDT = sdt;
            DiaChi = diachi;
            MonHoc = mh;
        }
    }
}
