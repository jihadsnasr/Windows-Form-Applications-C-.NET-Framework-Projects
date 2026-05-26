using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace snake_game_grid
{
    public partial class Form1 : Form
    {
        // Grid settings
        int cellSize = 30;
        int cols = 20;
        int rows = 15;

        // Game data
        List<Point> snake = new List<Point>();
        Point food;
        string direction = "Right";
        bool gameOver = false;

        // Tools
        Timer gameTimer = new Timer();
        Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();

            // Form settings
            this.DoubleBuffered = true;
            this.Width = cols * cellSize + 16;
            this.Height = rows * cellSize + 39;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Snake Game";
            this.BackColor = Color.Black;
            this.KeyPreview = true;

            // Events
            this.Paint += Form1_Paint;
            this.KeyDown += Form1_KeyDown;

            // Timer settings
            gameTimer.Interval = 100; // speed of snake
            gameTimer.Tick += GameTimer_Tick;

            StartGame();
        }

        void StartGame()
        {
            snake.Clear();

            // Starting snake
            snake.Add(new Point(5, 5)); // head
            snake.Add(new Point(4, 5));
            snake.Add(new Point(3, 5));

            direction = "Right";
            gameOver = false;

            SpawnFood();
            gameTimer.Start();
            Invalidate();
        }

        void SpawnFood()
        {
            do
            {
                food = new Point(rnd.Next(0, cols), rnd.Next(0, rows));
            }
            while (snake.Contains(food));
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            if (gameOver) return;

            Point head = snake[0];
            Point newHead = head;

            // Move depending on direction
            if (direction == "Up")
                newHead = new Point(head.X, head.Y - 1);
            else if (direction == "Down")
                newHead = new Point(head.X, head.Y + 1);
            else if (direction == "Left")
                newHead = new Point(head.X - 1, head.Y);
            else if (direction == "Right")
                newHead = new Point(head.X + 1, head.Y);

            // Wall collision
            if (newHead.X < 0 || newHead.X >= cols || newHead.Y < 0 || newHead.Y >= rows)
            {
                EndGame();
                return;
            }

            // Self collision
            if (snake.Contains(newHead))
            {
                EndGame();
                return;
            }

            // Add new head
            snake.Insert(0, newHead);

            // If food eaten
            if (newHead == food)
            {
                SpawnFood();
            }
            else
            {
                // Normal move: remove tail
                snake.RemoveAt(snake.Count - 1);
            }

            Invalidate(); // redraw form
        }

        void EndGame()
        {
            gameOver = true;
            gameTimer.Stop();
            Invalidate();

            DialogResult result = MessageBox.Show(
                "Game Over!\n\nScore: " + (snake.Count - 3) + "\n\nPlay again?",
                "Snake",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information);

            if (result == DialogResult.Yes)
            {
                StartGame();
            }
            else
            {
                this.Close();
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            // Prevent opposite direction turning
            if ((e.KeyCode == Keys.W || e.KeyCode == Keys.Up) && direction != "Down")
                direction = "Up";
            else if ((e.KeyCode == Keys.S || e.KeyCode == Keys.Down) && direction != "Up")
                direction = "Down";
            else if ((e.KeyCode == Keys.A || e.KeyCode == Keys.Left) && direction != "Right")
                direction = "Left";
            else if ((e.KeyCode == Keys.D || e.KeyCode == Keys.Right) && direction != "Left")
                direction = "Right";

            // Restart manually with R
            if (e.KeyCode == Keys.R)
            {
                StartGame();
            }
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            // Optional: draw grid
            using (Pen gridPen = new Pen(Color.FromArgb(40, 40, 40)))
            {
                for (int x = 0; x <= cols; x++)
                {
                    g.DrawLine(gridPen, x * cellSize, 0, x * cellSize, rows * cellSize);
                }

                for (int y = 0; y <= rows; y++)
                {
                    g.DrawLine(gridPen, 0, y * cellSize, cols * cellSize, y * cellSize);
                }
            }

            // Draw snake
            for (int i = 0; i < snake.Count; i++)
            {
                Rectangle rect = new Rectangle(
                    snake[i].X * cellSize,
                    snake[i].Y * cellSize,
                    cellSize,
                    cellSize
                );

                if (i == 0)
                    g.FillRectangle(Brushes.LimeGreen, rect); // head
                else
                    g.FillRectangle(Brushes.Green, rect); // body

                g.DrawRectangle(Pens.Black, rect);
            }

            // Draw food
            Rectangle foodRect = new Rectangle(
                food.X * cellSize,
                food.Y * cellSize,
                cellSize,
                cellSize
            );

            g.FillEllipse(Brushes.Red, foodRect);
            g.DrawEllipse(Pens.Black, foodRect);

            // Draw score
            g.DrawString(
                "Score: " + (snake.Count - 3),
                new Font("Arial", 14, FontStyle.Bold),
                Brushes.White,
                10,
                10
            );
        }
    }
}