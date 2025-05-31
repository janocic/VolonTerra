using System;
using System.Windows.Forms;
using VolonTerra.Models;
using System.Drawing; // Potrebno za ColorTranslator
using System.Drawing.Drawing2D; // Potrebno za GraphicsPath

namespace VolonTerra.Forms
{
    public partial class FrmReport : Form
    {
        private readonly Izvjestaj _izvjestaj;

        public FrmReport(Izvjestaj izvjestaj)
        {
            InitializeComponent();
            _izvjestaj = izvjestaj;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = ColorTranslator.FromHtml("#cee0dc"); // Postavljanje boje pozadine forme
        }

        private void FrmReport_Load(object sender, EventArgs e)
        {
           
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
            dgvVolonteri.AutoGenerateColumns = false; 
            dgvVolonteri.Columns.Clear(); 

            DataGridViewTextBoxColumn punoImeColumn = new DataGridViewTextBoxColumn();
            punoImeColumn.Name = "PunoImeColumn";
            punoImeColumn.HeaderText = "Puno ime volontera";
            punoImeColumn.DataPropertyName = "PunoIme"; 
            dgvVolonteri.Columns.Add(punoImeColumn);

            DataGridViewTextBoxColumn emailColumn = new DataGridViewTextBoxColumn();
            emailColumn.Name = "EmailColumn";
            emailColumn.HeaderText = "Email";
            emailColumn.DataPropertyName = "Email";
            dgvVolonteri.Columns.Add(emailColumn);

            DataGridViewTextBoxColumn prijavljenoSatiColumn = new DataGridViewTextBoxColumn();
            prijavljenoSatiColumn.Name = "PrijavljenoSatiColumn";
            prijavljenoSatiColumn.HeaderText = "Prijavljeno sati";
            prijavljenoSatiColumn.DataPropertyName = "PrijavljenoSati";
            dgvVolonteri.Columns.Add(prijavljenoSatiColumn);

            DataGridViewTextBoxColumn odradjenoSatiColumn = new DataGridViewTextBoxColumn();
            odradjenoSatiColumn.Name = "OdradjenoSatiColumn";
            odradjenoSatiColumn.HeaderText = "Odrađeno sati";
            odradjenoSatiColumn.DataPropertyName = "OdradjenoSati";
            dgvVolonteri.Columns.Add(odradjenoSatiColumn);
           
            DataGridViewTextBoxColumn postotakColumn = new DataGridViewTextBoxColumn();
            postotakColumn.Name = "PostotakColumn";
            postotakColumn.HeaderText = "Postotak odrađenih (%)";
            postotakColumn.DataPropertyName = "Postotak";
            postotakColumn.DefaultCellStyle.Format = "F1";
            dgvVolonteri.Columns.Add(postotakColumn);
            
            dgvVolonteri.DataSource = _izvjestaj.Volonteri;
           
            dgvVolonteri.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVolonteri.ReadOnly = true;
            dgvVolonteri.AllowUserToAddRows = false;
            dgvVolonteri.AllowUserToDeleteRows = false;
            dgvVolonteri.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Primijeni stil na gumbe (ako postoje na ovoj formi)
            ApplyCustomButtonStyles(this);
        }

        // Helper metoda za kreiranje zaobljenog path-a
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

        // Helper metoda za stiliziranje gumba na formi
        private void ApplyCustomButtonStyles(Control parentControl)
        {
            Color buttonFillColor = ColorTranslator.FromHtml("#b9cfd4");
            int borderRadius = 15; // Možete prilagoditi radijus zaobljenja

            foreach (Control ctrl in parentControl.Controls)
            {
                if (ctrl is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.BackColor = buttonFillColor;
                    
                    // Postavljanje Region svojstva za zaobljene rubove
                    // Ovo je najbolje učiniti kada je veličina gumba konačna.
                    // Ako se veličina gumba mijenja dinamički, Region bi se trebao ažurirati.
                    btn.Region = new Region(GetRoundedPath(btn.ClientRectangle, borderRadius));
                }
                
                // Rekurzivno primijeni na kontrole unutar kontejnera (npr. Panel, GroupBox)
                if (ctrl.HasChildren)
                {
                    ApplyCustomButtonStyles(ctrl);
                }
            }
        }
    }
}
