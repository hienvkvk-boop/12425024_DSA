using System;
using System.Collections.Generic;
using System.Text;

namespace Buoi06_TimKiem
{
    struct DanhBa
    {
        public string Ten;
        public string SoDienThoai;
    }

    struct SinhVien
    {
        public string MaSV;
        public string TenSV;
        public double DiemTB;
    }

    class NodeSV
    {
        public SinhVien Data;
        public NodeSV Left;
        public NodeSV Right;

        public NodeSV(SinhVien sv)
        {
            Data = sv;
            Left = null;
            Right = null;
        }
    }

    class CayBSTSinhVien
    {
        public NodeSV Root;

        public CayBSTSinhVien()
        {
            Root = null;
        }

        public NodeSV Them(NodeSV root, SinhVien sv)
        {
            if (root == null) return new NodeSV(sv);

            int cmp = string.Compare(sv.MaSV, root.Data.MaSV, StringComparison.OrdinalIgnoreCase);
            if (cmp < 0) root.Left = Them(root.Left, sv);
            else if (cmp > 0) root.Right = Them(root.Right, sv);
            else root.Data = sv;

            return root;
        }

        public NodeSV TimKiem(NodeSV root, string maSV)
        {
            if (root == null) return null;

            int cmp = string.Compare(maSV, root.Data.MaSV, StringComparison.OrdinalIgnoreCase);
            if (cmp == 0) return root;
            if (cmp < 0) return TimKiem(root.Left, maSV);
            return TimKiem(root.Right, maSV);
        }

        private NodeSV TimMin(NodeSV root)
        {
            while (root.Left != null) root = root.Left;
            return root;
        }

        public NodeSV Xoa(NodeSV root, string maSV)
        {
            if (root == null) return null;

            int cmp = string.Compare(maSV, root.Data.MaSV, StringComparison.OrdinalIgnoreCase);
            if (cmp < 0) root.Left = Xoa(root.Left, maSV);
            else if (cmp > 0) root.Right = Xoa(root.Right, maSV);
            else
            {
                if (root.Left == null) return root.Right;
                if (root.Right == null) return root.Left;

                NodeSV minRight = TimMin(root.Right);
                root.Data = minRight.Data;
                root.Right = Xoa(root.Right, minRight.Data.MaSV);
            }
            return root;
        }

        public void DuyetTangDan(NodeSV root)
        {
            if (root == null) return;
            DuyetTangDan(root.Left);
            Console.WriteLine("{0,-10} | {1,-22} | DTB: {2:F2}", root.Data.MaSV, root.Data.TenSV, root.Data.DiemTB);
            DuyetTangDan(root.Right);
        }
    }

    class Program
    {
        static void HienThiDanhBa(List<DanhBa> ds)
        {
            if (ds.Count == 0)
            {
                Console.WriteLine("Danh ba rong.");
                return;
            }
            for (int i = 0; i < ds.Count; i++)
            {
                Console.WriteLine((i + 1) + ". " + ds[i].Ten + " - " + ds[i].SoDienThoai);
            }
        }

        static int TimTuanTuDanhBa(List<DanhBa> ds, string tuKhoa)
        {
            for (int i = 0; i < ds.Count; i++)
            {
                if (ds[i].Ten.Equals(tuKhoa, StringComparison.CurrentCultureIgnoreCase) ||
                    ds[i].SoDienThoai == tuKhoa)
                {
                    return i;
                }
            }
            return -1;
        }

        static void SapXepDanhBaTheoTen(List<DanhBa> ds)
        {
            for (int i = 0; i < ds.Count - 1; i++)
            {
                for (int j = i + 1; j < ds.Count; j++)
                {
                    if (string.Compare(ds[i].Ten, ds[j].Ten, StringComparison.CurrentCultureIgnoreCase) > 0)
                    {
                        DanhBa temp = ds[i];
                        ds[i] = ds[j];
                        ds[j] = temp;
                    }
                }
            }
        }

        static int TimNhiPhanDanhBa(List<DanhBa> dsDaSapXep, string tenCanTim)
        {
            int left = 0;
            int right = dsDaSapXep.Count - 1;
            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                int cmp = string.Compare(dsDaSapXep[mid].Ten, tenCanTim, StringComparison.CurrentCultureIgnoreCase);
                if (cmp == 0) return mid;
                if (cmp < 0) left = mid + 1;
                else right = mid - 1;
            }
            return -1;
        }

        static void Bai1()
        {
            Console.WriteLine("=== BAI 1 ===");
            List<DanhBa> danhBa = new List<DanhBa>();

            Console.Write("Nhap so luong nguoi dung: ");
            int n = int.Parse(Console.ReadLine());
            for (int i = 0; i < n; i++)
            {
                DanhBa db;
                Console.Write("Ten nguoi dung " + (i + 1) + ": ");
                db.Ten = Console.ReadLine();
                Console.Write("So dien thoai: ");
                db.SoDienThoai = Console.ReadLine();
                danhBa.Add(db);
            }

            Console.WriteLine("\nDanh sach danh ba:");
            HienThiDanhBa(danhBa);

            Console.Write("\nNhap ten hoac SDT can tim (Tim tuan tu): ");
            string kw = Console.ReadLine();
            int vtTuanTu = TimTuanTuDanhBa(danhBa, kw);
            if (vtTuanTu != -1)
                Console.WriteLine("Tim thay: " + danhBa[vtTuanTu].Ten + " - " + danhBa[vtTuanTu].SoDienThoai);
            else
                Console.WriteLine("Khong tim thay.");

            Console.WriteLine("\n--- Them nguoi dung moi ---");
            DanhBa moi;
            Console.Write("Ten moi: ");
            moi.Ten = Console.ReadLine();
            Console.Write("SDT moi: ");
            moi.SoDienThoai = Console.ReadLine();
            danhBa.Add(moi);

            Console.Write("Nhap ten nguoi dung can xoa (bo trong neu bo qua): ");
            string tenXoa = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(tenXoa))
            {
                int vtXoa = TimTuanTuDanhBa(danhBa, tenXoa);
                if (vtXoa != -1)
                {
                    danhBa.RemoveAt(vtXoa);
                    Console.WriteLine("Da xoa: " + tenXoa);
                }
                else
                {
                    Console.WriteLine("Khong tim thay de xoa.");
                }
            }

            SapXepDanhBaTheoTen(danhBa);
            Console.WriteLine("\nDanh ba sau khi sap xep theo ten:");
            HienThiDanhBa(danhBa);

            Console.Write("\nNhap ten can tim (Tim nhi phan): ");
            string tenTimNP = Console.ReadLine();
            int vtNP = TimNhiPhanDanhBa(danhBa, tenTimNP);
            if (vtNP != -1)
                Console.WriteLine("Tim thay (Binary Search): " + danhBa[vtNP].Ten + " - " + danhBa[vtNP].SoDienThoai);
            else
                Console.WriteLine("Khong tim thay (Binary Search).");
        }

        static void Bai2()
        {
            Console.WriteLine("\n=== BAI 2 ===");
            CayBSTSinhVien cay = new CayBSTSinhVien();

            Console.Write("Nhap so luong sinh vien: ");
            int n = int.Parse(Console.ReadLine());
            for (int i = 0; i < n; i++)
            {
                SinhVien sv;
                Console.WriteLine("--- Sinh vien thu " + (i + 1) + " ---");
                Console.Write("Ma SV: ");
                sv.MaSV = Console.ReadLine();
                Console.Write("Ten SV: ");
                sv.TenSV = Console.ReadLine();
                Console.Write("Diem TB: ");
                sv.DiemTB = double.Parse(Console.ReadLine());
                cay.Root = cay.Them(cay.Root, sv);
            }

            Console.WriteLine("\nDanh sach sinh vien theo MaSV tang dan:");
            cay.DuyetTangDan(cay.Root);

            Console.Write("\nNhap MaSV can tim: ");
            string maTim = Console.ReadLine();
            NodeSV kqTim = cay.TimKiem(cay.Root, maTim);
            if (kqTim != null)
                Console.WriteLine("Tim thay: " + kqTim.Data.MaSV + " | " + kqTim.Data.TenSV + " | DTB: " + kqTim.Data.DiemTB.ToString("F2"));
            else
                Console.WriteLine("Khong tim thay sinh vien co ma " + maTim);

            Console.Write("\nNhap MaSV can xoa: ");
            string maXoa = Console.ReadLine();
            cay.Root = cay.Xoa(cay.Root, maXoa);

            Console.WriteLine("\nDanh sach sinh vien sau khi xoa:");
            cay.DuyetTangDan(cay.Root);
        }

        static void Bai6()
        {
            Console.WriteLine("\n=== BAI 6 ===");
            Console.Write("Nhap so luong sinh vien: ");
            int n = int.Parse(Console.ReadLine());
            SinhVien[] dsSV = new SinhVien[n];
            CayBSTSinhVien caySV = new CayBSTSinhVien();

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("--- Sinh vien thu " + (i + 1) + " ---");
                Console.Write("Ma SV: ");
                dsSV[i].MaSV = Console.ReadLine();
                Console.Write("Ten SV: ");
                dsSV[i].TenSV = Console.ReadLine();
                Console.Write("Diem TB: ");
                dsSV[i].DiemTB = double.Parse(Console.ReadLine());
                caySV.Root = caySV.Them(caySV.Root, dsSV[i]);
            }

            Console.WriteLine("\nDanh sach sinh vien co DiemTB > 7:");
            bool coSV = false;
            for (int i = 0; i < n; i++)
            {
                if (dsSV[i].DiemTB > 7.0)
                {
                    Console.WriteLine("{0,-10} | {1,-22} | DTB: {2:F2}", dsSV[i].MaSV, dsSV[i].TenSV, dsSV[i].DiemTB);
                    coSV = true;
                }
            }
            if (!coSV) Console.WriteLine("Khong co sinh vien nao co DiemTB > 7.");

            Console.Write("\nNhap MaSV can tim nhanh trong cay BST: ");
            string maCanTim = Console.ReadLine();
            NodeSV timThay = caySV.TimKiem(caySV.Root, maCanTim);
            if (timThay != null)
                Console.WriteLine("Tim thay: " + timThay.Data.MaSV + " | " + timThay.Data.TenSV + " | DTB: " + timThay.Data.DiemTB.ToString("F2"));
            else
                Console.WriteLine("Khong tim thay sinh vien co ma " + maCanTim);
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Bai1();
            Bai2();
            Bai6();
        }
    }
}
