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

namespace lab9_jihadnasr
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string connstring = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\\movies.accdb";
        private void fill_cmdtype()
        {
            try
            {
                using (OleDbConnection conn = new OleDbConnection(connstring))
                {
                    conn.Open();

                    string sql = "select Type from movietypes";

                    OleDbCommand cmd = new OleDbCommand(sql, conn);
                    OleDbDataAdapter adapter = new OleDbDataAdapter(cmd);
                    cmbType.Items.Clear();
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    foreach (DataRow dr in dt.Rows)
                    {
                        cmbType.Items.Add(dr[0].ToString());
                    }


                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            fill_cmdtype();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text) || numericUpDown1.Value<1900 || cmbType.SelectedIndex==-1 || (radioButton1.Checked == false && radioButton2.Checked == false))
            {
                MessageBox.Show("Fill all the fields please.");
                return;
            }
            try
            {
                using (OleDbConnection conn = new OleDbConnection(connstring))
                {
                    conn.Open();
                    string title = textBox1.Text;
                    string publisher = textBox2.Text;
                    int yearN = Convert.ToInt16(numericUpDown1.Value);
                    int typeId = cmbType.SelectedIndex + 1;
                    string previewed = radioButton1.Checked ? "Yes" : "No";

                    string sql = "INSERT INTO movies(Title, Publisher, Previewed, [Year], TypeID) values (title,publisher,previewed,yearN,typeid)";

                    OleDbCommand cmd = new OleDbCommand(sql, conn);
                    cmd.Parameters.AddWithValue("title", title);
                    cmd.Parameters.AddWithValue("publisher", publisher);
                    cmd.Parameters.AddWithValue("previewed", previewed);
                    cmd.Parameters.AddWithValue("yearN", yearN);
                    cmd.Parameters.AddWithValue("typeid", typeId);
                    OleDbDataAdapter adapter = new OleDbDataAdapter(cmd);

                    cmd.ExecuteNonQuery();
                    clear_values();

                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void clear_values()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            numericUpDown1.Value = 0;
            cmbType.SelectedIndex = -1;
            radioButton1.Checked = false;
            radioButton2.Checked = false;

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(titleSearch.Text))
            {
                MessageBox.Show("Enter a title first.");
                return;
            }
            try
            {
                using (OleDbConnection conn = new OleDbConnection(connstring))
                {
                    conn.Open();
                    string sql = "select * from movies where Title=@title";

                    OleDbCommand cmd = new OleDbCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@title", titleSearch.Text.Trim());
                    OleDbDataAdapter adapter = new OleDbDataAdapter(cmd);

                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.ClearSelection();
                    dataGridView1.DataSource = dt;
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (nudStart.Value<1800 || nudStart.Value<1800)
            {
                MessageBox.Show("Invalid Input");
                return;
            }
            try
            {

                using (OleDbConnection conn = new OleDbConnection(connstring))
                {
                    conn.Open();
                    string sql = "select * from movies where year<@end and year>@start";
                    int end = Convert.ToInt16(nudEnd.Value);
                    int start = Convert.ToInt16(nudStart.Value);

                    OleDbCommand cmd = new OleDbCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@end", end);
                    cmd.Parameters.AddWithValue("@start", start);
                    OleDbDataAdapter adapter = new OleDbDataAdapter(cmd);

                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView2.ClearSelection();
                    dataGridView2.DataSource = dt;
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

       
   
        private void dataGridView1_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                int movieID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);
                string title = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
                string publisher = dataGridView1.SelectedRows[0].Cells[2].Value.ToString();
                int yearN = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[4].Value);
                int typeID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[5].Value);
                bool IsPreviewed = dataGridView1.SelectedRows[0].Cells[3].Value.ToString() == "Yes" ? true : false;
                Form2 form2 = new Form2(movieID, title, publisher, yearN, typeID, IsPreviewed);
                form2.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }

}
