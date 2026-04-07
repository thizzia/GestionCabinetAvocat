using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace GestionCabinetAvocat
{
    public partial class Audience : Form
    {
        SqlConnection cnx;
        public Audience()
        {
            cnx = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\PC\\source\\repos\\GestionCabinetAvocat\\GestionCabinetAvocat.mdf;Integrated Security=True");

            InitializeComponent();
        }

        private void Audience_Load(object sender, EventArgs e)
        {
            // TODO: cette ligne de code charge les données dans la table 'gestionCabinetAvocatDataSet2.Audience'. Vous pouvez la déplacer ou la supprimer selon les besoins.
            this.audienceTableAdapter.Fill(this.gestionCabinetAvocatDataSet2.Audience);

        }

        private void fermer_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            cnx.Open();
            string sql = "insert into Client(IdAudience,dateAudience,lieuAudience,IdDossier)values('" + IdAudience.Text + "','" + date.Text + "','" + lieu.Text + "','" + IdDossier.Text + "')";
            IdAudience.Text = "";
            date.Text = "";
            lieu.Text = "";
            IdDossier.Text = "";
           

            SqlCommand cmd = new SqlCommand(sql, cnx);
            cmd.ExecuteNonQuery();
            cnx.Close();
            MessageBox.Show("Audience ajouté avec succés");
        }

        private void btnValider_Click(object sender, EventArgs e)
        {

        }

        private void btnEffacer_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Menu menu = new Menu();
            menu.Show();
            this.Hide();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
