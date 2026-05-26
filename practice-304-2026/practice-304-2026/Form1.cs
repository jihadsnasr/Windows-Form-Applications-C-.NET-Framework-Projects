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


namespace practice_304_2026
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(listView1.Items.Count > 0)
            {
                return;
            }

            using (OleDbConnection connection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\\Users\\user\\Documents\\Final1819.accdb"))
            {
                try
                {
                    connection.Open();

                    OleDbCommand cmd = new OleDbCommand("select * from clients", connection);

                    OleDbDataAdapter adapter = new OleDbDataAdapter(cmd);

                    DataTable dt = new DataTable();

                    dt.Columns.Add("ID");
                    dt.Columns.Add("FirstName");
                    dt.Columns.Add("LastName");
                    dt.Columns.Add("VIP");

                    adapter.Fill(dt);

                    listView1.View = View.Details;
                    listView1.GridLines = true;
                    listView1.Columns.Add("ID", 30);
                    listView1.Columns.Add("Firstname", 100);
                    listView1.Columns.Add("LastName", 100);
                    listView1.Columns.Add("VIP", 50);

                    foreach (DataRow row in dt.Rows)
                    {
                        ListViewItem item = new ListViewItem(row["ID"].ToString());
                        
                        item.SubItems.Add(row["FirstName"].ToString());
                        item.SubItems.Add(row["LastName"].ToString());
                        item.SubItems.Add(row["VIP"].ToString());
                        listView1.Items.Add(item);
                    }
                


                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
    }
}
