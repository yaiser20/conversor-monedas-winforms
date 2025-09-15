using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public class ConverterForm : Form
    {
        private TextBox txtAmount;
        private ComboBox cmbFrom;
        private ComboBox cmbTo;
        private Button btnConvert;
        private Label lblResult;

        private Dictionary<string, double> rates;

        public ConverterForm()
        {
            Text = "Conversor de Monedas";
            Size = new Size(400, 250);

            // Initialize currency conversion rates relative to US Dollar
            rates = new Dictionary<string, double>
            {
                {"Dólar", 1.0},
                {"Euro", 0.92},
                {"Yen", 146.50},
                {"Peso dominicano", 57.0}
            };

            Label lblAmount = new Label { Text = "Cantidad:", Location = new Point(20, 20), AutoSize = true };
            txtAmount = new TextBox { Location = new Point(100, 20), Width = 150 };

            Label lblFrom = new Label { Text = "De:", Location = new Point(20, 60), AutoSize = true };
            cmbFrom = new ComboBox { Location = new Point(100, 60), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblTo = new Label { Text = "A:", Location = new Point(20, 100), AutoSize = true };
            cmbTo = new ComboBox { Location = new Point(100, 100), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };

            cmbFrom.Items.AddRange(new object[] { "Dólar", "Euro", "Yen", "Peso dominicano" });
            cmbTo.Items.AddRange(new object[] { "Dólar", "Euro", "Yen", "Peso dominicano" });

            if (cmbFrom.Items.Count > 0)
            {
                cmbFrom.SelectedIndex = 0;
                cmbTo.SelectedIndex = 1;
            }

            btnConvert = new Button { Text = "Convertir", Location = new Point(100, 140) };
            btnConvert.Click += BtnConvert_Click;

            lblResult = new Label { Text = "Resultado: ", Location = new Point(20, 180), AutoSize = true };

            Controls.AddRange(new Control[] { lblAmount, txtAmount, lblFrom, cmbFrom, lblTo, cmbTo, btnConvert, lblResult });
        }

        private void BtnConvert_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtAmount.Text, out double amount))
            {
                string fromCurrency = cmbFrom.SelectedItem.ToString();
                string toCurrency = cmbTo.SelectedItem.ToString();
                
                double amountInUSD = amount / rates[fromCurrency];
                double convertedAmount = amountInUSD * rates[toCurrency];
                lblResult.Text = $"Resultado: {convertedAmount:0.00}";
            }
            else
            {
                MessageBox.Show("Ingrese una cantidad válida.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
