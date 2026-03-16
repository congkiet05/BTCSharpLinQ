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

            var groupedStudents = students.GroupBy(s => {
                if (s.Score >= 8) return "Giỏi";
                if (s.Score >= 6) return "Khá";
                return "Trung bình";
            });

            foreach (var group in groupedStudents)
            {
                Console.WriteLine($"\n--- Nhóm: {group.Key} ({group.Count()} sinh viên) ---");
                foreach (var sv in group)
                {
                    Console.WriteLine($"- {sv.Name}: {sv.Score}");
                }
            }

            Console.ReadKey();
        }
    }
}