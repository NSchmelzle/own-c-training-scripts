/*
============================================================================
 Author:        Nikhil Schmelzle
 Datei:         Teilpruefung1.cs
 Datum:         15.08.25
 Beschreibung:  Einfaches Textabenteuer (Konsolen-App)

 Vorgaben:
  a) Spielername mit Console.ReadLine()
  b) Zahl 1–10 mit int.Parse(), Fehlerbehandlung via try/catch
  c) Pfadwahl via if/else (Zahl < 5 -> Drache; sonst -> Troll)
  d) Einfaches Rechenelement; Typecasting auf float, +0.5f
  e) while-Schleife: Spiel wiederholen, bis der Spieler "Nein" sagt.
============================================================================
*/

using System;
class Program
{
    static void Main()
    {
        Console.Write("Willkommen, Abenteurer! Wie heisst du? ");
        string? spielername = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(spielername))
        {
            spielername = "Unbekannter Held";
        }
        bool weiterspielen = true;
        while (weiterspielen)
        {
            Console.Write($"{spielername}, waehle eine Zahl zwischen 1 und 10: ");
            int pfadZahl;
            try
            {
                string? raw = Console.ReadLine();
                pfadZahl = int.Parse(raw ?? string.Empty); // kann FormatException werfen
            }
            catch (FormatException)
            {
                Console.WriteLine("Das war keine Zahl. Runde uebersprungen – versuch es gleich nochmal.");
                goto AskToContinue;
            }
            catch (OverflowException)
            {
                Console.WriteLine("Die Zahl war zu gross/klein. Bitte nutze 1 bis 10.");
                goto AskToContinue;
            }
            if (pfadZahl < 1 || pfadZahl > 10)
            {
                Console.WriteLine("Hinweis: Erlaubt sind nur Zahlen von 1 bis 10.");
                goto AskToContinue;
            }
            // (c) Verzweigung ueber if/else
            if (pfadZahl < 5)
            {
                // Szenario: Freundlicher Drache
                Console.WriteLine("\nDu triffst auf einen freundlichen Drachen in einer warmen Hoehle.");
                Console.Write("Errate sein Alter in Jahrhunderten (ganze Zahl): ");
                int ratezahl;
                if (!int.TryParse(Console.ReadLine(), out ratezahl))
                {
                    Console.WriteLine("Der Drache versteht nur Zahlen. Er nickt hoeflich und fliegt davon...");
                }
                else
                {
                    // (d) Rechenelement: Eingabe -> int -> (float) cast -> +0.5f beeinflusst Ergebnis
                    float guess = (float)ratezahl;
                    float adjusted = guess + 0.5f; // kleine Schicksalskorrektur
                    const int drachenAlter = 4;     // erratbar
                    float diff = MathF.Abs(adjusted - drachenAlter);
                    if (diff <= 0.75f)
                    {
                        Console.WriteLine($"Beeindruckend! ({adjusted} vs. {drachenAlter}) Der Drache schenkt dir ein Juwel.");
                    }
                    else if (diff <= 2.0f)
                    {
                        Console.WriteLine($"Gar nicht schlecht ({adjusted} vs. {drachenAlter}). Du erhaeltst Drachenschokolade.");
                    }
                    else
                    {
                        Console.WriteLine($"Weit daneben ({adjusted} vs. {drachenAlter}). Der Drache wuenscht dir trotzdem Glueck.");
                    }
                }
            }
            else
            {
                // Szenario: Troll
                Console.WriteLine("\nEin grummeliger Troll versperrt dir den Weg an einer moosigen Bruecke.");
                Console.Write("Er fordert dich auf: \"Nenne meine Lieblingszahl (ganze Zahl)!\" ");
                int ratezahl;
                if (!int.TryParse(Console.ReadLine(), out ratezahl))
                {
                    Console.WriteLine("Der Troll schnaubt: \"Sprich in Zahlen, Reisender!\" – du gehst unverrichteter Dinge weiter.");
                }
                else
                {
                    float guess = (float)ratezahl;    // Typecasting int -> float
                    float adjusted = guess + 0.5f;    // Schicksalsbonus
                    // Lieblingszahl dynamisch je nach Pfad waehlen,
                    // damit verschiedene Eingaben gewinnen koennen
                    int trollLieblingszahl = (pfadZahl % 2 == 1) ? 6 : 8;
                    // Idee: Bei pfadZahl = 5 gewinnt Eingabe 5 -> 5.5 -> 6
                    //       Bei pfadZahl = 6 gewinnt Eingabe 7 -> 7.5 -> 8
                    float gerundet = MathF.Round(adjusted, MidpointRounding.AwayFromZero);
                    if (gerundet == trollLieblingszahl)
                    {
                        Console.WriteLine($"\"Harhar! ({adjusted} -> {gerundet}) Du darfst passieren.\" Der Troll laesst dich durch.");
                    }
                    else
                    {
                        Console.WriteLine($"\"Falsch! ({adjusted} -> {gerundet} != {trollLieblingszahl})\" – aber er zeigt dir den Weg zum Lagerfeuer.");
                    }
                }
            }

        AskToContinue:
            // (e) Wiederholung bis Spieler beendet; UND/ODER in der Abfrage verwenden
            Console.Write("\nMoechtest du weiterspielen? (Ja/Nein): ");
            string? answer = Console.ReadLine();
            if (answer != null &&
               (answer.Equals("ja", StringComparison.OrdinalIgnoreCase)
                || answer.Equals("j", StringComparison.OrdinalIgnoreCase)
                || answer.Equals("yes", StringComparison.OrdinalIgnoreCase)
                || answer.Equals("y", StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("\n--- Neue Runde startet! ---\n");
                weiterspielen = true;
            }
            else
            {
                weiterspielen = false;
                Console.WriteLine("\nDanke fuers Spielen! Bis zum naechsten Abenteuer.");
            }
        }
    }
}