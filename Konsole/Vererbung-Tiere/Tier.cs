namespace vererbung
{
    internal class Tier
    {
        public string Bild { get; set; }
        public string Nahrung { get; set; }
        public int Hunger { get; set; }
        public int Grenzen { get; set; }
        public string Ort { get; set; }

        public virtual void GeräuschMachen() 
        {
            Console.WriteLine("Das Tier macht ein Geräusch.");
        }
        public virtual void Essen() 
        {
            Console.WriteLine("Das Tier isst.");
        }
        public virtual void Schlafen() 
        {
            Console.WriteLine("Das Tier schläft.");
        }
        public virtual void Bewegen() 
        {
            Console.WriteLine("Das Tier bewegt sich.");
        }  
    }
}
