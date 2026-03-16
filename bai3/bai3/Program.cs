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

            var sortedNumbers = numbers.OrderBy(n => n).ToList();

            Console.WriteLine("\nDanh sach sau khi sap xep tang dan:");
            Console.WriteLine(string.Join(" -> ", sortedNumbers));

            Console.ReadKey();
        }
    }
}
