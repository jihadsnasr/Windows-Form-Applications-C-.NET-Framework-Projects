using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;

namespace practice_24_5_2026
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        string connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\\Users\\user\\Documents\\loginsys.accdb";

        private void button1_Click(object sender, EventArgs e)
        {

            if(string.IsNullOrEmpty(passTxtBox.Text) && string.IsNullOrEmpty(usernameTxtBox.Text))
            {
                MessageBox.Show("Fill all fields.");
                return;
            }
            if (!isReady)
            {
                return;
            }

            using (OleDbConnection conn = new OleDbConnection(connString))
            {

                string username = usernameTxtBox.Text;
                string pass = passTxtBox.Text;

                conn.Open();



                string sql = "insert into users([username], [password]) values (?, ?)";

                OleDbCommand cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@pass", pass);
                
                cmd.ExecuteNonQuery();

                usernameTxtBox.Text = "";
                passTxtBox.Text = "";
               
                


            }

        }

        bool isReady = false;

        private void usernameTxtBox_TextChanged(object sender, EventArgs e)
        {
            timer1.Enabled = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            button1.Enabled = false;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            using (OleDbConnection conn = new OleDbConnection(connString))
            {              

                conn.Open();

                string username = usernameTxtBox.Text;

                string sql = "select count(*) from users where username=@username";

                OleDbCommand cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.AddWithValue("@username", username);

                int counter = (int)cmd.ExecuteScalar();

                if (counter > 0)
                {
                    label3.Text = "Username exists.";
                    isReady = false;
                    button1.Enabled = false;
                }
                else
                {
                    label3.Text = "";
                    isReady = true;
                    button1.Enabled = true;
                }

                conn.Close();


            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
            Form2 f2 = new Form2();
            f2.Show();
            this.Hide();
        }
    }
}
