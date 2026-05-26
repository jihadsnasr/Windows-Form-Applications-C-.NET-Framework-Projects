using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JihadNasr___Lab7
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.Items.AddRange(new string[] { "mike", "fadi", "joe", "pierre" });
            progressBar1.Value = 0;
            progressBar1.Minimum = 0;
            progressBar1.Maximum = 15;
            button1.Enabled = false;
            seconds = 0;
            timer1.Enabled = true;
            label3.Text = "0 s";
            textBox1.Text = "";
            comboBox1 .SelectedIndex = -1;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(comboBox1.SelectedIndex != -1 && textBox1.Text != "")
            {
                if(textBox1.Text== "ABCCCNE")
                {
                    timer1.Stop();
                    MessageBox.Show("Welcome " + comboBox1.SelectedItem.ToString());
                    Form1_Load(sender, e);
                }
                else
                {
                    MessageBox.Show("Wrong Password");
                }
            }
        }
        int seconds = 0;
        private void timer1_Tick(object sender, EventArgs e)
        {
            if(seconds < 15)
            {
                seconds++;
                progressBar1.Value = seconds;
                label3.Text = seconds.ToString() + " s";
            }
            else
            {
                timer1.Stop();
                MessageBox.Show("Time's up!");            
                seconds = 0;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if(textBox1.Text.Length > 3 && comboBox1.SelectedIndex != -1)
            {
                button1.Enabled = true;
            }
            else
            {
                button1.Enabled = false;
            }
        }
    }
}
