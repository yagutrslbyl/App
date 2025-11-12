using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task
{
    public class Classroom
    {
        public static int IdCount = 0;
        public int Id { get; }

        public string Name { get; set; }

        public List<Student> students = new List<Student>();

        public ClassroomType Type;

        public Classroom(string name, ClassroomType type)
        {
            IdCount++;
            Id = IdCount;
            Name = name;
            Type = type;
        }

        public Classroom()
        {
            students = new List<Student>();
        }

        public void AddStudent(Student student)
        {
            int Limit;
            if (Type == ClassroomType.Backend)
            {
                Limit = 20;
            }
            else if (Type==ClassroomType.Frontend) Limit = 15;
            else
            {
                throw new ClassroomNotFoundException("Classroom not found");
            }

            if (students.Count > Limit)
            {
                Console.WriteLine("Limiti kecdiniz!");
            }
            else
            {
                foreach (var stud in students)
                {
                    if (stud == student)
                    {
                        Console.WriteLine("Bu student artiq var");

                    }
                    else students.Add(student);

                }
            }
        }

        public void FindId(int id)
        {
            foreach(var stud in students)
            {
                if (id == stud.Id)
                {
                    Console.WriteLine($"Student Name: {stud.Name}");
                }
            }
        }
        public void Delete(int id)
        {
            bool isExist = false;
            foreach(var stud in students)
            {
                if(id== stud.Id)
                {
                    students.Remove(stud);
                    isExist = true;
                }
                
            }
            if (!isExist)
            {
                throw new StudentNotFoundException("Student not found");
            }
        }



    }
}

