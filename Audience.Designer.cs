namespace GestionCabinetAvocat
{
    partial class Audience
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Audience));
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.IdDossier = new System.Windows.Forms.TextBox();
            this.lieu = new System.Windows.Forms.TextBox();
            this.date = new System.Windows.Forms.TextBox();
            this.IdAudience = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.fermer = new System.Windows.Forms.PictureBox();
            this.button4 = new System.Windows.Forms.Button();
            this.btnValider = new System.Windows.Forms.Button();
            this.btnAjouter = new System.Windows.Forms.Button();
            this.btnEffacer = new System.Windows.Forms.Button();
            this.gestionCabinetAvocatDataSet2 = new GestionCabinetAvocat.GestionCabinetAvocatDataSet2();
            this.audienceBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.audienceTableAdapter = new GestionCabinetAvocat.GestionCabinetAvocatDataSet2TableAdapters.AudienceTableAdapter();
            this.idAudienceDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dateAudienceDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lieuAudienceDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.idDossierDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fermer)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gestionCabinetAvocatDataSet2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.audienceBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.idAudienceDataGridViewTextBoxColumn,
            this.dateAudienceDataGridViewTextBoxColumn,
            this.lieuAudienceDataGridViewTextBoxColumn,
            this.idDossierDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.audienceBindingSource;
            this.dataGridView1.GridColor = System.Drawing.Color.White;
            this.dataGridView1.Location = new System.Drawing.Point(351, 20);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(484, 317);
            this.dataGridView1.TabIndex = 10;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.dataGridView1);
            this.panel1.Controls.Add(this.IdDossier);
            this.panel1.Controls.Add(this.lieu);
            this.panel1.Controls.Add(this.date);
            this.panel1.Controls.Add(this.IdAudience);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Location = new System.Drawing.Point(116, 64);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(851, 364);
            this.panel1.TabIndex = 14;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(149, 20);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(114, 94);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 11;
            this.pictureBox1.TabStop = false;
            // 
            // IdDossier
            // 
            this.IdDossier.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.IdDossier.Location = new System.Drawing.Point(193, 278);
            this.IdDossier.Name = "IdDossier";
            this.IdDossier.Size = new System.Drawing.Size(149, 24);
            this.IdDossier.TabIndex = 8;
            // 
            // lieu
            // 
            this.lieu.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lieu.Location = new System.Drawing.Point(193, 233);
            this.lieu.Name = "lieu";
            this.lieu.Size = new System.Drawing.Size(152, 24);
            this.lieu.TabIndex = 7;
            // 
            // date
            // 
            this.date.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.date.Location = new System.Drawing.Point(193, 190);
            this.date.Name = "date";
            this.date.Size = new System.Drawing.Size(152, 24);
            this.date.TabIndex = 6;
            // 
            // IdAudience
            // 
            this.IdAudience.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.IdAudience.Location = new System.Drawing.Point(195, 150);
            this.IdAudience.Name = "IdAudience";
            this.IdAudience.Size = new System.Drawing.Size(150, 24);
            this.IdAudience.TabIndex = 5;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(33, 286);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(137, 18);
            this.label5.TabIndex = 3;
            this.label5.Text = "Code du dossier:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(33, 240);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(147, 18);
            this.label4.TabIndex = 2;
            this.label4.Text = "Lieu de l\'audience:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(33, 197);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(48, 18);
            this.label3.TabIndex = 1;
            this.label3.Text = "Date:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(33, 153);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(156, 18);
            this.label2.TabIndex = 0;
            this.label2.Text = "Code de l\'audience:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label1.Location = new System.Drawing.Point(393, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(266, 31);
            this.label1.TabIndex = 15;
            this.label1.Text = "Gestion d\'Audience";
            // 
            // fermer
            // 
            this.fermer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.fermer.Image = ((System.Drawing.Image)(resources.GetObject("fermer.Image")));
            this.fermer.Location = new System.Drawing.Point(951, 12);
            this.fermer.Name = "fermer";
            this.fermer.Size = new System.Drawing.Size(26, 23);
            this.fermer.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.fermer.TabIndex = 20;
            this.fermer.TabStop = false;
            this.fermer.Click += new System.EventHandler(this.fermer_Click);
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.Location = new System.Drawing.Point(35, 385);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(75, 28);
            this.button4.TabIndex = 19;
            this.button4.Text = "Retour";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // btnValider
            // 
            this.btnValider.BackColor = System.Drawing.Color.Yellow;
            this.btnValider.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnValider.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnValider.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnValider.Location = new System.Drawing.Point(35, 297);
            this.btnValider.Name = "btnValider";
            this.btnValider.Size = new System.Drawing.Size(75, 28);
            this.btnValider.TabIndex = 17;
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
            this.btnAjouter.Location = new System.Drawing.Point(34, 250);
            this.btnAjouter.Name = "btnAjouter";
            this.btnAjouter.Size = new System.Drawing.Size(75, 32);
            this.btnAjouter.TabIndex = 16;
            this.btnAjouter.Text = "Ajouter";
            this.btnAjouter.UseVisualStyleBackColor = false;
            this.btnAjouter.Click += new System.EventHandler(this.btnAjouter_Click);
            // 
            // btnEffacer
            // 
            this.btnEffacer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnEffacer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEffacer.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnEffacer.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEffacer.Location = new System.Drawing.Point(35, 340);
            this.btnEffacer.Name = "btnEffacer";
            this.btnEffacer.Size = new System.Drawing.Size(75, 28);
            this.btnEffacer.TabIndex = 18;
            this.btnEffacer.Text = "Effacer";
            this.btnEffacer.UseVisualStyleBackColor = false;
            this.btnEffacer.Click += new System.EventHandler(this.btnEffacer_Click);
            // 
            // gestionCabinetAvocatDataSet2
            // 
            this.gestionCabinetAvocatDataSet2.DataSetName = "GestionCabinetAvocatDataSet2";
            this.gestionCabinetAvocatDataSet2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // audienceBindingSource
            // 
            this.audienceBindingSource.DataMember = "Audience";
            this.audienceBindingSource.DataSource = this.gestionCabinetAvocatDataSet2;
            // 
            // audienceTableAdapter
            // 
            this.audienceTableAdapter.ClearBeforeFill = true;
            // 
            // idAudienceDataGridViewTextBoxColumn
            // 
            this.idAudienceDataGridViewTextBoxColumn.DataPropertyName = "IdAudience";
            this.idAudienceDataGridViewTextBoxColumn.HeaderText = "IdAudience";
            this.idAudienceDataGridViewTextBoxColumn.Name = "idAudienceDataGridViewTextBoxColumn";
            // 
            // dateAudienceDataGridViewTextBoxColumn
            // 
            this.dateAudienceDataGridViewTextBoxColumn.DataPropertyName = "dateAudience";
            this.dateAudienceDataGridViewTextBoxColumn.HeaderText = "dateAudience";
            this.dateAudienceDataGridViewTextBoxColumn.Name = "dateAudienceDataGridViewTextBoxColumn";
            // 
            // lieuAudienceDataGridViewTextBoxColumn
            // 
            this.lieuAudienceDataGridViewTextBoxColumn.DataPropertyName = "lieuAudience";
            this.lieuAudienceDataGridViewTextBoxColumn.HeaderText = "lieuAudience";
            this.lieuAudienceDataGridViewTextBoxColumn.Name = "lieuAudienceDataGridViewTextBoxColumn";
            // 
            // idDossierDataGridViewTextBoxColumn
            // 
            this.idDossierDataGridViewTextBoxColumn.DataPropertyName = "IdDossier";
            this.idDossierDataGridViewTextBoxColumn.HeaderText = "IdDossier";
            this.idDossierDataGridViewTextBoxColumn.Name = "idDossierDataGridViewTextBoxColumn";
            // 
            // Audience
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(981, 450);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.fermer);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.btnValider);
            this.Controls.Add(this.btnAjouter);
            this.Controls.Add(this.btnEffacer);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Audience";
            this.Text = "Audience";
            this.Load += new System.EventHandler(this.Audience_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fermer)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gestionCabinetAvocatDataSet2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.audienceBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox IdDossier;
        private System.Windows.Forms.TextBox lieu;
        private System.Windows.Forms.TextBox date;
        private System.Windows.Forms.TextBox IdAudience;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox fermer;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button btnValider;
        private System.Windows.Forms.Button btnAjouter;
        private System.Windows.Forms.Button btnEffacer;
        private GestionCabinetAvocatDataSet2 gestionCabinetAvocatDataSet2;
        private System.Windows.Forms.BindingSource audienceBindingSource;
        private GestionCabinetAvocatDataSet2TableAdapters.AudienceTableAdapter audienceTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn idAudienceDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dateAudienceDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn lieuAudienceDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn idDossierDataGridViewTextBoxColumn;
    }
}