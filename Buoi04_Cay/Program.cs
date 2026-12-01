using System;
using System.Text;

namespace Buoi04_Cay
{
    class Node
    {
        public int Data;
        public Node Left;
        public Node Right;

        public Node(int data)
        {
            Data = data;
            Left = null;
            Right = null;
        }
    }

    class BinaryTree
    {
        public Node Root;

        public BinaryTree()
        {
            Root = null;
        }

        public int DemSoNut(Node root)
        {
            if (root == null) return 0;
            return 1 + DemSoNut(root.Left) + DemSoNut(root.Right);
        }

        public int TinhTongGiaTri(Node root)
        {
            if (root == null) return 0;
            return root.Data + TinhTongGiaTri(root.Left) + TinhTongGiaTri(root.Right);
        }

        public void HienThiCacNut(Node root)
        {
            if (root == null) return;
            Console.Write(root.Data + " ");
            HienThiCacNut(root.Left);
            HienThiCacNut(root.Right);
        }

        public void HienThiNutChan(Node root)
        {
            if (root == null) return;
            if (root.Data % 2 == 0)
            {
                Console.Write(root.Data + " ");
            }
            HienThiNutChan(root.Left);
            HienThiNutChan(root.Right);
        }

        public int DemNutChan(Node root)
        {
            if (root == null) return 0;
            int dem = (root.Data % 2 == 0) ? 1 : 0;
            return dem + DemNutChan(root.Left) + DemNutChan(root.Right);
        }

        public int DemSoConCuaNut(Node node)
        {
            if (node == null) return 0;
            int soCon = 0;
            if (node.Left != null) soCon++;
            if (node.Right != null) soCon++;
            return soCon;
        }

        public Node TimNut(Node root, int x)
        {
            if (root == null) return null;
            if (root.Data == x) return root;

            Node timTrai = TimNut(root.Left, x);
            if (timTrai != null) return timTrai;

            return TimNut(root.Right, x);
        }

        public void HienThiCayConTrai(Node root)
        {
            if (root == null || root.Left == null)
            {
                Console.Write("Khong co cay con trai");
                return;
            }
            HienThiCacNut(root.Left);
        }

        public void DuyetNLR(Node root)
        {
            if (root == null) return;
            Console.Write(root.Data + " ");
            DuyetNLR(root.Left);
            DuyetNLR(root.Right);
        }

        public void DuyetLNR(Node root)
        {
            if (root == null) return;
            DuyetLNR(root.Left);
            Console.Write(root.Data + " ");
            DuyetLNR(root.Right);
        }

        public void DuyetLRN(Node root)
        {
            if (root == null) return;
            DuyetLRN(root.Left);
            DuyetLRN(root.Right);
            Console.Write(root.Data + " ");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            BinaryTree tree = new BinaryTree();

            tree.Root = new Node(10);
            tree.Root.Left = new Node(5);
            tree.Root.Right = new Node(16);
            tree.Root.Left.Left = new Node(3);
            tree.Root.Left.Right = new Node(8);
            tree.Root.Right.Left = new Node(12);
            tree.Root.Right.Right = new Node(20);

          

            Console.WriteLine("Bai 1 - Tong so nut tren cay: " + tree.DemSoNut(tree.Root));
            Console.WriteLine("Bai 2 - Tong gia tri cac nut: " + tree.TinhTongGiaTri(tree.Root));

            Console.Write("Bai 3 - Gia tri cac nut tren cay: ");
            tree.HienThiCacNut(tree.Root);
            Console.WriteLine();

            Console.Write("Bai 4 - Cac nut co gia tri chan: ");
            tree.HienThiNutChan(tree.Root);
            Console.WriteLine();

            Console.WriteLine("Bai 5 - So luong nut co gia tri chan: " + tree.DemNutChan(tree.Root));

            int giaTriCanTim = 5;
            Node nutTimThay = tree.TimNut(tree.Root, giaTriCanTim);
            Console.WriteLine("Bai 6 - So con cua nut " + giaTriCanTim + ": " + tree.DemSoConCuaNut(nutTimThay));

            Console.Write("Bai 7 - Cac nut tren cay con trai: ");
            tree.HienThiCayConTrai(tree.Root);
            Console.WriteLine();

            Console.WriteLine("Bai 8 - Duyet cay nhi phan:");
            Console.Write("   + Duyet truoc (NLR): ");
            tree.DuyetNLR(tree.Root);
            Console.WriteLine();

            Console.Write("   + Duyet giua  (LNR): ");
            tree.DuyetLNR(tree.Root);
            Console.WriteLine();

            Console.Write("   + Duyet sau   (LRN): ");
            tree.DuyetLRN(tree.Root);
            Console.WriteLine();
        }
    }
}