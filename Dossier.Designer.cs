namespace GestionCabinetAvocat
{
    partial class Dossier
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Dossier));
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.IdCli = new System.Windows.Forms.TextBox();
            this.statutDossier = new System.Windows.Forms.TextBox();
            this.dateOuverture = new System.Windows.Forms.TextBox();
            this.titre = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.IdDossier = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.IdAvocat = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.btnRetour = new System.Windows.Forms.Button();
            this.btnEffacer = new System.Windows.Forms.Button();
            this.btnValider = new System.Windows.Forms.Button();
            this.btnAjouter = new System.Windows.Forms.Button();
            this.fermer = new System.Windows.Forms.PictureBox();
            this.gestionCabinetAvocatDataSet3 = new GestionCabinetAvocat.GestionCabinetAvocatDataSet3();
            this.dossierBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dossierTableAdapter = new GestionCabinetAvocat.GestionCabinetAvocatDataSet3TableAdapters.DossierTableAdapter();
            this.idDossierDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.titreDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dateOuvertureDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.statutDossierDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.idCliDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.idAvocatDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fermer)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gestionCabinetAvocatDataSet3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dossierBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.idDossierDataGridViewTextBoxColumn,
            this.titreDataGridViewTextBoxColumn,
            this.dateOuvertureDataGridViewTextBoxColumn,
            this.statutDossierDataGridViewTextBoxColumn,
            this.idCliDataGridViewTextBoxColumn,
            this.idAvocatDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.dossierBindingSource;
            this.dataGridView1.GridColor = System.Drawing.Color.White;
            this.dataGridView1.Location = new System.Drawing.Point(386, 37);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(500, 312);
            this.dataGridView1.TabIndex = 10;
            // 
            // IdCli
            // 
            this.IdCli.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.IdCli.Location = new System.Drawing.Point(200, 272);
            this.IdCli.Name = "IdCli";
            this.IdCli.Size = new System.Drawing.Size(171, 24);
            this.IdCli.TabIndex = 9;
            // 
            // statutDossier
            // 
            this.statutDossier.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.statutDossier.Location = new System.Drawing.Point(198, 221);
            this.statutDossier.Name = "statutDossier";
            this.statutDossier.Size = new System.Drawing.Size(173, 24);
            this.statutDossier.TabIndex = 8;
            // 
            // dateOuverture
            // 
            this.dateOuverture.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateOuverture.Location = new System.Drawing.Point(198, 169);
            this.dateOuverture.Name = "dateOuverture";
            this.dateOuverture.Size = new System.Drawing.Size(173, 24);
            this.dateOuverture.TabIndex = 7;
            // 
            // titre
            // 
            this.titre.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.titre.Location = new System.Drawing.Point(198, 119);
            this.titre.Name = "titre";
            this.titre.Size = new System.Drawing.Size(173, 24);
            this.titre.TabIndex = 6;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(54, 278);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(124, 18);
            this.label6.TabIndex = 4;
            this.label6.Text = "Code du Client:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(50, 227);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(141, 18);
            this.label5.TabIndex = 3;
            this.label5.Text = "Statut du dossier:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(54, 175);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(137, 18);
            this.label4.TabIndex = 2;
            this.label4.Text = "Date d\'ouverture:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(54, 125);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(47, 18);
            this.label3.TabIndex = 1;
            this.label3.Text = "Titre:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(50, 81);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(137, 18);
            this.label2.TabIndex = 0;
            this.label2.Text = "Code du dossier:";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label1.Location = new System.Drawing.Point(403, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(258, 31);
            this.label1.TabIndex = 7;
            this.label1.Text = "Gestion de dossier";
            // 
            // IdDossier
            // 
            this.IdDossier.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.IdDossier.Location = new System.Drawing.Point(200, 75);
            this.IdDossier.Name = "IdDossier";
            this.IdDossier.Size = new System.Drawing.Size(173, 24);
            this.IdDossier.TabIndex = 5;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.IdAvocat);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.dataGridView1);
            this.panel1.Controls.Add(this.IdCli);
            this.panel1.Controls.Add(this.statutDossier);
            this.panel1.Controls.Add(this.dateOuverture);
            this.panel1.Controls.Add(this.titre);
            this.panel1.Controls.Add(this.IdDossier);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Location = new System.Drawing.Point(134, 62);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(889, 406);
            this.panel1.TabIndex = 6;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(176, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(75, 66);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 12;
            this.pictureBox1.TabStop = false;
            // 
            // IdAvocat
            // 
            this.IdAvocat.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.IdAvocat.Location = new System.Drawing.Point(198, 325);
            this.IdAvocat.Name = "IdAvocat";
            this.IdAvocat.Size = new System.Drawing.Size(171, 24);
            this.IdAvocat.TabIndex = 12;
            this.IdAvocat.TextChanged += new System.EventHandler(this.textBox5_TextChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(52, 331);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(140, 18);
            this.label7.TabIndex = 11;
            this.label7.Text = "Code de l\'Avocat:";
            // 
            // btnRetour
            // 
            this.btnRetour.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnRetour.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRetour.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnRetour.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRetour.Location = new System.Drawing.Point(43, 388);
            this.btnRetour.Name = "btnRetour";
            this.btnRetour.Size = new System.Drawing.Size(75, 28);
            this.btnRetour.TabIndex = 27;
            this.btnRetour.Text = "Retour";
            this.btnRetour.UseVisualStyleBackColor = false;
            this.btnRetour.Click += new System.EventHandler(this.btnRetour_Click);
            // 
            // btnEffacer
            // 
            this.btnEffacer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnEffacer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEffacer.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnEffacer.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEffacer.Location = new System.Drawing.Point(43, 340);
            this.btnEffacer.Name = "btnEffacer";
            this.btnEffacer.Size = new System.Drawing.Size(75, 28);
            this.btnEffacer.TabIndex = 26;
            this.btnEffacer.Text = "Effacer";
            this.btnEffacer.UseVisualStyleBackColor = false;
            this.btnEffacer.Click += new System.EventHandler(this.btnEffacer_Click);
            // 
            // btnValider
            // 
            this.btnValider.BackColor = System.Drawing.Color.Yellow;
            this.btnValider.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnValider.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnValider.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnValider.Location = new System.Drawing.Point(43, 283);
            this.btnValider.Name = "btnValider";
            this.btnValider.Size = new System.Drawing.Size(75, 28);
            this.btnValider.TabIndex = 25;
            this.btnValider.Text = "Valider";
            this.btnValider.UseVisualStyleBackColor = false;
            this.btnValider.Click += new System.EventHandler(this.btnValider_Click);
            // 
            // btnAjouter
            // 
            this.btnAjouter.BackColor = System.Drawing.Color.Lime;
            this.btnAjouter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAjouter.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAjouter.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAjouter.Location = new System.Drawing.Point(43, 231);
            this.btnAjouter.Name = "btnAjouter";
            this.btnAjouter.Size = new System.Drawing.Size(75, 28);
            this.btnAjouter.TabIndex = 24;
            this.btnAjouter.Text = "Ajouter";
            this.btnAjouter.UseVisualStyleBackColor = false;
            this.btnAjouter.Click += new System.EventHandler(this.btnAjouter_Click);
            // 
            // fermer
            // 
            this.fermer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.fermer.Image = ((System.Drawing.Image)(resources.GetObject("fermer.Image")));
            this.fermer.Location = new System.Drawing.Point(993, 12);
            this.fermer.Name = "fermer";
            this.fermer.Size = new System.Drawing.Size(27, 26);
            this.fermer.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.fermer.TabIndex = 28;
            this.fermer.TabStop = false;
            this.fermer.Click += new System.EventHandler(this.fermer_Click_1);
            // 
            // gestionCabinetAvocatDataSet3
            // 
            this.gestionCabinetAvocatDataSet3.DataSetName = "GestionCabinetAvocatDataSet3";
            this.gestionCabinetAvocatDataSet3.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // dossierBindingSource
            // 
            this.dossierBindingSource.DataMember = "Dossier";
            this.dossierBindingSource.DataSource = this.gestionCabinetAvocatDataSet3;
            // 
            // dossierTableAdapter
            // 
            this.dossierTableAdapter.ClearBeforeFill = true;
            // 
            // idDossierDataGridViewTextBoxColumn
            // 
            this.idDossierDataGridViewTextBoxColumn.DataPropertyName = "IdDossier";
            this.idDossierDataGridViewTextBoxColumn.HeaderText = "IdDossier";
            this.idDossierDataGridViewTextBoxColumn.Name = "idDossierDataGridViewTextBoxColumn";
            // 
            // titreDataGridViewTextBoxColumn
            // 
            this.titreDataGridViewTextBoxColumn.DataPropertyName = "titre";
            this.titreDataGridViewTextBoxColumn.HeaderText = "titre";
            this.titreDataGridViewTextBoxColumn.Name = "titreDataGridViewTextBoxColumn";
            // 
            // dateOuvertureDataGridViewTextBoxColumn
            // 
            this.dateOuvertureDataGridViewTextBoxColumn.DataPropertyName = "DateOuverture";
            this.dateOuvertureDataGridViewTextBoxColumn.HeaderText = "DateOuverture";
            this.dateOuvertureDataGridViewTextBoxColumn.Name = "dateOuvertureDataGridViewTextBoxColumn";
            // 
            // statutDossierDataGridViewTextBoxColumn
            // 
            this.statutDossierDataGridViewTextBoxColumn.DataPropertyName = "StatutDossier";
            this.statutDossierDataGridViewTextBoxColumn.HeaderText = "StatutDossier";
            this.statutDossierDataGridViewTextBoxColumn.Name = "statutDossierDataGridViewTextBoxColumn";
            // 
            // idCliDataGridViewTextBoxColumn
            // 
            this.idCliDataGridViewTextBoxColumn.DataPropertyName = "IdCli";
            this.idCliDataGridViewTextBoxColumn.HeaderText = "IdCli";
            this.idCliDataGridViewTextBoxColumn.Name = "idCliDataGridViewTextBoxColumn";
            // 
            // idAvocatDataGridViewTextBoxColumn
            // 
            this.idAvocatDataGridViewTextBoxColumn.DataPropertyName = "IdAvocat";
            this.idAvocatDataGridViewTextBoxColumn.HeaderText = "IdAvocat";
            this.idAvocatDataGridViewTextBoxColumn.Name = "idAvocatDataGridViewTextBoxColumn";
            // 
            // Dossier
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(1035, 493);
            this.Controls.Add(this.fermer);
            this.Controls.Add(this.btnRetour);
            this.Controls.Add(this.btnEffacer);
            this.Controls.Add(this.btnValider);
            this.Controls.Add(this.btnAjouter);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Dossier";
            this.Text = "Dossier";
            this.Load += new System.EventHandler(this.Dossier_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fermer)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gestionCabinetAvocatDataSet3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dossierBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox IdCli;
        private System.Windows.Forms.TextBox statutDossier;
        private System.Windows.Forms.TextBox dateOuverture;
        private System.Windows.Forms.TextBox titre;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox IdDossier;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox IdAvocat;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnRetour;
        private System.Windows.Forms.Button btnEffacer;
        private System.Windows.Forms.Button btnValider;
        private System.Windows.Forms.Button btnAjouter;
        private System.Windows.Forms.PictureBox fermer;
        private GestionCabinetAvocatDataSet3 gestionCabinetAvocatDataSet3;
        private System.Windows.Forms.BindingSource dossierBindingSource;
        private GestionCabinetAvocatDataSet3TableAdapters.DossierTableAdapter dossierTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn idDossierDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn titreDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dateOuvertureDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn statutDossierDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn idCliDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn idAvocatDataGridViewTextBoxColumn;
    }
}