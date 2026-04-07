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
    public partial class Client : Form
    {
        SqlConnection cnx;
        public Client()
        {
            cnx = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\PC\\source\\repos\\GestionCabinetAvocat\\GestionCabinetAvocat.mdf;Integrated Security=True");
            InitializeComponent();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void fermer_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRetour_Click(object sender, EventArgs e)
        {
            Menu menu = new Menu();
            menu.Show();
            this.Hide();
        }

        private void Client_Load(object sender, EventArgs e)
        {
            // TODO: cette ligne de code charge les données dans la table 'gestionCabinetAvocatDataSet1.Client'. Vous pouvez la déplacer ou la supprimer selon les besoins.
            this.clientTableAdapter.Fill(this.gestionCabinetAvocatDataSet1.Client);

        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            cnx.Open();
            string sql = "insert into Client(IdCli,nom,prenoms,tel,adresse)values('"+IdCli.Text+"','"+nom.Text+ "','" + prenoms.Text + "','"+tel.Text+ "','"+adresse.Text+"')";
            IdCli.Text = "";
            nom.Text = "";
            prenoms.Text = "";
            tel.Text = "";
            adresse.Text = "";

            SqlCommand cmd = new SqlCommand(sql,cnx);
            cmd.ExecuteNonQuery();
            cnx.Close();
            MessageBox.Show("Client ajouté avec succés");


        }
    }
}
