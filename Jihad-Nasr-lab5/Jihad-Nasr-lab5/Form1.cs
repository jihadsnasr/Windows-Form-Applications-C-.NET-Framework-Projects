using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Jihad_Nasr_lab5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            using (MySqlConnection connection = new MySqlConnection("server=localhost;user=root;database=ProductsDB;password=;"))
            {
                try
                {
                    connection.Open();
                    MySqlCommand command = new MySqlCommand("SELECT No FROM Clients", connection);
                    MySqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        cmbClient.Items.Add(reader["No"].ToString());
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }


            using (MySqlConnection connection2 = new MySqlConnection("server=localhost;user=root;database=ProductsDB;password=;"))
            {
                try
                {
                    connection2.Open();

                    MySqlCommand command2 = new MySqlCommand("SELECT No FROM commands", connection2);
                    MySqlDataReader reader = command2.ExecuteReader();
                    while (reader.Read())
                    {
                        cmbCommands.Items.Add(reader["No"].ToString());
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (cmbCommands.SelectedItem != null)
            {
                using (MySqlConnection connection = new MySqlConnection("server=localhost;user=root;database=ProductsDB;password=;"))
                {
                    try
                    {
                        connection.Open();
                        MySqlCommand command = new MySqlCommand("SELECT * FROM detailscommands WHERE Command = @No", connection);
                        command.Parameters.AddWithValue("@No", cmbCommands.SelectedItem.ToString());
                        MySqlDataReader reader = command.ExecuteReader();

                        DataTable dt = new DataTable();
                        dt.Columns.Add("Command");
                        dt.Columns.Add("Article");
                        dt.Columns.Add("Qty");
                        dt.Columns.Add("Price");
                        while (reader.Read())
                        {
                            dt.Rows.Add(reader["Command"], reader["Article"], reader["Qty"], reader["Price"]);
                        }
                        dataGridView1.DataSource = dt;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (cmbCommands.SelectedItem != null)
            {
                using (MySqlConnection connection = new MySqlConnection("server=localhost;user=root;database=ProductsDB;password=;"))
                {
                    try
                    {
                        connection.Open();
                        MySqlCommand command = new MySqlCommand("DELETE from detailscommands WHERE Article = @No", connection);

                        string no = dataGridView1.CurrentRow.Cells["Article"].Value.ToString();

                        command.Parameters.AddWithValue("@No", no);
                        command.ExecuteNonQuery();
                        MessageBox.Show("Command deleted successfully.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            

            using (MySqlConnection connection = new MySqlConnection("server=localhost;user=root;database=ProductsDB;password=;"))
            {


                try
                {
                    connection.Open();
                    MySqlCommand command = new MySqlCommand("select Code from Articles where Stock > 0", connection);
                    MySqlDataReader dr = command.ExecuteReader();
                    while (dr.Read())
                    {
                        cmbArticle.Items.Add(dr["Code"].ToString());
                    }
                   

                    
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
            using (MySqlConnection connection = new MySqlConnection("server=localhost;user=root;database=ProductsDB;password=;"))
            {
                try
                {

                    if (cmbClient.SelectedItem != null)
                    {

                        connection.Open();
                        MySqlCommand cmd = new MySqlCommand("Insert into commands (Cmd_Date, Client) values (@Cmd_Date, @Client)", connection);
                        cmd.Parameters.AddWithValue("@Cmd_Date", DateTime.Now);
                        cmd.Parameters.AddWithValue("@Client", cmbClient.SelectedItem.ToString());
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Command added successfully.");
                    }
                    else
                    {
                        MessageBox.Show("Please select a client");
                    }
                }
                catch (Exception ex)
                {
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }

            using (MySqlConnection connection = new MySqlConnection("server=localhost;user=root;database=ProductsDB;password=;"))
            {
                try
                {
                    connection.Open();
                    MySqlCommand command = new MySqlCommand("select No from Commands where No = (select max(No) from Commands)", connection);
                    MySqlDataReader dr = command.ExecuteReader();
                    if (dr.Read())
                    {
                        txtNoCommand.Text = (Convert.ToInt32(dr["No"])).ToString();
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
                connection.Close();
            }


        }

        private void button1_Click(object sender, EventArgs e)
        {




            using (MySqlConnection connection1 = new MySqlConnection("server=localhost;user=root;database=ProductsDB;password=;"))
            {
                try
                {
                    connection1.Open();
                    MySqlCommand command = new MySqlCommand("select Article from detailscommands where Command = @No", connection1);
                    command.Parameters.AddWithValue("@No", txtNoCommand.Text);
                    using (MySqlDataReader dr1 = command.ExecuteReader())
                    {
                        if (dr1.HasRows)
                        {

                            MySqlCommand cmd = new MySqlCommand("Update detailscommands set Qty = @Qty, Price = @Price where Command = @No and Article = @Article", connection1);
                            cmd.Parameters.AddWithValue("@Qty", textBox1.Text);
                            cmd.Parameters.AddWithValue("@Price", textBox2.Text);
                            cmd.Parameters.AddWithValue("@No", txtNoCommand.Text);
                            cmd.Parameters.AddWithValue("@Article", cmbArticle.SelectedItem.ToString());
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                catch (Exception ee)
                {
                    MessageBox.Show("Error: " + ee.Message);
                }
            }


            using (MySqlConnection connection = new MySqlConnection("server=localhost;user=root;database=ProductsDB;password=;"))
            {
                try
                {

                    if (cmbArticle.SelectedItem != null && textBox1.Text != "" && textBox2.Text != "" && txtNoCommand.Text != "")
                    {

                        connection.Open();
                        MySqlCommand cmd = new MySqlCommand("Insert into detailscommands (Command, Article, Qty, Price) values (@cmd, @article, @qty, @price)", connection);
                        cmd.Parameters.AddWithValue("@cmd", txtNoCommand.Text);
                        cmd.Parameters.AddWithValue("@article", cmbArticle.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@qty", textBox1.Text);
                        cmd.Parameters.AddWithValue("@price", textBox2.Text);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Article addeed successfully.");
                    }
                    else
                    {
                        MessageBox.Show("Please enter price and qty.");
                    }
                }
                catch (Exception ex)
                {
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
            Form1_Load(sender, e);
        }
    }
}
