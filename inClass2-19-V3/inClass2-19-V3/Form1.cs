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

namespace inClass2_19_V3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            openFileDialog1.Filter = "Text files (*txt)|*.txt|Sql files|*.sql";
            openFileDialog1.InitialDirectory =@"C:\"; // use @ to use strings exactly as typed, no \n
            openFileDialog1.Multiselect = true;       
        }

        private void button1_Click(object sender, EventArgs e)
        {
           DialogResult r = openFileDialog1.ShowDialog();
            if (r == DialogResult.OK)
            {
                textBox1.Text = openFileDialog1.FileName;
                listBox1.DataSource = openFileDialog1.FileNames;
                using (StreamReader sr = new StreamReader(openFileDialog1.FileName))
                {
                    textBox2.Text = sr.ReadToEnd();
                }
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(listBox1.SelectedIndex >= 0)
            {
                textBox2.Clear();
                using (StreamReader sr = new StreamReader(listBox1.SelectedItem.ToString()))
                {
                    textBox2.Text = sr.ReadToEnd();
                }

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            DialogResult r = sfd.ShowDialog();
            if(r == DialogResult.OK)
            {
                using(StreamWriter sw = new StreamWriter(sfd.FileName))
                {
                    sw.WriteLine(textBox2.Text);
                }
            }
        }
    }
}
