namespace vererbung
{
    internal class Nilpferd:Tier
    {
        public override void GeräuschMachen()
        {
            Console.WriteLine("Nilpferd macht Grunz-Geräusch.");
        }

        public override void Essen()
        {
            Nahrung = "Heu.";
            Console.WriteLine("Nilpferd isst " + Nahrung);
        }
    }
}
