using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionCabinetAvocat
{
    public partial class Avocat : Form
    {
        SqlConnection cnx;
    
        public Avocat()
        {
            cnx = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\PC\\source\\repos\\GestionCabinetAvocat\\GestionCabinetAvocat.mdf;Integrated Security=True");
            InitializeComponent();
            specialite.Items.AddRange(new string[] { "Droit civil","Droit de la famille","Droit pénal","DRoit des affaires","Droit public" });
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Avocat_Load(object sender, EventArgs e)
        {

        }

        private void pictureFermer_Click(object sender, EventArgs e)
        {
            this.Close();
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
            string sql = "insert into Client(IdCli,nom,prenoms,tel,adresse,email,specialite)values('" + IdAvocat.Text + "','" + nom1.Text + "','" + prenom1.Text + "','" + numtel1.Text + "','" + adresse1.Text + "','" + email.Text + "','" + specialite.Text + "')";
            IdAvocat.Text = "";
            nom1.Text = "";
            prenom1.Text = "";
            numtel1.Text = "";
            adresse1.Text = "";
            email.Text = "";
            specialite.Text = "";

            SqlCommand cmd = new SqlCommand(sql, cnx);
            cmd.ExecuteNonQuery();
            cnx.Close();
            MessageBox.Show("Un Avocat ajouté avec succés");

        }
    }
}
