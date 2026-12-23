namespace Kreisflaeche
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Gebe einen Radius ein: ");
            double radius = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Die Fläche eines Kreises mit dem Radius {0}cm beträgt {1}cm^2", radius, GetCircleArea(radius));
        }

        static double GetCircleArea(double radius)
        {
           
            return Math.PI * radius * radius;
        }
    }
}
