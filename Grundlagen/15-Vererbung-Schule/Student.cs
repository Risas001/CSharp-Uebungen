using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VererbungSchule
{
    class Student(string firstname, string lastname, int age) : Person(firstname, lastname, age)
    {
        public void ListenToTeacher()
        {
            Console.WriteLine("Der/Die Schüler/in {0} {1} hört dem Lehrer zu!", FirstName, LastName);
        }
    }
}
