/*
=======================================================================
 Author:        Nikhil Schmelzle
 Datei:         Kunde.cs
 Projekt:       c-sharp-tpl-3-nikhil-schmelzle
 Datum:         02.09.25
 Beschreibung:  Kundenverwaltung-Windows Form
============================================================================
*/
using System;
public class Kunde
{
    public string Name { get; private set; }
    public string Adresse { get; private set; }
    public string Telefonnummer { get; private set; }
    public Kunde(string name, string adresse, string telefonnummer)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name darf nicht leer sein.");
        if (string.IsNullOrWhiteSpace(adresse)) throw new ArgumentException("Adresse darf nicht leer sein.");
        if (string.IsNullOrWhiteSpace(telefonnummer)) throw new ArgumentException("Telefonnummer darf nicht leer sein.");

        Name = name.Trim();
        Adresse = adresse.Trim();
        Telefonnummer = telefonnummer.Trim();
    }
    public override string ToString() => Name;
}