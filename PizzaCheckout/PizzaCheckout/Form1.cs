using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PizzaCheckout
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void UpdatePrice()
        {
            double size = 0, toppings = 0, subtotal = 0, tax = 0, total = 0;


            if (samallRadioButton.Checked)
                size = 7.95;
            else if (mediumvisaRadioButton.Checked)
                size = 11.95;
            else if (largeRadioButton.Checked)
                size = 14.95;
            else if (supremeRadioButton.Checked)
                size = 18.95;


            if (extracheeseCheckBox.Checked) toppings += 0.95;
            if (groundbeefCheckBox.Checked) toppings += 0.95;
            if (anchoivesCheckBox.Checked) toppings += 0.95;
            if (oliveCheckBox.Checked) toppings += 0.95;
            if (pepperoniCheckBox.Checked) toppings += 0.95;
            if (jalapenoCheckBox.Checked) toppings += 0.95;
            if (baconCheckBox.Checked) toppings += 0.95;
            if (mushroomsCheckBox.Checked) toppings += 0.95;
            if (italianCheckBox.Checked) toppings += 0.95;
            if (hamCheckBox.Checked) toppings += 0.95;
            if (onionCheckBox.Checked) toppings += 0.95;
            if (greenCheckBox.Checked) toppings += 0.95;
            
            subtotal = size + toppings;
            tax = subtotal * 0.14;
            total = subtotal + tax;

            pizzaTextBox.Text = size.ToString("C");
            toppingsTextBox.Text = toppings.ToString("C");
            subtotalTextBox.Text = subtotal.ToString("C");
            taxTextBox.Text = tax.ToString("C");
            totalTextBox.Text = total.ToString("C");
        }

        private void samallRadioButton_CheckedChanged(object sender, EventArgs e) => UpdatePrice();
        private void mediumRadioButton_CheckedChanged(object sender, EventArgs e) => UpdatePrice();
        private void largeRadioButton_CheckedChanged(object sender, EventArgs e) => UpdatePrice();
        private void supremeRadioButton_CheckedChanged(object sender, EventArgs e) => UpdatePrice();

        private void extracheeseCheckBox_CheckedChanged(object sender, EventArgs e) => UpdatePrice();
        private void groundbeefCheckBox_CheckedChanged(object sender, EventArgs e) => UpdatePrice();
        private void anchoivesCheckBox_CheckedChanged(object sender, EventArgs e) => UpdatePrice();
        private void oliveCheckBox_CheckedChanged(object sender, EventArgs e) => UpdatePrice();
        private void pepperoniCheckBox_CheckedChanged(object sender, EventArgs e) => UpdatePrice();
        private void jalapenoCheckBox_CheckedChanged(object sender, EventArgs e) => UpdatePrice();
        private void baconCheckBox_CheckedChanged(object sender, EventArgs e) => UpdatePrice();
        private void mushroomsCheckBox_CheckedChanged(object sender, EventArgs e) => UpdatePrice();
        private void italianCheckBox_CheckedChanged(object sender, EventArgs e) => UpdatePrice();
        private void hamCheckBox_CheckedChanged(object sender, EventArgs e) => UpdatePrice();
        private void onionCheckBox_CheckedChanged(object sender, EventArgs e) => UpdatePrice();
        private void greenCheckBox_CheckedChanged(object sender, EventArgs e) => UpdatePrice();



        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void placeorderButton_Click(object sender, EventArgs e)
        {

            string name = nameTextbox.Text;
            string address = addressTextbox.Text;
            string telephone = telephoneTextbox.Text;
            string telephone2 = telephone2Textbox.Text;


            string payment = "";
            if (visaRadioButton.Checked) payment = "Visa";
            else if (masterRadioButton.Checked) payment = "MasterCard";
            else if (chequeRadioButton.Checked) payment = "Cheque";
            else if (cashRadioButton.Checked) payment = "Cash";


            double size = 0;
            string pizzasize = "";
            if (samallRadioButton.Checked) { size = 7.95; pizzasize = "Small"; }
            else if (mediumvisaRadioButton.Checked) { size = 11.95; pizzasize = "Medium"; }
            else if (largeRadioButton.Checked) { size = 14.95; pizzasize = "Large"; }
            else if (supremeRadioButton.Checked) { size = 18.95; pizzasize = "supreme"; }

            double toppings = 0;
            List<string> selecttoppings = new List<string>();

            if (extracheeseCheckBox.Checked) { toppings += 0.95; selecttoppings.Add("Extra Cheese"); }
            if (groundbeefCheckBox.Checked) { toppings += 0.95; selecttoppings.Add("Mushrooms"); }
            if (anchoivesCheckBox.Checked) { toppings += 0.95; selecttoppings.Add("Green Pepper"); }
            if (oliveCheckBox.Checked) { toppings += 0.95; selecttoppings.Add("Onion"); }
            if (pepperoniCheckBox.Checked) { toppings += 0.95; selecttoppings.Add("Ground Beef"); }
            if (jalapenoCheckBox.Checked) { toppings += 0.95; selecttoppings.Add("Anchovies"); }
            if (baconCheckBox.Checked) { toppings += 0.95; selecttoppings.Add("Olives"); }
            if (mushroomsCheckBox.Checked) { toppings += 0.95; selecttoppings.Add("Pepperoni"); }
            if (italianCheckBox.Checked) { toppings += 0.95; selecttoppings.Add("Jalapeños"); }
            if (hamCheckBox.Checked) { toppings += 0.95; selecttoppings.Add("Bacon"); }
            if (onionCheckBox.Checked) { toppings += 0.95; selecttoppings.Add("Italian Sausage"); }
            if (greenCheckBox.Checked) { toppings += 0.95; selecttoppings.Add("Ham"); }


            double subtotal = size + toppings;
            double taxrate = subtotal * 0.14;
            double total = subtotal + taxrate;

            
            string message = $"Sold To: {name}\n" +
                             $"Address: {address}\n" +
                             $"Telephone: {telephone} - {telephone2}\n\n" +
                             $"Paid by: {payment}\n\n" +
                             $"Pizza Size: {pizzasize}\n" +
                             "Toppings:\n                 " + string.Join("\n                 ",     selecttoppings) + "\n\n" +
                             $"Pizza: {size:C}\n" +
                             $"Toppings: {toppings:C}\n" +
                             $"Subtotal: {subtotal:C}\n" +
                             $"Tax (8%): {taxrate:C}\n" +
                             $"Total: {total:C}";

            MessageBox.Show(message, "Order Details");
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            nameTextbox.Clear();
            telephoneTextbox.Clear();
            addressTextbox.Clear();
            chequeTextbox.Clear();
            telephone2Textbox.Clear();

            visaRadioButton.Checked = false;
            masterRadioButton.Checked = false;
            chequeRadioButton.Checked = false;
            cashRadioButton.Checked = false;

            samallRadioButton.Checked = false;
            mediumvisaRadioButton.Checked = false;
            largeRadioButton.Checked = false;
            supremeRadioButton.Checked = false;

            extracheeseCheckBox.Checked = false;
            groundbeefCheckBox.Checked = false;
            anchoivesCheckBox.Checked = false;
            oliveCheckBox.Checked = false;
            pepperoniCheckBox.Checked = false;
            jalapenoCheckBox.Checked = false;
            baconCheckBox.Checked = false;
            mushroomsCheckBox.Checked = false;
            italianCheckBox.Checked = false;
            hamCheckBox.Checked = false;
            onionCheckBox.Checked = false;
            greenCheckBox.Checked = false;

            pizzaTextBox.Clear();
            toppingsTextBox.Clear();
            subtotalTextBox.Clear();
            taxTextBox.Clear();
            totalTextBox.Clear();



        }
    }
}
