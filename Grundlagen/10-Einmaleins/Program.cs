namespace Einmaleins
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MultiplicationList();
            Console.ReadKey();
        }

        static void MultiplicationList()
        {
            for (int i = 1; i <= 10; i++)
            {
                for (int j = 1; j <= 10; j++)
                {
                  
                   Console.Write("{0} * {1} = {2}\t", j, i, i * j);
                    
                }

                Console.WriteLine();
                

            }
        }
    }
}
