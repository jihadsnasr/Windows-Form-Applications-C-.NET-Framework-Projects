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

namespace login_signup
{
    public partial class Form2 : Form
    {
        string username;
        int globalID;
        public Form2(string username)
        {
            InitializeComponent();
            this.username = username;
            if (!newUser())
            {
                globalID = GetId();
            }
        }
        string connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\\Users\\user\\Documents\\signupproj.accdb";

        
        private int GetId()
        {
            using (OleDbConnection conn = new OleDbConnection(connString))
            {

                conn.Open();


                string sql = "select ID from users where username = ?";
                OleDbCommand cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.AddWithValue("?", username);
                
                return (int)cmd.ExecuteScalar();

            }
        }

        private bool newUser()
        {
            using (OleDbConnection conn = new OleDbConnection(connString))
            {
                conn.Open();

                string sql = "select count(*) from tasks where userID = (select ID from users where username=?)";
                OleDbCommand cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.AddWithValue("?", username);

                if((int)cmd.ExecuteScalar() == 0)
                {
                    using (OleDbConnection conn2 = new OleDbConnection(connString))
                    {
                        conn2.Open();

                        string sql2 = "insert into tasks(userID, description) values (?,?)";

                        OleDbCommand cmd2 = new OleDbCommand(sql2, conn2);
                        cmd2.Parameters.AddWithValue("?", globalID);
                        cmd2.Parameters.AddWithValue("?", globalTasks);

                        cmd2.ExecuteNonQuery();

                        conn2.Close();
                    }



                    conn.Close();
                    return true;
                }
                conn.Close();
                return false;

               
            }
        }

        string globalTasks = "";
        private void Form2_Load(object sender, EventArgs e)
        {
            if(username=="newuser#D@E!@DAFDSXCBCD@#$%TA$T@#$^!$ERGADFSGA")
            {
                MessageBox.Show("New user, start by adding your tasks.");
                return;
            }

            if (newUser())
            {
                MessageBox.Show("You never added any tasks, what are you doing with your life?");
                return;
            }
            
            using (OleDbConnection conn = new OleDbConnection(connString))
            {
                conn.Open();       

                string sql = "select description from tasks where userID = (select ID from users where username=?)";
                OleDbCommand cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.AddWithValue("?", username);

                OleDbDataAdapter da = new OleDbDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
               
                string tasks = dt.Rows[0][0].ToString();
                globalTasks = tasks;
                var arr = tasks.Split(',');
                dataGridView1.ClearSelection();
                dataGridView1.Rows.Clear();
                dataGridView1.AllowUserToAddRows = false;
                
                dataGridView1.Columns.Add("Description", "Description");
                dataGridView1.Columns[0].Width = 400;
                foreach ( string task in arr )
                {
                    dataGridView1.Rows.Add(task);
                }
                dataGridView1.AllowUserToAddRows = false;

                conn.Close();
            }


        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("Fill out the input first.");
                return;
            }
            using (OleDbConnection conn = new OleDbConnection(connString))
            {
                conn.Open();

                string newTask = textBox1.Text;
                textBox1.Clear();

                globalTasks += "," + newTask;

                string sql = "update tasks set description=? where userID = ?";
                OleDbCommand cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.AddWithValue("?", globalTasks);
                cmd.Parameters.AddWithValue("?", globalID.ToString());

                cmd.ExecuteNonQuery();

                conn.Close();

                Form2_Load(sender, e);
            }
        }
    }
}
