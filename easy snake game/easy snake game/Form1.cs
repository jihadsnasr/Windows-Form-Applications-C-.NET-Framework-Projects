using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace easy_snake_game
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string prev;
        string direction = "down";
        int speed = 10;

        private void timer1_Tick(object sender, EventArgs e)
        {

            if (!snake.Bounds.IntersectsWith(this.DisplayRectangle))
            {
                timer1.Stop();
                MessageBox.Show("Game Over!");  
            }
            if(snake.Bounds.IntersectsWith(apple.Bounds))
            {                
                int x = rnd.Next(0, 500);
                int y = rnd.Next(0,400);

                apple.Location = new Point(x, y);

                //speed++;

           
                snake.Size = new Size(snake.Width + 10, snake.Height + 10);
            }
            switch(direction)
            {
                case "up":
                    snake.Top -= speed;
                    break;
                case "down":
                    snake.Top += speed;
                    break;
                case "left":
                    snake.Left -= speed;
                    break;
                case "right":
                    snake.Left += speed;
                    break;
            }
        }
        Image originalSnake;
        Random rnd = new Random();
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W && direction != "down")
                direction = "up";

            else if (e.KeyCode == Keys.S && direction != "up")
                direction = "down";

            else if (e.KeyCode == Keys.D && direction != "left")
                direction = "right";

            else if (e.KeyCode == Keys.A && direction != "right")
                direction = "left";

            SetRotation(direction);
        }
        private void SetRotation(string dir)
        {
            Image img = (Image)originalSnake.Clone();

            switch (dir)
            {
                case "up":
                    img.RotateFlip(RotateFlipType.Rotate180FlipNone);
                    break;
                case "down":
                    img.RotateFlip(RotateFlipType.RotateNoneFlipNone);
                    break;
                case "left":
                    img.RotateFlip(RotateFlipType.Rotate90FlipNone);
                    break;
                case "right":
                    img.RotateFlip(RotateFlipType.Rotate270FlipNone);
                    break;
            }

            snake.Image = img;
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            originalSnake = snake.Image;
            SetRotation(direction); // apply initial direction
        }
    }
}
