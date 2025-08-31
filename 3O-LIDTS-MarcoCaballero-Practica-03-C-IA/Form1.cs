using System;
using System.Globalization;
using System.Windows.Forms;

namespace _3O_LIDTS_MarcoCaballero_Practica_03_C_IA
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(tbCelsius.Text))
                {
                    double c = double.Parse(tbCelsius.Text, CultureInfo.InvariantCulture);
                    double f = (c * 9.0 / 5.0) + 32.0;
                    double k = c + 273.15;
                    tbFahrenheit.Text = f.ToString("F2", CultureInfo.InvariantCulture);
                    tbKelvin.Text = k.ToString("F2", CultureInfo.InvariantCulture);
                }
                else if (!string.IsNullOrWhiteSpace(tbFahrenheit.Text))
                {
                    double f = double.Parse(tbFahrenheit.Text, CultureInfo.InvariantCulture);
                    double c = (f - 32.0) * 5.0 / 9.0;
                    double k = c + 273.15;
                    tbCelsius.Text = c.ToString("F2", CultureInfo.InvariantCulture);
                    tbKelvin.Text = k.ToString("F2", CultureInfo.InvariantCulture);
                }
                else if (!string.IsNullOrWhiteSpace(tbKelvin.Text))
                {
                    double k = double.Parse(tbKelvin.Text, CultureInfo.InvariantCulture);
                    double c = k - 273.15;
                    double f = (c * 9.0 / 5.0) + 32.0;
                    tbCelsius.Text = c.ToString("F2", CultureInfo.InvariantCulture);
                    tbFahrenheit.Text = f.ToString("F2", CultureInfo.InvariantCulture);
                }
                else
                {
                    MessageBox.Show("Por favor, ingrese un valor en uno de los campos.", "Advertencia",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Entrada inválida. Por favor ingrese solo números.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            tbCelsius.Clear();
            tbFahrenheit.Clear();
            tbKelvin.Clear();
        }
    }
}

