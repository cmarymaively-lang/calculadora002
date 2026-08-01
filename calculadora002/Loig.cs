using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace calculadora002
{
    public partial class Loig : Form
    {
        public Loig()
        {
            InitializeComponent();
        }

        private void Btningresar_Click(object sender, EventArgs e)
        {
            if (textuser.Text == "mary" && textconclave.Text == "54419")
            {
                this.Hide();
                Loig app = new Loig();
                app.Show();


            }
            else

            {

                MessageBox.Show("sus datos son invalidos por favor intente de nuevo");
            }
        }
    }
}





