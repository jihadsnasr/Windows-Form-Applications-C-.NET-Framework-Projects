using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace snake_game
{
    public partial class LeaderboardForm : Form
    {
        private readonly string supabaseUrl = "https://ouaeywhqcbatjfzvtyxt.supabase.co";
        private readonly string supabaseKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6Im91YWV5d2hxY2JhdGpmenZ0eXh0Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3NzQ4MTgzODAsImV4cCI6MjA5MDM5NDM4MH0.0x0D9ECers-tcm5_Pf7FWIMIeYV7-sY7HfjSxT8GKzo";

        public LeaderboardForm()
        {
            InitializeComponent();
            this.Load += LeaderboardForm_Load;
        }

        public class Player
        {
            public int id { get; set; }
            public string name { get; set; }
            public int score { get; set; }
            public DateTime? date { get; set; }
        }

        private async void LeaderboardForm_Load(object sender, EventArgs e)
        {
            await LoadPlayersAsync();
        }

        private async Task LoadPlayersAsync()
        {
            try
            {
                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Clear();
                    client.DefaultRequestHeaders.Add("apikey", supabaseKey);
                    client.DefaultRequestHeaders.Add("Authorization", "Bearer " + supabaseKey);
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(
                        new MediaTypeWithQualityHeaderValue("application/json"));

                    string url = $"{supabaseUrl}/rest/v1/players" +
                                 "?select=id,name,score,date" +
                                 "&order=score.desc" +
                                 "&limit=20";

                    HttpResponseMessage response = await client.GetAsync(url);
                    string json = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        MessageBox.Show(
                            "Failed to load leaderboard.\n\n" + json,
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                        return;
                    }

                    var players = JsonConvert.DeserializeObject<List<Player>>(json) ?? new List<Player>();

                    dataGridView1.DataSource = null;
                    dataGridView1.AutoGenerateColumns = true;
                    dataGridView1.DataSource = players;

                    if (dataGridView1.Columns["id"] != null)
                        dataGridView1.Columns["id"].Visible = false;

                    if (dataGridView1.Columns["name"] != null)
                    {
                        dataGridView1.Columns["name"].HeaderText = "Player";
                        dataGridView1.Columns["name"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    }

                    if (dataGridView1.Columns["score"] != null)
                    {
                        dataGridView1.Columns["score"].HeaderText = "Score";
                        dataGridView1.Columns["score"].Width = 80;
                    }

                    if (dataGridView1.Columns["date"] != null)
                    {
                        dataGridView1.Columns["date"].HeaderText = "Date";
                        dataGridView1.Columns["date"].DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";
                        dataGridView1.Columns["date"].Width = 140;
                    }

                    dataGridView1.ReadOnly = true;
                    dataGridView1.AllowUserToAddRows = false;
                    dataGridView1.AllowUserToDeleteRows = false;
                    dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    dataGridView1.MultiSelect = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unexpected error:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}