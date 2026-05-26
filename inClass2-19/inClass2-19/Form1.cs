using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace inClass2_19
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void display(object sender, EventArgs e)
        {
            label1.Text = ((ToolStripItem)sender).Text;
        }
        private void toolStripLabel2_Click(object sender, EventArgs e)
        {

        }
        private void toolStripLabel2_MouseHover(object sender, EventArgs e)
        {
            toolStripLabel2.ShowDropDown();
        }

        private void toolStripLabel1_MouseHover(object sender, EventArgs e)
        {
            toolStripLabel1.ShowDropDown();
        }

        private void toolStripLabel3_Click(object sender, EventArgs e)
        {

        }
    }
}
