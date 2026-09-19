using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Prog.session_07.exs
{
    public class ChuyenXe
    {
        public string MaSoChuyen { get; set; }
        public string HoTenTaiXe { get; set; }
        public string SoXe { get; set; }
        public double DoanhThu { get; set; }
       /* public ChuyenXe(string maSoChuyen, string hoTenTaiXe, string soXe, double doanhThu)
        {
            MaSoChuyen = maSoChuyen;
            HoTenTaiXe = hoTenTaiXe;
            SoXe = soXe;
            DoanhThu = doanhThu;
        }*/
        public override string ToString()
        {
            return $"MaSoChuyen: {MaSoChuyen}, HoTenTaiXe: {HoTenTaiXe}, SoXe: {SoXe}, DoanhThu: {DoanhThu}";
        }
    }

    public class ChuyenXeNoiThanh: ChuyenXe
    {
        public string SoTuyen { get; set; }
        public int SoKm { get; set; }

    }

    public class ChuyenXeNgoaiThanh : ChuyenXe
    {
        public string NoiDen { get; set; }
        public int SoNgayDiDuoc { get; set; }

    }


    public class Driver
    {
        public static void Main(string[] args)
        {
            ChuyenXeNoiThanh chuyenXeNoiThanh = new ChuyenXeNoiThanh
            {
                MaSoChuyen = "CX001",
                HoTenTaiXe = "Nguyen Van A",
                SoXe = "29A-12345",
                DoanhThu = 1000000,
                SoTuyen = "Tuyen 1",
                SoKm = 50
            };
            ChuyenXeNgoaiThanh chuyenXeNgoaiThanh = new ChuyenXeNgoaiThanh
            {
                MaSoChuyen = "CX002",
                HoTenTaiXe = "Tran Van B",
                SoXe = "29B-67890",
                DoanhThu = 2000000,
                NoiDen = "Da Nang",
                SoNgayDiDuoc = 2
            };
            Console.WriteLine(chuyenXeNoiThanh.ToString());
            Console.WriteLine(chuyenXeNgoaiThanh.DoanhThu);
            Console.WriteLine(chuyenXeNgoaiThanh.ToString());
        }
    }
}
