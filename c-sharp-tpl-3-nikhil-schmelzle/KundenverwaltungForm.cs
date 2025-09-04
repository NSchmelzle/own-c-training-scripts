/*
=======================================================================
 Author:        Nikhil Schmelzle
 Datei:         Kundenverwaltungsform.cs
 Projekt:       c-sharp-tpl-3-nikhil-schmelzle
 Datum:         02.09.25
 Beschreibung:  Kundenverwaltung-Windows Form
 Türkische, Italienische und Deutsche Namen als Beispiel
============================================================================
*/
using System;
using System.Linq;
using System.Windows.Forms;
public class KundenverwaltungForm : Form
{
    private Label lblTitel = new Label();
    private ListBox lstKunden = new ListBox();
    private Button btnKundenHinzufügen = new Button();
    private Button btnDetailsAnzeigen = new Button();
    private Button btnKundenLöschen = new Button();
    private Panel pnlDetails = new Panel();
    private Label lblDetails = new Label();
    private Label lblName = new Label();
    private Label lblAdresse = new Label();
    private Label lblTelefon = new Label();
    private TextBox txtName = new TextBox();
    private TextBox txtAdresse = new TextBox();
    private TextBox txtTelefon = new TextBox();

    // voll qualifiziert, damit kein Konflikt entsteht
    private System.ComponentModel.BindingList<Kunde> kundenListe =
        new System.ComponentModel.BindingList<Kunde>();
    private static readonly Random Rng = new Random();
    public KundenverwaltungForm()
    {
        Text = "Kundenverwaltung";
        Width = 900; Height = 520;
        StartPosition = FormStartPosition.CenterScreen;

        lblTitel.Text = "Kundenverwaltung";
        lblTitel.Left = 20; lblTitel.Top = 15; lblTitel.Width = 300; lblTitel.Height = 30;
        lblTitel.Font = new System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Bold);

        lstKunden.Left = 20; lstKunden.Top = 60; lstKunden.Width = 360; lstKunden.Height = 360;
        lstKunden.DataSource = kundenListe;
        lstKunden.DisplayMember = nameof(Kunde.Name);

        btnKundenHinzufügen.Text = "Kunden hinzufügen";
        btnKundenHinzufügen.Left = 20; btnKundenHinzufügen.Top = 430; btnKundenHinzufügen.Width = 160;
        btnKundenHinzufügen.Click += KundenHinzufügen_Click;

        btnDetailsAnzeigen.Text = "Details anzeigen";
        btnDetailsAnzeigen.Left = 190; btnDetailsAnzeigen.Top = 430; btnDetailsAnzeigen.Width = 130;
        btnDetailsAnzeigen.Click += DetailsAnzeigen_Click;

        btnKundenLöschen.Text = "Kunden löschen";
        btnKundenLöschen.Left = 325; btnKundenLöschen.Top = 430; btnKundenLöschen.Width = 130;
        btnKundenLöschen.Click += KundenLöschen_Click;

        pnlDetails.Left = 400; pnlDetails.Top = 60; pnlDetails.Width = 460; pnlDetails.Height = 360;
        pnlDetails.BorderStyle = BorderStyle.FixedSingle;

        lblDetails.Text = "Detailansicht";
        lblDetails.Left = 15; lblDetails.Top = 15; lblDetails.Width = 200;
        lblDetails.Font = new System.Drawing.Font("Segoe UI", 11, System.Drawing.FontStyle.Bold);

        lblName.Text = "Name:"; lblName.Left = 15; lblName.Top = 60; lblName.Width = 100;
        txtName.Left = 120; txtName.Top = 58; txtName.Width = 300; txtName.ReadOnly = true;

        lblAdresse.Text = "Adresse:"; lblAdresse.Left = 15; lblAdresse.Top = 100; lblAdresse.Width = 100;
        txtAdresse.Left = 120; txtAdresse.Top = 98; txtAdresse.Width = 300; txtAdresse.ReadOnly = true;

        lblTelefon.Text = "Telefon:"; lblTelefon.Left = 15; lblTelefon.Top = 140; lblTelefon.Width = 100;
        txtTelefon.Left = 120; txtTelefon.Top = 138; txtTelefon.Width = 300; txtTelefon.ReadOnly = true;

        pnlDetails.Controls.AddRange(new Control[] { lblDetails, lblName, txtName, lblAdresse, txtAdresse, lblTelefon, txtTelefon });

        Controls.AddRange(new Control[] { lblTitel, lstKunden, btnKundenHinzufügen, btnDetailsAnzeigen, btnKundenLöschen, pnlDetails });

        StartdatenErzeugen();
    }
    private void StartdatenErzeugen()
    {
        string stadt = "Ulm";
        string plz = "89073";
        string[] namen =
        {
            "Lena Müller", "Johann Schmidt", "Mia Weber", "Felix Wagner",
            "Ahmet Demir", "Elif Yilmaz", "Mehmet Kaya", "Aylin Sahin",
            "Giulia Rossi", "Luca Bianchi", "Alessia Romano", "Marco Conti"
        };
        var alle = namen.Take(10).ToArray();
        foreach (var name in alle)
        {
            kundenListe.Add(new Kunde(
                name,
                $"{plz} {stadt}, Herdbruckerstraße {Rng.Next(1, 120)}",
                TelefonnummerErzeugen()));
        }
    }
    private static string TelefonnummerErzeugen()
    {
        var digits = new char[7];
        for (int i = 0; i < digits.Length; i++)
            digits[i] = (char)('0' + Rng.Next(0, 10));
        return $"+0123-{new string(digits)}";
    }
    private void KundenHinzufügen_Click(object? sender, EventArgs e)
    {
        using var dlg = new AddKundeDialog();
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            try
            {
                var k = new Kunde(
                    dlg.KundenName,
                    dlg.KundenAdresse,
                    string.IsNullOrWhiteSpace(dlg.KundenTelefon) ? TelefonnummerErzeugen() : dlg.KundenTelefon
                );
                kundenListe.Add(k);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Eingabefehler", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
    private void DetailsAnzeigen_Click(object? sender, EventArgs e)
    {
        if (lstKunden.SelectedItem is not Kunde k)
        {
            MessageBox.Show("Bitte zuerst einen Kunden aus der Liste auswählen.", "Hinweis",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        txtName.Text = k.Name;
        txtAdresse.Text = k.Adresse;
        txtTelefon.Text = k.Telefonnummer;
    }
    private void KundenLöschen_Click(object? sender, EventArgs e)
    {
        if (lstKunden.SelectedItem is not Kunde k)
        {
            MessageBox.Show("Bitte zuerst einen Kunden aus der Liste auswählen.", "Hinweis",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var sicher = MessageBox.Show($"Kunde \"{k.Name}\" wirklich löschen?", "Sicherheitsabfrage",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (sicher == DialogResult.Yes)
        {
            kundenListe.Remove(k);
            txtName.Clear();
            txtAdresse.Clear();
            txtTelefon.Clear();
        }
    }
}