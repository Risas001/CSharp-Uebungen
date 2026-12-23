using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VererbungSchule
{
     class Teacher(string firstname, string lastname, int age) : Person(firstname, lastname, age)
    {
        public void Teach()
        {
            Console.WriteLine("Herr/Frau {0} unterrichtet die Klasse!", LastName);
        }

    }
}
