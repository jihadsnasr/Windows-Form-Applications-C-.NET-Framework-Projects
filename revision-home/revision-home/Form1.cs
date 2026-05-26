using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
namespace revision_home
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null) return;

            string model = comboBox2.SelectedItem.ToString();

            if (model == "Dell Inspiron 15")
            {
                textBox1.Text = "650";  
            }
            else if (model == "Dell Vostro 3510")
            {
                textBox1.Text = "700";  
            }
            else if (model == "Dell AIO INSPIRON I5400")
            {
                textBox1.Text = "950";  
            }
            else if (model == "Dell Alienware 25")
            {
                textBox1.Text = "500";   
            }

            else if (model == "HP Omen-DC0020NR")
            {
                textBox1.Text = "1200";  
            }
            else if (model == "HP Gaming I5-EC0013DX")
            {
                textBox1.Text = "900";   
            }
            else if (model == "HP Omen - 15 Inch - DH1059NR")
            {
                textBox1.Text = "1300"; 
            }

            else if (model == "Toshiba Satellite C55")
            {
                textBox1.Text = "550";   
            }
            else if (model == "Toshiba Tecra A50")
            {
                textBox1.Text = "850";   
            }
            else if (model == "Toshiba Dynabook Portege")
            {
                textBox1.Text = "1100";  
            }

            else if (model == "Acer Aspire 5")
            {
                textBox1.Text = "600";   
            }
            else if (model == "Acer Nitro 5")
            {
                textBox1.Text = "900";   
            }
            else if (model == "Acer Predator Helios 300")
            {
                textBox1.Text = "1400";  
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            label4.Text = "";
            pictureBox1.Image = null;
            comboBox2.Text = "";
            comboBox2.Items.Clear();

            string brand = comboBox1.SelectedItem.ToString();

            if (brand == "Dell")
            {
                comboBox2.Items.Add("Dell Inspiron 15");
                comboBox2.Items.Add("Dell Vostro 3510");
                comboBox2.Items.Add("Dell AIO INSPIRON I5400");
                comboBox2.Items.Add("Dell Alienware 25");
                pictureBox1.Image = Properties.Resources.dell;
            }
            else if (brand == "HP")
            {
                comboBox2.Items.Add("HP Omen-DC0020NR");
                comboBox2.Items.Add("HP Gaming I5-EC0013DX");
                comboBox2.Items.Add("HP Omen - 15 Inch - DH1059NR");
                pictureBox1.Image = Properties.Resources.hp;
            }
            else if (brand == "Toshiba")
            {
                comboBox2.Items.Add("Toshiba Satellite C55");
                comboBox2.Items.Add("Toshiba Tecra A50");
                comboBox2.Items.Add("Toshiba Dynabook Portege");
                pictureBox1.Image = Properties.Resources.toshiba;
            }
            else if (brand == "Acer")
            {
                comboBox2.Items.Add("Acer Aspire 5");
                comboBox2.Items.Add("Acer Nitro 5");
                comboBox2.Items.Add("Acer Predator Helios 300");
                pictureBox1.Image = Properties.Resources.acer;
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex >= 0 && comboBox2.SelectedIndex >= 0)
            {

                try
                {
                    double price = Convert.ToDouble(textBox1.Text);
                    if (textBox2.Text == "")
                    {
                        label4.Text = "";
                        textBox3.Text = "";
                        return;
                    }

                    double quantity = Convert.ToDouble(textBox2.Text);
                    if (quantity <= 0) return;
                    double total = price * quantity;
                    textBox3.Text = total.ToString();
                    label4.Text = "";

                }
                catch
                {
                    label4.Text = "Invalid Quantity!";
                }
            }
            else
            {
                label4.Text = "Please select a brand and model first!";
            }
            
        }

        private void button1_Click(object sender, EventArgs e)
        {

            bool checkedOne = false;
            string color = "";
            foreach (Control c in groupBox1.Controls)
            {
                if (c is RadioButton)
                {
                    RadioButton rb = (RadioButton)c;

                    if (rb.Checked == true)
                    {
                        checkedOne = true;
                        color = rb.Text;
                        break;
                    }
                }
            }

            bool checkedOne2 = false;
            string memory = "";

            foreach (Control c in groupBox2.Controls)
            {
                if (c is RadioButton)
                {
                    RadioButton rb = (RadioButton)c;

                    if (rb.Checked == true)
                    {
                        checkedOne2 = true;
                        memory = rb.Text;
                        break;
                    }
                }
            }



            if (checkedOne && checkedOne2 && comboBox1.SelectedIndex >= 0 && comboBox2.SelectedIndex >= 0 && textBox2.Text != "")
            {

                string str2 = checkBox1.Checked ? "warranty" : "no warranty";
                string str = $"{comboBox1.Text} | {comboBox2.Text} | {color} | {memory} | {textBox1.Text} | {textBox2.Text} | {dateTimePicker1.Text} | {str2} | {textBox3.Text}\n";
                listBox1.Items.Add(str);
                label4.Text = "";
                comboBox1.Text = "";
                comboBox2.Text = "";
                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
                label4.Text = "";
                groupBox1.Controls.OfType<RadioButton>().ToList().ForEach(rb => rb.Checked = false);
                groupBox2.Controls.OfType<RadioButton>().ToList().ForEach(rb => rb.Checked = false);
                checkBox1.Checked = false;
                dateTimePicker1.ResetText();
            }
            else
            {
                label4.Text = "Please fill in all the fields!";
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            DialogResult dr = sfd.ShowDialog();
            if (dr == DialogResult.OK)
            {
                using (StreamWriter sw = new StreamWriter(sfd.FileName))
                {
                    foreach (var item in listBox1.Items)
                    {
                        sw.WriteLine(item.ToString());
                    }
                }
            }           
        }
    }
}
