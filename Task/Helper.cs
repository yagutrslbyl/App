using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task;

namespace Task
{
    public static class Helper
    {
        public static bool isValidName(this string Name)
        {
            if (!char.IsUpper(Name[0]))
            {
                return false;
            }
            if (Name.Contains(' '))
            {
                return false;
            }
            if (Name.Length < 3)
            {
                return false;
            }
            if (string.IsNullOrEmpty(Name))
            {
                return false;
            }

            return true;
        }


        public static bool isValidClassroomName(this string ClassroomName)
        {
            if (string.IsNullOrWhiteSpace(ClassroomName))
            {
                return false;
            }
            if (ClassroomName.Length != 5)
            {
                return false;
            }
            if (!char.IsUpper(ClassroomName[0]) || !char.IsUpper(ClassroomName[1]))
            {
                return false;
            }
            for(int i=2; i<5; i++)
            {
                if (!char.IsDigit(ClassroomName[i]))
                {
                    return false;
                }
            }
            return true;
        }
    }
}