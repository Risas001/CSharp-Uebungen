using System;

namespace BMIRechner
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Bitte gebe dein Körpergewicht ein [KG]: ");
            double weight = Convert.ToDouble(Console.ReadLine());

            Console.Write("Bitte gebe deine Körpergröße ein [M]: ");
            double height = Convert.ToDouble(Console.ReadLine());

            double result = weight / (height * height);

            if (result >= 0 && result < 18.5)
            {
                Console.WriteLine("{0} -> Untergewicht", Math.Round(result, 1));
            }
            else if (result >= 18.5 && result < 25)
            {
                Console.WriteLine("{0} -> Normalgewicht", Math.Round(result, 1));
            }
            else if (result >= 25 && result < 30)
            {
                Console.WriteLine("{0} -> Übergewicht", Math.Round(result, 1));
            }
            else if (result >= 30 && result < 35)
            {
                Console.WriteLine("{0} -> Adipositas Grad 1", Math.Round(result, 1));
            }
            else if (result >= 35 && result < 40)
            {
                Console.WriteLine("{0} -> Adipositas Grad 2", Math.Round(result, 1));
            }
            else 
            {
                Console.WriteLine("{0} -> Adipositas Grad 3", Math.Round(result, 1));
            }

            Console.ReadKey();
        }
    }
}
