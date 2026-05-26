using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
namespace projwithdb2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        string connectionString = "server=localhost;user=root;password=;database=schoolDBB;";

        private void button1_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM teachers";
                    MySqlCommand command = new MySqlCommand(query, conn);
                    MySqlDataAdapter adapter = new MySqlDataAdapter(command);
                    comboBox1.Items.Clear();
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    foreach (DataRow row in dt.Rows)
                    {
                        comboBox1.Items.Add(row["firstname"].ToString() +" "+ row["lastname"].ToString());
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {


            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string selectedTeacher = (comboBox1.SelectedItem.ToString().Split())[0];
                    string sql = $"SELECT id from teachers where firstname = @fname";

                    MySqlCommand command  = new MySqlCommand(sql, conn);
                    command.Parameters.AddWithValue("@fname", selectedTeacher);
                    object res = command.ExecuteScalar();


                    label1.Text = res != null ? res.ToString() : "not found";

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: "+ ex.Message);
                }
            }


            

        }
    }
}
