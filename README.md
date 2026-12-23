# C#-Übungen

Kleine Programme, mit denen ich C# gelernt habe: aus dem Informatik-Unterricht (2022 und 2023) und aus einem C#-Kurs im Selbststudium (2025). 2026 habe ich sie zusammengestellt, auf .NET 10 gebracht und gefundene Fehler behoben.

## Fenster-Programme (Windows Forms)

| Projekt | Beschreibung |
|---|---|
| [Getränkeautomat](Fenster/Getraenkeautomat) | Mengen wählen, Summe berechnen, zurücksetzen |
| [Zinsrechner](Fenster/Zinsrechner) | Kapital mit Zinseszins für jedes Jahr |
| [Versandkosten-Rechner](Fenster/Versandkosten-Rechner) | Klausuraufgabe: Versandpauschale unter 100 Euro, 2 % Rabatt ab 200 Euro |

![Getränkeautomat](Bilder/getraenkeautomat.png) ![Versandkosten-Rechner](Bilder/versandkosten-rechner.png)

![Zinsrechner](Bilder/zinsrechner.png)

## Konsolen-Programme

| Projekt | Thema |
|---|---|
| [Kreditkarten-Prüfer](Konsole/Kreditkarten-Pruefer) | Luhn-Algorithmus |
| [Vererbung Tiere](Konsole/Vererbung-Tiere) | Vererbung über mehrere Stufen, `virtual`, `override`, Polymorphie |
| [Sportwagen](Konsole/Sportwagen) | Vererbung, Kapselung, Eingabeprüfung mit `TryParse` |
| [Artikel-Klasse](Konsole/Artikel-Klasse) | Klausuraufgabe: private Felder, Getter und Setter |
| [Ausnahmen](Konsole/Ausnahmen) | `try`, `catch`, `finally` |

## Grundlagen (C#-Kurs 2025)

Der Ordner [Grundlagen](Grundlagen) enthält 15 kurze Aufgaben in Lernreihenfolge: Variablen, Methoden, Fallunterscheidungen, Arrays, Schleifen, Klassen und Vererbung. Darunter BMI-Rechner, Taschenrechner, Palindrom-Prüfer und Flächenrechner.

Aus demselben Kurs stammt mein Spiel [Hangman](https://github.com/Risas001/Hangman).

## Starten

Im Ordner des gewünschten Programms `dotnet run` ausführen oder die `.csproj` in Visual Studio öffnen. Die Fenster-Programme brauchen Windows.
