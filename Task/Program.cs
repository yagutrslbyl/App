using Microsoft.VisualBasic.FileIO;
using System.Transactions;
using Task;

class Program
{
    static void Main()
    {

        List<Classroom> classrooms = DataStorage.LoadData();
        List<Student> students = new List<Student>();
        while (true)
        {
            Console.WriteLine("-----Menyu-----");
            Console.WriteLine("1. Classroom yarat");
            Console.WriteLine("2. Student yarat");
            Console.WriteLine("3. Bunun telebeleri ekrana cixart");
            Console.WriteLine("4. Secilmis sinifdeki telebeleri ekrana cixart");
            Console.WriteLine("5. Telebe sil");
            Console.WriteLine("Secim edin");
            char input;
            string choice = Console.ReadLine();
            if (choice.Length == 1 && "12345".Contains(choice))
            {
                input = choice[0];
                break; 
            }
            else
            {
                Console.WriteLine("Duzgun secim edin! (1-5 arasi)");
            }


            switch (input)
            {
                case '1':
                EnterClassroomName:
                    Console.WriteLine("Enter Classroom Name:");
                    string name = Console.ReadLine();
                    if (name.isValidClassroomName() == false)
                    {
                        Console.WriteLine("Classroom name is invalid! (2 capital letters + 3 digits)");
                        goto EnterClassroomName;
                    }
                    try
                    {
                        Console.WriteLine("Enter Classroom Type (Backend / Frontend):");
                        string classroomType = Console.ReadLine();

                        if (classroomType != "Backend" && classroomType != "Frontend")
                        {
                            throw new ClassroomNotFoundException("Bu tipdə sinif yoxdur!");
                        }
                        ClassroomType classroomType1 = Enum.Parse<ClassroomType>(classroomType);
                        Classroom newClassroom = new(name, classroomType1);
                        classrooms.Add(newClassroom);
                        Console.WriteLine("Classroom yaradildi");
                        DataStorage.SavaData(classrooms);
                    }
                    catch (ClassroomNotFoundException ex)
                    {
                        Console.WriteLine("Classroom tipi tapilmadi");
                    }

                    break;
                case '2':

                    Console.WriteLine("Enter Student Name:");
                Entername:
                    string StudentName = Console.ReadLine();
                    if (!StudentName.isValidName())
                    {
                        Console.WriteLine("Enter correct type of name please.");
                        goto Entername;
                    }
                EnterSurname:
                    Console.WriteLine("Enter Student Surname:");
                    string Surname = Console.ReadLine();

                    if (!Surname.isValidName())
                    {
                        Console.WriteLine("Enter correct type of surname please.");
                        goto EnterSurname;
                    }

                    Console.WriteLine("Aşağıdakı siniflərdən birini seçin:");
                    foreach (var cls in classrooms)
                        Console.WriteLine($"- {cls.Name} ({cls.Type})");
                    string selectedClassroom = Console.ReadLine();
                    var selectedClass = classrooms.FirstOrDefault(c => c.Name == selectedClassroom);

                    if (selectedClass == null)
                        throw new ClassroomNotFoundException("Classroom not found");
                    else
                    {
                        Student newStudent = new(StudentName, Surname);
                        selectedClass.AddStudent(newStudent);
                        DataStorage.SaveData(classrooms);
                        Console.WriteLine("Sagird yaradildi");
                        DataStorage.SavaData(classrooms);
                        break;

                    }



                case '3':
                    if (classrooms.Count == 0)
                    {
                        Console.WriteLine("Heç bir sinif yoxdur!");
                    }
                    else
                    {
                        foreach (var cls in classrooms)
                        {
                            Console.WriteLine($"Classroom: {cls.Name}, Type: {cls.Type}");
                            foreach (var stud in cls.students)
                            {
                                Console.WriteLine($" - {stud.Name} {stud.Surname}");
                            }
                        }
                    }
                    break;
                case '4':

                    Console.WriteLine("Movcud siniflerden birini secin: ");
                    foreach (var cls in classrooms)
                    {
                        Console.WriteLine(cls.Name);
                    }
                    string select = Console.ReadLine();
                    var selected = classrooms.FirstOrDefault(c => c.Name == select);
                    if (selected == null)
                    {
                        throw new ClassroomNotFoundException("Class not found");
                    }
                    else
                    {
                        foreach (var stud in selected.students)
                        {
                            Console.WriteLine(stud.Name);
                        }
                    }
                    break;
                case '5':

                    Console.WriteLine("Silinecek telebenin sinifini daxil edin:");
                    string willDelete = Console.ReadLine();
                    var willDeleted = classrooms.FirstOrDefault(c => c.Name == willDelete);
                    if (willDeleted == null)
                    {
                        throw new ClassroomNotFoundException("Classroom not found");

                    }
                    else
                    {
                        Console.WriteLine("Silinecek telebenin Id-sini daxil edin:");
                        int id = int.Parse(Console.ReadLine());
                        willDeleted.Delete(id);
                        DataStorage.SavaData(classrooms);
                    }
                    break;
                default:
                    Console.WriteLine("Duzgun secim edin!");
                    break;
            }


        }
    }
}
