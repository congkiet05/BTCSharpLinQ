using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bai8
{
    internal class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Score { get; set; }
        public override string ToString()
        {
            return $"ID: {Id,-5} | Ten: {Name,-10} | Diem: {Score}";
        }
    }
}
