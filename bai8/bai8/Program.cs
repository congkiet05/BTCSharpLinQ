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

            double diemTrungBinh = students.Any() ? students.Average(s => s.Score) : 0;

            Console.WriteLine($"Diem trung binh cua ca lop la: {diemTrungBinh:F2}");

            Console.ReadKey();
        }
    }
}