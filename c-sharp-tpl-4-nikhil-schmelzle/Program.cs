/*
=======================================================================
 Author:        Nikhil Schmelzle
 Datei:         Program.cs
 Projekt:       c-sharp-tpl-4-nikhil-schmelzle
 Datum:         03.09.25
 Beschreibung:  Pizzeria Bestellsystem – Einstiegspunkt
=======================================================================
*/
using System;
using System.Windows.Forms;
internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new PizzeriaForm());
    }
}