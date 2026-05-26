using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ebplab3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            DateTime date = DateTime.Now;
            dateTimePicker1.Value = date;
            comboBox1.SelectedIndex = -1;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string[] months = { "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" };
            int day = dateTimePicker1.Value.Day;
            string month = months[dateTimePicker1.Value.Month - 1];
            int year = dateTimePicker1.Value.Year;
            string dateS = day+" " + month + " " + year;
            if (comboBox1.SelectedIndex != -1 && textBox1.Text!="" && dateTimePicker1.Value != DateTime.Now)
            {
                MessageBox.Show(("Name: " + textBox1.Text + "\nD.O.B: "+dateS + "\nPreferences: " + comboBox1.SelectedItem.ToString() ),"Summary of your application" , MessageBoxButtons.OK);
            }           
        }
    }
}
