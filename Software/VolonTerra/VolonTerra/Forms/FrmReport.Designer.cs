namespace VolonTerra.Forms
{
    partial class FrmReport
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtNaziv = new System.Windows.Forms.TextBox();
            this.txtLokacija = new System.Windows.Forms.TextBox();
            this.txtOpis = new System.Windows.Forms.TextBox();
            this.txtPocetak = new System.Windows.Forms.TextBox();
            this.txtZavrsetak = new System.Windows.Forms.TextBox();
            this.txtBroj = new System.Windows.Forms.TextBox();
            this.txtPrijavljeno = new System.Windows.Forms.TextBox();
            this.txtOdradjeno = new System.Windows.Forms.TextBox();
            this.txtPostotak = new System.Windows.Forms.TextBox();
            this.dgvVolonteri = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVolonteri)).BeginInit();
            this.SuspendLayout();
            // 
            // txtNaziv
            // 
            this.txtNaziv.Location = new System.Drawing.Point(25, 32);
            this.txtNaziv.Name = "txtNaziv";
            this.txtNaziv.ReadOnly = true;
            this.txtNaziv.Size = new System.Drawing.Size(229, 22);
            this.txtNaziv.TabIndex = 0;
            // 
            // txtLokacija
            // 
            this.txtLokacija.Location = new System.Drawing.Point(25, 60);
            this.txtLokacija.Name = "txtLokacija";
            this.txtLokacija.ReadOnly = true;
            this.txtLokacija.Size = new System.Drawing.Size(229, 22);
            this.txtLokacija.TabIndex = 1;
            // 
            // txtOpis
            // 
            this.txtOpis.Location = new System.Drawing.Point(25, 107);
            this.txtOpis.Multiline = true;
            this.txtOpis.Name = "txtOpis";
            this.txtOpis.ReadOnly = true;
            this.txtOpis.Size = new System.Drawing.Size(229, 97);
            this.txtOpis.TabIndex = 2;
            // 
            // txtPocetak
            // 
            this.txtPocetak.Location = new System.Drawing.Point(25, 224);
            this.txtPocetak.Name = "txtPocetak";
            this.txtPocetak.ReadOnly = true;
            this.txtPocetak.Size = new System.Drawing.Size(229, 22);
            this.txtPocetak.TabIndex = 3;
            // 
            // txtZavrsetak
            // 
            this.txtZavrsetak.Location = new System.Drawing.Point(25, 252);
            this.txtZavrsetak.Name = "txtZavrsetak";
            this.txtZavrsetak.ReadOnly = true;
            this.txtZavrsetak.Size = new System.Drawing.Size(229, 22);
            this.txtZavrsetak.TabIndex = 4;
            // 
            // txtBroj
            // 
            this.txtBroj.Location = new System.Drawing.Point(167, 294);
            this.txtBroj.Name = "txtBroj";
            this.txtBroj.ReadOnly = true;
            this.txtBroj.Size = new System.Drawing.Size(87, 22);
            this.txtBroj.TabIndex = 5;
            // 
            // txtPrijavljeno
            // 
            this.txtPrijavljeno.Location = new System.Drawing.Point(167, 322);
            this.txtPrijavljeno.Name = "txtPrijavljeno";
            this.txtPrijavljeno.ReadOnly = true;
            this.txtPrijavljeno.Size = new System.Drawing.Size(87, 22);
            this.txtPrijavljeno.TabIndex = 6;
            // 
            // txtOdradjeno
            // 
            this.txtOdradjeno.Location = new System.Drawing.Point(167, 350);
            this.txtOdradjeno.Name = "txtOdradjeno";
            this.txtOdradjeno.ReadOnly = true;
            this.txtOdradjeno.Size = new System.Drawing.Size(87, 22);
            this.txtOdradjeno.TabIndex = 7;
            // 
            // txtPostotak
            // 
            this.txtPostotak.Location = new System.Drawing.Point(167, 378);
            this.txtPostotak.Name = "txtPostotak";
            this.txtPostotak.ReadOnly = true;
            this.txtPostotak.Size = new System.Drawing.Size(87, 22);
            this.txtPostotak.TabIndex = 8;
            // 
            // dgvVolonteri
            // 
            this.dgvVolonteri.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVolonteri.Location = new System.Drawing.Point(283, 32);
            this.dgvVolonteri.Name = "dgvVolonteri";
            this.dgvVolonteri.RowHeadersWidth = 51;
            this.dgvVolonteri.RowTemplate.Height = 24;
            this.dgvVolonteri.Size = new System.Drawing.Size(505, 368);
            this.dgvVolonteri.TabIndex = 9;
            // 
            // FrmReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvVolonteri);
            this.Controls.Add(this.txtPostotak);
            this.Controls.Add(this.txtOdradjeno);
            this.Controls.Add(this.txtPrijavljeno);
            this.Controls.Add(this.txtBroj);
            this.Controls.Add(this.txtZavrsetak);
            this.Controls.Add(this.txtPocetak);
            this.Controls.Add(this.txtOpis);
            this.Controls.Add(this.txtLokacija);
            this.Controls.Add(this.txtNaziv);
            this.Name = "FrmReport";
            this.Text = "FrmReport";
            ((System.ComponentModel.ISupportInitialize)(this.dgvVolonteri)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtNaziv;
        private System.Windows.Forms.TextBox txtLokacija;
        private System.Windows.Forms.TextBox txtOpis;
        private System.Windows.Forms.TextBox txtPocetak;
        private System.Windows.Forms.TextBox txtZavrsetak;
        private System.Windows.Forms.TextBox txtBroj;
        private System.Windows.Forms.TextBox txtPrijavljeno;
        private System.Windows.Forms.TextBox txtOdradjeno;
        private System.Windows.Forms.TextBox txtPostotak;
        private System.Windows.Forms.DataGridView dgvVolonteri;
    }
}