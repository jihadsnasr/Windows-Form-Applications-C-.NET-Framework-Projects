using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace td2_ex2_home
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Add("Milk");
            comboBox1.Items.Add("Bread");
            comboBox1.Items.Add("Cheese");
            comboBox1.Items.Add("Rice");
            comboBox1.Items.Add("Sugar");
            comboBox1.Items.Add("Flour");

            for(int i=0;i<=50; i++) 
                comboBox2.Items.Add(i);

            comboBox2.SelectedIndex = 0;
            listBox1.BackColor = Color.Gray;
            listBox1.ForeColor = Color.White;
            textBox1.Text = "1";
            comboBox2.SelectedIndex = 0;
            comboBox2.MaxDropDownItems = 10;
            string header = string.Format(
            "{0,-10} {1,-12} {2,-12} {3,-5} {4,-12} {5,-10} {6,-12}",
            "Invoice", "Category", "Product", "Qty", "UnitPrice", "Discount", "Total");

            listBox2.Items.Add(header);
            //listBox2.Items.Add("Invoice\t Category \t Product \t Qty\t Unit Price \t Discount\t Total Invoice");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null || numericUpDown1.Value == 0 || comboBox2.SelectedItem == null || listBox1.SelectedItem==null)
            {
                MessageBox.Show("Please enter all the required information.");
                return;
            }
            string num = textBox1.Text;
            string cat = comboBox1.SelectedItem.ToString();
            string prod = listBox1.SelectedItem.ToString();
            string qty = comboBox2.SelectedItem.ToString();
            string unitPrice = numericUpDown1.Value.ToString();
            bool discount = checkBox1.Checked;

            double totalInvoice = Convert.ToDouble(qty) * Convert.ToDouble(unitPrice);
            string result = string.Format(
                "{0,-10} {1,-12} {2,-12} {3,-5} {4,-12} {5,-10} {6,-12}",
                num,
                cat,
                prod,
                qty,
                "$" + unitPrice,
                discount ? "None" : "5%",
                "$" + totalInvoice.ToString("0.00"));

            //string result = $"{num}, \t {cat}, {prod}\t{qty}, $ {unitPrice}, \t {(discount ? "none" : "5%")}, \t ${totalInvoice:00.00}";
            listBox2.Items.Add(result);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(comboBox1.SelectedIndex == 0)
            {
                listBox1.Items.Clear();
                listBox1.Items.Add("Milk v1");
                listBox1.Items.Add("Milk v2");
                listBox1.Items.Add("Milk v3");
                listBox1.Items.Add("Milk v4");
            }
            if (comboBox1.SelectedIndex == 1)
            {
                listBox1.Items.Clear();
                listBox1.Items.Add("Bread v1");
                listBox1.Items.Add("Bread v2");
                listBox1.Items.Add("Bread v3");
                listBox1.Items.Add("Bread v4");
            }
            if (comboBox1.SelectedIndex == 2)
            {
                listBox1.Items.Clear();
                listBox1.Items.Add("Cheese v1");
                listBox1.Items.Add("Cheese v2");
                listBox1.Items.Add("Cheese v3");
                listBox1.Items.Add("Cheese v4");
            }
            if(comboBox1.SelectedIndex == 3)
            {
                listBox1.Items.Clear();
                listBox1.Items.Add("Rice v1");
                listBox1.Items.Add("Rice v2");
                listBox1.Items.Add("Rice v3");
                listBox1.Items.Add("Rice v4");
            }
            if (comboBox1.SelectedIndex == 4)
            {
                listBox1.Items.Clear();
                listBox1.Items.Add("Sugar v1");
                listBox1.Items.Add("Sugar v2");
                listBox1.Items.Add("Sugar v3");
                listBox1.Items.Add("Sugar v4");
            }
            if (comboBox1.SelectedIndex == 5)
            {
                listBox1.Items.Clear();
                listBox1.Items.Add("Flour v1");
                listBox1.Items.Add("Flour v2");
                listBox1.Items.Add("Flour v3");
                listBox1.Items.Add("Flour v4");
            }
        }
    }
}
