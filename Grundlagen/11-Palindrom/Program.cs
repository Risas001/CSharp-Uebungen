namespace Palindrom
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Gebe einen Text ein: ");
            string text = Console.ReadLine().ToLower().Replace(" ", "");


            string reversed = "";
            for (int i = text.Length - 1; i >= 0; i--)
            {

                reversed += text[i];
            }

            if (text == reversed)
            {
                Console.WriteLine("{0} ist ein Palindrom", text);
            }
            else
            {
                Console.WriteLine("{0} ist kein Palindrom", text);
            }

            Console.ReadKey();
        }
    }
}
