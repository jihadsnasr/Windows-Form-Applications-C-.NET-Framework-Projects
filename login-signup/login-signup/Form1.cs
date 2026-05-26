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
using System.Web;
using System.Security.Cryptography;
using BCrypt.Net;

namespace login_signup
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\\Users\\user\\Documents\\signupproj.accdb";


        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // sign up button
            if(textBox1.Text=="" && textBox2.Text == "")
            {
                MessageBox.Show("Please fill out all fields.");
                return;
            }

            using (OleDbConnection conn = new OleDbConnection(connString))
            {

                conn.Open();

                string sql = "select count(*) from users where username=?";
                OleDbCommand cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.AddWithValue("?", textBox1.Text);

                int counter = (int)cmd.ExecuteScalar();

                if (counter > 0)
                {
                    MessageBox.Show("Username taken");
                    return;
                }
               
                
                string username = textBox1.Text;
                string pass = textBox2.Text;

                string safePass = BCrypt.Net.BCrypt.EnhancedHashPassword(pass, workFactor: 12);


                string sql2 = "insert into users ([username], [password]) values (?,?)";
                OleDbCommand cmd2 = new OleDbCommand(sql2, conn);
                cmd2.Parameters.AddWithValue("?", username);
                cmd2.Parameters.AddWithValue("?", safePass);

                cmd2.ExecuteNonQuery();

                
                Form2 f2 = new Form2("newuser#D@E!@DAFDSXCBCD@#$%TA$T@#$^!$ERGADFSGA");
                this.Hide();
                f2.ShowDialog();

            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" && textBox2.Text == "")
            {
                MessageBox.Show("Please fill out all fields.");
                return;
            }

            using (OleDbConnection conn = new OleDbConnection(connString))
            {

                conn.Open();

                string sql = "select password from users where username=?";
                OleDbCommand cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.AddWithValue("?", textBox1.Text);

                OleDbDataReader dr = cmd.ExecuteReader();

                if(!dr.Read())
                {
                    MessageBox.Show("Username not found");
                    return;
                }


                string username = textBox1.Text;
                string pass = textBox2.Text;
                string storedPass = dr["password"].ToString();

                bool isPass = BCrypt.Net.BCrypt.EnhancedVerify(pass, storedPass);

                if (isPass)
                {
                    
                    Form2 f2 = new Form2(username);
                    this.Hide();
                    f2.ShowDialog();

                }
                else
                {
                    MessageBox.Show("Wrong Password");
                }
         
                


                


            }
        }
    }
}
