using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace tree_view_online
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            tv1.Nodes.Add(new TreeNode("aaa"));
            tv1.Nodes.Add(new TreeNode("bbb"));
            tv1.Nodes.Add(new TreeNode("ccc"));

            tv1.Nodes[0].Nodes.Add(new TreeNode("aaa-1"));
            tv1.Nodes[0].Nodes.Add(new TreeNode("aaa-2"));
            tv1.Nodes[0].Nodes.Add(new TreeNode("aaa-3"));

            tv1.Nodes[1].Nodes.Add(new TreeNode("bbb-1"));
            tv1.Nodes[1].Nodes.Add(new TreeNode("bbb-2"));
            tv1.Nodes[1].Nodes.Add(new TreeNode("bbb-3"));

            tv1.Nodes[2].Nodes.Add(new TreeNode("ccc-1"));
            tv1.Nodes[2].Nodes.Add(new TreeNode("ccc-2"));
            tv1.Nodes[2].Nodes.Add(new TreeNode("ccc-3"));

            tv1.CheckBoxes = true;

        }

        private void tv1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            MessageBox.Show(tv1.SelectedNode.FullPath);
            tv1.SelectedNode.Expand();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < tv1.Nodes.Count; i++)
            {
                for (int j = 0; j < tv1.Nodes[i].Nodes.Count; j++)
                {
                    if (tv1.Nodes[i].Nodes[j].Checked)
                    {
                        MessageBox.Show(tv1.Nodes[i].Nodes[j].FullPath);
                    }
                }
            }
        }
    }
}
