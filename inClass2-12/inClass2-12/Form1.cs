using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace inClass2_12
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void Input_CheckedChanged(object sender, EventArgs e)
        {
            if(sender is CheckBox)
            {
                CheckBox ck = (CheckBox)sender;
                listBoxValues.Items.Add(ck.Name + "=" + ck.Checked);
            }
            if(sender is RadioButton)
            {
                RadioButton ck = (RadioButton)sender;
                listBoxValues.Items.Add(ck.Name + "=" + ck.Checked);
            }
        }
    }
}
