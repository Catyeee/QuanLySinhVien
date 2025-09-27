using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;
using Newtonsoft.Json;

namespace BaiTap1
{
    public class DocGhiFile
    {
        private string txtFile = "sinhvien.txt";
        private string xmlFile = "sinhvien.xml";
        private string jsonFile = "sinhvien.json";

        // ================= TXT =================
        public List<SinhVien> DocTuFileTxt()
        {
            var ds = new List<SinhVien>();
            if (!File.Exists(txtFile)) return ds;

            foreach (var line in File.ReadAllLines(txtFile, Encoding.UTF8))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] s = line.Split('|');
                if (s.Length >= 9)
                {
                    SinhVien sv = new SinhVien
                    {
                        MSSV = s[0],
                        HoTenLot = s[1],
                        Ten = s[2],
                        NgaySinh = DateTime.Parse(s[3]),
                        Lop = s[4],
                        GioiTinh = s[5] == "1",
                        CMND = s[6],
                        SDT = s[7],
                        DiaChi = s[8],
                        MonHoc = s.Length > 9 ? s[9].Split(';').ToList() : new List<string>()
                    };
                    ds.Add(sv);
                }
            }
            return ds;
        }

        public void GhiXuongFileTxt(List<SinhVien> ds)
        {
            using (StreamWriter sw = new StreamWriter(txtFile, false, Encoding.UTF8))
            {
                foreach (SinhVien sv in ds)
                {
                    string gioiTinh = sv.GioiTinh ? "1" : "0";
                    string monHoc = string.Join(";", sv.MonHoc);

                    string line = string.Join("|", new string[]
                    {
                        sv.MSSV,
                        sv.HoTenLot,
                        sv.Ten,
                        sv.NgaySinh.ToString("dd/MM/yyyy"),
                        sv.Lop,
                        gioiTinh,
                        sv.CMND,
                        sv.SDT,
                        sv.DiaChi,
                        monHoc
                    });

                    sw.WriteLine(line);
                }
            }
        }

        // ================= XML =================
        public List<SinhVien> DocTuFileXml()
        {
            if (!File.Exists(xmlFile)) return new List<SinhVien>();

            XmlSerializer serializer = new XmlSerializer(typeof(List<SinhVien>));
            using (FileStream fs = new FileStream(xmlFile, FileMode.Open))
            {
                return (List<SinhVien>)serializer.Deserialize(fs);
            }
        }

        public void GhiXuongFileXml(List<SinhVien> ds)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<SinhVien>));
            using (FileStream fs = new FileStream(xmlFile, FileMode.Create))
            {
                serializer.Serialize(fs, ds);
            }
        }

        // ================= JSON =================
        public List<SinhVien> DocTuFileJson()
        {
            if (!File.Exists(jsonFile)) return new List<SinhVien>();
            string json = File.ReadAllText(jsonFile, Encoding.UTF8);
            return JsonConvert.DeserializeObject<List<SinhVien>>(json);
        }

        public void GhiXuongFileJson(List<SinhVien> ds)
        {
            string json = JsonConvert.SerializeObject(ds, Formatting.Indented);
            File.WriteAllText(jsonFile, json, Encoding.UTF8);
        }
    }
}
