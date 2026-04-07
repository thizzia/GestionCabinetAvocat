using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace GestionCabinetAvocat
{
    public partial class Dossier : Form
    {
        SqlConnection cnx;
        public Dossier()
        {
            cnx = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\PC\\source\\repos\\GestionCabinetAvocat\\GestionCabinetAvocat.mdf;Integrated Security=True");
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Dossier_Load(object sender, EventArgs e)
        {
            // TODO: cette ligne de code charge les données dans la table 'gestionCabinetAvocatDataSet3.Dossier'. Vous pouvez la déplacer ou la supprimer selon les besoins.
            this.dossierTableAdapter.Fill(this.gestionCabinetAvocatDataSet3.Dossier);

        }

        private void fermer_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnRetour_Click(object sender, EventArgs e)
        {
            Menu menu = new Menu();
            menu.Show();
            this.Hide();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            cnx.Open();
            string sql = "insert into Client(IdDossier,titre,date,statutDossier,IdCli,IdAvocat)values('" + IdDossier.Text + "','" + titre.Text + "','" + dateOuverture.Text + "','" + IdCli.Text + "','" + IdAvocat.Text + "')";
            IdDossier.Text = "";
            titre.Text = "";
            dateOuverture.Text = "";
            IdCli.Text = "";
            IdAvocat.Text = "";

            SqlCommand cmd = new SqlCommand(sql, cnx);
            cmd.ExecuteNonQuery();
            cnx.Close();
            MessageBox.Show("Dossier ajouté avec succés");
        }

        private void btnValider_Click(object sender, EventArgs e)
        {

        }

        private void btnEffacer_Click(object sender, EventArgs e)
        {

        }

        private void fermer_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
