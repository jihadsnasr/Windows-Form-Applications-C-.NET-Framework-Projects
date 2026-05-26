using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Random_Game
{
    public partial class Form1 : Form
    {
        readonly string supabaseUrl = "https://ouaeywhqcbatjfzvtyxt.supabase.co";
        readonly string supabaseKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6Im91YWV5d2hxY2JhdGpmenZ0eXh0Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3NzQ4MTgzODAsImV4cCI6MjA5MDM5NDM4MH0.0x0D9ECers-tcm5_Pf7FWIMIeYV7-sY7HfjSxT8GKzo";

        public Form1()
        {
            InitializeComponent();
        }

        public class Player
        {
            public int id { get; set; }
            public string name { get; set; }
            public int score { get; set; }
            public DateTime date { get; set; }
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns = true;
            await LoadPlayersAsync();
        }

        async Task AddPlayerAsync(string name, int score)
        {
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Add("apikey", supabaseKey);
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + supabaseKey);
                client.DefaultRequestHeaders.Accept.Add(
                    new MediaTypeWithQualityHeaderValue("application/json"));

                var payload = JsonConvert.SerializeObject(new
                {
                    name = name,
                    score = score,
                    date = DateTime.UtcNow
                });

                var content = new StringContent(payload, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(
                    supabaseUrl + "/rest/v1/players",
                    content
                );

                string result = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        "Insert failed\nHTTP " + (int)response.StatusCode + "\n\n" + result
                    );
                    return;
                }

                MessageBox.Show("Player added successfully!");
            }
        }

        async Task LoadPlayersAsync()
        {
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("apikey", supabaseKey);
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + supabaseKey);
                client.DefaultRequestHeaders.Accept.Add(
                    new MediaTypeWithQualityHeaderValue("application/json"));

                string url = supabaseUrl + "/rest/v1/players?select=id,name,score,date&order=id.asc";

                var response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();

                var players = JsonConvert.DeserializeObject<List<Player>>(json);

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = players;
            }
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            try
            {
                await LoadPlayersAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading players:\n" + ex.Message);
            }
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            string name = Microsoft.VisualBasic.Interaction.InputBox("Enter player name:", "Add Player");
            string scoreStr = Microsoft.VisualBasic.Interaction.InputBox("Enter score:", "Add Player");

            if (string.IsNullOrWhiteSpace(name) || !int.TryParse(scoreStr, out int score))
            {
                MessageBox.Show("Invalid input.");
                return;
            }

            try
            {
                await AddPlayerAsync(name, score);
                await LoadPlayersAsync(); // refresh grid
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error:\n" + ex.ToString());
            }
        }
    }
}