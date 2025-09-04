/*
=======================================================================
 Author:        Nikhil Schmelzle
 Datei:         Program.cs
 Projekt:       c-sharp-tpl-3-nikhil-schmelzle
 Datum:         02.09.25
 Beschreibung:  Kundenverwaltung-Windows Form
============================================================================
*/
using System;
using System.Windows.Forms;
internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new KundenverwaltungForm());
    }
}