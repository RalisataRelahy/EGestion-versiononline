using EGestion.Models;
using EGestion.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace EGestion.Forms
{
    public partial class ProduitForm : UserControl
    {
        ProduitManager produitService;
        DataGridView dataGridviewProduit;
        System.Windows.Forms.Button btnAjout;
        TableLayoutPanel panelBottom;
        TableLayoutPanel mainLayout;
        System.Windows.Forms.Button btnSupprimer;


        public ProduitForm()
        {
            this.produitService = new ProduitManager();
            this.dataGridviewProduit = new DataGridView();
            this.btnAjout = new System.Windows.Forms.Button();
            this.panelBottom = new TableLayoutPanel();
            this.btnSupprimer = new System.Windows.Forms.Button();
            this.mainLayout = new TableLayoutPanel();
            InitializeComponent();
            ChargerProduits();
        }

        private void InitializeComponent()
        {
            // Configuration du TableLayoutPanel pour le layout responsive
            mainLayout.Dock = DockStyle.Fill;
            mainLayout.RowCount = 2;
            mainLayout.ColumnCount = 1;
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));

            // DataGridView avec style moderne
            dataGridviewProduit.Dock = DockStyle.Fill;
            dataGridviewProduit.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridviewProduit.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridviewProduit.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridviewProduit.MultiSelect = false;
            dataGridviewProduit.BackgroundColor = Color.White;
            dataGridviewProduit.BorderStyle = BorderStyle.None;
            dataGridviewProduit.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridviewProduit.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridviewProduit.EnableHeadersVisualStyles = false;

            // Style de l'en-tête
            dataGridviewProduit.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            dataGridviewProduit.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridviewProduit.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridviewProduit.ColumnHeadersDefaultCellStyle.Padding = new Padding(10);
            dataGridviewProduit.ColumnHeadersHeight = 45;

            // Style des cellules
            dataGridviewProduit.DefaultCellStyle.BackColor = Color.White;
            dataGridviewProduit.DefaultCellStyle.ForeColor = Color.FromArgb(44, 62, 80);
            dataGridviewProduit.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dataGridviewProduit.DefaultCellStyle.SelectionBackColor = Color.FromArgb(41, 128, 185);
            dataGridviewProduit.DefaultCellStyle.SelectionForeColor = Color.White;
            dataGridviewProduit.DefaultCellStyle.Padding = new Padding(8);
            dataGridviewProduit.RowTemplate.Height = 40;
            dataGridviewProduit.ReadOnly = true;
            dataGridviewProduit.AllowUserToAddRows = false;
            dataGridviewProduit.AllowUserToDeleteRows = false;
            dataGridviewProduit.AllowUserToResizeRows = false;
            dataGridviewProduit.AllowUserToResizeColumns = false;
            dataGridviewProduit.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);
            dataGridviewProduit.GridColor = Color.FromArgb(230, 235, 240);

            // Panel pour les boutons avec padding
            panelBottom.Dock = DockStyle.Fill;
            panelBottom.BackColor = Color.FromArgb(236, 240, 241);
            panelBottom.Padding = new Padding(10);
            panelBottom.ColumnCount = 3;
            panelBottom.RowCount = 1;
            panelBottom.ColumnStyles.Clear();
            panelBottom.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize)); // Bouton Supprimer
            panelBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 10F)); // Espacement
            panelBottom.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize)); // Bouton Ajouter

            // Button Supprimer stylisé
            btnSupprimer.Text = "❌ Supprimer";
            btnSupprimer.Size = new Size(150, 40);
            btnSupprimer.Anchor = AnchorStyles.Left;
            btnSupprimer.BackColor = Color.FromArgb(231, 76, 60);
            btnSupprimer.ForeColor = Color.White;
            btnSupprimer.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSupprimer.FlatStyle = FlatStyle.Flat;
            btnSupprimer.FlatAppearance.BorderSize = 0;
            btnSupprimer.Cursor = Cursors.Hand;
            btnSupprimer.FlatAppearance.MouseOverBackColor = Color.FromArgb(192, 57, 43);
            btnSupprimer.FlatAppearance.MouseDownBackColor = Color.FromArgb(160, 40, 30);
            btnSupprimer.Click += BtnSupprimer_Click;

            // Button Ajout stylisé
            btnAjout.Text = "➕ Ajouter Produit";
            btnAjout.Size = new Size(150, 40);
            btnAjout.Anchor = AnchorStyles.Left;
            btnAjout.BackColor = Color.FromArgb(46, 204, 113);
            btnAjout.ForeColor = Color.White;
            btnAjout.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAjout.FlatStyle = FlatStyle.Flat;
            btnAjout.FlatAppearance.BorderSize = 0;
            btnAjout.Cursor = Cursors.Hand;
            btnAjout.FlatAppearance.MouseOverBackColor = Color.FromArgb(39, 174, 96);
            btnAjout.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 140, 75);
            btnAjout.Click += BtnAjout_Click;

            // Événement de redimensionnement pour responsiveness
            this.Resize += ProduitForm_Resize;

            // Ajout des boutons au panel
            panelBottom.Controls.Add(btnSupprimer, 0, 0);
            panelBottom.Controls.Add(btnAjout, 2, 0);

            // Ajout au layout principal
            mainLayout.Controls.Add(dataGridviewProduit, 0, 0);
            mainLayout.Controls.Add(panelBottom, 0, 1);

            // Ajouter le layout au UserControl
            Controls.Add(mainLayout);

            // Taille initiale et minimale
            this.Size = new Size(800, 500);
            this.MinimumSize = new Size(400, 300);
            this.BackColor = Color.White;
        }

        private void ProduitForm_Resize(object sender, EventArgs e)
        {
            // Ajuster la taille et le texte des boutons selon la largeur
            if (this.Width < 600)
            {
                btnAjout.Text = "➕ Ajouter";
                btnAjout.Width = 100;
                btnSupprimer.Text = "❌";
                btnSupprimer.Width = 50;
            }
            else if (this.Width < 800)
            {
                btnAjout.Text = "➕ Ajouter";
                btnAjout.Width = 120;
                btnSupprimer.Text = "❌ Suppr.";
                btnSupprimer.Width = 100;
            }
            else
            {
                btnAjout.Text = "➕ Ajouter Produit";
                btnAjout.Width = 150;
                btnSupprimer.Text = "❌ Supprimer";
                btnSupprimer.Width = 150;
            }
        }

        private void ChargerProduits()
        {
            var produits = produitService.ListerProduit();
            dataGridviewProduit.DataSource = null;
            dataGridviewProduit.DataSource = produits;

            // Renommer manuellement les colonnes
            if (dataGridviewProduit.Columns.Count > 0)
            {
                if (dataGridviewProduit.Columns["Id"] != null)
                    dataGridviewProduit.Columns["Id"].HeaderText = "ID";

                if (dataGridviewProduit.Columns["Nom"] != null)
                    dataGridviewProduit.Columns["Nom"].HeaderText = "Nom du Produit";

                if (dataGridviewProduit.Columns["PrixVente"] != null)
                    dataGridviewProduit.Columns["PrixVente"].HeaderText = "Prix de Vente";

                if (dataGridviewProduit.Columns["PrixAchat"] != null)
                    dataGridviewProduit.Columns["PrixAchat"].HeaderText = "Prix d'Achat";

                if (dataGridviewProduit.Columns["Unite"] != null)
                    dataGridviewProduit.Columns["Unite"].HeaderText = "Unité";

                if (dataGridviewProduit.Columns["Quantite"] != null)
                    dataGridviewProduit.Columns["Quantite"].HeaderText = "Quantité";

                if (dataGridviewProduit.Columns["DateAjout"] != null)
                    dataGridviewProduit.Columns["DateAjout"].HeaderText = "Date d'Ajout/Modification";

                if (dataGridviewProduit.Columns["IdCat"] != null)
                    dataGridviewProduit.Columns["IdCat"].Visible = false;

                if (dataGridviewProduit.Columns["NomCategorie"] != null)
                    dataGridviewProduit.Columns["NomCategorie"].HeaderText = "Categorie";
            }
        }
        
        public List<string> LoadAllNameCategorie()
        {
            List<Categorie> cat = produitService.ListerCategorie();

            List<string> nc = new List<string>();
            foreach(var n in cat)
            {
                nc.Add(n.NomCategorie);
            }
            return nc;
            
        }
        public int GetIdOfCat(string nm)
        {
            List<Categorie> cat = produitService.ListerCategorie();

            foreach (var c in cat)
            {
                if (c.NomCategorie == nm)
                {
                    return c.idCat; // retourne dès qu’on trouve
                }
            }

            // Si on ne trouve rien, on peut renvoyer -1 ou lever une exception
            return -1;
        }

        private void BtnAjout_Click(object sender, EventArgs e)
        {
            using (Form form = new Form())
            {
                form.Text = "Ajouter un Produit";
                form.Size = new Size(450, 500);
                form.StartPosition = FormStartPosition.CenterParent;
                form.BackColor = Color.White;
                form.FormBorderStyle = FormBorderStyle.FixedDialog;
                form.MaximizeBox = false;
                form.MinimizeBox = false;

                TableLayoutPanel formLayout = new TableLayoutPanel();
                formLayout.Dock = DockStyle.Fill;
                formLayout.Padding = new Padding(20);
                formLayout.ColumnCount = 1;
                formLayout.RowCount = 8;
                formLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

                for (int i = 0; i < 6; i++)
                    formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
                formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 10F)); // Espace
                formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F)); // Bouton

                // Style pour les contrôles
                Font txtFont = new Font("Segoe UI", 10F);

                System.Windows.Forms.TextBox txtNom = CreateStyledTextBox("Nom du produit", txtFont);
                System.Windows.Forms.TextBox txtPrixVente = CreateStyledTextBox("Prix de vente", txtFont);
                System.Windows.Forms.TextBox txtPrixAchat = CreateStyledTextBox("Prix d'achat", txtFont);
                System.Windows.Forms.TextBox txtUnite = CreateStyledTextBox("Unité", txtFont);
                System.Windows.Forms.TextBox txtQuantite = CreateStyledTextBox("Quantité", txtFont);

                // ComboBox pour les catégories
                System.Windows.Forms.ComboBox cmbCategorie = new System.Windows.Forms.ComboBox();
                cmbCategorie.Dock = DockStyle.Fill;
                cmbCategorie.Font = txtFont;
                cmbCategorie.DropDownStyle = ComboBoxStyle.DropDownList;
                cmbCategorie.Margin = new Padding(0, 5, 0, 5);
                cmbCategorie.Height = 35;
                var categories = produitService.ListerCategorie();
                // Charger les catégories
                //cmbCategorie.Items.AddRange(LoadAllNameCategorie().ToArray());
                cmbCategorie.DataSource = categories;
                cmbCategorie.DisplayMember = "NomCategorie"; // ce que l’utilisateur voit
                cmbCategorie.ValueMember = "idCat";    // ce qu’on récupère

                // Sélectionner la première catégorie si la liste n'est pas vide
                if (cmbCategorie.Items.Count > 0)
                    cmbCategorie.SelectedIndex = 0;


                // Button Enregistrer stylisé
                System.Windows.Forms.Button btnSave = new System.Windows.Forms.Button();
                btnSave.Text = "Enregistrer";
                btnSave.Dock = DockStyle.Fill;
                btnSave.Height = 45;
                btnSave.BackColor = Color.FromArgb(52, 152, 219);
                btnSave.ForeColor = Color.White;
                btnSave.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                btnSave.FlatStyle = FlatStyle.Flat;
                btnSave.FlatAppearance.BorderSize = 0;
                btnSave.Cursor = Cursors.Hand;
                btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(41, 128, 185);
                btnSave.Margin = new Padding(0, 10, 0, 0);

                btnSave.Click += (s, ev) =>
                {
                    try
                    {
                        // Validation des champs
                        if (string.IsNullOrWhiteSpace(txtNom.Text))
                        {
                            MessageBox.Show("Le nom du produit est obligatoire.", "Champ requis",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        string nom = txtNom.Text.Trim();
                        int pv = int.Parse(txtPrixVente.Text);
                        int pa = int.Parse(txtPrixAchat.Text);
                        string unite = txtUnite.Text.Trim();
                        int q = int.Parse(txtQuantite.Text);
                        int idCategorie = (int)cmbCategorie.SelectedValue;


                        produitService.AddProduct(new Produit(nom, pv, pa, unite, q, DateTime.Now, idCategorie));
                        ChargerProduits();
                        form.Close();
                        MessageBox.Show("Produit ajouté avec succès!", "Succès",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (FormatException)
                    {
                        MessageBox.Show("Veuillez entrer des valeurs numériques valides pour les prix et la quantité.",
                            "Erreur de saisie", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erreur: " + ex.Message, "Erreur",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                formLayout.Controls.Add(txtNom, 0, 0);
                formLayout.Controls.Add(txtPrixVente, 0, 1);
                formLayout.Controls.Add(txtPrixAchat, 0, 2);
                formLayout.Controls.Add(txtUnite, 0, 3);
                formLayout.Controls.Add(txtQuantite, 0, 4);
                formLayout.Controls.Add(cmbCategorie, 0, 5);
                formLayout.Controls.Add(btnSave, 0, 7);

                form.Controls.Add(formLayout);
                form.ShowDialog();
            }
        }

        private void BtnSupprimer_Click(object sender, EventArgs e)
        {
            if (dataGridviewProduit.SelectedRows.Count > 0)
            {
                try
                {
                    // Récupérer l'ID du produit sélectionné
                    // Note: Vérifiez le nom exact de la colonne dans votre base de données
                    var idCell = dataGridviewProduit.SelectedRows[0].Cells["Id"];
                    if (idCell == null || idCell.Value == null)
                    {
                        MessageBox.Show("Impossible de récupérer l'ID du produit.", "Erreur",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    int idProduit = Convert.ToInt32(idCell.Value);

                    // Confirmation
                    var result = MessageBox.Show("Voulez-vous vraiment supprimer ce produit ?",
                        "Confirmation de suppression",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        produitService.SupprimerProduit(idProduit);
                        ChargerProduits();
                        MessageBox.Show("Produit supprimé avec succès!", "Succès",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors de la suppression: " + ex.Message, "Erreur",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner une ligne à supprimer!", "Sélection requise",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private System.Windows.Forms.TextBox CreateStyledTextBox(string placeholder, Font font)
        {
            System.Windows.Forms.TextBox txt = new System.Windows.Forms.TextBox();
            txt.PlaceholderText = placeholder;
            txt.Dock = DockStyle.Fill;
            txt.Font = font;
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Margin = new Padding(0, 5, 0, 5);
            txt.Height = 35;
            return txt;
        }
    }
}