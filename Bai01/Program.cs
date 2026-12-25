using System;

namespace BaiTap1
{
    class Program
    {
        static void Main(string[] args)
        {
            double r = NhapBanKinh();
            double chuVi = TinhChuVi(r);
            double dienTich = TinhDienTich(r);

            // In ket qua (lam tron 2 chu so thap phan)
            Console.WriteLine($"chu vi hình tròn là: {chuVi}; diện tích hình tròn là: {dienTich}");

        }

        public static double NhapBanKinh()
        {
            Console.Write(" nhập bán kính r: ");
            double r;
            do
            {
                // luôn thực hiện 1 lệnh nhắc lại
                r = double.Parse(Console.ReadLine());

                if (r <= 0 ) Console.WriteLine("nhập bán kính lớn hơn 0 nha ");

            } while (r <= 0 ); // kiểm tra liên tục


            return r; // trả về r
        }

        public static double TinhChuVi(double r)
        {
            // chu vi là : C = 2 * pi * r
            // ko bt xài thư viện math
            double pi = 3.14;

            return 2 * pi * r;
        }

        public static double TinhDienTich(double r)
        {
            // TODO
            // diện tích là pi * r^2

            double pi = 3.14;
            return pi * r * r;
        }
    }
}
