using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using VolonTerra.Models;
using VolonTerra.Repositories;
using System.Drawing.Drawing2D; 

namespace VolonTerra.Forms
{
    public partial class FrmEvents : Form
    {
        private int? odabraniDogadajId = null;
        private DateTime defaultDatum = new DateTime(2025, 1, 1);
        public FrmEvents()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = ColorTranslator.FromHtml("#cee0dc"); 
        }

        private void FrmEvents_Load(object sender, EventArgs e)
        {
            dgvDogadaji.RowHeadersVisible = false;
            dtpPretragaDatum.Value = defaultDatum;

            OsvjeziTablicu();
            ApplyCustomButtonStyles(this);
        }

        private void OsvjeziTablicu()
        {
            
            var events = DogadajRepozitorij.DohvatiSve();
            if (events != null && events.Any())
            {
                events = events.OrderByDescending(ev => ev.Id).ToList();
            }
            dgvDogadaji.DataSource = null;
            dgvDogadaji.DataSource = events;

            
            if (dgvDogadaji.Columns["Id"] != null) dgvDogadaji.Columns["Id"].Visible = false;
            if (dgvDogadaji.Columns["Opis"] != null) dgvDogadaji.Columns["Opis"].Visible = false;
            if (dgvDogadaji.Columns["VrijemePocetka"] != null) dgvDogadaji.Columns["VrijemePocetka"].Visible = false;
            if (dgvDogadaji.Columns["VrijemeZavrsetka"] != null) dgvDogadaji.Columns["VrijemeZavrsetka"].Visible = false;

            
            dgvDogadaji.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8);
            dgvDogadaji.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8, FontStyle.Bold);
        }

        private void dgvDogadaji_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var odabrani = dgvDogadaji.Rows[e.RowIndex].DataBoundItem as Event;
                if (odabrani != null)
                {
                    odabraniDogadajId = odabrani.Id;
                    txtNaziv.Text = odabrani.Naziv;
                    txtOpis.Text = odabrani.Opis;
                    txtLokacija.Text = odabrani.Lokacija;
                    dtpPocetak.Value = odabrani.VrijemePocetka;
                    dtpZavrsetak.Value = odabrani.VrijemeZavrsetka;
                    txtBrojVolontera.Text = odabrani.BrojVolontera.ToString();
                }
            }
        }

        private void btnSpremi_Click(object sender, EventArgs e)
        {
            
            if (string.IsNullOrWhiteSpace(txtNaziv.Text) ||
                string.IsNullOrWhiteSpace(txtOpis.Text) ||
                string.IsNullOrWhiteSpace(txtLokacija.Text) ||
                string.IsNullOrWhiteSpace(txtBrojVolontera.Text))
            {
                MessageBox.Show(this, "Sva polja su obavezna!", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            
            if (!int.TryParse(txtBrojVolontera.Text, out int brojVolontera))
            {
                MessageBox.Show(this, "Unesite ispravan broj volontera!", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var dogadaj = new Event
            {
                Naziv = txtNaziv.Text,
                Opis = txtOpis.Text,
                Lokacija = txtLokacija.Text,
                VrijemePocetka = dtpPocetak.Value,
                VrijemeZavrsetka = dtpZavrsetak.Value,
                BrojVolontera = brojVolontera
            };

            if (!odabraniDogadajId.HasValue)
            {
                DogadajRepozitorij.Dodaj(dogadaj);
                MessageBox.Show(this, "Kreiran novi događaj", "Obavijest", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                dogadaj.Id = odabraniDogadajId.Value;
                DogadajRepozitorij.Azuriraj(dogadaj);
                MessageBox.Show(this, "Događaj uspješno ažuriran", "Obavijest", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            ResetirajKontrole();
            OsvjeziTablicu();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetirajKontrole();
        }

        private void ResetirajKontrole()
        {
            odabraniDogadajId = null;
            txtNaziv.Clear();
            txtOpis.Clear();
            txtLokacija.Clear();
            dtpPocetak.Value = DateTime.Now;
            dtpZavrsetak.Value = DateTime.Now;
            txtBrojVolontera.Clear();
        }

        private void btnObrisi_Click(object sender, EventArgs e)
        {
            if (odabraniDogadajId.HasValue)
            {
                var potvrda = MessageBox.Show(this, "Želite li obrisati ovaj događaj?", "Potvrda", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (potvrda == DialogResult.Yes)
                {
                    DogadajRepozitorij.Obrisi(odabraniDogadajId.Value);
                    ResetirajKontrole();
                    OsvjeziTablicu();
                }
            }
        }

        private void btnIzvjestaj_Click(object sender, EventArgs e)
        {
            if (!odabraniDogadajId.HasValue)
            {
                MessageBox.Show(this, "Molimo odaberite događaj za koji želite pregledati izvještaj.", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var izvjestaj = IzvjestajRepozitorij.DohvatiIzvjestajZaDogadaj(odabraniDogadajId.Value);

           
            if (izvjestaj == null || izvjestaj.Volonteri == null || !izvjestaj.Volonteri.Any())
            {
                MessageBox.Show(this, "Izvještaj nije dostupan za odabrani događaj.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var formaDetalji = new FrmReport(izvjestaj);
            formaDetalji.ShowDialog(this);
        }

        

    private void btnFiltriraj_Click(object sender, EventArgs e)
    {
        string lokacija = txtPretragaLokacija.Text.Trim().ToLower();
        DateTime odabraniDatum = dtpPretragaDatum.Value;

    
        var sviDogadaji = DogadajRepozitorij.DohvatiSve();

       
        var filtrirani = sviDogadaji.Where(d =>
            (string.IsNullOrEmpty(lokacija) || (d.Lokacija != null && d.Lokacija.ToLower().Contains(lokacija))) &&
            (dtpPretragaDatum.Value.Date != defaultDatum.Date ?
                (d.VrijemePocetka.Month == odabraniDatum.Month && d.VrijemePocetka.Year == odabraniDatum.Year)
                : true)
        ).ToList();

        
        if (chkImaIzvjestaj.Checked)
        {
            filtrirani = filtrirani.Where(d =>
            {
                var izvjestaj = IzvjestajRepozitorij.DohvatiIzvjestajZaDogadaj(d.Id);
                return (izvjestaj != null && izvjestaj.Volonteri != null && izvjestaj.Volonteri.Any());
            }).ToList();
        }

        dgvDogadaji.DataSource = null;
        dgvDogadaji.DataSource = filtrirani;

        if (filtrirani.Any())
        {
            if (dgvDogadaji.Columns["Id"] != null) dgvDogadaji.Columns["Id"].Visible = false;
            if (dgvDogadaji.Columns["Opis"] != null) dgvDogadaji.Columns["Opis"].Visible = false;
            if (dgvDogadaji.Columns["VrijemePocetka"] != null) dgvDogadaji.Columns["VrijemePocetka"].Visible = false;
            if (dgvDogadaji.Columns["VrijemeZavrsetka"] != null) dgvDogadaji.Columns["VrijemeZavrsetka"].Visible = false;
        }
    }

    private void btnOcistiFiltere_Click(object sender, EventArgs e)
        {
            txtPretragaLokacija.Clear();
            dtpPretragaDatum.Value = defaultDatum;
            OsvjeziTablicu();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {
            
        }

        
        private GraphicsPath GetRoundedPath(Rectangle bounds, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            float curveSize = radius * 2F;

            path.StartFigure();
            path.AddArc(bounds.X, bounds.Y, curveSize, curveSize, 180, 90);
            path.AddArc(bounds.Right - curveSize, bounds.Y, curveSize, curveSize, 270, 90);
            path.AddArc(bounds.Right - curveSize, bounds.Bottom - curveSize, curveSize, curveSize, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - curveSize, curveSize, curveSize, 90, 90);
            path.CloseFigure();
            return path;
        }

        
        private void ApplyCustomButtonStyles(Control parentControl)
        {
            Color buttonFillColor = ColorTranslator.FromHtml("#b9cfd4");
            int borderRadius = 15;

            foreach (Control ctrl in parentControl.Controls)
            {
                if (ctrl is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.BackColor = buttonFillColor;

                    btn.Region = new Region(GetRoundedPath(btn.ClientRectangle, borderRadius));
                }

                if (ctrl.HasChildren)
                {
                    ApplyCustomButtonStyles(ctrl);
                }
            }
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}
