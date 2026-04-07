using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionCabinetAvocat
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void Menu_Load(object sender, EventArgs e)
        {

        }

        private void pictureAvocat_Click(object sender, EventArgs e)
        {
            Avocat Avocat = new Avocat();
            Avocat.Show();
            this.Hide();
        }

        private void pictureClient_Click(object sender, EventArgs e)
        {
            Client c = new Client();
            c.Show();
            this.Hide();
        }

        private void picturePayement_Click(object sender, EventArgs e)
        {
            payement p = new payement();
            p.Show();
            this.Hide();
        }

        private void pictureDossier_Click(object sender, EventArgs e)
        {
            Dossier d = new Dossier();
            d.Show();
            this.Hide();
        }

        private void pictureAudience_Click(object sender, EventArgs e)
        {
            Audience au = new Audience();
            au.Show();
            this.Hide();
        }

        private void Fermer_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
