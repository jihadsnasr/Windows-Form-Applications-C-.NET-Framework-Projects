using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Data.OleDb;

namespace Jihad_Nasr_Lab4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            listBox1.Items.Clear();
            label5.Text = "|";
            numericUpDown1.Value = 0;
            textBox1.Text = "";
            dateTimePicker1.Value = DateTime.Now;

            using (OleDbConnection conn = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\user\Documents\Database3.accdb"))
            {
                try
                {
                    conn.Open();
                    OleDbCommand cmd = new OleDbCommand("SELECT * FROM Person", conn);
                    OleDbDataAdapter da = new OleDbDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;

                    foreach(DataRow dr in dt.Rows)
                    {
                        listBox1.Items.Add(dr[2].ToString());
                    }



                } catch (Exception ex) {
                    MessageBox.Show("Error: " + ex.Message);
                }
                

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem != null)
            {

                int index = listBox1.SelectedIndex;
                int id = -1;
                DataTable dt = dataGridView1.DataSource as DataTable;
                if (dt != null && index >= 0 && index < dt.Rows.Count)
                    id = Convert.ToInt16(dt.Rows[index][0]);

                else
                    return;

                string sql = "DELETE FROM Person WHERE ID = @ID";
                using (OleDbConnection conn = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\user\Documents\Database3.accdb"))
                {
                    try
                    {
                        conn.Open();
                        OleDbCommand cmd = new OleDbCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@ID", id);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Record deleted successfully.");
                        Form1_Load(sender, e);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }

                }
            }
        }

        private void dataGridView1_RowStateChanged(object sender, DataGridViewRowStateChangedEventArgs e)
        {
            DataTable dt = dataGridView1.DataSource as DataTable;

            if (dt != null && e.Row.Index >= 0 && e.Row.Index < dt.Rows.Count)
            {
                DataRow dr = dt.Rows[e.Row.Index];
                label5.Text = dr[0].ToString();
                numericUpDown1.Value = Convert.ToInt16(dr[1]);
                textBox1.Text = dr[2].ToString();
                dateTimePicker1.Value = Convert.ToDateTime(dr[3]);

            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (button3.Text == "New")
            {
                button3.Text = "Insert";
                label5.Text = "|";
                numericUpDown1.Value = 0;
                textBox1.Text = "";
                dateTimePicker1.Value = DateTime.Now;

            }
            else
            {
                string sql = "INSERT INTO Person (Age, FirstName, Updated) VALUES (@Age, @Name, @BirthDate)";
                using (OleDbConnection conn = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\user\Documents\Database3.accdb"))
                {
                    try
                    {
                        conn.Open();
                        OleDbCommand cmd = new OleDbCommand(sql, conn);

                        if (numericUpDown1.Value == 0 || string.IsNullOrEmpty(textBox1.Text) || dateTimePicker1.Value == DateTime.Now)
                        {
                            MessageBox.Show("Please fill in all fields.");
                            return;
                        }


                        cmd.Parameters.AddWithValue("@Age", numericUpDown1.Value);
                        cmd.Parameters.AddWithValue("@Name", textBox1.Text);
                        cmd.Parameters.AddWithValue("@BirthDate", dateTimePicker1.Value);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Record added successfully.");
                        Form1_Load(sender, e);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
           if(dataGridView1.SelectedRows.Count > 0)
            {
                string sql = "UPDATE Person SET Age = @Age, FirstName = @Name, Updated = @BirthDate WHERE ID = @ID";
                using (OleDbConnection conn = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\user\Documents\Database3.accdb"))
                {
                    try
                    {
                        conn.Open();
                        OleDbCommand cmd = new OleDbCommand(sql, conn);

                        if (numericUpDown1.Value == 0 || string.IsNullOrEmpty(textBox1.Text) || dateTimePicker1.Value == DateTime.Now)
                        {
                            MessageBox.Show("Please fill in all fields.");
                            return;
                        }


                        cmd.Parameters.AddWithValue("@Age", numericUpDown1.Value);
                        cmd.Parameters.AddWithValue("@Name", textBox1.Text);
                        cmd.Parameters.AddWithValue("@BirthDate", dateTimePicker1.Value);
                        cmd.Parameters.AddWithValue("@ID", Convert.ToInt16(label5.Text));
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Record updated successfully.");
                        Form1_Load(sender, e);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }
    }
}
