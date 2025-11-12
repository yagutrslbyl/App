using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task
{
    public class Student
    {
        public static int IdCount=0;
        public int Id { get; set; }

        public string Name { get; set; }

        public string Surname { get; set; }
        public Student(string name, string surname)
        {
            IdCount++;
            Id = IdCount;
            Name = name;
            Surname = surname;
        }

    }
}
