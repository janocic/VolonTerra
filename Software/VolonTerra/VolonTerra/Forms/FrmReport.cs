using System;
using System.Windows.Forms;
using VolonTerra.Models;

namespace VolonTerra.Forms
{
    public partial class FrmReport : Form
    {
        private readonly Izvjestaj _izvjestaj;

        public FrmReport(Izvjestaj izvjestaj)
        {
            InitializeComponent();
            _izvjestaj = izvjestaj;
        }

        private void FrmReport_Load(object sender, EventArgs e)
        {
            // Postavi osnovne podatke o događaju
            txtNaziv.Text = _izvjestaj.NazivDogadaja;
            txtLokacija.Text = _izvjestaj.Lokacija;
            txtOpis.Text = _izvjestaj.Opis;
            txtPocetak.Text = _izvjestaj.VrijemePocetka.ToString("g");
            txtZavrsetak.Text = _izvjestaj.VrijemeZavrsetka.ToString("g");
            txtBroj.Text = _izvjestaj.BrojVolontera.ToString();
            txtPrijavljeno.Text = _izvjestaj.PrijavljenoSati.ToString();
            txtOdradjeno.Text = _izvjestaj.OdradjenoSati.ToString();
            txtPostotak.Text = _izvjestaj.PostotakObavljenosti.ToString("F1") + " %";

            // Konfiguriraj stupce za dgvVolonteri
            dgvVolonteri.AutoGenerateColumns = false; // Isključujemo automatsko generiranje stupaca
            dgvVolonteri.Columns.Clear(); // Čistimo postojeće stupce ako ih ima (npr. iz Designera)

            // Dodaj stupac za "Puno ime"
            DataGridViewTextBoxColumn punoImeColumn = new DataGridViewTextBoxColumn();
            punoImeColumn.Name = "PunoImeColumn";
            punoImeColumn.HeaderText = "Puno ime volontera";
            punoImeColumn.DataPropertyName = "PunoIme"; // Povezuje se sa svojstvom PunoIme u klasi VolunteerReport
            dgvVolonteri.Columns.Add(punoImeColumn);

            // Dodaj stupac za "Email"
            DataGridViewTextBoxColumn emailColumn = new DataGridViewTextBoxColumn();
            emailColumn.Name = "EmailColumn";
            emailColumn.HeaderText = "Email";
            emailColumn.DataPropertyName = "Email";
            dgvVolonteri.Columns.Add(emailColumn);

            // Dodaj stupac za "Prijavljeno sati"
            DataGridViewTextBoxColumn prijavljenoSatiColumn = new DataGridViewTextBoxColumn();
            prijavljenoSatiColumn.Name = "PrijavljenoSatiColumn";
            prijavljenoSatiColumn.HeaderText = "Prijavljeno sati";
            prijavljenoSatiColumn.DataPropertyName = "PrijavljenoSati";
            dgvVolonteri.Columns.Add(prijavljenoSatiColumn);

            // Dodaj stupac za "Odrađeno sati"
            DataGridViewTextBoxColumn odradjenoSatiColumn = new DataGridViewTextBoxColumn();
            odradjenoSatiColumn.Name = "OdradjenoSatiColumn";
            odradjenoSatiColumn.HeaderText = "Odrađeno sati";
            odradjenoSatiColumn.DataPropertyName = "OdradjenoSati";
            dgvVolonteri.Columns.Add(odradjenoSatiColumn);

            // Dodaj stupac za "Postotak odrađenih sati"
            DataGridViewTextBoxColumn postotakColumn = new DataGridViewTextBoxColumn();
            postotakColumn.Name = "PostotakColumn";
            postotakColumn.HeaderText = "Postotak odrađenih (%)";
            postotakColumn.DataPropertyName = "Postotak";
            postotakColumn.DefaultCellStyle.Format = "F1"; // Formatiraj kao broj s jednom decimalom
            dgvVolonteri.Columns.Add(postotakColumn);

            // Učitaj volontere u tablicu NAKON definiranja stupaca
            dgvVolonteri.DataSource = _izvjestaj.Volonteri;

            // Ostale postavke za DataGridView
            dgvVolonteri.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVolonteri.ReadOnly = true;
            dgvVolonteri.AllowUserToAddRows = false;
            dgvVolonteri.AllowUserToDeleteRows = false;
            dgvVolonteri.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }
    }
}
