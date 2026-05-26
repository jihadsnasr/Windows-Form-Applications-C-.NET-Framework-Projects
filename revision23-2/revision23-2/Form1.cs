using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace revision23_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox2.Text += textBox1.Text +"|";
        }

        private void button2_Click(object sender, EventArgs e)
        {
           string str = textBox2.Text;
            
            List <string> lst = str.Split('|').ToList();

            lst.Remove(textBox1.Text);

            textBox2.Text = string.Join("|", lst);

        }
    }
}
