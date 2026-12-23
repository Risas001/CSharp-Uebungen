using System;

class Program
{
    // Prüfung nach dem Luhn-Algorithmus
    static void Main(string[] args)
    {
        Console.Write("Bitte geben Sie Ihre Kreditkartennummer ein (nur Zahlen erlaubt): ");
        string cardNumber = Console.ReadLine();

        // Überprüfen, ob nur Zahlen eingegeben wurden
        if (string.IsNullOrEmpty(cardNumber) || !IsNumeric(cardNumber))
        {
            Console.WriteLine("Die Eingabe ist ungültig! Es dürfen nur Zahlen eingegeben werden.");
            Console.ReadLine();
            return;
        }

        int sum = 0;
        bool alternate = false;

        // Schritt 1: Die Kreditkartennummer von hinten nach vorne durchlaufen
        for (int i = cardNumber.Length - 1; i >= 0; i--)
        {
            int num = int.Parse(cardNumber[i].ToString());

            // Schritt 2: Jede zweite Ziffer verdoppeln
            if (alternate)
            {
                num *= 2;
                if (num > 9)
                {
                    num -= 9;
                }
            }

            sum += num;
            alternate = !alternate;
        }

        // Schritt 3: Wenn die Summe durch 10 teilbar ist, ist die Kreditkartennummer gültig
        bool isValid = (sum % 10 == 0);
        Console.WriteLine("Die Kreditkartennummer " + cardNumber + " ist " + (isValid ? "gültig" : "ungültig"));
        Console.ReadLine();
    }

    // Überprüfen, ob nur Zahlen eingegeben wurden
    static bool IsNumeric(string input)
    {
        foreach (char c in input)
        {
            if (c < '0' || c > '9')
            {
                return false;
            }
        }
        return true;
    }
}
