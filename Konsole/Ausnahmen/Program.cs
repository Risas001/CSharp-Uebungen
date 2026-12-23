using System;

namespace Ausnahmen
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.Write("Geben sie ihre Erste Zahl ein: ");
                int Eingabe_eins = Convert.ToInt32(Console.ReadLine());
                Console.Write("Geben sie ihre Zweite Zahl ein: ");
                int Eingabe_zwei = Convert.ToInt32(Console.ReadLine());
                int Ergebnis = Eingabe_eins / Eingabe_zwei;

                Console.WriteLine("{0} : {1} = {2}", Eingabe_eins, Eingabe_zwei, Ergebnis);
            }

            catch (DivideByZeroException)
            {
                Console.WriteLine("Es darf nicht durch null geteilt werden.");
            }

            catch (Exception)
            {
                Console.WriteLine("Es ist ein Fehler Aufgetreten!");
            }

            finally
            {
                Console.WriteLine("Programm beendet.");
            }
        }
    }
}
