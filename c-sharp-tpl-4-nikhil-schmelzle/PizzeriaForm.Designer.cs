using System.Windows.Forms;
partial class PizzeriaForm
{
    /// <summary>Designer variables.</summary>
    private System.ComponentModel.IContainer components = null;
    private ListBox lstPizzen = null!;
    private ComboBox cmbGröße = null!;
    private CheckBox chkExtraKäse = null!;
    private CheckBox chkOhneZwiebeln = null!;
    private CheckBox chkExtraScharf = null!;
    private CheckBox chkVeganerKäse = null!;
    private CheckBox chkOhnePilze = null!;
    private CheckBox chkOliven = null!;
    private CheckBox chkRucola = null!;
    private CheckBox chkKnoblauch = null!;
    private CheckBox chkKäserand = null!;
    private Button btnBestellen = null!;
    private Label lblZusammenfassung = null!;
    private Label lblTitel = null!;
    private Label lblGröße = null!;

    /// räumt die resourcen auf
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        // Form
        this.Text = "Pizzeria – Bestellsystem";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.ClientSize = new System.Drawing.Size(820, 520);
        this.FormBorderStyle = FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;

        // Titel
        lblTitel = new Label
        {
            Text = "Pizzeria – Bestellsystem",
            AutoSize = true,
            Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold),
            Left = 20,
            Top = 15
        };

        // Listde (Box) der verschiedenen Pizzen
        lstPizzen = new ListBox
        {
            Left = 20,
            Top = 60,
            Width = 250,
            Height = 300,
            Name = "lstPizzen"
        };
        lstPizzen.Items.AddRange(new object[]
        {
            "Margherita","Salami","Funghi","Prosciutto","Quattro Formaggi",
            "Hawaii","Vegetarisch","Tonno","Diavola"
        });

        // Größe
        lblGröße = new Label
        {
            Text = "Größe:",
            AutoSize = true,
            Left = 300,
            Top = 60
        };
        cmbGröße = new ComboBox
        {
            Left = 360,
            Top = 56,
            Width = 140,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Name = "cmbGröße"
        };
        cmbGröße.Items.AddRange(new object[] { "klein", "mittel", "groß" });

        // CheckBoxen (Optionen für Zutaten etc.)
        int baseLeft = 300;
        int baseTop = 100;
        int vGap = 28;
        chkExtraKäse = new CheckBox { Text = "extra Käse", Left = baseLeft, Top = baseTop + vGap * 0, AutoSize = true, Name = "chkExtraKäse" };
        chkOhneZwiebeln = new CheckBox { Text = "ohne Zwiebeln", Left = baseLeft, Top = baseTop + vGap * 1, AutoSize = true, Name = "chkOhneZwiebeln" };
        chkExtraScharf = new CheckBox { Text = "extra scharf", Left = baseLeft, Top = baseTop + vGap * 2, AutoSize = true, Name = "chkExtraScharf" };
        chkVeganerKäse = new CheckBox { Text = "veganer Käse", Left = baseLeft, Top = baseTop + vGap * 3, AutoSize = true, Name = "chkVeganerKäse" };
        chkOhnePilze = new CheckBox { Text = "ohne Pilze", Left = baseLeft, Top = baseTop + vGap * 4, AutoSize = true, Name = "chkOhnePilze" };
        chkOliven = new CheckBox { Text = "Oliven", Left = baseLeft + 180, Top = baseTop + vGap * 0, AutoSize = true, Name = "chkOliven" };
        chkRucola = new CheckBox { Text = "Rucola", Left = baseLeft + 180, Top = baseTop + vGap * 1, AutoSize = true, Name = "chkRucola" };
        chkKnoblauch = new CheckBox { Text = "Knoblauch", Left = baseLeft + 180, Top = baseTop + vGap * 2, AutoSize = true, Name = "chkKnoblauch" };
        chkKäserand = new CheckBox { Text = "Käserand", Left = baseLeft + 180, Top = baseTop + vGap * 3, AutoSize = true, Name = "chkKäserand" };

        // Bestätigungs-Button für die Bestellung
        btnBestellen = new Button
        {
            Text = "Bestellung bestätigen",
            Left = 300,
            Top = baseTop + vGap * 6,
            Width = 220,
            Height = 32,
            Name = "btnBestellen"
        };
        btnBestellen.Click += btnBestellen_Click;

        // Zusammenfassung
        lblZusammenfassung = new Label
        {
            Text = "",
            Left = 20,
            Top = 380,
            AutoSize = false,
            Width = 760,
            Height = 80,
            Name = "lblZusammenfassung"
        };

        // Controls hinzufügen
        this.Controls.Add(lblTitel);
        this.Controls.Add(lstPizzen);
        this.Controls.Add(lblGröße);
        this.Controls.Add(cmbGröße);
        this.Controls.Add(chkExtraKäse);
        this.Controls.Add(chkOhneZwiebeln);
        this.Controls.Add(chkExtraScharf);
        this.Controls.Add(chkVeganerKäse);
        this.Controls.Add(chkOhnePilze);
        this.Controls.Add(chkOliven);
        this.Controls.Add(chkRucola);
        this.Controls.Add(chkKnoblauch);
        this.Controls.Add(chkKäserand);
        this.Controls.Add(btnBestellen);
        this.Controls.Add(lblZusammenfassung);
    }
    #endregion
}