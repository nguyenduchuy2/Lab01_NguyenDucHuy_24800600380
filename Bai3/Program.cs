
using Bai3;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Bai3
{
    internal class Program
    {
        // Bước 2: Danh sách chung List<Person>
        static List<Person> danhSach = new List<Person>();

        // Thuộc tính hỗ trợ lấy nhanh danh sách SV và GV từ danhSach chung
        static IEnumerable<Student> danhSachSV => danhSach.OfType<Student>();
        static IEnumerable<Teacher> danhSachGV => danhSach.OfType<Teacher>();

        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n===== QUAN LY SINH VIEN VA GIANG VIEN =====");
                Console.WriteLine("1. Them sinh vien");
                Console.WriteLine("2. Them giao vien");
                Console.WriteLine("3. Xuat danh sach sinh vien");
                Console.WriteLine("4. Xuat danh sach giao vien");
                Console.WriteLine("5. So luong tung danh sach (tong so sinh vien, tong so giao vien)");
                Console.WriteLine("6. Xuat danh sach sinh vien thuoc khoa \"CNTT\"");
                Console.WriteLine("7. Xuat danh sach giao vien co chuyen mon chua \"Lap trinh\"");
                Console.WriteLine("8. Xuat sinh vien co diem trung binh cao nhat va thuoc khoa \"CNTT\"");
                Console.WriteLine("9. Thong ke so luong theo tung xep loai hoc luc");
                Console.WriteLine("0. Thoat");
                Console.Write("Chon chuc nang: ");

                string chon = Console.ReadLine();

                switch (chon)
                {
                    case "1":ThemSinhVien();break;
                    case "2":ThemGiaoVien();break;
                    case "3":XuatDanhSachSV();break;
                    case "4":XuatDanhSachGV();break;
                    case "5":ThongKeSoLuong();break;
                    case "6":XuatSinhVienCNTT();break;
                    case "7":XuatGiaoVienLapTrinh();break;
                    case "8":XuatSinhVienDiemCaoNhatCNTT();break;
                    case "9":ThongKeXepLoai();break;
                    case "0":return;
                    default:Console.WriteLine("Chuc nang khong hop le!");break;
                }
            }
        }

        // Bước 3.1: Thêm sinh viên (nhập 5 thông tin, kiểm tra trùng MaSo, DiemTB 0-10, SDT nullable)
        static void ThemSinhVien()
        {
            Console.WriteLine("\n--- THEM SINH VIEN ---");

            string maSo;
            while (true)
            {
                Console.Write("Ma so: ");
                maSo = Console.ReadLine();
                if (danhSachSV.Any(x => x.MaSo.Equals(maSo, StringComparison.OrdinalIgnoreCase)))
                {
                    Console.WriteLine("Ma so sinh vien da ton tai! Vui long nhap ma khac.");
                }
                else
                {
                    break;
                }
            }

            Console.Write("Ho ten: ");
            string hoTen = Console.ReadLine();

            Console.Write("Khoa: ");
            string khoa = Console.ReadLine();

            double diemTB = NhapSoThuc("Diem trung binh (0-10): ", 0, 10);

            Console.Write("So dien thoai (co the bo trong): ");
            string sdtInput = Console.ReadLine();
            string? soDienThoai = string.IsNullOrWhiteSpace(sdtInput) ? null : sdtInput;

            danhSach.Add(new Student(maSo, hoTen, khoa, diemTB, soDienThoai));
            Console.WriteLine("=> Them sinh vien thanh cong!");
        }

        // Bước 3.2: Thêm giáo viên (nhập 4 thông tin, kiểm tra trùng MaSo trong danhSachGV)
        static void ThemGiaoVien()
        {
            Console.WriteLine("\n--- THEM GIAO VIEN ---");

            string maSo;
            while (true)
            {
                Console.Write("Ma so: ");
                maSo = Console.ReadLine();
                if (danhSachGV.Any(x => x.MaSo.Equals(maSo, StringComparison.OrdinalIgnoreCase)))
                {
                    Console.WriteLine("Ma so giao vien da ton tai! Vui long nhap ma khac.");
                }
                else
                {
                    break;
                }
            }

            Console.Write("Ho ten: ");
            string hoTen = Console.ReadLine();

            Console.Write("Khoa: ");
            string khoa = Console.ReadLine();

            Console.Write("Chuyen mon: ");
            string chuyenMon = Console.ReadLine();

            danhSach.Add(new Teacher(maSo, hoTen, khoa, chuyenMon));
            Console.WriteLine("=> Them giao vien thanh cong!");
        }

        // Bước 3.3: Xuất danh sách SV và GV dùng foreach in qua ToString()
        static void XuatDanhSachSV()
        {
            Console.WriteLine("\n--- DANH SACH SINH VIEN ---");
            if (!danhSachSV.Any())
            {
                Console.WriteLine("(Khong co du lieu)");
                return;
            }
            foreach (var sv in danhSachSV)
            {
                Console.WriteLine(sv);
            }
        }

        static void XuatDanhSachGV()
        {
            Console.WriteLine("\n--- DANH SACH GIAO VIEN ---");
            if (!danhSachGV.Any())
            {
                Console.WriteLine("(Khong co du lieu)");
                return;
            }
            foreach (var gv in danhSachGV)
            {
                Console.WriteLine(gv);
            }
        }

        // Bước 3.4: Chức năng 5 — Dùng danhSachSV.Count() và danhSachGV.Count()
        static void ThongKeSoLuong()
        {
            Console.WriteLine("\n--- SO LUONG TUNG DANH SACH ---");
            Console.WriteLine($"Tong so sinh vien: {danhSachSV.Count()}");
            Console.WriteLine($"Tong so giao vien: {danhSachGV.Count()}");
        }

        // Chức năng 6: SV thuộc khoa CNTT — Where(x => x.Khoa == "CNTT")
        static void XuatSinhVienCNTT()
        {
            Console.WriteLine("\n--- DANH SACH SINH VIEN KHOA CNTT ---");
            var ketQua = danhSachSV.Where(x => x.Khoa == "CNTT");

            if (!ketQua.Any())
            {
                Console.WriteLine("(Khong co du lieu)");
                return;
            }
            foreach (var sv in ketQua)
            {
                Console.WriteLine(sv);
            }
        }

        // Chức năng 7: GV có chuyên môn chứa "Lap trinh" — Where(x => x.ChuyenMon.Contains(...))
        static void XuatGiaoVienLapTrinh()
        {
            Console.WriteLine("\n--- DANH SACH GIAO VIEN CHUYEN MON LAP TRINH ---");
            var ketQua = danhSachGV.Where(x => x.ChuyenMon.Contains("Lap trinh", StringComparison.OrdinalIgnoreCase));

            if (!ketQua.Any())
            {
                Console.WriteLine("(Khong co du lieu)");
                return;
            }
            foreach (var gv in ketQua)
            {
                Console.WriteLine(gv);
            }
        }

        // Chức năng 8: SV điểm TB cao nhất, khoa CNTT — Where lọc khoa rồi OrderByDescending(x => x.DiemTB).First()
        static void XuatSinhVienDiemCaoNhatCNTT()
        {
            Console.WriteLine("\n--- SINH VIEN DIEM TB CAO NHAT KHOA CNTT ---");
            var dsCNTT = danhSachSV.Where(x => x.Khoa == "CNTT");

            if (!dsCNTT.Any())
            {
                Console.WriteLine("(Khong co sinh vien khoa CNTT)");
                return;
            }

            var svCaoNhat = dsCNTT.OrderByDescending(x => x.DiemTB).First();
            Console.WriteLine(svCaoNhat);
        }

        // Hàm phụ XepLoai(double diemTB) theo đúng mốc ranh giới 8.0, 6.5, 5.0 gợi ý ở bước test
        static string XepLoai(double diemTB)
        {
            if (diemTB >= 9.0) return "Xuat sac";
            if (diemTB >= 8.0) return "Gioi";
            if (diemTB >= 6.5) return "Kha";
            if (diemTB >= 5.0) return "Trung binh";
            return "Yeu";
        }

        // Chức năng 9: Thống kê theo xếp loại — GroupBy(x => XepLoai(x.DiemTB)) rồi Count() từng nhóm
        static void ThongKeXepLoai()
        {
            Console.WriteLine("\n--- THONG KE THEO XEP LOAI HOC LUC ---");
            if (!danhSachSV.Any())
            {
                Console.WriteLine("(Khong co du lieu)");
                return;
            }

            var thongKe = danhSachSV
                .GroupBy(x => XepLoai(x.DiemTB))
                .Select(g => new
                {
                    Loai = g.Key,
                    SoLuong = g.Count()
                });

            foreach (var nhom in thongKe)
            {
                Console.WriteLine("Xep loai: {0,-12} | So luong: {1,3}", nhom.Loai, nhom.SoLuong);
            }
        }

        static double NhapSoThuc(string thongBao, double min, double max)
        {
            double gtri;
            while (true)
            {
                Console.Write(thongBao);
                if (double.TryParse(Console.ReadLine(), out gtri) && gtri >= min && gtri <= max)
                {
                    return gtri;
                }
                Console.WriteLine($"Vui long nhap so thuc trong khoang {min} - {max}!");
            }
        }
    }
}