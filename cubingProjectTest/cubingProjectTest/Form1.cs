using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace cubingProjectTest
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Color f = new Color();
            Color u = new Color();
            Color b = new Color();
            Color d = new Color();
            Color r = new Color();
            Color l = new Color();
            f = F.BackColor;
            u = U.BackColor;
            b = B.BackColor;
            d = D.BackColor;
            
            F.BackColor = d;
            U.BackColor = f;
            B.BackColor = u;
            D.BackColor = b;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Color f = new Color();
            Color u = new Color();
            Color b = new Color();
            Color d = new Color();
            Color r = new Color();
            Color l = new Color();
            f = F.BackColor;
            u = U.BackColor;
            b = B.BackColor;
            d = D.BackColor;

            F.BackColor = u;
            U.BackColor = b;
            B.BackColor = d;
            D.BackColor = f;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Color f = new Color();
            Color u = new Color();
            Color b = new Color();
            Color d = new Color();
            Color r = new Color();
            Color l = new Color();
            f = F.BackColor;
            u = U.BackColor;
            b = B.BackColor;
            d = D.BackColor;
            r = R.BackColor;
            l = L.BackColor;

            F.BackColor = r;
            L.BackColor = f;
            B.BackColor = l;
            R.BackColor = b;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Color f = new Color();
            Color u = new Color();
            Color b = new Color();
            Color d = new Color();
            Color r = new Color();
            Color l = new Color();
            f = F.BackColor;
            u = U.BackColor;
            b = B.BackColor;
            d = D.BackColor;
            r = R.BackColor;
            l = L.BackColor;

            F.BackColor = l;
            L.BackColor = b;
            B.BackColor = r;
            R.BackColor = f;
        }
    }
}
