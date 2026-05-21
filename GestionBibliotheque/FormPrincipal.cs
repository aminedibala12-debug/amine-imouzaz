using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;

namespace GestionBibliotheque
{
    /// <summary>
    /// VERSION 4 — Application Windows Forms — THÈME VIOLET / BORDEAUX
    /// Palette : fond lavande #F3E5F5, header #4A148C, accent violet #6A1B9A / #9C27B0,
    /// bouton rouge #B71C1C, texte #370B64, lavande clair #E1BEE7
    /// </summary>
    public partial class FormPrincipal : Form
    {
        private List<Livre> listeLivres = new List<Livre>();
        private int prochainId = 1;
        private Livre livreSelectionne = null;

        // Couleurs du thème Violet / Bordeaux
        private readonly Color CHeader = Color.FromArgb(74, 20, 140);   // #4A148C
        private readonly Color CFormBg = Color.FromArgb(243, 229, 245); // #F3E5F5
        private readonly Color CLavande = Color.FromArgb(225, 190, 231); // #E1BEE7
        private readonly Color CVioletDark = Color.FromArgb(106, 27, 154);  // #6A1B9A
        private readonly Color CVioletMid = Color.FromArgb(156, 39, 176);  // #9C27B0
        private readonly Color CTextDark = Color.FromArgb(55, 15, 100);   // #370B64
        private readonly Color CBordeaux = Color.FromArgb(183, 28, 28);   // #B71C1C
        private readonly Color CGridLine = Color.FromArgb(206, 147, 216); // #CE93D8

        public FormPrincipal()
        {
            InitializeComponent();
            ConfigurerDataGridView();
            AppliquerThemeDataGridView();
            cmbFiltreType.SelectedIndex = 0;
            cmbCategorie.SelectedIndex = 0;
            ActualiserStatut();
        }

        /// <summary>
        /// Configure les colonnes du DataGridView
        /// </summary>
        private void ConfigurerDataGridView()
        {
            dgvLivres.Columns.Clear();
            dgvLivres.AutoGenerateColumns = false;

            dgvLivres.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "IdLivre", HeaderText = "ID", Width = 50 });
            dgvLivres.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Titre", HeaderText = "Titre", Width = 200 });
            dgvLivres.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Auteur", HeaderText = "Auteur", Width = 150 });
            dgvLivres.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "AnneePublication", HeaderText = "Année", Width = 60 });
            dgvLivres.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Editeur", HeaderText = "Éditeur", Width = 130 });
            dgvLivres.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ISBN", HeaderText = "ISBN", Width = 130 });
            dgvLivres.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Categorie", HeaderText = "Catégorie", Width = 100 });
            dgvLivres.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DisponibiliteTexte", HeaderText = "Disponibilité", Width = 100 });
        }

        /// <summary>
        /// Applique le thème violet au DataGridView
        /// </summary>
        private void AppliquerThemeDataGridView()
        {
            dgvLivres.EnableHeadersVisualStyles = false;
            dgvLivres.ColumnHeadersDefaultCellStyle.BackColor = CHeader;
            dgvLivres.ColumnHeadersDefaultCellStyle.ForeColor = CLavande;
            dgvLivres.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvLivres.ColumnHeadersDefaultCellStyle.SelectionBackColor = CHeader;

            dgvLivres.DefaultCellStyle.BackColor = Color.White;
            dgvLivres.DefaultCellStyle.ForeColor = CTextDark;
            dgvLivres.DefaultCellStyle.SelectionBackColor = CLavande;
            dgvLivres.DefaultCellStyle.SelectionForeColor = CHeader;
            dgvLivres.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvLivres.RowTemplate.Height = 30;
            dgvLivres.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 240, 250);
        }

        private void RafraichirGrille(List<Livre> livres = null)
        {
            var source = livres ?? listeLivres;
            dgvLivres.DataSource = source.Select(l => new
            {
                l.IdLivre,
                l.Titre,
                l.Auteur,
                l.AnneePublication,
                l.Editeur,
                l.ISBN,
                l.Categorie,
                DisponibiliteTexte = l.DisponibiliteTexte()
            }).ToList();
            dgvLivres.Refresh();
            ActualiserStatut();
        }

        private void ActualiserStatut()
        {
            int total = listeLivres.Count;
            int dispos = listeLivres.Count(l => l.Disponibilite);
            toolStripStatusLabel.Text = $"Prêt — {total} livre(s) | {dispos} disponible(s) | {total - dispos} emprunté(s)";
        }

        // =================================================================
        // 1. CRÉER UN LIVRE
        // =================================================================
        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitre.Text))
            { MessageBox.Show("Le champ Titre est obligatoire.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (string.IsNullOrWhiteSpace(txtAuteur.Text))
            { MessageBox.Show("Le champ Auteur est obligatoire.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (!int.TryParse(txtAnnee.Text, out int annee) || annee < 0)
            { MessageBox.Show("Année invalide.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (string.IsNullOrWhiteSpace(txtISBN.Text))
            { MessageBox.Show("Le champ ISBN est obligatoire.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (listeLivres.Any(l => l.ISBN.Equals(txtISBN.Text.Trim(), StringComparison.OrdinalIgnoreCase)))
            { MessageBox.Show("Un livre avec cet ISBN existe déjà !", "Doublon", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }

            Livre nouveau = new Livre(prochainId++, txtTitre.Text.Trim(), txtAuteur.Text.Trim(),
                annee, txtEditeur.Text.Trim(), txtISBN.Text.Trim(),
                cmbCategorie.SelectedItem?.ToString() ?? "Autre", chkDisponibilite.Checked);
            listeLivres.Add(nouveau);
            RafraichirGrille();
            ReinitialiserChamps();
            MessageBox.Show($"Livre ajouté ! ID : {nouveau.IdLivre}", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // =================================================================
        // 2. MODIFIER UN LIVRE
        // =================================================================
        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (livreSelectionne == null) return;
            if (string.IsNullOrWhiteSpace(txtTitre.Text))
            { MessageBox.Show("Le champ Titre est obligatoire.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (!int.TryParse(txtAnnee.Text, out int annee) || annee < 0)
            { MessageBox.Show("Année invalide.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (listeLivres.Any(l => l.IdLivre != livreSelectionne.IdLivre && l.ISBN.Equals(txtISBN.Text.Trim(), StringComparison.OrdinalIgnoreCase)))
            { MessageBox.Show("ISBN déjà utilisé par un autre livre !", "Doublon", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }

            livreSelectionne.Titre = txtTitre.Text.Trim();
            livreSelectionne.Auteur = txtAuteur.Text.Trim();
            livreSelectionne.AnneePublication = annee;
            livreSelectionne.Editeur = txtEditeur.Text.Trim();
            livreSelectionne.ISBN = txtISBN.Text.Trim();
            livreSelectionne.Categorie = cmbCategorie.SelectedItem?.ToString() ?? "Autre";
            livreSelectionne.Disponibilite = chkDisponibilite.Checked;

            RafraichirGrille();
            ReinitialiserChamps();
            MessageBox.Show("Livre modifié avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // =================================================================
        // 3. SUPPRIMER UN LIVRE
        // =================================================================
        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (livreSelectionne == null) return;
            if (MessageBox.Show($"Supprimer : {livreSelectionne.Titre} ?", "Confirmation",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                listeLivres.Remove(livreSelectionne);
                RafraichirGrille();
                ReinitialiserChamps();
                MessageBox.Show("Livre supprimé !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // =================================================================
        // 4. FILTRE / RECHERCHE
        // =================================================================
        private void btnFiltrer_Click(object sender, EventArgs e)
        {
            if (cmbFiltreType.SelectedIndex < 0) return;
            string type = cmbFiltreType.SelectedItem.ToString();
            List<Livre> resultats = new List<Livre>();

            switch (type)
            {
                case "Titre":
                    string t = txtFiltre.Text.Trim().ToLower();
                    resultats = listeLivres.Where(l => l.Titre.ToLower().Contains(t)).ToList(); break;
                case "Auteur":
                    string a = txtFiltre.Text.Trim().ToLower();
                    resultats = listeLivres.Where(l => l.Auteur.ToLower().Contains(a)).ToList(); break;
                case "Disponibles":
                    resultats = listeLivres.Where(l => l.Disponibilite).ToList(); break;
                case "Empruntés":
                    resultats = listeLivres.Where(l => !l.Disponibilite).ToList(); break;
            }
            RafraichirGrille(resultats);
        }

        private void btnToutAfficher_Click(object sender, EventArgs e)
        {
            txtFiltre.Clear();
            RafraichirGrille();
        }

        // =================================================================
        // SÉLECTION DANS LE DATAGRIDVIEW
        // =================================================================
        private void dgvLivres_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            int id = Convert.ToInt32(dgvLivres.Rows[e.RowIndex].Cells[0].Value);
            livreSelectionne = listeLivres.FirstOrDefault(l => l.IdLivre == id);
            if (livreSelectionne != null)
            {
                txtIdLivre.Text = livreSelectionne.IdLivre.ToString();
                txtTitre.Text = livreSelectionne.Titre;
                txtAuteur.Text = livreSelectionne.Auteur;
                txtAnnee.Text = livreSelectionne.AnneePublication.ToString();
                txtEditeur.Text = livreSelectionne.Editeur;
                txtISBN.Text = livreSelectionne.ISBN;
                cmbCategorie.SelectedItem = livreSelectionne.Categorie;
                chkDisponibilite.Checked = livreSelectionne.Disponibilite;
                btnModifier.Enabled = true;
                btnSupprimer.Enabled = true;
            }
        }

        private void btnNouveau_Click(object sender, EventArgs e) => ReinitialiserChamps();

        private void ReinitialiserChamps()
        {
            livreSelectionne = null;
            txtIdLivre.Clear(); txtTitre.Clear(); txtAuteur.Clear();
            txtAnnee.Clear(); txtEditeur.Clear(); txtISBN.Clear();
            cmbCategorie.SelectedIndex = 0;
            chkDisponibilite.Checked = true;
            btnModifier.Enabled = false;
            btnSupprimer.Enabled = false;
            txtTitre.Focus();
        }

        private void lblAuteur_Click(object sender, EventArgs e)
        {

        }

        private void txtIdLivre_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
