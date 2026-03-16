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

            Console.WriteLine("Danh sach goc: " + string.Join(", ", numbers));

            List<int> squares = numbers.Select(n => n * n).ToList();

            Console.WriteLine("Danh sach binh phuong: " + string.Join(", ", squares));

            Console.ReadKey();
        }
    }
}
