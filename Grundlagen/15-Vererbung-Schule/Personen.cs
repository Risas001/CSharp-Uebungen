using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VererbungSchule
{
     class Person
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }

        public Person(string firstname, string lastname, int age) 
        {
            FirstName = firstname;
            LastName = lastname;
            Age = age;        
        }

        public void PrintInformation()
        {
            Console.WriteLine("Name: {0} {1}", FirstName, LastName);
            Console.WriteLine("Alter: {0}", Age);
        }
    }
}
