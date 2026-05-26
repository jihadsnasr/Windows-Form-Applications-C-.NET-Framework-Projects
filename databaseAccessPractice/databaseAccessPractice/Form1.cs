using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;

namespace databaseAccessPractice
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
string connectionString =
    @"Data Source=C:\Users\user\Documents\StudentDB.db";
        private void CreateDatabase()
        {
            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqliteCommand(
                    "CREATE TABLE IF NOT EXISTS Student " +
                    "(ID INTEGER PRIMARY KEY AUTOINCREMENT," +
                    " Name TEXT, Grade INTEGER)", conn
                );
                cmd.ExecuteNonQuery();
            }
        }



        private void Form1_Load(object sender, EventArgs e)
        {
            CreateDatabase();

            SQLiteConnection conn = new SQLiteConnection(connectionString);
            if (conn.State == ConnectionState.Closed)
                conn.Open();

            SQLiteCommand cmd = new SQLiteCommand(
                "SELECT * FROM Student", conn  // ← fixed
            );

            SQLiteDataReader reader = cmd.ExecuteReader();

            listBox1.Items.Clear();

            while (reader.Read())
            {
                string row = "";
                for (int i = 0; i < reader.FieldCount; i++)
                    row += reader[i].ToString() + "#";

                listBox1.Items.Add(row);
            }
        }
    }
}
