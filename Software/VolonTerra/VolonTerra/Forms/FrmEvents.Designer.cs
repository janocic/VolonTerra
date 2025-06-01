namespace VolonTerra.Forms
{
    partial class FrmEvents
    {
        
        private System.ComponentModel.IContainer components = null;

        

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmEvents));
            this.dgvDogadaji = new System.Windows.Forms.DataGridView();
            this.txtNaziv = new System.Windows.Forms.TextBox();
            this.txtOpis = new System.Windows.Forms.TextBox();
            this.txtLokacija = new System.Windows.Forms.TextBox();
            this.dtpPocetak = new System.Windows.Forms.DateTimePicker();
            this.dtpZavrsetak = new System.Windows.Forms.DateTimePicker();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnSpremi = new System.Windows.Forms.Button();
            this.btnObrisi = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtBrojVolontera = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.btnIzvjestaj = new System.Windows.Forms.Button();
            this.txtPretragaLokacija = new System.Windows.Forms.TextBox();
            this.dtpPretragaDatum = new System.Windows.Forms.DateTimePicker();
            this.btnFiltriraj = new System.Windows.Forms.Button();
            this.btnOcistiFiltere = new System.Windows.Forms.Button();
            this.chkImaIzvjestaj = new System.Windows.Forms.CheckBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDogadaji)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvDogadaji
            // 
            this.dgvDogadaji.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDogadaji.Location = new System.Drawing.Point(350, 12);
            this.dgvDogadaji.Name = "dgvDogadaji";
            this.dgvDogadaji.RowHeadersWidth = 51;
            this.dgvDogadaji.RowTemplate.Height = 24;
            this.dgvDogadaji.Size = new System.Drawing.Size(424, 245);
            this.dgvDogadaji.TabIndex = 0;
            this.dgvDogadaji.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDogadaji_CellClick);
            // 
            // txtNaziv
            // 
            this.txtNaziv.Location = new System.Drawing.Point(103, 12);
            this.txtNaziv.Name = "txtNaziv";
            this.txtNaziv.Size = new System.Drawing.Size(200, 22);
            this.txtNaziv.TabIndex = 1;
            // 
            // txtOpis
            // 
            this.txtOpis.Location = new System.Drawing.Point(106, 100);
            this.txtOpis.Multiline = true;
            this.txtOpis.Name = "txtOpis";
            this.txtOpis.Size = new System.Drawing.Size(197, 71);
            this.txtOpis.TabIndex = 2;
            // 
            // txtLokacija
            // 
            this.txtLokacija.Location = new System.Drawing.Point(103, 53);
            this.txtLokacija.Name = "txtLokacija";
            this.txtLokacija.Size = new System.Drawing.Size(200, 22);
            this.txtLokacija.TabIndex = 3;
            // 
            // dtpPocetak
            // 
            this.dtpPocetak.AllowDrop = true;
            this.dtpPocetak.CustomFormat = "dd.MM.yyyy HH:mm";
            this.dtpPocetak.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpPocetak.Location = new System.Drawing.Point(103, 194);
            this.dtpPocetak.Name = "dtpPocetak";
            this.dtpPocetak.Size = new System.Drawing.Size(200, 22);
            this.dtpPocetak.TabIndex = 4;
            // 
            // dtpZavrsetak
            // 
            this.dtpZavrsetak.CustomFormat = "dd.MM.yyyy HH:mm";
            this.dtpZavrsetak.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpZavrsetak.Location = new System.Drawing.Point(103, 235);
            this.dtpZavrsetak.Name = "dtpZavrsetak";
            this.dtpZavrsetak.Size = new System.Drawing.Size(200, 22);
            this.dtpZavrsetak.TabIndex = 5;
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(210, 334);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(93, 39);
            this.btnReset.TabIndex = 6;
            this.btnReset.Text = "Resetiraj";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnSpremi
            // 
            this.btnSpremi.Location = new System.Drawing.Point(12, 334);
            this.btnSpremi.Name = "btnSpremi";
            this.btnSpremi.Size = new System.Drawing.Size(93, 39);
            this.btnSpremi.TabIndex = 7;
            this.btnSpremi.Text = "Spremi";
            this.btnSpremi.UseVisualStyleBackColor = true;
            this.btnSpremi.Click += new System.EventHandler(this.btnSpremi_Click);
            // 
            // btnObrisi
            // 
            this.btnObrisi.Location = new System.Drawing.Point(791, 57);
            this.btnObrisi.Name = "btnObrisi";
            this.btnObrisi.Size = new System.Drawing.Size(98, 39);
            this.btnObrisi.TabIndex = 8;
            this.btnObrisi.Text = "Obriši";
            this.btnObrisi.UseVisualStyleBackColor = true;
            this.btnObrisi.Click += new System.EventHandler(this.btnObrisi_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(18, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(47, 16);
            this.label1.TabIndex = 9;
            this.label1.Text = "Naziv: ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(18, 56);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 16);
            this.label2.TabIndex = 10;
            this.label2.Text = "Lokacija:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(18, 100);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(38, 16);
            this.label3.TabIndex = 11;
            this.label3.Text = "Opis:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(18, 194);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(63, 16);
            this.label4.TabIndex = 12;
            this.label4.Text = "Početak: ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(18, 240);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(70, 16);
            this.label5.TabIndex = 13;
            this.label5.Text = "Završetak:";
            // 
            // txtBrojVolontera
            // 
            this.txtBrojVolontera.Location = new System.Drawing.Point(203, 281);
            this.txtBrojVolontera.Name = "txtBrojVolontera";
            this.txtBrojVolontera.Size = new System.Drawing.Size(100, 22);
            this.txtBrojVolontera.TabIndex = 14;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(18, 284);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(96, 16);
            this.label6.TabIndex = 15;
            this.label6.Text = "Broj volontera: ";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // btnIzvjestaj
            // 
            this.btnIzvjestaj.Location = new System.Drawing.Point(791, 12);
            this.btnIzvjestaj.Name = "btnIzvjestaj";
            this.btnIzvjestaj.Size = new System.Drawing.Size(98, 39);
            this.btnIzvjestaj.TabIndex = 16;
            this.btnIzvjestaj.Text = "Izvještaj";
            this.btnIzvjestaj.UseVisualStyleBackColor = true;
            this.btnIzvjestaj.Click += new System.EventHandler(this.btnIzvjestaj_Click);
            // 
            // txtPretragaLokacija
            // 
            this.txtPretragaLokacija.Location = new System.Drawing.Point(350, 306);
            this.txtPretragaLokacija.Name = "txtPretragaLokacija";
            this.txtPretragaLokacija.Size = new System.Drawing.Size(150, 22);
            this.txtPretragaLokacija.TabIndex = 0;
            // 
            // dtpPretragaDatum
            // 
            this.dtpPretragaDatum.CustomFormat = "MM/yyyy";
            this.dtpPretragaDatum.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpPretragaDatum.Location = new System.Drawing.Point(506, 306);
            this.dtpPretragaDatum.Name = "dtpPretragaDatum";
            this.dtpPretragaDatum.ShowUpDown = true;
            this.dtpPretragaDatum.Size = new System.Drawing.Size(150, 22);
            this.dtpPretragaDatum.TabIndex = 1;
            // 
            // btnFiltriraj
            // 
            this.btnFiltriraj.Location = new System.Drawing.Point(676, 273);
            this.btnFiltriraj.Name = "btnFiltriraj";
            this.btnFiltriraj.Size = new System.Drawing.Size(98, 39);
            this.btnFiltriraj.TabIndex = 2;
            this.btnFiltriraj.Text = "Filtriraj";
            this.btnFiltriraj.Click += new System.EventHandler(this.btnFiltriraj_Click);
            // 
            // btnOcistiFiltere
            // 
            this.btnOcistiFiltere.Location = new System.Drawing.Point(676, 334);
            this.btnOcistiFiltere.Name = "btnOcistiFiltere";
            this.btnOcistiFiltere.Size = new System.Drawing.Size(98, 39);
            this.btnOcistiFiltere.TabIndex = 0;
            this.btnOcistiFiltere.Text = "Očisti filtere";
            this.btnOcistiFiltere.Click += new System.EventHandler(this.btnOcistiFiltere_Click);
            // 
            // chkImaIzvjestaj
            // 
            this.chkImaIzvjestaj.AutoSize = true;
            this.chkImaIzvjestaj.Location = new System.Drawing.Point(350, 344);
            this.chkImaIzvjestaj.Name = "chkImaIzvjestaj";
            this.chkImaIzvjestaj.Size = new System.Drawing.Size(102, 20);
            this.chkImaIzvjestaj.TabIndex = 17;
            this.chkImaIzvjestaj.Text = "Ima izvještaj";
            this.chkImaIzvjestaj.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(347, 281);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(61, 16);
            this.label7.TabIndex = 18;
            this.label7.Text = "Lokacija:";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(503, 281);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(105, 16);
            this.label8.TabIndex = 19;
            this.label8.Text = "Mjesec i godina:";
            // 
            // FrmEvents
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(906, 399);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.chkImaIzvjestaj);
            this.Controls.Add(this.btnOcistiFiltere);
            this.Controls.Add(this.txtPretragaLokacija);
            this.Controls.Add(this.dtpPretragaDatum);
            this.Controls.Add(this.btnFiltriraj);
            this.Controls.Add(this.btnIzvjestaj);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtBrojVolontera);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnObrisi);
            this.Controls.Add(this.btnSpremi);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.dtpZavrsetak);
            this.Controls.Add(this.dtpPocetak);
            this.Controls.Add(this.txtLokacija);
            this.Controls.Add(this.txtOpis);
            this.Controls.Add(this.txtNaziv);
            this.Controls.Add(this.dgvDogadaji);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FrmEvents";
            this.Text = "Uređivanje događaja";
            this.Load += new System.EventHandler(this.FrmEvents_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDogadaji)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvDogadaji;
        private System.Windows.Forms.TextBox txtNaziv;
        private System.Windows.Forms.TextBox txtOpis;
        private System.Windows.Forms.TextBox txtLokacija;
        private System.Windows.Forms.DateTimePicker dtpPocetak;
        private System.Windows.Forms.DateTimePicker dtpZavrsetak;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnSpremi;
        private System.Windows.Forms.Button btnObrisi;
        private System.Windows.Forms.Button btnIzvjestaj;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtBrojVolontera;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtPretragaLokacija;
        private System.Windows.Forms.DateTimePicker dtpPretragaDatum;
        private System.Windows.Forms.Button btnFiltriraj;
        private System.Windows.Forms.Button btnOcistiFiltere;
        private System.Windows.Forms.CheckBox chkImaIzvjestaj;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
    }
}