namespace MethodenBegruessung
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            string firstName = GetTextInput("Gebe deinen Vornamen ein: ");

            string lastName = GetTextInput("Gebe deinen Nachnamen ein: ");


            Console.WriteLine("Hallo {0} {1}.", firstName, lastName);


            Console.ReadKey();
        }

        static string GetTextInput(string message)
        {
            Console.Write(message);
            return Console.ReadLine();
        }
    }
}
