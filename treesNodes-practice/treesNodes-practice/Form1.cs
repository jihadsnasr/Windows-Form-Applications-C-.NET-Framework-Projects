using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace treesNodes_practice
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            treeView1.Nodes.Add(new TreeNode("A"));
            treeView1.Nodes.Add(new TreeNode("B"));
            treeView1.Nodes.Add(new TreeNode("C"));

            treeView1.Nodes[0].Nodes.Add(new TreeNode("1"));
            treeView1.Nodes[0].Nodes.Add(new TreeNode("2"));
            treeView1.Nodes[0].Nodes.Add(new TreeNode("3"));

            treeView1.Nodes[1].Nodes.Add(new TreeNode("1"));
            treeView1.Nodes[1].Nodes.Add(new TreeNode("2"));
            treeView1.Nodes[1].Nodes.Add(new TreeNode("3"));

            treeView1.Nodes[2].Nodes.Add(new TreeNode("1"));
            treeView1.Nodes[2].Nodes.Add(new TreeNode("2"));
            treeView1.Nodes[2].Nodes.Add(new TreeNode("3"));

        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show(treeView1.SelectedNode.Text, "Tree View", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
        }
    }
}
