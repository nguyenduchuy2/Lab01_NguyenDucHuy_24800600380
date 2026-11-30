using System;
using System.Collections.Generic;
using System.Text;

namespace Bai2
{
    public class Student
    {
        public string MaSo { get; set; }
        public string HoTen { get; set; }
        public string Khoa { get; set; }
        public double? DiemTB { get; set; }
        public string? SoDienThoai { get; set; }

        public Student(string maSo, string hoTen, string khoa, double? diemtb, string soDienThoai)
        {
            MaSo = maSo;
            HoTen = hoTen;
            Khoa = khoa;
            DiemTB = diemtb;
            SoDienThoai = soDienThoai;
        }

        public override string ToString()
        {
            return $"{MaSo} - {HoTen} - {Khoa} - DiemTB: {DiemTB:0.0}";
        }     
    }
}