using System;
using System.Windows.Forms;
using EGestion.Forms;

namespace EGestion
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Méthode pour charger dynamiquement un UserControl
        public void LoadPage(UserControl uc)
        {
            // Supprime tous les anciens contrôles (s’il y en a)
            this.panelContainer.Controls.Clear();

            // Remplit le panel avec le UserControl
            uc.Dock = DockStyle.Fill;
            this.panelContainer.Controls.Add(uc);
            uc.BringToFront();
        }

        private void btnProduits_Click(object sender, EventArgs e)
        {
            LoadPage(new ProduitForm());
        }

        private void btnVentes_Click(object sender, EventArgs e)
        {
            // Ici tu peux charger un autre UserControl comme VentesForm
            MessageBox.Show("Page Ventes non encore implémentée !");
        }

        private void btnClients_Click(object sender, EventArgs e)
        {
            // Ici tu peux charger un autre UserControl comme ClientsForm
            MessageBox.Show("Page Clients non encore implémentée !");
        }
    }
}
