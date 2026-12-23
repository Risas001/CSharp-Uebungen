namespace KlasseHund
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dog dog = new Dog("Bello", 3, "pitbull", "male");
            Console.WriteLine(dog.Age);


            dog.Name = "Bello";
            dog.Age = 12;
            dog.Race = "pitbull";
            dog.Gender = "Male";
            dog.Bark();
            dog.Eat();

            Console.WriteLine(dog.Age);
            Console.ReadKey();
        }

        class Dog
        {
            public string Name { get; set; }
            public int Age { get; set; }
            public string Race { get; set; }
            public string Gender { get; set; }

            public Dog(string name, int age, string race, string gender)
            {
                this.Name = name;
                this.Age = age;
                this.Race = race;
                Gender = gender;
            }

            public void Bark()
            {
                Console.WriteLine("{0} bellt!",Name);
            }
            public void Eat()
            {
                Console.WriteLine("{0} frisst!", Name);
            }
        }


    }
}
