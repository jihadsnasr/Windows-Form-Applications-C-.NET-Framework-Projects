using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace connectingToAccessPractice
{
    public partial class Form1 : Form
    {
        private string connStr = @"Provider=Microsoft.ACE.OLEDB.16.0;Data Source=C:\Users\user\Documents\Database1.accdb;";

        public Form1()
        {
            InitializeComponent();
        }

        private void TestConnection()
        {
            using (OleDbConnection conn = new OleDbConnection(connStr))
            {
                try
                {
                    conn.Open();
                    MessageBox.Show("Connected successfully");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            TestConnection();
        }
    }
}