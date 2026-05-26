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

namespace revision_at_home_28_2_ex2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string str = textBox2.Text;
            Array arr = str.Split('|');
            List <string> list = new List<string>();

            if (checkBox1.Checked)
            {

                foreach (string s in arr)
                {
                    if (!list.Contains(s))
                    {
                        list.Add(s);
                    }
                }
                if (!list.Contains(textBox1.Text))
                {
                    list.Add(textBox1.Text.ToString());
                    textBox1.Clear();
                }

                else
                {
                    MessageBox.Show("The item is already in the list.");
                }
                string result = string.Join("|", list);
                textBox2.Clear();                
                textBox2.Text = result;
            }
            else
            {
                textBox2.Text += textBox1.Text+"|";
                textBox1.Clear();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
            string str = textBox2.Text;
            Array arr = str.Split('|');

            ArrayList list = new ArrayList();
            foreach (string s in arr)
            {
                list.Add(s);
            }
            if (list.Contains(textBox1.Text))
            {
                list.Remove(textBox1.Text);
                string result = string.Join("|", list.ToArray());
                textBox2.Text = result;
                textBox1.Clear();
            }
            else
                MessageBox.Show("The item is not in the list.");
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                string str = textBox2.Text;
                Array arr = str.Split('|');

                List<string> list = new List<string>();
                foreach (string s in arr)
                {
                    if (!list.Contains(s))
                        list.Add(s);
                }
                string result = string.Join("|", list);
                textBox2.Text = result;
            }
        }
    }
}
