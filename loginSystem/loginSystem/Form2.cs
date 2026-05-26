using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace loginSystem
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
               string.IsNullOrWhiteSpace(textBox2.Text) ||
               string.IsNullOrWhiteSpace(textBox3.Text) ||
               (!radioButton1.Checked && !radioButton2.Checked) ||
               comboBox1.SelectedItem == null||
               numericUpDown1.Value <= 0 ||
               dateTimePicker1.Value == DateTime.Now)
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection("server=localhost;user=root;password=;database=test1"))
            {
                try
                {
                    conn.Open();

                    string query = "SELECT * FROM users WHERE email = @email";
                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    
                    cmd.Parameters.AddWithValue("@email", textBox1.Text);

                    MySqlDataReader reader = cmd.ExecuteReader();
                    reader.Close();

                    if (reader.HasRows)
                    {
                        MessageBox.Show("Email already registered.");
                        return;
                    }          
                    

                    string query2 = "INSERT INTO users (email,name,password,gender,dob,job,salary) VALUES (@email, @name, @password, @gender, @dob, @job, @salary)";
                    MySqlCommand cmd2 = new MySqlCommand(query2, conn);
                    cmd2.Parameters.AddWithValue("@email", textBox1.Text);
                    cmd2.Parameters.AddWithValue("@name", textBox2.Text);
                    cmd2.Parameters.AddWithValue("@password", textBox3.Text);
                    string gender = "";
                    if (radioButton1.Checked)
                    {
                        gender = "male";
                    }
                    else if (radioButton2.Checked)
                    { gender = "female";
                    }
                    if (gender == "")
                    {
                        MessageBox.Show("Please select a gender.");
                        return;
                    }


                    cmd2.Parameters.AddWithValue("@gender", gender);
                    cmd2.Parameters.AddWithValue("@dob", dateTimePicker1.Value);
                    cmd2.Parameters.AddWithValue("@job", comboBox1.SelectedItem.ToString());
                    cmd2.Parameters.AddWithValue("@salary", numericUpDown1.Value);

                    cmd2.ExecuteNonQuery();
                    MessageBox.Show("Registration successful!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
    }
}