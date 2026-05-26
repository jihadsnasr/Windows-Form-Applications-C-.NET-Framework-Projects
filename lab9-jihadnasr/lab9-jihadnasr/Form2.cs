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

namespace lab9_jihadnasr
{
    public partial class Form2 : Form
    {
        public string title, publisher;
        int year, typeM, movieID;
        bool previewed;
        private void Form2_Load(object sender, EventArgs e)
        {
            fill_cmdtype();
            textBox1.Text = title; 
            textBox2.Text = publisher;
            numericUpDown1.Value = year;
            radioButton1.Checked = previewed;
            radioButton2.Checked = !previewed;

            cmbType.SelectedIndex = typeM-1;
            
            
        }

        
        public Form2(int movieID,string title, string publisher, int year, int typeN, bool previewed)
        {
            InitializeComponent();
            this.title = title;
            this.publisher = publisher;
            this.year = year;
            this.typeM = typeN;
            this.previewed = previewed;
            this.movieID = movieID;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text) || numericUpDown1.Value < 1900 || cmbType.SelectedIndex == -1 || (radioButton1.Checked == false && radioButton2.Checked == false))
            {
                MessageBox.Show("Fill all the fields please.");
                return;
            }
            using (OleDbConnection conn = new OleDbConnection(connstring))
            {
                try
                {
                    conn.Open();
                    string title = textBox1.Text;
                    string publisher = textBox2.Text;
                    int yearN = Convert.ToInt16(numericUpDown1.Value);
                    int typeId = cmbType.SelectedIndex + 1;
                    string previewed = radioButton1.Checked ? "Yes" : "No";

                    string sql = "UPDATE movies set Title=@title, Publisher=@publisher, Previewed=@previewed, [Year]=@yearN, TypeID=@typeid where movieID=@movieID";

                    OleDbCommand cmd = new OleDbCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@title", title);
                    cmd.Parameters.AddWithValue("@publisher", publisher);
                    cmd.Parameters.AddWithValue("@previewed", previewed);
                    cmd.Parameters.AddWithValue("@yearN", yearN);
                    cmd.Parameters.AddWithValue("@typeid", typeId);
                    cmd.Parameters.AddWithValue("@movieID", movieID);
                    OleDbDataAdapter adapter = new OleDbDataAdapter(cmd);

                    cmd.ExecuteNonQuery();

                    conn.Close();
                    MessageBox.Show("Updated Successfully");
                     this.Close();
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                
            }
        }

        string connstring = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\\movies.accdb";
        private void fill_cmdtype()
        {
            try
            {
                using (OleDbConnection conn = new OleDbConnection(connstring))
                {
                    conn.Open();

                    string sql = "select typeID, [Type] from movietypes";

                    OleDbCommand cmd = new OleDbCommand(sql, conn);
                    OleDbDataAdapter adapter = new OleDbDataAdapter(cmd);
                    cmbType.Items.Clear();
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    cmbType.DataSource = dt;
                    cmbType.DisplayMember = "Type";
                    cmbType.ValueMember = "typeID";

                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


    }
}
