/*
=======================================================================
 Author:        Nikhil Schmelzle
 Datei:         PizzeriaForm.cs
 Projekt:       c-sharp-tpl-4-nikhil-schmelzle
 Datum:         03.09.25
 Beschreibung:  Pizzeria-Bestellservice-Windows Form
 Mit Beispielzutaten und Pizzen (im Designer)
============================================================================
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
public partial class PizzeriaForm : Form
{
    public PizzeriaForm()
    {
        InitializeComponent();
        // Default-Größe setzen, falls nicht bereits im Designer gesetzt
        if (cmbGröße.Items.Count > 0 && cmbGröße.SelectedIndex < 0)
            cmbGröße.SelectedIndex = 1; // mittel
    }
    // Click-Handler (mit InitializeComponent verbunden)
    private void btnBestellen_Click(object? sender, EventArgs e)
    {
        if (lstPizzen.SelectedItem == null)
        {
            MessageBox.Show("Bitte eine Pizza auswählen.", "Hinweis",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (cmbGröße.SelectedItem == null)
        {
            MessageBox.Show("Bitte eine Größe auswählen.", "Hinweis",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        string pizza = lstPizzen.SelectedItem!.ToString()!;
        string größe = cmbGröße.SelectedItem!.ToString()!;

        var optionen = new List<string>();
        if (chkExtraKäse.Checked) optionen.Add("extra Käse");
        if (chkOhneZwiebeln.Checked) optionen.Add("ohne Zwiebeln");
        if (chkExtraScharf.Checked) optionen.Add("extra scharf");
        if (chkVeganerKäse.Checked) optionen.Add("veganer Käse");
        if (chkOhnePilze.Checked) optionen.Add("ohne Pilze");
        if (chkOliven.Checked) optionen.Add("Oliven");
        if (chkRucola.Checked) optionen.Add("Rucola");
        if (chkKnoblauch.Checked) optionen.Add("Knoblauch");
        if (chkKäserand.Checked) optionen.Add("Käserand");

        string optText = optionen.Any() ? string.Join(", ", optionen) : "keine";
        lblZusammenfassung.Text = $"Bestellung: {pizza} ({größe}) – Optionen: {optText}";
    }
}