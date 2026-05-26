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
namespace revision_2_22_v2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Clear();          
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            openFileDialog1.FilterIndex = 2;
            DialogResult dr = openFileDialog1.ShowDialog();
            
            if (dr == DialogResult.OK)
            {
                string path = openFileDialog1.FileName;
                string ext = Path.GetExtension(path).ToLower();

                if(ext == ".txt")
                {
                    using (StreamReader sr = new StreamReader(path))
                    {
                        textBox1.Text = sr.ReadToEnd();
                    }
                }
                else if(ext == ".png" || ext == ".jpg" || ext == ".jpeg")
                {
                    pictureBox1.Image = Image.FromFile(path);
                }
                else
                    textBox1.Text = "Unsupported file type.";
            }
        }
    }
}
