using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Prog.session_07.ex02
{
    public enum TinhTrangSach
    {
        Sach_Moi,
        Sach_Cu,
    }
    public class SachGK:Sach
    {
        public TinhTrangSach TinhTrang { get; set; }

        public SachGK(string maSach, DateTime ngayNhap, double donGia, int soluong,
            string nhaXuatBan,TinhTrangSach tinhTrang) 
            : base(maSach, ngayNhap, donGia, 
                soluong, nhaXuatBan)
        {
            this.TinhTrang = tinhTrang;
        }

        public override decimal TinhTien()
        {
            decimal tt = 0;
            if (TinhTrang == TinhTrangSach.Sach_Moi)
                tt = (decimal)(Soluong * DonGia);
            else
                tt= (decimal)(Soluong * DonGia*0.5);
            return tt;
        }
    }
}
