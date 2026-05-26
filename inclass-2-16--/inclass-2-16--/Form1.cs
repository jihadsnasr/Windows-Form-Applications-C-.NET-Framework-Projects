using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace inclass_2_16__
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

        private void display(object sender, MouseEventArgs e)
        {
            label2.Text =  e.Location.X.ToString() + "," + e.Location.Y.ToString() ;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Mouse_Leave(object sender, EventArgs e)
        {
            listBox1.Text = String.Format(

                "Mouse Leave: {0:hh:mm:ss}", DateTime.Now

                );
        }
        private void Mouse_Up(object sender, EventArgs e)
        {
            listBox1.Text = String.Format(

                "Mouse Up: {0:hh:mm:ss}", DateTime.Now

                );
        }
        private void Mouse_Down(object sender, EventArgs e)
        {
            listBox1.Text = String.Format(

                "Mouse Down: {0:hh:mm:ss}", DateTime.Now

                );
        }
        private void Mouse_Enter(object sender, EventArgs e)
        {
            listBox1.Items.Add(

                String.Format("Mouse Enter: {0:hh:mm:ss}", DateTime.Now)

                );
        }
        private void button1_Click(object sender, EventArgs e)
        {
            label2.Text = "";
            listBox1.Items.Clear();
        }

    }
}
