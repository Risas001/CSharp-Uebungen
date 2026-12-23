namespace Rechenoperatoren
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Gebe Zahl1 ein: ");
            double numberOne = Convert.ToDouble(Console.ReadLine());

            Console.Write("Gebe Zahl2 ein: ");
            double numberTwo = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine();

            Console.WriteLine("{0} + {1} = {2}", numberOne, numberTwo, numberOne + numberTwo);
            Console.WriteLine("{0} - {1} = {2}", numberOne, numberTwo, numberOne - numberTwo);
            Console.WriteLine("{0} * {1} = {2}", numberOne, numberTwo, numberOne * numberTwo);
            Console.WriteLine("{0} / {1} = {2}", numberOne, numberTwo, numberOne / numberTwo);
            Console.WriteLine("{0} % {1} = {2}", numberOne, numberTwo, numberOne % numberTwo);

            Console.ReadKey();
        }
    }
}
