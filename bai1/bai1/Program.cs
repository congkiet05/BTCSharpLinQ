using System;
using System.Collections.Generic;
using System.Linq; 

namespace SuDungLINQ
{
    class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };

            List<int> evenNumbers = numbers.Where(n => n % 2 == 0).ToList();

            Console.WriteLine("Cac so chan trong danh sach la:");
            Console.WriteLine(string.Join(", ", evenNumbers));

            Console.ReadKey();
        }
    }
}