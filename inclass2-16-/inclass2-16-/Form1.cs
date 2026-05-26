using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace inclass2_16_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void hScrollBar1_Scroll(object sender, ScrollEventArgs e)
        {
            label1.Text  = e.NewValue.ToString();
            hScrollBar2.Value = hScrollBar1.Value;
            numericUpDown1.Value = hScrollBar1.Value;
            pictureBox1.BackColor = Color.FromArgb(hScrollBar1.Value, hScrollBar2.Value, hScrollBar3.Value);
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            hScrollBar2.Value = Convert.ToInt32(numericUpDown1.Value);

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            hScrollBar1.Value = 7;
            hScrollBar1.Minimum = 1;
            hScrollBar1.Maximum = 255;
            hScrollBar1.SmallChange = 1;
            hScrollBar1.LargeChange = 11;
            hScrollBar2.Minimum = hScrollBar1.Minimum;
            hScrollBar2.Maximum = hScrollBar1.Maximum;
            hScrollBar2.Value = hScrollBar1.Value;
            hScrollBar2.LargeChange = hScrollBar1.LargeChange;
            hScrollBar2.SmallChange = hScrollBar1.SmallChange;
            numericUpDown1.Minimum = hScrollBar1.Minimum;
            numericUpDown1.Maximum = hScrollBar1.Maximum;
            numericUpDown1.Value = hScrollBar1.Value;
        }

        private void hScrollBar3_Scroll(object sender, ScrollEventArgs e)
        {
            pictureBox1.BackColor = Color.FromArgb(hScrollBar1.Value, hScrollBar2.Value, hScrollBar3.Value);

        }

        private void hScrollBar2_Scroll(object sender, ScrollEventArgs e)
        {
            pictureBox1.BackColor = Color.FromArgb(hScrollBar1.Value, hScrollBar2.Value, hScrollBar3.Value);

        }
    }
}
