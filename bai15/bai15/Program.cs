using System;
using System.Collections.Generic;
using System.Linq; 

namespace LoaiBoTrungLap
{
    class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 1, 2, 2, 3, 4, 4, 5 };

            int totalNumbers = numbers.Sum();

            Console.WriteLine($"Tong cac so la: {totalNumbers}"); 
            Console.ReadKey();
        }
    }
}