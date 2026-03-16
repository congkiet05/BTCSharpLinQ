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

            var sinhVienGioi = students.Where(s => s.Score >= 8).ToList();

            Console.WriteLine("--- Danh sach sinh vien gioi (Score >= 8) ---");
            if (sinhVienGioi.Count > 0)
            {
                foreach (var sv in sinhVienGioi)
                {
                    Console.WriteLine($"ID: {sv.Id} | Ten: {sv.Name} | Diem: {sv.Score}");
                }
            }
            else
            {
                Console.WriteLine("Khong co sinh vien nao dat yeu cau.");
            }

            Console.ReadKey();
        }
    }
}