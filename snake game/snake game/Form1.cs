using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Media;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WMPLib;

namespace snake_game
{
    public partial class Form1 : Form
    {
        readonly string supabaseUrl = "https://ouaeywhqcbatjfzvtyxt.supabase.co";
        readonly string supabaseKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6Im91YWV5d2hxY2JhdGpmenZ0eXh0Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3NzQ4MTgzODAsImV4cCI6MjA5MDM5NDM4MH0.0x0D9ECers-tcm5_Pf7FWIMIeYV7-sY7HfjSxT8GKzo";

        string direction = "up";
        string prevDirection = "up";
        int speed = 5;
        int score = 0;

        WindowsMediaPlayer backgroundMusic = new WindowsMediaPlayer();
        public Form1()
        {
            InitializeComponent();
        }

        private void PlayEatSound()
        {
            SoundPlayer bite = new SoundPlayer(Properties.Resources.cartoon_bite_sound_effect);
            bite.Play();
        }

        public class Player
        {
            public int id { get; set; }
            public string name { get; set; }
            public int score { get; set; }
            public DateTime date { get; set; }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Image img = pictureBox1.Image;
            img.RotateFlip(RotateFlipType.Rotate180FlipNone);
            pictureBox1.Image = img;

            this.KeyPreview = true;
            label2.Text = score.ToString();

            
        }
            string musicPath = System.IO.Path.Combine(Application.StartupPath, "outro2.wav");
            

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W && direction != "down")
            {
                prevDirection = direction;
                direction = "up";
                rotate_head();
            }
            else if (e.KeyCode == Keys.S && direction != "up")
            {
                prevDirection = direction;
                direction = "down";
                rotate_head();
            }
            else if (e.KeyCode == Keys.D && direction != "left")
            {
                prevDirection = direction;
                direction = "right";
                rotate_head();
            }
            else if (e.KeyCode == Keys.A && direction != "right")
            {
                prevDirection = direction;
                direction = "left";
                rotate_head();
            }
        }
        Random rnd = new Random();
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (pictureBox1.Bounds.IntersectsWith(pictureBox2.Bounds))
            {
                
                pictureBox2.Location = new Point(rnd.Next(5, 650), rnd.Next(5, 400));

                speed += 1;
                pictureBox1.Size = new Size(pictureBox1.Size.Width + 5, pictureBox1.Size.Height + 5);
                PlayEatSound();

                score++;
                label2.Text = score.ToString();
            }

            if (!pictureBox1.Bounds.IntersectsWith(this.ClientRectangle))
            {
                end_game();
                return;
            }

            switch (direction)
            {
                case "up":
                    pictureBox1.Top -= speed;
                    break;
                case "down":
                    pictureBox1.Top += speed;
                    break;
                case "right":
                    pictureBox1.Left += speed;
                    break;
                case "left":
                    pictureBox1.Left -= speed;
                    break;
            }
        }

        private async Task AddPlayerAsync(string playerName, int playerScore)
        {
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Add("apikey", supabaseKey);
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + supabaseKey);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(
                    new MediaTypeWithQualityHeaderValue("application/json"));

                var payload = JsonConvert.SerializeObject(new
                {
                    name = playerName.Trim(),
                    score = playerScore,
                    date = DateTime.UtcNow
                });

                var content = new StringContent(payload, System.Text.Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync(
                    $"{supabaseUrl}/rest/v1/players",
                    content
                );

                string result = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception(result);
                }
            }
        }

        private async void end_game()
        {
            timer1.Stop();
            backgroundMusic.controls.stop();

            MessageBox.Show("Game Over!\nYour score: " + score);

            string playerName = Microsoft.VisualBasic.Interaction.InputBox(
                "Enter your name:",
                "Save Score"
            );

            if (!string.IsNullOrWhiteSpace(playerName))
            {
                try
                {
                    await AddPlayerAsync(playerName, score);
                    MessageBox.Show("Score saved successfully.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error saving score:\n" + ex.Message);
                }
            }
        }

        private void rotate_head()
        {
            Image img = pictureBox1.Image;

            if (
                prevDirection == "up" && direction == "right" ||
                prevDirection == "right" && direction == "down" ||
                prevDirection == "down" && direction == "left" ||
                prevDirection == "left" && direction == "up"
               )
            {
                img.RotateFlip(RotateFlipType.Rotate90FlipNone);
            }
            else if (
                prevDirection == "up" && direction == "left" ||
                prevDirection == "left" && direction == "down" ||
                prevDirection == "down" && direction == "right" ||
                prevDirection == "right" && direction == "up"
                    )
            {
                img.RotateFlip(RotateFlipType.Rotate270FlipNone);
            }

            pictureBox1.Image = img;
        }

        private void buttonLeaderboard_Click(object sender, EventArgs e)
        {
            LeaderboardForm f = new LeaderboardForm();
            f.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LeaderboardForm f = new LeaderboardForm();
            f.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            backgroundMusic.URL = musicPath;
            backgroundMusic.settings.setMode("loop", true);
            backgroundMusic.settings.volume = 50;
            pictureBox1.Location = new Point(250, 288);
            pictureBox1.Visible = true;
            pictureBox1.Size = new Size(30, 30);
            speed = 5;
            score = 0;
            label2.Text = score.ToString();

            backgroundMusic.controls.play();
            timer1.Start();
        }
    }
}