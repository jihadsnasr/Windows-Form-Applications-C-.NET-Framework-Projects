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
using System.IO;
using System.Net.Mail;
using System.ComponentModel.Design;

namespace Jihad_Nasr_Lab8
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\user\Documents\Final1819.accdb";

        private void Form1_Load(object sender, EventArgs e)
        {

            refresh();
        }

        private void refresh()
        {
            nudStars.Minimum = 1;
            nudStars.Maximum = 5;
            nudStars.Value = 3;

            btnBook.Enabled = false;
            btnDelete.Enabled = false;
            btnSave.Enabled = false;
            nudGuests.Enabled = false;
            nudGuests.Value = 1;
            nudNights.Enabled = false;
            nudNights.Value = 1;
            dtpStartDate.Enabled = false;
            dtpStartDate.Value = DateTime.Now;

            txtTotalAmount.ReadOnly = true;
            textBox1.Text = "";
            txtTotalAmount.Text = "";
            dataGridView1.DataSource = null;

            fill_cmb_clients();
        }

        private void cmdClients_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmdClients.SelectedValue == null)
                    return;

                if (cmdClients.SelectedValue is DataRowView)
                    return;

                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {

                    conn.Open();
                    string sql =
                    @"SELECT r.ID,
                         h.HotelName,
                         h.Location,
                         r.StartDate,
                         r.NumberOfNights,
                         r.NumberOfPersons
                  FROM Reservations AS r
                  INNER JOIN Hotels AS h
                  ON r.HotelCode = h.Code
                  WHERE r.UserID = ?";

                    OleDbCommand cmd = new OleDbCommand(sql, conn);

                    cmd.Parameters.AddWithValue("?", Convert.ToInt32(cmdClients.SelectedValue));

                    OleDbDataAdapter da = new OleDbDataAdapter(cmd);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    listView1.Clear();

                    listView1.View = View.Details;
                    listView1.Columns.Add("ID", 30);
                    listView1.Columns.Add("HotelName", 80);
                    listView1.Columns.Add("Location", 70);
                    listView1.Columns.Add("StartDate", 100);
                    listView1.Columns.Add("NumberOfNights", 110);
                    listView1.Columns.Add("NumberOfPersons", 100);


                    foreach (DataRow dr in dt.Rows)
                    {
                        ListViewItem item = new ListViewItem(dr["ID"].ToString());

                        
                        item.SubItems.Add(dr["HotelName"].ToString());
                        item.SubItems.Add(dr["Location"].ToString());
                        item.SubItems.Add(dr["StartDate"].ToString());
                        item.SubItems.Add(dr["NumberOfNights"].ToString());
                        item.SubItems.Add(dr["NumberOfPersons"].ToString());

                        listView1.Items.Add(item);
                    }


                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(listView1.SelectedItems.Count > 0)
            {
                btnDelete.Enabled = true;
            }
            else
            {
                btnDelete.Enabled = false;
            }
        }


        private void fill_cmb_clients()
        {
            try
            {

                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {

                    OleDbCommand cmd = new OleDbCommand("SELECT ID, FirstName & ' ' & LastName as ClientName from Clients", conn);

                    OleDbDataAdapter adapter = new OleDbDataAdapter(cmd);

                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    cmdClients.DataSource = dt;
                    cmdClients.DisplayMember = "ClientName";
                    cmdClients.ValueMember = "ID";

                }

            }
            catch (Exception ex) {
                MessageBox.Show(ex.Message);
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (listView1.SelectedItems.Count == 0)
                {
                    btnDelete.Enabled = false;
                    return;
                }

                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM Reservations WHERE ID = ?";
                    OleDbCommand cmd = new OleDbCommand(query, conn);
                    cmd.Parameters.AddWithValue("?", Convert.ToInt32(listView1.SelectedItems[0].Text));
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                listView1.SelectedItems[0].Remove();
                fill_cmb_clients();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Get_Hotels(string sqlquery)
        {
            try {

                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {

                    connection.Open();

                    OleDbCommand cmd = new OleDbCommand(sqlquery, connection);

                    OleDbDataAdapter adapter = new OleDbDataAdapter(cmd);

                    DataTable dt = new DataTable();

                    adapter.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {

                        txtTotalAmount.Text = Convert.ToString(dt.Rows[0][4]);
                        dataGridView1.DataSource = dt;

                    }

                }

            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBox1.Text != "")
                {
                    dataGridView1.ClearSelection();
                    string location = textBox1.Text;
                    int stars = Convert.ToInt32(nudStars.Value);

                    string sql = "select * from Hotels where Location='" + location.ToString() + "' and StarRating='" + stars.ToString() + "';";

                    Get_Hotels(sql);

                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                nudGuests.Enabled = true;
                nudNights.Enabled = true;
                dtpStartDate.Enabled = true;
                btnBook.Enabled = true;
                btnSave.Enabled = true;
              
            }
        }
        private void GetTotal()
        {
            try
            {
                if (dataGridView1.SelectedRows.Count > 0)
                {
                    double ppnpp = Convert.ToDouble(dataGridView1.SelectedRows[0].Cells[4].Value);
                    int persons = Convert.ToInt16(nudGuests.Value);
                    int nights = Convert.ToInt16(nudNights.Value);
                    double total = ppnpp * persons * nights;

                    using (OleDbConnection conn = new OleDbConnection(connectionString))
                    {
                        conn.Open();
                        string sql = "select VIP from Clients where ID =?";
                        OleDbCommand cmd = new OleDbCommand(sql, conn);
                        cmd.Parameters.AddWithValue("?", cmdClients.SelectedValue.ToString());
                        OleDbDataReader reader = cmd.ExecuteReader();
                        int vip = 0;
                        if (reader.Read())
                        {
                            vip = Convert.ToInt16(reader["VIP"]);
                        }
                        if (vip == 1)
                        {
                            total = total * 0.8; // the 20% discount
                        }
                    }

                    txtTotalAmount.Text = total.ToString();
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void nudNights_ValueChanged(object sender, EventArgs e)
        {
            GetTotal();
        }

        private void nudGuests_ValueChanged(object sender, EventArgs e)
        {
            GetTotal();
        }

        private void btnBook_Click(object sender, EventArgs e)
        {
            if(dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select an Hotel first.");
                return;
            }
            if (dataGridView1.SelectedRows[0].Cells[0].Value == null)
            {
                MessageBox.Show("Select a non empty row.");
                return;
            }
            if(cmdClients.SelectedIndex == -1)
            {
                MessageBox.Show("Select a client first.");
                return;
            }
            try
            {
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    connection.Open();

                    string userid = cmdClients.SelectedValue.ToString();
                    string hotelcode = (dataGridView1.SelectedRows[0].Cells[0].Value.ToString());
                    string startdate = dtpStartDate.Value.ToShortDateString();
                    int numOfPeople = Convert.ToInt16(nudGuests.Value);
                    int numOfNights = Convert.ToInt16(nudNights.Value);
                    if (userid == "" || hotelcode == "")
                    {
                        MessageBox.Show("Invalid Booking.");
                        return;
                    }

                    OleDbCommand cmd = new OleDbCommand("insert into reservations(UserID, HotelCode, StartDate, NumberOfNights, NumberOfPersons) Values (?,?,?,?,?);", connection);
                    cmd.Parameters.AddWithValue("?", userid);
                    cmd.Parameters.AddWithValue("?", hotelcode);
                    cmd.Parameters.AddWithValue("?", startdate);
                    cmd.Parameters.AddWithValue("?", numOfNights);
                    cmd.Parameters.AddWithValue("?", numOfPeople);

                    cmd.ExecuteNonQuery();
                    
                    MessageBox.Show("Booked Successfully");
                    refresh();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string hotelname = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
                string numNights = nudNights.Value.ToString();
                string numPersons = nudGuests.Value.ToString();
                string sdate = dtpStartDate.Value.ToShortDateString();
                string totalPrice = txtTotalAmount.Text;
                string output = $"Hotel: {hotelname} | Nights: {numNights} | Persons: {numPersons} | Date: {sdate} | Total Cost: {totalPrice}\n";
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Text | *.txt";
                DialogResult dr = sfd.ShowDialog();

                if (dr == DialogResult.OK && sfd.FileName != "")
                {
                    string path = sfd.FileName;
                    File.WriteAllText(path, output);
                    MessageBox.Show("Saved successfully.");
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
    }
}
