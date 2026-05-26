using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab6_Jihad_Nasr
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            listBox1.Items.AddRange(new string[] { "Football", "Basketball", "Baseball", "Tennis", "Hockey" });
            button1 .Enabled = false;
            button2 .Enabled = false;
            listBox1.SelectionMode = SelectionMode.MultiExtended;
            listBox2.SelectionMode = SelectionMode.MultiExtended;
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(listBox1.Items.Count > 0)
            {
                button1.Enabled = true;

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            for (int i = listBox1.SelectedIndices.Count - 1; i >= 0; i--)
            {
                int index = listBox1.SelectedIndices[i];
                listBox2.Items.Add(listBox1.Items[index]);
                listBox1.Items.RemoveAt(index);
            }
            
            button1.Enabled = listBox1.SelectedItems.Count > 0;
            button2.Enabled = listBox2.Items.Count > 0;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            for (int i = listBox2.SelectedIndices.Count - 1; i >= 0; i--)
            {
                int index = listBox2.SelectedIndices[i];
                listBox2.Items.RemoveAt(index);
            }
            if(listBox2.Items.Count == 0)
            {
                button2.Enabled = false;
            }
            
        }
    }
}
