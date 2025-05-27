using System;
using System.Windows.Forms;
using VolonTerra.Models;
using VolonTerra.Repositories;

namespace VolonTerra.Forms
{
    public partial class FrmEvents : Form
    {
        private int? odabraniDogadajId = null;
        public FrmEvents()
        {
            InitializeComponent();
        }

        private void FrmEvents_Load(object sender, EventArgs e)
        {
            OsvjeziTablicu();
        }

        private void OsvjeziTablicu()
        {
            dgvDogadaji.DataSource = null;
            dgvDogadaji.DataSource = DogadajRepozitorij.DohvatiSve();
            dgvDogadaji.Columns["Id"].Visible = false;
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
            if (!int.TryParse(txtBrojVolontera.Text, out int brojVolontera))
            {
                MessageBox.Show("Unesite ispravan broj volontera!", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            }
            else
            {
                dogadaj.Id = odabraniDogadajId.Value;
                DogadajRepozitorij.Azuriraj(dogadaj);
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
                var potvrda = MessageBox.Show("Želite li obrisati ovaj događaj?", "Potvrda", MessageBoxButtons.YesNo);
                if (potvrda == DialogResult.Yes)
                {
                    DogadajRepozitorij.Obrisi(odabraniDogadajId.Value);
                    ResetirajKontrole();
                    OsvjeziTablicu();
                }
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {
            // Add any logic here if needed, or leave empty
        }
    }
}
