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

            Student firstGoodStudent = students.FirstOrDefault(s => s.Score > 7);

            if (firstGoodStudent != null)
            {
                Console.WriteLine($"Sinh vien dau tien co diem > 7 la: {firstGoodStudent.Name}");
                Console.WriteLine($"Diem: {firstGoodStudent.Score}");
            }
            else
            {
                Console.WriteLine("Khong tim thay sinh vien nao co diem > 7.");
            }

            Console.ReadKey();
        }
    }
}