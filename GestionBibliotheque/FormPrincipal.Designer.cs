namespace GestionBibliotheque
{
    partial class FormPrincipal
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

        #region Code généré par le Concepteur Windows Form

        private void InitializeComponent()
        {
            panelHeader = new Panel();
            lblTitreApp = new Label();
            panelFormulaire = new Panel();
            lblIdLivre = new Label();
            txtIdLivre = new TextBox();
            lblTitre = new Label();
            txtTitre = new TextBox();
            lblAuteur = new Label();
            txtAuteur = new TextBox();
            lblAnnee = new Label();
            txtAnnee = new TextBox();
            lblEditeur = new Label();
            txtEditeur = new TextBox();
            lblISBN = new Label();
            txtISBN = new TextBox();
            lblCategorie = new Label();
            cmbCategorie = new ComboBox();
            lblDisponibilite = new Label();
            chkDisponibilite = new CheckBox();
            btnAjouter = new Button();
            btnModifier = new Button();
            btnSupprimer = new Button();
            btnNouveau = new Button();
            panelFiltre = new Panel();
            lblFiltrePar = new Label();
            cmbFiltreType = new ComboBox();
            txtFiltre = new TextBox();
            btnFiltrer = new Button();
            btnToutAfficher = new Button();
            dgvLivres = new DataGridView();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel = new ToolStripStatusLabel();
            panelHeader.SuspendLayout();
            panelFormulaire.SuspendLayout();
            panelFiltre.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLivres).BeginInit();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.Black;
            panelHeader.Controls.Add(lblTitreApp);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Margin = new Padding(4, 5, 4, 5);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1457, 100);
            panelHeader.TabIndex = 0;
            // 
            // lblTitreApp
            // 
            lblTitreApp.AutoSize = true;
            lblTitreApp.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitreApp.ForeColor = Color.FromArgb(225, 190, 231);
            lblTitreApp.Location = new Point(36, 23);
            lblTitreApp.Margin = new Padding(4, 0, 4, 0);
            lblTitreApp.Name = "lblTitreApp";
            lblTitreApp.Size = new Size(594, 48);
            lblTitreApp.TabIndex = 0;
            lblTitreApp.Text = "Gestion des Livres — Bibliothèque";
            // 
            // panelFormulaire
            // 
            panelFormulaire.BackColor = Color.Black;
            panelFormulaire.Controls.Add(lblIdLivre);
            panelFormulaire.Controls.Add(txtIdLivre);
            panelFormulaire.Controls.Add(lblTitre);
            panelFormulaire.Controls.Add(txtTitre);
            panelFormulaire.Controls.Add(lblAuteur);
            panelFormulaire.Controls.Add(txtAuteur);
            panelFormulaire.Controls.Add(lblAnnee);
            panelFormulaire.Controls.Add(txtAnnee);
            panelFormulaire.Controls.Add(lblEditeur);
            panelFormulaire.Controls.Add(txtEditeur);
            panelFormulaire.Controls.Add(lblISBN);
            panelFormulaire.Controls.Add(txtISBN);
            panelFormulaire.Controls.Add(lblCategorie);
            panelFormulaire.Controls.Add(cmbCategorie);
            panelFormulaire.Controls.Add(lblDisponibilite);
            panelFormulaire.Controls.Add(chkDisponibilite);
            panelFormulaire.Controls.Add(btnAjouter);
            panelFormulaire.Controls.Add(btnModifier);
            panelFormulaire.Controls.Add(btnSupprimer);
            panelFormulaire.Controls.Add(btnNouveau);
            panelFormulaire.Location = new Point(7, 113);
            panelFormulaire.Margin = new Padding(4, 5, 4, 5);
            panelFormulaire.Name = "panelFormulaire";
            panelFormulaire.Size = new Size(614, 625);
            panelFormulaire.TabIndex = 1;
            // 
            // lblIdLivre
            // 
            lblIdLivre.AutoSize = true;
            lblIdLivre.Font = new Font("Segoe UI", 9.5F);
            lblIdLivre.ForeColor = Color.White;
            lblIdLivre.Location = new Point(21, 30);
            lblIdLivre.Margin = new Padding(4, 0, 4, 0);
            lblIdLivre.Name = "lblIdLivre";
            lblIdLivre.Size = new Size(84, 25);
            lblIdLivre.TabIndex = 0;
            lblIdLivre.Text = "ID Livre :";
            // 
            // txtIdLivre
            // 
            txtIdLivre.BackColor = Color.White;
            txtIdLivre.BorderStyle = BorderStyle.FixedSingle;
            txtIdLivre.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            txtIdLivre.ForeColor = Color.FromArgb(74, 20, 140);
            txtIdLivre.Location = new Point(200, 25);
            txtIdLivre.Margin = new Padding(4, 5, 4, 5);
            txtIdLivre.Name = "txtIdLivre";
            txtIdLivre.ReadOnly = true;
            txtIdLivre.Size = new Size(142, 33);
            txtIdLivre.TabIndex = 1;
            txtIdLivre.TextChanged += txtIdLivre_TextChanged;
            // 
            // lblTitre
            // 
            lblTitre.AutoSize = true;
            lblTitre.Font = new Font("Segoe UI", 9.5F);
            lblTitre.ForeColor = Color.White;
            lblTitre.Location = new Point(21, 87);
            lblTitre.Margin = new Padding(4, 0, 4, 0);
            lblTitre.Name = "lblTitre";
            lblTitre.Size = new Size(59, 25);
            lblTitre.TabIndex = 2;
            lblTitre.Text = "Titre :";
            // 
            // txtTitre
            // 
            txtTitre.BackColor = Color.White;
            txtTitre.BorderStyle = BorderStyle.FixedSingle;
            txtTitre.Font = new Font("Segoe UI", 9.5F);
            txtTitre.ForeColor = Color.FromArgb(55, 15, 100);
            txtTitre.Location = new Point(200, 82);
            txtTitre.Margin = new Padding(4, 5, 4, 5);
            txtTitre.Name = "txtTitre";
            txtTitre.Size = new Size(385, 33);
            txtTitre.TabIndex = 3;
            // 
            // lblAuteur
            // 
            lblAuteur.AutoSize = true;
            lblAuteur.Font = new Font("Segoe UI", 9.5F);
            lblAuteur.ForeColor = Color.White;
            lblAuteur.Location = new Point(21, 143);
            lblAuteur.Margin = new Padding(4, 0, 4, 0);
            lblAuteur.Name = "lblAuteur";
            lblAuteur.Size = new Size(78, 25);
            lblAuteur.TabIndex = 4;
            lblAuteur.Text = "Auteur :";
            lblAuteur.Click += lblAuteur_Click;
            // 
            // txtAuteur
            // 
            txtAuteur.BackColor = Color.White;
            txtAuteur.BorderStyle = BorderStyle.FixedSingle;
            txtAuteur.Font = new Font("Segoe UI", 9.5F);
            txtAuteur.ForeColor = Color.FromArgb(55, 15, 100);
            txtAuteur.Location = new Point(200, 138);
            txtAuteur.Margin = new Padding(4, 5, 4, 5);
            txtAuteur.Name = "txtAuteur";
            txtAuteur.Size = new Size(385, 33);
            txtAuteur.TabIndex = 5;
            // 
            // lblAnnee
            // 
            lblAnnee.AutoSize = true;
            lblAnnee.Font = new Font("Segoe UI", 9.5F);
            lblAnnee.ForeColor = Color.White;
            lblAnnee.Location = new Point(21, 200);
            lblAnnee.Margin = new Padding(4, 0, 4, 0);
            lblAnnee.Name = "lblAnnee";
            lblAnnee.Size = new Size(75, 25);
            lblAnnee.TabIndex = 6;
            lblAnnee.Text = "Année :";
            // 
            // txtAnnee
            // 
            txtAnnee.BackColor = Color.White;
            txtAnnee.BorderStyle = BorderStyle.FixedSingle;
            txtAnnee.Font = new Font("Segoe UI", 9.5F);
            txtAnnee.ForeColor = Color.FromArgb(55, 15, 100);
            txtAnnee.Location = new Point(200, 195);
            txtAnnee.Margin = new Padding(4, 5, 4, 5);
            txtAnnee.Name = "txtAnnee";
            txtAnnee.Size = new Size(142, 33);
            txtAnnee.TabIndex = 7;
            // 
            // lblEditeur
            // 
            lblEditeur.AutoSize = true;
            lblEditeur.Font = new Font("Segoe UI", 9.5F);
            lblEditeur.ForeColor = Color.White;
            lblEditeur.Location = new Point(21, 257);
            lblEditeur.Margin = new Padding(4, 0, 4, 0);
            lblEditeur.Name = "lblEditeur";
            lblEditeur.Size = new Size(81, 25);
            lblEditeur.TabIndex = 8;
            lblEditeur.Text = "Éditeur :";
            // 
            // txtEditeur
            // 
            txtEditeur.BackColor = Color.White;
            txtEditeur.BorderStyle = BorderStyle.FixedSingle;
            txtEditeur.Font = new Font("Segoe UI", 9.5F);
            txtEditeur.ForeColor = Color.FromArgb(55, 15, 100);
            txtEditeur.Location = new Point(200, 252);
            txtEditeur.Margin = new Padding(4, 5, 4, 5);
            txtEditeur.Name = "txtEditeur";
            txtEditeur.Size = new Size(385, 33);
            txtEditeur.TabIndex = 9;
            // 
            // lblISBN
            // 
            lblISBN.AutoSize = true;
            lblISBN.Font = new Font("Segoe UI", 9.5F);
            lblISBN.ForeColor = Color.White;
            lblISBN.Location = new Point(21, 313);
            lblISBN.Margin = new Padding(4, 0, 4, 0);
            lblISBN.Name = "lblISBN";
            lblISBN.Size = new Size(61, 25);
            lblISBN.TabIndex = 10;
            lblISBN.Text = "ISBN :";
            // 
            // txtISBN
            // 
            txtISBN.BackColor = Color.White;
            txtISBN.BorderStyle = BorderStyle.FixedSingle;
            txtISBN.Font = new Font("Segoe UI", 9.5F);
            txtISBN.ForeColor = Color.FromArgb(55, 15, 100);
            txtISBN.Location = new Point(200, 308);
            txtISBN.Margin = new Padding(4, 5, 4, 5);
            txtISBN.Name = "txtISBN";
            txtISBN.Size = new Size(285, 33);
            txtISBN.TabIndex = 11;
            // 
            // lblCategorie
            // 
            lblCategorie.AutoSize = true;
            lblCategorie.Font = new Font("Segoe UI", 9.5F);
            lblCategorie.ForeColor = Color.White;
            lblCategorie.Location = new Point(21, 370);
            lblCategorie.Margin = new Padding(4, 0, 4, 0);
            lblCategorie.Name = "lblCategorie";
            lblCategorie.Size = new Size(103, 25);
            lblCategorie.TabIndex = 12;
            lblCategorie.Text = "Catégorie :";
            // 
            // cmbCategorie
            // 
            cmbCategorie.BackColor = Color.White;
            cmbCategorie.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategorie.FlatStyle = FlatStyle.Flat;
            cmbCategorie.Font = new Font("Segoe UI", 9.5F);
            cmbCategorie.ForeColor = Color.FromArgb(55, 15, 100);
            cmbCategorie.Items.AddRange(new object[] { "Roman", "Science", "Histoire", "Informatique", "Philosophie", "Art", "Autre" });
            cmbCategorie.Location = new Point(200, 365);
            cmbCategorie.Margin = new Padding(4, 5, 4, 5);
            cmbCategorie.Name = "cmbCategorie";
            cmbCategorie.Size = new Size(284, 33);
            cmbCategorie.TabIndex = 13;
            // 
            // lblDisponibilite
            // 
            lblDisponibilite.AutoSize = true;
            lblDisponibilite.Font = new Font("Segoe UI", 9.5F);
            lblDisponibilite.ForeColor = Color.White;
            lblDisponibilite.Location = new Point(21, 430);
            lblDisponibilite.Margin = new Padding(4, 0, 4, 0);
            lblDisponibilite.Name = "lblDisponibilite";
            lblDisponibilite.Size = new Size(127, 25);
            lblDisponibilite.TabIndex = 14;
            lblDisponibilite.Text = "Disponibilité :";
            // 
            // chkDisponibilite
            // 
            chkDisponibilite.AutoSize = true;
            chkDisponibilite.Checked = true;
            chkDisponibilite.CheckState = CheckState.Checked;
            chkDisponibilite.Font = new Font("Segoe UI", 9.5F);
            chkDisponibilite.ForeColor = Color.White;
            chkDisponibilite.Location = new Point(200, 430);
            chkDisponibilite.Margin = new Padding(4, 5, 4, 5);
            chkDisponibilite.Name = "chkDisponibilite";
            chkDisponibilite.Size = new Size(128, 29);
            chkDisponibilite.TabIndex = 15;
            chkDisponibilite.Text = "Disponible";
            // 
            // btnAjouter
            // 
            btnAjouter.BackColor = Color.FromArgb(64, 0, 0);
            btnAjouter.Cursor = Cursors.Hand;
            btnAjouter.FlatAppearance.BorderSize = 0;
            btnAjouter.FlatStyle = FlatStyle.Flat;
            btnAjouter.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAjouter.ForeColor = Color.White;
            btnAjouter.Location = new Point(322, 493);
            btnAjouter.Margin = new Padding(4, 5, 4, 5);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(136, 63);
            btnAjouter.TabIndex = 16;
            btnAjouter.Text = "Ajouter";
            btnAjouter.UseVisualStyleBackColor = false;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // btnModifier
            // 
            btnModifier.BackColor = Color.Black;
            btnModifier.Cursor = Cursors.Hand;
            btnModifier.Enabled = false;
            btnModifier.FlatAppearance.BorderSize = 0;
            btnModifier.FlatStyle = FlatStyle.Flat;
            btnModifier.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnModifier.ForeColor = Color.White;
            btnModifier.Location = new Point(474, 420);
            btnModifier.Margin = new Padding(4, 5, 4, 5);
            btnModifier.Name = "btnModifier";
            btnModifier.Size = new Size(136, 63);
            btnModifier.TabIndex = 17;
            btnModifier.Text = "Modifier";
            btnModifier.UseVisualStyleBackColor = false;
            btnModifier.Click += btnModifier_Click;
            // 
            // btnSupprimer
            // 
            btnSupprimer.BackColor = Color.FromArgb(0, 64, 0);
            btnSupprimer.Cursor = Cursors.Hand;
            btnSupprimer.Enabled = false;
            btnSupprimer.FlatAppearance.BorderSize = 0;
            btnSupprimer.FlatStyle = FlatStyle.Flat;
            btnSupprimer.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSupprimer.ForeColor = Color.White;
            btnSupprimer.Location = new Point(478, 557);
            btnSupprimer.Margin = new Padding(4, 5, 4, 5);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(136, 63);
            btnSupprimer.TabIndex = 18;
            btnSupprimer.Text = "Supprimer";
            btnSupprimer.UseVisualStyleBackColor = false;
            btnSupprimer.Click += btnSupprimer_Click;
            // 
            // btnNouveau
            // 
            btnNouveau.BackColor = Color.Lime;
            btnNouveau.Cursor = Cursors.Hand;
            btnNouveau.FlatAppearance.BorderSize = 0;
            btnNouveau.FlatStyle = FlatStyle.Flat;
            btnNouveau.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnNouveau.ForeColor = Color.White;
            btnNouveau.Location = new Point(478, 484);
            btnNouveau.Margin = new Padding(4, 5, 4, 5);
            btnNouveau.Name = "btnNouveau";
            btnNouveau.Size = new Size(121, 63);
            btnNouveau.TabIndex = 19;
            btnNouveau.Text = "Nouveau";
            btnNouveau.UseVisualStyleBackColor = false;
            btnNouveau.Click += btnNouveau_Click;
            // 
            // panelFiltre
            // 
            panelFiltre.BackColor = Color.Black;
            panelFiltre.Controls.Add(lblFiltrePar);
            panelFiltre.Controls.Add(cmbFiltreType);
            panelFiltre.Controls.Add(txtFiltre);
            panelFiltre.Controls.Add(btnFiltrer);
            panelFiltre.Controls.Add(btnToutAfficher);
            panelFiltre.Location = new Point(636, 113);
            panelFiltre.Margin = new Padding(4, 5, 4, 5);
            panelFiltre.Name = "panelFiltre";
            panelFiltre.Size = new Size(807, 117);
            panelFiltre.TabIndex = 2;
            // 
            // lblFiltrePar
            // 
            lblFiltrePar.AutoSize = true;
            lblFiltrePar.BackColor = Color.White;
            lblFiltrePar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblFiltrePar.ForeColor = Color.FromArgb(74, 20, 140);
            lblFiltrePar.Location = new Point(16, 65);
            lblFiltrePar.Margin = new Padding(4, 0, 4, 0);
            lblFiltrePar.Name = "lblFiltrePar";
            lblFiltrePar.Size = new Size(110, 25);
            lblFiltrePar.TabIndex = 0;
            lblFiltrePar.Text = "Filtrer par :";
            // 
            // cmbFiltreType
            // 
            cmbFiltreType.BackColor = Color.White;
            cmbFiltreType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFiltreType.FlatStyle = FlatStyle.Flat;
            cmbFiltreType.Font = new Font("Segoe UI", 9.5F);
            cmbFiltreType.ForeColor = Color.FromArgb(55, 15, 100);
            cmbFiltreType.Items.AddRange(new object[] { "Titre", "Auteur", "Disponibles", "Empruntés" });
            cmbFiltreType.Location = new Point(134, 62);
            cmbFiltreType.Margin = new Padding(4, 5, 4, 5);
            cmbFiltreType.Name = "cmbFiltreType";
            cmbFiltreType.Size = new Size(198, 33);
            cmbFiltreType.TabIndex = 1;
            // 
            // txtFiltre
            // 
            txtFiltre.BackColor = Color.White;
            txtFiltre.BorderStyle = BorderStyle.FixedSingle;
            txtFiltre.Font = new Font("Segoe UI", 9.5F);
            txtFiltre.ForeColor = Color.FromArgb(55, 15, 100);
            txtFiltre.Location = new Point(343, 12);
            txtFiltre.Margin = new Padding(4, 5, 4, 5);
            txtFiltre.Name = "txtFiltre";
            txtFiltre.Size = new Size(256, 33);
            txtFiltre.TabIndex = 2;
            // 
            // btnFiltrer
            // 
            btnFiltrer.BackColor = Color.FromArgb(255, 192, 192);
            btnFiltrer.FlatAppearance.BorderSize = 0;
            btnFiltrer.FlatStyle = FlatStyle.Flat;
            btnFiltrer.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnFiltrer.ForeColor = Color.White;
            btnFiltrer.Location = new Point(614, 8);
            btnFiltrer.Margin = new Padding(4, 5, 4, 5);
            btnFiltrer.Name = "btnFiltrer";
            btnFiltrer.Size = new Size(86, 47);
            btnFiltrer.TabIndex = 3;
            btnFiltrer.Text = "Chercher";
            btnFiltrer.UseVisualStyleBackColor = false;
            btnFiltrer.Click += btnFiltrer_Click;
            // 
            // btnToutAfficher
            // 
            btnToutAfficher.BackColor = Color.FromArgb(255, 128, 128);
            btnToutAfficher.FlatAppearance.BorderSize = 0;
            btnToutAfficher.FlatStyle = FlatStyle.Flat;
            btnToutAfficher.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnToutAfficher.ForeColor = Color.FromArgb(225, 190, 231);
            btnToutAfficher.Location = new Point(711, 8);
            btnToutAfficher.Margin = new Padding(4, 5, 4, 5);
            btnToutAfficher.Name = "btnToutAfficher";
            btnToutAfficher.Size = new Size(79, 47);
            btnToutAfficher.TabIndex = 4;
            btnToutAfficher.Text = "Tout";
            btnToutAfficher.UseVisualStyleBackColor = false;
            btnToutAfficher.Click += btnToutAfficher_Click;
            // 
            // dgvLivres
            // 
            dgvLivres.AllowUserToAddRows = false;
            dgvLivres.AllowUserToDeleteRows = false;
            dgvLivres.BackgroundColor = Color.FromArgb(243, 229, 245);
            dgvLivres.BorderStyle = BorderStyle.None;
            dgvLivres.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvLivres.ColumnHeadersHeight = 34;
            dgvLivres.EnableHeadersVisualStyles = false;
            dgvLivres.GridColor = Color.FromArgb(206, 147, 216);
            dgvLivres.Location = new Point(7, 750);
            dgvLivres.Margin = new Padding(4, 5, 4, 5);
            dgvLivres.MultiSelect = false;
            dgvLivres.Name = "dgvLivres";
            dgvLivres.ReadOnly = true;
            dgvLivres.RowHeadersWidth = 62;
            dgvLivres.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLivres.Size = new Size(1436, 417);
            dgvLivres.TabIndex = 1;
            dgvLivres.CellClick += dgvLivres_CellClick;
            // 
            // statusStrip1
            // 
            statusStrip1.BackColor = Color.FromArgb(74, 20, 140);
            statusStrip1.ImageScalingSize = new Size(24, 24);
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel });
            statusStrip1.Location = new Point(0, 1018);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Padding = new Padding(1, 0, 20, 0);
            statusStrip1.Size = new Size(1457, 32);
            statusStrip1.TabIndex = 0;
            // 
            // toolStripStatusLabel
            // 
            toolStripStatusLabel.ForeColor = Color.FromArgb(225, 190, 231);
            toolStripStatusLabel.Name = "toolStripStatusLabel";
            toolStripStatusLabel.Size = new Size(136, 25);
            toolStripStatusLabel.Text = "Prêt — 0 livre(s)";
            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(1457, 1050);
            Controls.Add(statusStrip1);
            Controls.Add(dgvLivres);
            Controls.Add(panelFiltre);
            Controls.Add(panelFormulaire);
            Controls.Add(panelHeader);
            ForeColor = Color.FromArgb(55, 15, 100);
            Margin = new Padding(4, 5, 4, 5);
            Name = "FormPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestion des Livres — Thème Violet";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelFormulaire.ResumeLayout(false);
            panelFormulaire.PerformLayout();
            panelFiltre.ResumeLayout(false);
            panelFiltre.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLivres).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitreApp;
        private System.Windows.Forms.Panel panelFormulaire;
        private System.Windows.Forms.Label lblIdLivre;
        private System.Windows.Forms.TextBox txtIdLivre;
        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.TextBox txtTitre;
        private System.Windows.Forms.Label lblAuteur;
        private System.Windows.Forms.TextBox txtAuteur;
        private System.Windows.Forms.Label lblAnnee;
        private System.Windows.Forms.TextBox txtAnnee;
        private System.Windows.Forms.Label lblEditeur;
        private System.Windows.Forms.TextBox txtEditeur;
        private System.Windows.Forms.Label lblISBN;
        private System.Windows.Forms.TextBox txtISBN;
        private System.Windows.Forms.Label lblCategorie;
        private System.Windows.Forms.ComboBox cmbCategorie;
        private System.Windows.Forms.CheckBox chkDisponibilite;
        private System.Windows.Forms.Label lblDisponibilite;
        private System.Windows.Forms.Button btnAjouter;
        private System.Windows.Forms.Button btnModifier;
        private System.Windows.Forms.Button btnSupprimer;
        private System.Windows.Forms.Button btnNouveau;
        private System.Windows.Forms.Panel panelFiltre;
        private System.Windows.Forms.Label lblFiltrePar;
        private System.Windows.Forms.ComboBox cmbFiltreType;
        private System.Windows.Forms.TextBox txtFiltre;
        private System.Windows.Forms.Button btnFiltrer;
        private System.Windows.Forms.Button btnToutAfficher;
        private System.Windows.Forms.DataGridView dgvLivres;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel;
    }
}
