using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace td2_ex1_at_home
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(textBox1.Text == "" || comboBox1.SelectedItem == null
                || ((!radioButton3.Checked && !radioButton4.Checked)) || numericUpDown1.Value == 0)
            {
                MessageBox.Show("Please fill all values.");
                return;
            }
            string name = textBox1.Text;
            string country = comboBox1.SelectedItem.ToString();
            string gender;
            if (radioButton3.Checked)
                gender = "Male";
            else
                gender = "Female";
            string date = dateTimePicker1.Value.ToShortDateString();
            int age = (int)numericUpDown1.Value;
            bool s = checkBox1.Checked;
            string subscription = s ? "Subscribed" : "Not Subscribed";
            

            string message = $"{name} | {country} | {gender}" +
                             $" | {date} | {age} | {subscription}";
        
            listBox1.Items.Add(message);
            button2_Click(sender, e);

        }

        int name=0, country=0, gender=0, date=0, age = 0;

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            name++;
            if (name==1)
                progressBar1.Value += 20;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            country++;
            if(country==1)
                progressBar1.Value += 20;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            comboBox1.SelectedItem = null;
            radioButton3.Checked = false;
            radioButton4.Checked = false;
            dateTimePicker1.Value = DateTime.Now;
            numericUpDown1.Value = 0;
            checkBox1.Checked = false;
            progressBar1.Value = 0;
                
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
            gender++;
            if(gender==1)
                progressBar1.Value += 20;
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

            if (dateTimePicker1.Value != DateTime.Now && date == 0)
            {
                date++;
                progressBar1.Value += 20;
            }
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            age++;
            if (age==1)
                progressBar1.Value += 20;
        }
    }
}
