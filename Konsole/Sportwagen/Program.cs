using System;

namespace Auto
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SportAuto meinAuto = new SportAuto(200) { Türen = 2 };
            var isValidGeschwindigkeit = false;
            var isValidErhöhung = false;
            while (!isValidGeschwindigkeit)
            {
                Console.Write("Bitte geben Sie die aktuelle Geschwindigkeit ein: ");
                var aktuelleGeschwindigkeit = Console.ReadLine();
                if (int.TryParse(aktuelleGeschwindigkeit, out int geschwindigkeit) && geschwindigkeit >= 0)
                {
                    meinAuto.SetGeschwindigkeit(geschwindigkeit);
                    isValidGeschwindigkeit = true;
                }
                else
                {
                    Console.WriteLine("Ungültiger Wert, bitte geben Sie eine positive Zahl ein");
                }
            }
            while (!isValidErhöhung)
            {
                Console.Write("Bitte geben Sie den Wert zur Erhöhung der Geschwindigkeit ein: ");
                var erhöhung = Console.ReadLine();
                if (int.TryParse(erhöhung, out int erhöhungWert) && erhöhungWert >= 0)
                {
                    meinAuto.GeschwindigkeitErhöhen(erhöhungWert);
                    isValidErhöhung = true;
                }
                else
                {
                    Console.WriteLine("Ungültiger Wert, bitte geben Sie eine positive Zahl ein");
                }
            }
            meinAuto.Anzeige();
            Console.ReadLine();
        }
    }
    class Auto
    {
        public int Türen { get; set; }

        private int Geschwindigkeit;
        public int GetGeschwindigkeit()
        {
            return Geschwindigkeit;
        }
        public void SetGeschwindigkeit(int Geschwindigkeit)
        {
            this.Geschwindigkeit = Geschwindigkeit;
        }
        public virtual void GeschwindigkeitErhöhen(int Erhöhen)
        {
            Geschwindigkeit += Erhöhen;
        }
        public void Anzeige()
        {
            Console.WriteLine("Aktuelle Geschwindigkeit: {0} km/h", Geschwindigkeit);
            Console.WriteLine("Anzahl der Türen: {0}", Türen);
        }
    }

    class SportAuto : Auto
    {
        private int maxGeschwindigkeit;
        public int MaxGeschwindigkeit
        {
            get { return maxGeschwindigkeit; }
            set { maxGeschwindigkeit = value; }
        }

        public SportAuto(int maxGeschwindigkeit)
        {
            this.maxGeschwindigkeit = maxGeschwindigkeit;
        }

        public override void GeschwindigkeitErhöhen(int erhöhung)
        {
            base.GeschwindigkeitErhöhen(erhöhung);
            // Nie schneller als die Höchstgeschwindigkeit
            SetGeschwindigkeit(Math.Min(GetGeschwindigkeit(), maxGeschwindigkeit));
        }
    }
}
