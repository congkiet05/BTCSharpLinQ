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

            int soLuong = students.Count(s => s.Score >= 7);

            Console.WriteLine($"So sinh vien co diem tu 7 tro len la: {soLuong}");

            Console.ReadKey();
        }
    }
}