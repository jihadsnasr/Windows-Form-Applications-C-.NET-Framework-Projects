using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gameidea
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Right)
            {
                pictureBox1.Left += 20;
            }
            else if(e.KeyCode == Keys.Left)
            {
                pictureBox1.Left -= 20;
            }

            else if( e.KeyCode == Keys.Up)
            {
                pictureBox1.Top -= 20;
            }
            else if( (e.KeyCode == Keys.Down) )
            {
                pictureBox1.Top += 20;
            }

        }
        public SoundPlayer sp = new SoundPlayer(Properties.Resources.cartoon_bite);

        Random rnd = new Random();
        int score = 0;
        private void timer1_Tick(object sender, EventArgs e)
        {
            

            if (pictureBox1.Bounds.IntersectsWith(pictureBox2.Bounds))
            {
                sp.Play();
                score++;
                int x = rnd.Next(2, 350);
                int y = rnd.Next(2, 300);
                pictureBox1.Left = x;
                pictureBox1.Top = y;
                label1.Text = "SCORE:" + score.ToString();
                pictureBox2.Width = pictureBox2.Width + 10;
                pictureBox2.Height = pictureBox2.Height + 10;
            }

            

        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            int directionInt = rnd.Next(0, 3);
            if (directionInt == 0)
            {
                pictureBox2.Left += 5;
            }
            else if (directionInt == 1)
            {
                pictureBox2.Left -= 10;
            }
            else if(directionInt == 2)
            {
                pictureBox2.Top += 5;
            }
            else
            {
                pictureBox2.Top -= 5;
            }
            if (pictureBox2.Top>=270 || pictureBox2.Left>=270 || pictureBox2.Left<=1)
            {
                if (directionInt == 0)
                {
                    pictureBox2.Left = 50;
                    pictureBox2.Top = 50;
                }
                else if (directionInt == 1)
                {
                    pictureBox2.Left = 200;
                    pictureBox2.Top = 200;
                }
                else if( directionInt == 2)
                {
                    pictureBox2.Left = 200;
                    pictureBox2.Top = 10;
                }
            }
        }
    }
}
