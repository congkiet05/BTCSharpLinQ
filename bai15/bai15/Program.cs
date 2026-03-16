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

            List<int> uniqueNumbers = numbers.Distinct().ToList();
            
            Console.WriteLine("Danh sach goc: " + string.Join(" ", numbers));
            Console.WriteLine("Danh sach sau khi loai trung: " + string.Join(" ", uniqueNumbers));

            Console.ReadKey();
        }
    }
}