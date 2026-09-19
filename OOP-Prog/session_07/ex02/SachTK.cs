using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Prog.session_07.ex02
{
    public class SachTK:Sach
    {
        public double Thue { get; set; }

        public SachTK(string maSach, DateTime ngayNhap, double donGia, int soluong,
            string nhaXuatBan, double thue)
            : base(maSach, ngayNhap, donGia,
                soluong, nhaXuatBan)
        {
            this.Thue = thue;
        }

        public override decimal TinhTien()
        {
            return (decimal)(Soluong * DonGia * Thue);
        }
    }
}
