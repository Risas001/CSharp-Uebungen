using System;

namespace ArtikelKlasse
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Artikel Pullover = new Artikel();
            Pullover.setPreis(20.99);
            Pullover.setName("Pullover");

            Console.WriteLine("Name des Artikels: " + Pullover.getName() );
            Console.WriteLine("Der Kostet: " + Pullover.getPreis());
            Console.WriteLine("Der Preis mit Rabatt: " + Math.Round(Pullover.getPreis() * 0.90, 2));

            
        }
    }
}

class Artikel
{
    private string name;
    private double preis;

    public double getPreis()
    {
        return preis;
    }
    public void setPreis(double Preis)
    {
        this.preis = Preis;
    }
    public string getName()
    {
        return name;
    }
    public void setName(string Name)
    {
        this.name = Name;
    }

}
