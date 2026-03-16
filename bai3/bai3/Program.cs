using System;
using System.Collections.Generic;
using System.Linq; 

namespace SapXepLINQ
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Nhap cac so nguyen (cach nhau boi dau cach): ");
            string input = Console.ReadLine();

            List<int> numbers = input.Split(' ')
                                     .Select(int.Parse)
                                     .ToList();

            // Sử dụng LINQ .Count() với điều kiện số chẵn (n % 2 == 0)
            bool hasLonHon10 = numbers.Any(n => n > 10);

            Console.WriteLine(hasLonHon10 ? "co phan tu lon hon 10":"khong co phan tu lon hon 10");

            Console.ReadKey();
        }
    }
}
