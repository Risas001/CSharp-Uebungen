namespace vererbung
{
    internal class Hundeartige: Tier
    {
        public override void Essen()
        {
            Nahrung = "Fleisch.";
            Console.WriteLine("Hundeartiges Tier isst " + Nahrung);
        }
        public override void Schlafen()
        {
            Console.WriteLine("Hundeartiges Tier schläft mit einem Auge offen.");
        }
    }
}
