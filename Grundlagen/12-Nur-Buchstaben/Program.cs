namespace NurBuchstaben
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Gebe einen Text ein: ");
            string text = Console.ReadLine();

            Console.Write("Ausgabe: ");

            foreach (char Text in text)
            {
                if (char.IsLetter(Text))
                {
                    Console.Write(Text);
                }
            }
            Console.ReadKey();


            
        }
    }
}
