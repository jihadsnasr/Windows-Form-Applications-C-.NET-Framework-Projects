using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace inClass_2_19_v6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add(textBox1.Text);
            textBox1.Clear();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ColorDialog cd = new ColorDialog();
            DialogResult dr = cd.ShowDialog();
            if (dr == DialogResult.OK)
            {
                ForeColor = cd.Color;
                listBox1.ForeColor = cd.Color;
                textBox1.ForeColor = cd.Color;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            FontDialog fd = new FontDialog();
            DialogResult dr = fd.ShowDialog();
            if (dr == DialogResult.OK)
            {
                this.Font = fd.Font;
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            string str = textBox1.Text.Trim();
            int count = (str.Split(' ')).Length;
            textBox2.Text = count.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog fd = new OpenFileDialog();
            DialogResult dr = fd.ShowDialog();
            if (dr == DialogResult.OK)
            {
                using(StreamReader sr = new StreamReader(fd.FileName))
                {
                    textBox1.Text = sr.ReadToEnd();
                }
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            
            

        }

        private void button2_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            DialogResult dr = sfd.ShowDialog();
            if (dr == DialogResult.OK)
            {
                using(StreamWriter sr = new StreamWriter(sfd.FileName))
                {
                    sr.WriteLine(textBox1.Text);
                }
            }
        }
    }
}
