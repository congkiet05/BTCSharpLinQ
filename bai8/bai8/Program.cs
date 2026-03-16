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

            var topStudent = students.MaxBy(s => s.Score);

            if (topStudent != null)
            {
                Console.WriteLine($"Sinh vien xuat sac nhat la: {topStudent.Name}");
                Console.WriteLine($"Voi so diem: {topStudent.Score}");
            }

            Console.ReadKey();
        }
    }
}