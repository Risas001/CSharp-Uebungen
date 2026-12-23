namespace vererbung
{
    internal class Tiger : Katzenartige
    {
        public override void GeräuschMachen()
        {
            Console.WriteLine("Tiger macht Brüll-Geräusch.");
        }

        public override void Essen()
        {
            Nahrung = "Fleisch.";
            Console.WriteLine("Tiger isst " + Nahrung);
        }
    }
}
