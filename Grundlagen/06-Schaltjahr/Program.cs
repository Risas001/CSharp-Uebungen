namespace Schaltjahr
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Gebe ein Jahr ein: ");
            int year = Convert.ToInt32(Console.ReadLine());

            if (leapYear(year))
            {
                Console.WriteLine("{0} ist ein Schaltjahr!", year);
            }
            else
            {
                Console.WriteLine("{0} ist kein Schaltjahr!", year);
            }
            Console.ReadKey();

            static bool leapYear(int year)
            {

                return (year % 4 == 0 && year % 100 != 0 || year % 400 == 0);
            }

        }
    }
}
