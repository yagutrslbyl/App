using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task
{
    internal class StudentNotFoundException : Exception
    {
        public StudentNotFoundException(string message): base(message)
        {
            
        }
    }
}
