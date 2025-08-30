using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConversiondeTemperatura
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Calcular_Click(object sender, EventArgs e)
        {

            if (tbCelcius.Text != "" || tbFahrenhert.Text != "" || tbKelvin.Text != "")
            {
                if (!string.IsNullOrEmpty(tbCelcius.Text))
                {
                    MessageBox.Show("Celsius");
                    float Ce = float.Parse(tbCelcius.Text);
                    float Fa = (Ce * 9.0f / 5.0f) + 32;
                    tbKelvin.Text = Fa.ToString();
                }
                else if (!string.IsNullOrEmpty(tbFahrenhert.Text))
                {
                    MessageBox.Show("Fahrenhert");
                    float Fa = float.Parse(tbFahrenhert.Text);
                    float Ce = (Fa - 32) * 5.0f / 9.0f;
                    tbCelcius.Text = Ce.ToString();
                    float Ke = Ce + 273;
                    tbKelvin.Text = Ke.ToString();
                }
                else if (!string.IsNullOrEmpty(tbKelvin.Text))
                {

                    MessageBox.Show("Kelvin");
                    float Ke = float.Parse(tbKelvin.Text);
                    float Ce = Ke - 273;
                    tbCelcius.Text = Ce.ToString();
                    float Fa = (Ce * 0.9f / 0.5f) + 32;
                    tbFahrenhert.Text = Fa.ToString();
                }
            }
            else
            {
                MessageBox.Show("Ingrese valores en los TextBox para el calculo de temperatura");
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            tbCelcius.Text = "0.0";
            tbFahrenhert.Text = "0.0";
            tbKelvin.Text = "0.0";
            //txtCelsius.Clear();
            //txtFahrenhait.Clear();
            //txtKevin.Clear();
        }

        private void Form1_cs(object sender, EventArgs e)
        {

        }

        private void lbTemperatura_Click(object sender, EventArgs e)
        {

        }

        private void lbCelsius_Click(object sender, EventArgs e)
        {

        }

        private void lbFahrenhait_Click(object sender, EventArgs e)
        {

        }

        private void lbKelvin_Click(object sender, EventArgs e)
        {

        }

        private void txtCelsius_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtFahrenhait_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtKevin_TextChanged(object sender, EventArgs e)
        {


        }
    }

}