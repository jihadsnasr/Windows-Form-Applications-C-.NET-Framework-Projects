using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace practice_24_5_2026
{
    public partial class Form3 : Form
    {
        string username;
        public Form3(string username)
        {
            InitializeComponent();
            this.username = username;
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            label2.Text = username;
        }
    }
}
