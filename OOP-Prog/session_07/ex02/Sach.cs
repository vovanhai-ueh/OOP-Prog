using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Prog.session_07.ex02
{
   

    public abstract class Sach
    {
        //: Mã sách, ngày nhập, đơn giá, số lượng, nhà xuất bản,

        public string MaSach { get; set; }
        public DateTime NgayNhap { get; set; }
        public double DonGia { get; set; }
        public int Soluong { get; set; }
        public String NhaXuatBan { get; set; }

        public Sach(string maSach, DateTime ngayNhap, double donGia, int soluong, string nhaXuatBan)
        {
            MaSach = maSach;
            NgayNhap = ngayNhap;
            DonGia = donGia;
            Soluong = soluong;
            NhaXuatBan = nhaXuatBan;
        }

        public abstract decimal TinhTien();

        public override int GetHashCode()
        {
            return MaSach.ToLower().GetHashCode();
        }
        override public bool Equals(object obj)
        {
            if (obj is Sach sach)
            {
                return this.MaSach.Equals(sach.MaSach, StringComparison.OrdinalIgnoreCase);
            }
            return false;
        }
        override public string ToString()
        {
            return $"MaSach: {MaSach}, NgayNhap: {NgayNhap.ToShortDateString()}, DonGia: {DonGia}, Soluong: {Soluong}, NhaXuatBan: {NhaXuatBan}";
        }
    }
}
