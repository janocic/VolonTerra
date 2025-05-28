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

            // Učitaj volontere u tablicu
            dgvVolonteri.DataSource = _izvjestaj.Volonteri;
            dgvVolonteri.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVolonteri.ReadOnly = true;
            dgvVolonteri.AllowUserToAddRows = false;
            dgvVolonteri.AllowUserToDeleteRows = false;
            dgvVolonteri.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }
    }
}
