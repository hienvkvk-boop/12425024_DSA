using System;
using System.Text;

namespace Buoi05_SapXep
{
    struct SinhVienBai1
    {
        public string MaSV;
        public string HoTen;
        public double Diem1;
        public double Diem2;
        public double Diem3;

        public double DiemTB
        {
            get { return (Diem1 + Diem2 + Diem3) / 3.0; }
        }
    }

    struct SinhVienBai2
    {
        public string MaSV;
        public string HoTen;
        public double Diem1;
        public double Diem2;
        public double Diem3;

        public double DiemTB
        {
            get { return (Diem1 + Diem2 + Diem3) / 3.0; }
        }
    }

    struct SinhVienQL
    {
        public string MaSV;
        public string Ten;
        public string NgaySinh;
        public string QueQuan;
        public string Lop;
        public double DiemTB;
    }

    class Program
    {
        static void SapXepDiemTBGiamDan(SinhVienBai1[] ds, int n)
        {
            for (int i = 0; i < n - 1; i++)
            {
                int maxIdx = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (ds[j].DiemTB > ds[maxIdx].DiemTB)
                    {
                        maxIdx = j;
                    }
                }
                if (maxIdx != i)
                {
                    SinhVienBai1 temp = ds[i];
                    ds[i] = ds[maxIdx];
                    ds[maxIdx] = temp;
                }
            }
        }

        static void Bai1()
        {
            Console.WriteLine("=== BAI 1 ===");
            Console.Write("Nhap so luong sinh vien: ");
            int n = int.Parse(Console.ReadLine());
            SinhVienBai1[] ds = new SinhVienBai1[n];

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("--- Sinh vien thu " + (i + 1) + " ---");
                Console.Write("Ma SV: ");
                ds[i].MaSV = Console.ReadLine();
                Console.Write("Ho ten: ");
                ds[i].HoTen = Console.ReadLine();
                Console.Write("Diem mon 1: ");
                ds[i].Diem1 = double.Parse(Console.ReadLine());
                Console.Write("Diem mon 2: ");
                ds[i].Diem2 = double.Parse(Console.ReadLine());
                Console.Write("Diem mon 3: ");
                ds[i].Diem3 = double.Parse(Console.ReadLine());
            }

            SapXepDiemTBGiamDan(ds, n);

            Console.WriteLine("\nDanh sach sau khi sap xep diem TB giam dan:");
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("{0,-10} | {1,-22} | DTB: {2:F2}", ds[i].MaSV, ds[i].HoTen, ds[i].DiemTB);
            }
        }

        static void SapXepTheoHoTenSV(SinhVienBai2[] ds, int n)
        {
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    if (ds[i].HoTen.CompareTo(ds[j].HoTen) > 0)
                    {
                        SinhVienBai2 temp = ds[i];
                        ds[i] = ds[j];
                        ds[j] = temp;
                    }
                }
            }
        }

        static void Bai2()
        {
            Console.WriteLine("\n=== BAI 2 ===");
            Console.Write("Nhap so luong sinh vien: ");
            int n = int.Parse(Console.ReadLine());
            SinhVienBai2[] ds = new SinhVienBai2[n];

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("--- Sinh vien thu " + (i + 1) + " ---");
                Console.Write("Ma SV: ");
                ds[i].MaSV = Console.ReadLine();
                Console.Write("Ho ten: ");
                ds[i].HoTen = Console.ReadLine();
                Console.Write("Diem mon 1: ");
                ds[i].Diem1 = double.Parse(Console.ReadLine());
                Console.Write("Diem mon 2: ");
                ds[i].Diem2 = double.Parse(Console.ReadLine());
                Console.Write("Diem mon 3: ");
                ds[i].Diem3 = double.Parse(Console.ReadLine());
            }

            SapXepTheoHoTenSV(ds, n);

            Console.WriteLine("\nDanh sach sinh vien sau khi sap xep theo ho ten:");
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("{0,-10} | {1,-22} | DTB: {2:F2}", ds[i].MaSV, ds[i].HoTen, ds[i].DiemTB);
            }
        }

        static void BubbleSortTangDan(int[] arr)
        {
            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - 1 - i; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                    }
                }
            }
        }

        static void Bai3()
        {
            Console.WriteLine("\n=== BAI 3 ===");
            Console.Write("Nhap so phan tu n: ");
            int n = int.Parse(Console.ReadLine());
            int[] arr = new int[n];

            for (int i = 0; i < n; i++)
            {
                Console.Write("arr[" + i + "] = ");
                arr[i] = int.Parse(Console.ReadLine());
            }

            BubbleSortTangDan(arr);

            Console.Write("Mang sau khi sap xep tang dan: ");
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i] + (i < arr.Length - 1 ? " " : ""));
            }
            Console.WriteLine();
        }

        static void HoanDoiSV(ref SinhVienQL a, ref SinhVienQL b)
        {
            SinhVienQL temp = a;
            a = b;
            b = temp;
        }

        static void HienThiDanhSachSV(SinhVienQL[] ds, int n)
        {
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("{0,-10} | {1,-12} | {2,-12} | {3,-14} | {4,-10} | DTB: {5:F2}",
                    ds[i].MaSV, ds[i].Ten, ds[i].NgaySinh, ds[i].QueQuan, ds[i].Lop, ds[i].DiemTB);
            }
        }

        static void SapXepTheoTenSV(SinhVienQL[] ds, int n)
        {
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    if (ds[i].Ten.CompareTo(ds[j].Ten) > 0)
                    {
                        HoanDoiSV(ref ds[i], ref ds[j]);
                    }
                }
            }
        }

        static void SapXepTheoMaSVTangDan(SinhVienQL[] ds, int n)
        {
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    if (ds[i].MaSV.CompareTo(ds[j].MaSV) > 0)
                    {
                        HoanDoiSV(ref ds[i], ref ds[j]);
                    }
                }
            }
        }

        static void SapXepTheoDiemTBGiamDanQL(SinhVienQL[] ds, int n)
        {
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    if (ds[i].DiemTB < ds[j].DiemTB)
                    {
                        HoanDoiSV(ref ds[i], ref ds[j]);
                    }
                }
            }
        }

        static void Bai4()
        {
            Console.WriteLine("\n=== BAI 4 ===");
            Console.Write("Nhap so luong sinh vien: ");
            int n = int.Parse(Console.ReadLine());
            SinhVienQL[] ds = new SinhVienQL[n];

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("--- Nhap sinh vien thu " + (i + 1) + " ---");
                Console.Write("Ma sinh vien: ");
                ds[i].MaSV = Console.ReadLine();
                Console.Write("Ten: ");
                ds[i].Ten = Console.ReadLine();
                Console.Write("Ngay sinh: ");
                ds[i].NgaySinh = Console.ReadLine();
                Console.Write("Que quan: ");
                ds[i].QueQuan = Console.ReadLine();
                Console.Write("Lop: ");
                ds[i].Lop = Console.ReadLine();
                Console.Write("DiemTB: ");
                ds[i].DiemTB = double.Parse(Console.ReadLine());
            }

            Console.WriteLine("\n--- Danh sach ban dau ---");
            HienThiDanhSachSV(ds, n);

            SapXepTheoTenSV(ds, n);
            Console.WriteLine("\n--- Sap xep theo Ten (alphabet) ---");
            HienThiDanhSachSV(ds, n);

            SapXepTheoMaSVTangDan(ds, n);
            Console.WriteLine("\n--- Sap xep theo MaSV (tang dan) ---");
            HienThiDanhSachSV(ds, n);

            SapXepTheoDiemTBGiamDanQL(ds, n);
            Console.WriteLine("\n--- Sap xep theo DiemTB (giam dan) ---");
            HienThiDanhSachSV(ds, n);
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Bai1();
            Bai2();
            Bai3();
            Bai4();
        }
    }
}