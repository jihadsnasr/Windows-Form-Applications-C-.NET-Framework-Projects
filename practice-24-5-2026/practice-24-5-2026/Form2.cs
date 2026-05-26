using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace practice_24_5_2026
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        string connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\\Users\\user\\Documents\\loginsys.accdb";

        private void button1_Click(object sender, EventArgs e)
        {
            using (OleDbConnection conn = new OleDbConnection(connString))
            {
                conn.Open();

                string username = usernameTxtBox.Text;
                string pass = passTxtBox.Text;

                string sql = "Select count(*) from users where username=? and password=?";

                OleDbCommand cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@pass", pass);

                if((int)cmd.ExecuteScalar() > 0)
                {
                    Form3 f3 = new Form3(username);
                    this.Close();
                    f3.Show();

                }
                else
                {
                    MessageBox.Show("not found, register please.");
                }
            }
        }
    }
}
