using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Prog.session_07.ex02
{
    public class LibraryUEH
    {
        public static void Main(string[] args)
        {
            /*
             string maSach, DateTime ngayNhap, double donGia, int soluong,
            string nhaXuatBan,TinhTrangSach tinhTrang*/
            List<Sach> books = new List<Sach>();
            books.Add(new SachGK("GK1001", DateTime.Now, 200000d,10, "NXB UEX", TinhTrangSach.Sach_Moi));
            books.Add(new SachGK("GK1002", DateTime.Now, 213000d,15, "NXB TT", TinhTrangSach.Sach_Moi));
            books.Add(new SachGK("GK1003", DateTime.Now, 190000d,5, "NXB TN", TinhTrangSach.Sach_Cu));
            
            books.Add(new SachTK("TK1001", DateTime.Now, 130000d,7, "NXB DHYD",0.1));
            books.Add(new SachTK("TK1002", DateTime.Now, 170000d,9, "NXB DHYD",0.15));
            books.Add(new SachTK("TK1003", DateTime.Now, 250000d,3, "NXB DHYD",0.2));

            decimal tienSGK = 0, tienSTK = 0;
            foreach (var book in books)
            {
                Console.Write(book);
                Console.WriteLine($", Thanh tien: {book.TinhTien()}");
                if (book is SachGK)
                    tienSGK += book.TinhTien();
                else
                    tienSTK += book.TinhTien();
            }

            Console.WriteLine("\nNXB? ");string nxb = Console.ReadLine();
            foreach (var book in books)
            {
                if (book.NhaXuatBan.ToLower() == nxb.ToLower())
                {
                    Console.WriteLine(book);
                }
            }



            }
    }
}
