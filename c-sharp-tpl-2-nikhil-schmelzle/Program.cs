/*
========================================================================
 Author:        Nikhil Schmelzle
 Datei:         Program.cs
 Projekt:       c-sharp-tpl-2-nikhil-schmelzle
 Datum:         15.08.25
 Beschreibung:  Schulverwaltungs-System: Klassen, Lehrer, Schüler, Noten
============================================================================
*/
using System;
using System.Collections.Generic;
#region Domänenklassen
// Basisklasse Person
public class Person
{
    public string Name { get; }
    public int ID { get; }

    public Person(string name, int id)
    {
        Name = name;
        ID = id;
    }
}
// Abgeleitete Klassen: Lehrer, Schüler
public class Lehrer : Person
{
    public string Fach { get; }
    public Lehrer(string name, int id, string fach)
        : base(name, id)
    {
        Fach = fach;
    }
}
public class Schüler : Person
{
    // Fach und Note
    public Dictionary<string, int> Noten { get; }
    public Schüler(string name, int id)
        : base(name, id)
    {
        Noten = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
    }
    public void NoteSetzen(string fach, int note)
    {
        // einfache Bereichsprüfung 1..6
        if (note < 1 || note > 6)
            throw new ArgumentOutOfRangeException(nameof(note), "Note muss zwischen 1 und 6 liegen.");
        Noten[fach] = note;
    }
    public void NotenAusgeben()
    {
        Console.WriteLine($"   - {Name} (ID {ID})");
        foreach (var kv in Noten)
        {
            Console.WriteLine($"       {kv.Key}: {kv.Value}");
        }
    }
}
// Klasse mit Klassenlehrer und Schülerliste
public class Klasse
{
    public string Klassenname { get; }
    public Lehrer Klassenlehrer { get; }
    public List<Schüler> SchülerListe { get; }
    public Klasse(string klassenname, Lehrer klassenlehrer)
    {
        Klassenname = klassenname;
        Klassenlehrer = klassenlehrer;
        SchülerListe = new List<Schüler>();
    }
    public void SchülerHinzufügen(Schüler s)
    {
        SchülerListe.Add(s);
    }
    public void KlasseAusgeben()
    {
        Console.WriteLine($"\n== Klasse {Klassenname} ==");
        Console.WriteLine($"Klassenlehrer: {Klassenlehrer.Name} (Fach: {Klassenlehrer.Fach})");
        Console.WriteLine("Schüler & Noten:");
        foreach (var s in SchülerListe)
        {
            s.NotenAusgeben();
        }
    }
}
#endregion
class Program
{
    static readonly string[] Fächer = new[]
    {
        "Mathe", "Englisch", "Chemie", "Kunst", "Physik", "Politik"
    };
    static void Main()
    {
        // Umlaute sauber in der Konsole
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        // d) Mindestens zwei Klassen erstellen
        var alexandra = new Lehrer("Alexandra", 100, "Mathe");
        var ahmad = new Lehrer("Ahmad", 200, "Englisch");
        var klasse10A = new Klasse("10A", alexandra);
        var klasse10B = new Klasse("10B", ahmad);
        // Je 10 Schüler pro Klasse
        // 10A: enthält auch Nikhil (mich)
        var schueler10A = new List<Schüler>
        {
            new Schüler("Lena",   1),
            new Schüler("Johann", 2),
            new Schüler("Giulia", 3),
            new Schüler("Luca",   4),
            new Schüler("Camille",5),
            new Schüler("Louis",  6),
            new Schüler("Sofía",  7),
            new Schüler("Diego",  8),
            new Schüler("Emily",  9),
            new Schüler("Nikhil", 10), // (Ich mit speziellen Noten)
        };
        var schueler10B = new List<Schüler>
        {
            new Schüler("Mia",    11),
            new Schüler("Felix",  12),
            new Schüler("Alessia",13),
            new Schüler("Marco",  14),
            new Schüler("Chloé",  15),
            new Schüler("Hugo",   16),
            new Schüler("Lucía",  17),
            new Schüler("Mateo",  18),
            new Schüler("Olivia", 19),
            new Schüler("James",  20),
        };
        foreach (var s in schueler10A) klasse10A.SchülerHinzufügen(s);
        foreach (var s in schueler10B) klasse10B.SchülerHinzufügen(s);
        // Noten zuweisen (Demo):
        // - Standard: ein kleines Muster je nach ID, damit es variiert
        // - Nikhil: 3 überall, 4 in Englisch, 1 in Mathe und Chemie
        NotenZuweisenStandard(klasse10A);
        NotenZuweisenStandard(klasse10B);
        NotenZuweisenNikhilSpezial(klasse10A);
        // Ausgabe
        klasse10A.KlasseAusgeben();
        klasse10B.KlasseAusgeben();
        Console.WriteLine("\nFertig. Drücke eine Taste zum Beenden.");
        Console.ReadKey();
    }
    static void NotenZuweisenStandard(Klasse klasse)
    {
        foreach (var s in klasse.SchülerListe)
        {
            foreach (var fach in Fächer)
            {
                // Muster-Note (1..5) basierend auf ID und Fachindex – deterministisch, aber gemischt
                int basis = 2 + ((s.ID + Array.IndexOf(Fächer, fach)) % 4); // 2..5
                s.NoteSetzen(fach, basis);
            }
        }
    }
    static void NotenZuweisenNikhilSpezial(Klasse klasse)
    {
        var nikhil = klasse.SchülerListe.Find(s => s.Name.Equals("Nikhil", StringComparison.OrdinalIgnoreCase));
        if (nikhil == null) return;
        // 3 überall
        foreach (var fach in Fächer)
            nikhil.NoteSetzen(fach, 3);
        // 4 in Englisch
        nikhil.NoteSetzen("Englisch", 4);
        // 1 in Mathe und Chemie
        nikhil.NoteSetzen("Mathe", 1);
        nikhil.NoteSetzen("Chemie", 1);
    }
}