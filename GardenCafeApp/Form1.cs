using System;
using System.Windows.Forms;

namespace GardenCafeApp
{
    public partial class Form1 : Form
    {
        // Prices for menu items
        private decimal caramelPrice = 150.00m;
        private decimal mochaPrice = 140.00m;
        private decimal chocolatePrice = 130.00m;
        private decimal vanillaPrice = 110.00m;
        private decimal matchaPrice = 170.00m;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Initialize labels to default values
            labelCaramelAmount.Text = "Php 0.00";
            labelMochaAmount.Text = "Php 0.00";
            labelChocolateAmount.Text = "Php 0.00";
            labelVanillaAmount.Text = "Php 0.00";
            labelMatchaAmount.Text = "Php 0.00";

            labelTotal.Text = "Php 0.00";
            labelVAT.Text = "Php 0.00";
            labelAmountToPay.Text = "Php 0.00";
            labelChange.Text = "Php 0.00";
        }

        private void numericUpDownCaramel_ValueChanged(object sender, EventArgs e)
        {
            UpdateItemAmount(numericUpDownCaramel, labelCaramelAmount, caramelPrice);
        }

        private void numericUpDownMocha_ValueChanged(object sender, EventArgs e)
        {
            UpdateItemAmount(numericUpDownMocha, labelMochaAmount, mochaPrice);
        }

        private void numericUpDownChocolate_ValueChanged(object sender, EventArgs e)
        {
            UpdateItemAmount(numericUpDownChocolate, labelChocolateAmount, chocolatePrice);
        }

        private void numericUpDownVanilla_ValueChanged(object sender, EventArgs e)
        {
            UpdateItemAmount(numericUpDownVanilla, labelVanillaAmount, vanillaPrice);
        }

        private void numericUpDownMatcha_ValueChanged(object sender, EventArgs e)
        {
            UpdateItemAmount(numericUpDownMatcha, labelMatchaAmount, matchaPrice);
        }

        private void UpdateItemAmount(NumericUpDown numericUpDown, Label labelAmount, decimal price)
        {
            decimal quantity = numericUpDown.Value;
            decimal amount = quantity * price;
            labelAmount.Text = "Php " + amount.ToString("0.00");

            UpdateTotal();
        }

        private void UpdateTotal()
        {
            // Calculate the total amount for all items
            decimal total =
                (numericUpDownCaramel.Value * caramelPrice) +
                (numericUpDownMocha.Value * mochaPrice) +
                (numericUpDownChocolate.Value * chocolatePrice) +
                (numericUpDownVanilla.Value * vanillaPrice) +
                (numericUpDownMatcha.Value * matchaPrice);

            labelTotal.Text = "Php " + total.ToString("0.00");

            // Calculate VAT (10%)
            decimal vat = total * 0.10m;
            labelVAT.Text = "Php " + vat.ToString("0.00");

            // Calculate the total amount to pay
            decimal amountToPay = total + vat;
            labelAmountToPay.Text = "Php " + amountToPay.ToString("0.00");
        }

        private void textBoxCash_TextChanged(object sender, EventArgs e)
        {
            decimal cash;

            // Validate cash input
            if (decimal.TryParse(textBoxCash.Text, out cash))
            {
                // Extract amount to pay from the label
                decimal amountToPay = decimal.Parse(labelAmountToPay.Text.Substring(4));
                decimal change = cash - amountToPay;

                // Display change
                labelChange.Text = change >= 0
                    ? "Php " + change.ToString("0.00")
                    : "Php 0.00"; // No negative change
            }
            else
            {
                labelChange.Text = "Php 0.00"; // Reset if invalid input
            }
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void buttonNextCustomer_Click(object sender, EventArgs e)
        {
            // Reset quantities to 0
            numericUpDownCaramel.Value = 0;
            numericUpDownMocha.Value = 0;
            numericUpDownChocolate.Value = 0;
            numericUpDownVanilla.Value = 0;
            numericUpDownMatcha.Value = 0;

            // Clear cash input
            textBoxCash.Clear();

            // Reset labels
            labelCaramelAmount.Text = "Php 0.00";
            labelMochaAmount.Text = "Php 0.00";
            labelChocolateAmount.Text = "Php 0.00";
            labelVanillaAmount.Text = "Php 0.00";
            labelMatchaAmount.Text = "Php 0.00";

            labelTotal.Text = "Php 0.00";
            labelVAT.Text = "Php 0.00";
            labelAmountToPay.Text = "Php 0.00";
            labelChange.Text = "Php 0.00";
        }
    }
}
