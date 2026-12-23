using vererbung;

// Polymorphie: jedes Tier führt seine eigene Fassung der Methoden aus
Tier[] tiere = { new Katze(), new Tiger(), new Löwe(), new Nilpferd(), new Hund(), new Wolf() };

foreach (Tier tier in tiere)
{
    tier.GeräuschMachen();
    tier.Essen();
    tier.Schlafen();
    tier.Bewegen();
    Console.WriteLine();
}
