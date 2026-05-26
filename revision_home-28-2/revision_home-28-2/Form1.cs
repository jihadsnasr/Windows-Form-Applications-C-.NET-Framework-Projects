using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace revision_home_28_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(numericUpDown1.Value < 0 ) 
                MessageBox.Show("POSTIVE NUMBER ONLY");
            else { 
            
            
                progressBar1.Maximum = (int)numericUpDown1.Value;
                progressBar1.Value += 1;




                timer1.Start();



            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (progressBar1.Value == progressBar1.Maximum)
            {

                timer1.Stop();
                MessageBox.Show("DONE");
                numericUpDown1.ResetText();
                progressBar1.Value = 0;
            }
            else
                progressBar1.Value += 1;
        }
    }
}
