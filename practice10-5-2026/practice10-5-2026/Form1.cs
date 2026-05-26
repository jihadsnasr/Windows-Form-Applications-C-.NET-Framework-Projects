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

namespace practice10_5_2026
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        DataSet ds = new DataSet(); 

        private void Form1_Load(object sender, EventArgs e)
        {
            btnCancel.Enabled = false;
            btnSave.Enabled = false;
            button4.Enabled = false;
            button5.Enabled = false;
            button6.Enabled = false;
            button7.Enabled = false;

            textBox1.Enabled = false;
            textBox2.Enabled = false;
            textBox3.Enabled = false;
            textBox4.Enabled = false;
        }

        private void clear_textboxes()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
        }
        string connStr = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\user\Documents\mydb.accdb;";
        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Enabled = true;
            textBox2.Enabled = true;
            textBox3.Enabled = true;
            textBox4.Enabled = true;

            clear_textboxes();
            btnAddNew.Enabled = false;
            btnCancel.Enabled = true;
            btnSave.Enabled = true;
            
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            btnAddNew.Enabled = true;
            btnCancel.Enabled = false;
            btnSave.Enabled = false;
            button4.Enabled = true;
            button5.Enabled = true;
            button6.Enabled = true;
            button7.Enabled = true;
            lblErrors.Text = "";
            textBox1.Enabled = false;
            textBox2.Enabled = false;
            textBox3.Enabled = false;
            textBox4.Enabled = false;
            NavigateRecords();

        }

        int currRow = 0;
        private void NavigateRecords()
        {
            using (OleDbConnection conn = new OleDbConnection(connStr))
            {
                conn.Open();

                string sql = "select FirstName, LastName, JobTitle, Department from users";
                    
                OleDbCommand cmd = new OleDbCommand(sql, conn);
            
                OleDbDataAdapter da = new OleDbDataAdapter(cmd);
                ds.Clear();
                da.Fill(ds);

                string FirstName = ds.Tables[0].Rows[currRow]["FirstName"].ToString();
                string LastName = ds.Tables[0].Rows[currRow]["LastName"].ToString();
                string JobTitle = ds.Tables[0].Rows[currRow]["JobTitle"].ToString();
                string Dep = ds.Tables[0].Rows[currRow]["Department"].ToString();

                textBox1.Text = FirstName;
                textBox2.Text = LastName;
                textBox3.Text = JobTitle;
                textBox4.Text = Dep;

                conn.Close();

            }


        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "" && textBox2.Text != "" && textBox3.Text != "" && textBox4.Text != "")
            {
                if(!int.TryParse(textBox4.Text, out int dep)) {
                    lblErrors.Text = "Invalid Dep Num";
                    return;
                }

                lblErrors.Text = "";
                using (OleDbConnection conn = new OleDbConnection(connStr))
                {
                    conn.Open();
                    string sql = "INSERT INTO users(FirstName, LastName, JobTitle, Department) VALUES (@fname, @lname, @job, @dep);";

                    OleDbCommand cmd = new OleDbCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@fname", textBox1.Text);
                    cmd.Parameters.AddWithValue("@lname", textBox2.Text);
                    cmd.Parameters.AddWithValue("@jobn", textBox3.Text);
                    cmd.Parameters.AddWithValue("@dep", Convert.ToInt16(textBox4.Text));

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Added Successfully");
                    conn.Close();
                }

                btnCancel_Click(sender, e); 
            }
            else
            {
                lblErrors.Text = "Missing Input!";
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if(currRow+1 < ds.Tables[0].Rows.Count)
            {
                currRow++;
                string FirstName = ds.Tables[0].Rows[currRow]["FirstName"].ToString();
                string LastName = ds.Tables[0].Rows[currRow]["LastName"].ToString();
                string JobTitle = ds.Tables[0].Rows[currRow]["JobTitle"].ToString();
                string Dep = ds.Tables[0].Rows[currRow]["Department"].ToString();

                textBox1.Text = FirstName;
                textBox2.Text = LastName;
                textBox3.Text = JobTitle;
                textBox4.Text = Dep;
                
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (currRow-1 >= 0 && ds.Tables[0].Rows.Count>=0)
            {
                currRow--;
                string FirstName = ds.Tables[0].Rows[currRow]["FirstName"].ToString();
                string LastName = ds.Tables[0].Rows[currRow]["LastName"].ToString();
                string JobTitle = ds.Tables[0].Rows[currRow]["JobTitle"].ToString();
                string Dep = ds.Tables[0].Rows[currRow]["Department"].ToString();

                textBox1.Text = FirstName;
                textBox2.Text = LastName;
                textBox3.Text = JobTitle;
                textBox4.Text = Dep;
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (ds.Tables[0].Rows.Count >= 0)
            {
                
                string FirstName = ds.Tables[0].Rows[0]["FirstName"].ToString();
                string LastName = ds.Tables[0].Rows[0]["LastName"].ToString();
                string JobTitle = ds.Tables[0].Rows[0]["JobTitle"].ToString();
                string Dep = ds.Tables[0].Rows[0]["Department"].ToString();

                textBox1.Text = FirstName;
                textBox2.Text = LastName;
                textBox3.Text = JobTitle;
                textBox4.Text = Dep;
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (ds.Tables[0].Rows.Count >= 0)
            {
                int index = ds.Tables[0].Rows.Count - 1;
                string FirstName = ds.Tables[0].Rows[index]["FirstName"].ToString();
                string LastName = ds.Tables[0].Rows[index]["LastName"].ToString();
                string JobTitle = ds.Tables[0].Rows[index]["JobTitle"].ToString();
                string Dep = ds.Tables[0].Rows[index]["Department"].ToString();

                textBox1.Text = FirstName;
                textBox2.Text = LastName;
                textBox3.Text = JobTitle;
                textBox4.Text = Dep;
            }
        }
    }
}
