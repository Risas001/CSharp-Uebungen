namespace VariablenundEingabe
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            //Aufgabe 1
            byte age = 18;
            long Vermögen = 185000000000;
            bool Verheiratet = true;
            string name = "Max";
            char anfang = name[0];
            decimal müsli = 4.98m;

            //Aufgabe 2
            Console.Write("Gib dein Vornamen ein: ");
            string vorname = Console.ReadLine();

            Console.Write("Gib dein Nachnamen ein: ");
            string nachname = Console.ReadLine();

            Console.Write("Gib dein Alter ein: ");
            byte alter = Convert.ToByte(Console.ReadLine());

            Console.WriteLine(vorname);
            Console.WriteLine(nachname);
            Console.WriteLine(alter);
            Console.WriteLine();
            
            //Bonus
            Console.WriteLine("Hallo " + vorname +" " + nachname + ", willkommen zurück!");
            Console.WriteLine("Hallo {0} {1}, willkommen zurück!", vorname, nachname);

            Console.ReadKey();



        }
    }
}
