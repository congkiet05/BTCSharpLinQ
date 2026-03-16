namespace bai8
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            List<Student> students = new List<Student>() 
            { 
                new Student { Id = 1, Name = "An", Score = 8 }, 
                new Student { Id = 2, Name = "Binh", Score = 6 }, 
                new Student { Id = 3, Name = "Chi", Score = 9 }, 
                new Student { Id = 4, Name = "Dung", Score = 7 } 
            };

            var top3 = students.OrderByDescending(s => s.Score)
                               .Take(3)
                               .ToList();

            Console.WriteLine("--- Top 3 sinh vien co diem cao nhat ---");
            top3.ForEach(sv => Console.WriteLine($"{sv.Name} - {sv.Score} diem"));

            Console.ReadKey();
        }
    }
}