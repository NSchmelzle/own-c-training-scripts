/*
=======================================================================
 Author:        Nikhil Schmelzle
 Datei:         AddKundeDialog.cs
 Projekt:       c-sharp-tpl-3-nikhil-schmelzle
 Datum:         02.09.25
 Beschreibung:  Kundenverwaltung-Windows Form
============================================================================
*/
using System;
using System.Windows.Forms;
public class AddKundeDialog : Form
{
    private TextBox txtName = new TextBox();
    private TextBox txtAdresse = new TextBox();
    private TextBox txtTelefon = new TextBox();
    private Button btnOk = new Button();
    private Button btnCancel = new Button();
    public string KundenName => txtName.Text.Trim();
    public string KundenAdresse => txtAdresse.Text.Trim();
    public string KundenTelefon => txtTelefon.Text.Trim();

    public AddKundeDialog()
    {
        Text = "Kunden hinzufügen";
        Width = 420; Height = 230;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false; MinimizeBox = false;

        var lblName = new Label { Text = "Name:", Left = 15, Top = 20, Width = 90 };
        txtName.Left = 120; txtName.Top = 18; txtName.Width = 260;
        var lblAdresse = new Label { Text = "Adresse:", Left = 15, Top = 60, Width = 90 };
        txtAdresse.Left = 120; txtAdresse.Top = 58; txtAdresse.Width = 260;
        var lblTelefon = new Label { Text = "Telefon:", Left = 15, Top = 100, Width = 90 };
        txtTelefon.Left = 120; txtTelefon.Top = 98; txtTelefon.Width = 260;

        btnOk.Text = "OK"; btnOk.Left = 220; btnOk.Top = 140; btnOk.Width = 75;
        btnOk.DialogResult = DialogResult.OK;
        btnCancel.Text = "Abbrechen"; btnCancel.Left = 305; btnCancel.Top = 140; btnCancel.Width = 75;
        btnCancel.DialogResult = DialogResult.Cancel;
        Controls.AddRange(new Control[] { lblName, txtName, lblAdresse, txtAdresse, lblTelefon, txtTelefon, btnOk, btnCancel });

        AcceptButton = btnOk;
        CancelButton = btnCancel;
    }
}