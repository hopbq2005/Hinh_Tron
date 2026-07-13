using System;

public class HinhTron
{
    public double bankinh;

    public double getChuVi()
    {
        return 2 * Math.PI * bankinh;
    }

    public double getDienTich()
    {
        return Math.PI * Math.Pow(bankinh, 2);
    }

    public void Xuat()
    {
        Console.WriteLine("Ban kinh: " + bankinh);
        Console.WriteLine("Chu vi: " + getChuVi());
        Console.WriteLine("Dien tich: " + getDienTich());
    }
}

class Program
{
    static void Main(string[] args)
    {
        HinhTron ht = new HinhTron();

        Console.Write("Nhap ban kinh: ");
        ht.bankinh = double.Parse(Console.ReadLine());

        ht.Xuat();
    }
}