namespace EGestion
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelContainer;
        private System.Windows.Forms.Button btnProduits;
        private System.Windows.Forms.Button btnVentes;
        private System.Windows.Forms.Button btnClients;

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
            this.components = new System.ComponentModel.Container();

            // --- Panel principal ---
            this.panelContainer = new Panel();
            this.panelContainer.Location = new Point(150, 0);
            this.panelContainer.Size = new Size(this.ClientSize.Width - 150, this.ClientSize.Height);
            this.panelContainer.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.Controls.Add(this.panelContainer);

            // --- Bouton Produits ---
            this.btnProduits = new System.Windows.Forms.Button();
            this.btnProduits.Text = "Produits";
            this.btnProduits.Location = new System.Drawing.Point(10, 20);
            this.btnProduits.Size = new System.Drawing.Size(130, 40);
            this.btnProduits.Click += new System.EventHandler(this.btnProduits_Click);

            // --- Bouton Ventes ---
            this.btnVentes = new System.Windows.Forms.Button();
            this.btnVentes.Text = "Ventes";
            this.btnVentes.Location = new System.Drawing.Point(10, 70);
            this.btnVentes.Size = new System.Drawing.Size(130, 40);
            this.btnVentes.Click += new System.EventHandler(this.btnVentes_Click);

            // --- Bouton Clients ---
            this.btnClients = new System.Windows.Forms.Button();
            this.btnClients.Text = "Clients";
            this.btnClients.Location = new System.Drawing.Point(10, 120);
            this.btnClients.Size = new System.Drawing.Size(130, 40);
            this.btnClients.Click += new System.EventHandler(this.btnClients_Click);

            // --- Form ---
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Text = "EGestion Dashboard";

            // Ajouter tous les contrôles au formulaire
            this.Controls.Add(this.panelContainer);
            this.Controls.Add(this.btnProduits);
            this.Controls.Add(this.btnVentes);
            this.Controls.Add(this.btnClients);
        }

        #endregion
    }
}
