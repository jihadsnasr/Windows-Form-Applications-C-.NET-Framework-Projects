using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;
using System.Xml.Linq;

namespace databasesAccessPractice
{
    public partial class Form1 : Form
    {
        OleDbConnection con;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void LoadData()
        {
            listBoxDB.Items.Clear();

            try
            {
                con.Open();

                OleDbCommand cmd = new OleDbCommand("SELECT * FROM Table1", con);
                OleDbDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    listBoxDB.Items.Add(
                        dr["ID"].ToString() + "#" +
                        dr["Age"].ToString() + "#" +
                        dr["FirstName"].ToString() + "#" +
                        Convert.ToDateTime(dr["Updated"]).ToShortDateString()
                    );
                }

                dr.Close();
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }

        private void listBoxDB_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxDB.SelectedItem == null)
                return;

            string line = listBoxDB.SelectedItem.ToString();
            string[] parts = line.Split('#');

            txtID.Text = parts[0];
            nudAge.Value = Convert.ToDecimal(parts[1]);
            txtName.Text = parts[2];
            dtpUpdated.Value = Convert.ToDateTime(parts[3]);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}