using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;

namespace _3OLIDTS_ErnestoVazquez_03cs_IA
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btCalcular_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(tbCelsius.Text))
                {
                    double celsius = double.Parse(tbCelsius.Text, CultureInfo.InvariantCulture);
                    double fahrenheit = (celsius * 9.0 / 5.0) + 32;
                    double kelvin = celsius + 273.15;

                    tbFahrenheit.Text = fahrenheit.ToString("F2");
                    tbKelvin.Text = kelvin.ToString("F2");
                }
                else if (!string.IsNullOrWhiteSpace(tbFahrenheit.Text))
                {
                    double fahrenheit = double.Parse(tbFahrenheit.Text, CultureInfo.InvariantCulture);
                    double celsius = (fahrenheit - 32) * 5.0 / 9.0;
                    double kelvin = celsius + 273.15;

                    tbCelsius.Text = celsius.ToString("F2");
                    tbKelvin.Text = kelvin.ToString("F2");
                }
                else if (!string.IsNullOrWhiteSpace(tbKelvin.Text))
                {
                    double kelvin = double.Parse(tbKelvin.Text, CultureInfo.InvariantCulture);
                    double celsius = kelvin - 273.15;
                    double fahrenheit = (celsius * 9.0 / 5.0) + 32;

                    tbCelsius.Text = celsius.ToString("F2");
                    tbFahrenheit.Text = fahrenheit.ToString("F2");
                }
                else
                {
                    MessageBox.Show("Por favor, ingrese un valor numerico en uno de los campos.", "Advertencia",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Datos no compatibles. Por favor ingrese numeros enteros.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btLimpiar_Click(object sender, EventArgs e)
        {
            tbCelsius.Clear();
            tbFahrenheit.Clear();
            tbKelvin.Clear();
        }
    }
}
