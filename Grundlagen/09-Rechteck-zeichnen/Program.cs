namespace Rechteckzeichnen
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DrawRectangle(10, 5);
            Console.ReadKey();
        }

        static void DrawRectangle(int Zeile, int Spalte)
        {
            for (int i = 0; i < Spalte; i++)
            {
                for (int j = 0; j < Zeile; j++)
                {
                    
                    Console.Write("#");
                    
                }
                Console.WriteLine();
                
            }
        }
    }
}
