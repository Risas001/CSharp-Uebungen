namespace Flaechenrechner
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Dreieck: "+AreaCalculator.Dreieck(5, 12));
            Console.WriteLine("Rechteck: "+ AreaCalculator.Rechteck(10, 4));
            Console.WriteLine("Quadrat: "+ AreaCalculator.Quadrat(4));
            Console.WriteLine("Kreis: "+ AreaCalculator.Kreis(10));

            Console.ReadKey();
        }
    }

    static class AreaCalculator
    {
        public static double Rechteck(double höhe, double breite)
        {
            return höhe * breite;
        }
        public static double Quadrat(double Seitenlänge)
        {
            return Seitenlänge * Seitenlänge;
        }
        public static double Kreis(double Radius)
        { 
            return Radius * Radius * Math.PI; 
        }
        public static double Dreieck(double GrundseitenLänge,double Höhe)
        {
            return (GrundseitenLänge * Höhe) / 2;
        }

        
    }
}
