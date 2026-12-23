namespace ZweidimensionalesArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[,] names = new string[2, 4];
            names[0, 0] = "Sabine";
            names[1, 0] = "Müller";

            names[0, 1] = "Sandra";
            names[1, 1] = "Maier";

            names[0, 2] = "Klaus";
            names[1, 2] = "Schmidt";

            names[0, 3] = "Max";
            names[1, 3] = "Mustermann";


            string[,] name = new string[,]
                {
                    {
                        "Sabine",
                        "Sandra",
                        "Klaus",
                        "Max"
                    },
                    {
                        "Müller",
                        "Maier",
                        "Schmidt",
                        "Mustermann"

                    }
                };

            Console.WriteLine("{0} {1},{2} {3},{4} {5},{6} {7}", names[0, 0], names[1, 0], names[0, 1], names[1, 1], names[0, 2], names[1, 2], names[0, 3], names[1, 3]);
            Console.WriteLine("{0} {1},{2} {3},{4} {5},{6} {7}", name[0, 0], name[1, 0], name[0, 1], name[1, 1], name[0, 2], name[1, 2], name[0, 3], name[1, 3]);
            Console.ReadKey();





        }
    }
}
