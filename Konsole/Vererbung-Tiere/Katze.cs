namespace vererbung
{
    internal class Katze: Katzenartige
    {
        public override void GeräuschMachen()
        {
            Console.WriteLine("Katze macht Miau-Geräusch.");
        }

        public override void Essen()
        {
            Nahrung = "Fleisch oder Fisch.";
            Console.WriteLine("Katze isst " + Nahrung);
        }
    }
}
