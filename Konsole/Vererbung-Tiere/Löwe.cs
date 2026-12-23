namespace vererbung
{
    internal class Löwe : Katzenartige
    {
        public override void GeräuschMachen()
        {
            Console.WriteLine("Löwe macht Brüll-Geräusch.");
        }

        public override void Essen()
        {
            Nahrung = "Fleisch.";
            Console.WriteLine("Löwe isst " + Nahrung);
        }
    }    
}
