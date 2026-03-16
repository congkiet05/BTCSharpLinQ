using System;
using System.Collections.Generic;
using System.Linq; 

namespace LoaiBoTrungLap
{
    class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 1, 2, 2, 3, 4, 4, 4, 5 };

            var mostFrequentGroup = numbers.GroupBy(n => n)
                                           .OrderByDescending(g => g.Count())
                                           .FirstOrDefault();

            if (mostFrequentGroup != null)
            {
                Console.WriteLine($"Gia tri xuat hien nhieu nhat: {mostFrequentGroup.Key}");
                Console.WriteLine($"So lan xuat hien: {mostFrequentGroup.Count()}");
            }
            Console.ReadKey();
        }
    }
}