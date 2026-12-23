namespace VererbungSchule
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person[] peopleInClassroom =
            {
                 new Teacher("John", "Smith", 32),
                 new Student("Sabrina", "Müller", 18),
                 new Student("Anna", "Matt", 17),
                 new Student("Peter", "Fredl", 18),
                 new Student("Matthias", "Maier", 18)
            };


            foreach (Person person in peopleInClassroom)
            {
                if (person is Teacher teacher)
                {
                    teacher.PrintInformation();
                    teacher.Teach();
                    Console.WriteLine();
                }
                else if (person is Student student) 
                {
                    student.PrintInformation();
                    student.ListenToTeacher();
                    Console.WriteLine();
                }
            }
            Console.ReadKey();


        }
    }
}
