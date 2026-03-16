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

            bool coSinhVienRot = students.Any(s => s.Score < 5);

            Console.WriteLine(coSinhVienRot
                ? "Co sinh vien rot mon!"
                : "Khong co sinh vien rot mon!");

            if (coSinhVienRot)
            {
                var dsRot = students.Where(s => s.Score < 5).ToList();
                Console.WriteLine("Danh sach sinh vien rot:");
                dsRot.ForEach(sv => Console.WriteLine($"- {sv.Name} ({sv.Score} diem)"));
            }

            Console.ReadKey();
        }
    }
}