using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace GestionCabinetAvocat
{
    public partial class Login : Form
    {
        
        public Login()
        {
            InitializeComponent();
           
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            string nomUtilisateur =txtutilisateur.Text;
            string motdePasse = txtpassword.Text;
            if(nomUtilisateur == "Thizzia" && motdePasse == "2387") 
            {
                Menu menu = new Menu();
                menu.Show();
                this.Hide();
                
                
               
            }
            else
            {
                MessageBox.Show("Nom ou mot de passe incorrect!");
            }
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            txtutilisateur.Clear();
            txtpassword.Clear();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
