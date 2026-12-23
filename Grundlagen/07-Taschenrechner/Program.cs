using System;

namespace Taschenrechner
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Write("Gebe Zahl Eins ein: ");
                double NumberOne = Convert.ToDouble(Console.ReadLine());
                Console.Write("Gebe Zahl Zwei ein: ");
                double NumberTwo = Convert.ToDouble(Console.ReadLine());
                Console.Write("Gebe den Rechenoperator ein: ");
                char Operator = Convert.ToChar(Console.ReadLine());

                switch(Operator)
                {
                    case '+':
                        Console.WriteLine("{0} {1} {2} = {3}", NumberOne, Operator, NumberTwo, Math.Round(NumberOne + NumberTwo, 2));
                        break;
                    case '-':
                        Console.WriteLine("{0} {1} {2} = {3}", NumberOne, Operator, NumberTwo, Math.Round(NumberOne - NumberTwo, 2));
                        break;
                    case '*':
                        Console.WriteLine("{0} {1} {2} = {3}", NumberOne, Operator, NumberTwo, Math.Round(NumberOne * NumberTwo, 2));
                        break;
                    case '/':
                        Console.WriteLine("{0} {1} {2} = {3}", NumberOne, Operator, NumberTwo, Math.Round(NumberOne / NumberTwo, 2));
                        break;
                    default:
                        Console.WriteLine("Ungültiger Operator");
                        break;
                }

                Console.ReadKey();
                Console.Clear();
                        
            }
        }
    }
}
