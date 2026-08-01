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
    public partial class calculadora : Form
    {
        public calculadora()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int num1 = int.Parse(textnum1.Text);
            int num2 = int.Parse(textnum2.Text);
            int num3 = int.Parse(textnum3.Text);
            int suma = num1 + num2;
            MessageBox.Show("El resultado de la suma es " + suma);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            int num1 = int.Parse(textnum1.Text);
            int num2 = int.Parse(textnum2.Text);
            int num3 = int.Parse(textnum3.Text);
            int resta = num1 - num2 - num3;
            MessageBox.Show("El resultados es " + resta);


        }

        private void Btndiv_Click(object sender, EventArgs e)
        {
            float num1 = float.Parse(textnum1.Text);
            float num2 = float.Parse(textnum2.Text);

            if (num2 > 0 ) 
            {

                float division = num1 / num2;
                MessageBox.Show("El resultadoes" + division);

            }
            else
            {
                MessageBox.Show("La division es indefinida ");



            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int num1 = int.Parse(textnum1.Text);
            int num2 = int.Parse(textnum2.Text);
            int num3 = int.Parse(textnum3.Text);
            int producto = num1 * num2 * num3;
            MessageBox.Show("El resultado es " + producto);
        }
    }
}

        

    
