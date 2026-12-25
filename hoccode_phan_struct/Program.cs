using System;

namespace QuanLySinhVien;

struct SinhVien
{
    public string Ten;
    public double Toan;
    public double Ly;
    public double Hoa;

    // TODO 1: Viết constructor nhận 4 tham số để gán cho 4 field trên
    public SinhVien(string ten, double toan, double ly, double hoa)
    {
        Ten=ten;
        Toan=toan;
        Ly=ly;
        Hoa=hoa;


    }
    public double TongDiem() => Toan + Ly + Hoa;
}

internal class Program
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        // TODO 2: Nhập số lượng sinh viên n từ bàn phím
        Console.Write("Nhập số lượng sinh viên n: ");
        int n = int.Parse(Console.ReadLine());




        
        // TODO 3: Khai báo mảng SinhVien[] ds = new SinhVien[n];

        SinhVien[] ds = new SinhVien[n];
        for(int i = 0 ; i <= n - 1 ; i++)
        {
            Console.WriteLine($"\n--- Sinh viên thứ {i + 1} ---");
            Console.Write("Tên SV: ");
            string ten = Console.ReadLine();
            Console.Write("Điểm Toán: ");
            double toan = double.Parse(Console.ReadLine());
            Console.Write("Điểm Lý: ");
            double ly = double.Parse(Console.ReadLine());
            Console.Write("Điểm Hóa: ");
            double hoa = double.Parse(Console.ReadLine());
            ds[i] = new SinhVien(ten,toan,ly,hoa);

        }

        // TODO 4: Dùng vòng lặp for (i = 0 -> n - 1) để nhập từng sinh viên
        //         và gán vào ds[i]

        
        Console.WriteLine("\nTên SV\tToán\tLý\tHóa");
        foreach(SinhVien sv in ds)
        {
            Console.WriteLine($"{sv.Ten}\t{sv.Toan}\t{sv.Ly}\t{sv.Hoa}");
        }

        SinhVien maxTong = ds[0];
        SinhVien maxHoa = ds[0];
        SinhVien maxToan = ds[0];
        SinhVien maxLy = ds[0];


        for( int i = 1; i < ds.Length; i++)
        {
            if( ds[i].TongDiem() > maxTong.TongDiem())
            {
                maxTong = ds[i];
                
            }
            if (ds[i].Toan > maxToan.Toan) maxToan = ds[i];
            if (ds[i].Ly > maxLy.Ly) maxLy = ds[i];
            if (ds[i].Hoa > maxHoa.Hoa) maxHoa = ds[i];
        }
        Console.WriteLine($"Top 1 tổng điểm: {maxTong.Ten} - {maxTong.TongDiem()}");
        Console.WriteLine($"Cao nhất Toán: {maxToan.Ten} - {maxToan.Toan}");
        Console.WriteLine($"Cao nhất Lý: {maxLy.Ten} - {maxLy.Ly}");
        Console.WriteLine($"Cao nhất Hóa: {maxHoa.Ten} - {maxHoa.Hoa}");
        

        // TODO 5: Dùng vòng lặp for hoặc foreach để in mỗi sinh viên 1 hàng,
        //         các thông tin cách nhau bằng dấu \t
    }

}