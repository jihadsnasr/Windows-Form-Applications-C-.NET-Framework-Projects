using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ex2Ebplab3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("E");
            listBox1.Items.Add("C");
            listBox1.Items.Add("A");
            listBox1.Items.Add("B");            
            listBox1.Items.Add("D");            
            listBox1.Items.Add("F");


        }

        private void button2_Click(object sender, EventArgs e)
        {
            List<string> list = new List<string>();
            foreach (var item in listBox1.Items)
            {
                list.Add(item.ToString());
            }
            list.Sort();
            listBox1.Items.Clear();
            foreach (var item in list)
            {
                listBox1.Items.Add(item);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if(listBox1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select an item to remove.");
            }

            else
            {
                listBox1.Items.Remove(listBox1.SelectedItem);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Text = listBox1.Items.Count.ToString();
            textBox2.Text = listBox1.SelectedIndex.ToString();
        }
    }
}
