using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace inclass2_16
{
    
    public partial class Form1 : Form
    {
        double sec = 0, min=0, hr=0;
        public Form1()
        {
            InitializeComponent();
            textBox1.ReadOnly = true;
        }
        bool isRunning = false;
        private void button1_Click(object sender, EventArgs e)
        {
            if (isRunning)
            {
                timer1.Start();
                button1.Text = "Stop";
            }
            if(!isRunning)
            {
                timer1.Stop();
                button1.Text = "Start";
            }
            isRunning = !isRunning;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            sec++;
            if(sec == 10)
            {
                min++;
                sec = 0;
            }
            if (min == 60)
            {
                hr++;
                min = 0;
            }
            string str =  hr.ToString() + ":" + min.ToString() + ":" + sec.ToString();  
            textBox1.Text = str;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
