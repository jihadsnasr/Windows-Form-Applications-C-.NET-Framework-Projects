using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TicTacToe_JSN
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        ArrayList arr = new ArrayList();
        
        private void clearBtns()
        {
            button1.Text = "";
            button1.Enabled = true;
            button2.Text = "";
            button2.Enabled = true;
            button3.Text = "";
            button3.Enabled = true;
            button4.Text = "";
            button4.Enabled = true;
            button5.Text = "";
            button5.Enabled = true;
            button6.Text = "";
            button6.Enabled = true;
            button7.Text = "";
            button7.Enabled = true;
            button8.Text = "";
            button8.Enabled = true;
            button9.Text = "";
            button9.Enabled = true;
        }

        private void checkWinner()
        {
            if ((arr[0].ToString() == arr[1].ToString() && arr[1].ToString() == arr[2].ToString() && arr[1].ToString() == "X") ||
                (arr[3].ToString() == arr[4].ToString() && arr[4].ToString() == arr[5].ToString() && arr[4].ToString() == "X") ||
                (arr[6].ToString() == arr[7].ToString() && arr[7].ToString() == arr[8].ToString() && arr[7].ToString() == "X") ||
                (arr[0].ToString() == arr[3].ToString() && arr[3].ToString() == arr[6].ToString() && arr[3].ToString() == "X") ||
                (arr[1].ToString() == arr[4].ToString() && arr[4].ToString() == arr[7].ToString() && arr[4].ToString() == "X") ||
                (arr[2].ToString() == arr[5].ToString() && arr[5].ToString() == arr[8].ToString() && arr[5].ToString() == "X") ||
                (arr[0].ToString() == arr[4].ToString() && arr[4].ToString() == arr[8].ToString() && arr[4].ToString() == "X") ||
                (arr[2].ToString() == arr[4].ToString() && arr[4].ToString() == arr[6].ToString() && arr[4].ToString() == "X"))
            {
                SoundPlayer sp = new SoundPlayer(Properties.Resources.victory);
                sp.Play();
                
                MessageBox.Show("You won!");
                label1.Text = Convert.ToString(Convert.ToInt32(label1.Text) + 1);
                clearBtns();
            }
            else if((arr[0].ToString() == arr[1].ToString() && arr[1].ToString() == arr[2].ToString() && arr[1].ToString() == "O") ||
                (arr[3].ToString() == arr[4].ToString() && arr[4].ToString() == arr[5].ToString() && arr[4].ToString() == "O") ||
                (arr[6].ToString() == arr[7].ToString() && arr[7].ToString() == arr[8].ToString() && arr[7].ToString() == "O") ||
                (arr[0].ToString() == arr[3].ToString() && arr[3].ToString() == arr[6].ToString() && arr[3].ToString() == "O") ||
                (arr[1].ToString() == arr[4].ToString() && arr[4].ToString() == arr[7].ToString() && arr[4].ToString() == "O") ||
                (arr[2].ToString() == arr[5].ToString() && arr[5].ToString() == arr[8].ToString() && arr[5].ToString() == "O") ||
                (arr[0].ToString() == arr[4].ToString() && arr[4].ToString() == arr[8].ToString() && arr[4].ToString() == "O") ||
                (arr[2].ToString() == arr[4].ToString() && arr[4].ToString() == arr[6].ToString() && arr[4].ToString() == "O"))
            {
                SoundPlayer sp = new SoundPlayer(Properties.Resources.failed);
                sp.Play();
                MessageBox.Show("You lost!");
                label2.Text = Convert.ToString(Convert.ToInt32(label2.Text) + 1);
                clearBtns();
            }
            else if (arr[3].ToString() != "" && arr[4].ToString() != "" && arr[5].ToString() != "" && arr[6].ToString() != "" && arr[7].ToString() != "" && arr[8].ToString() != "" && arr[0].ToString() != "" && arr[1].ToString() != "" && arr[2].ToString() != "")
            {
                MessageBox.Show("It's a tie!");
                clearBtns();
            }
            
        }
        private void validate(object sender, EventArgs e)
        {
            arr.Clear();
            arr.Add(button1.Text);
            arr.Add(button2.Text);
            arr.Add(button3.Text);
            arr.Add(button4.Text);
            arr.Add(button5.Text);
            arr.Add(button6.Text);
            arr.Add(button7.Text);
            arr.Add(button8.Text);
            arr.Add(button9.Text);

            checkWinner();
        }

        private void button_click(object sender, EventArgs e)
        {
            if(easyBtn.Enabled && normalBtn.Enabled && hardBtn.Enabled)
            {
                SoundPlayer s = new SoundPlayer(Properties.Resources.WARNING);
                s.Play();
               
                MessageBox.Show("Select a difficulty first.", "Error Detected", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            SoundPlayer sp = new SoundPlayer(Properties.Resources.click);
            sp.Play();

            Button btn = (Button)sender;
            if (btn.Text == "")
            {
                btn.Text = "X";
                btn.Enabled = false;
            }

            validate(sender, e);
            robots();
            validate(sender, e);
        }

        private void robotEasy()
        {
            List <Button> list = new List<Button>();
            List<Button> lst = new List<Button>();
            list.Add(button1);
            list.Add(button2);
            list.Add(button3);
            list.Add(button4);
            list.Add(button5);
            list.Add(button6);
            list.Add(button7);
            list.Add(button8);
            list.Add(button9);

            foreach (Button c in list) {
                if (c.Enabled == true)
                    lst.Add((Button)c);
            }

            int size = lst.Count;
            Button btn = lst[new Random().Next(0, size)];

            btn.Text = "O";
            btn.Enabled = false;
        }
        private void robotNormal()
        {
            if (
                !button1.Enabled && !button2.Enabled && button3.Enabled && button1.Text == button2.Text && button1.Text == "O"
                )
            {
                button3.Text = "O";
                button3.Enabled = false;
                return;
            }
            else if
                (
                button1.Enabled && !button2.Enabled && !button3.Enabled && button2.Text == button3.Text && button2.Text == "O"
                )
            {
                button1.Text = "O";
                button1.Enabled = false;
                return;
            }
            else if
                (
                !button1.Enabled && button2.Enabled && !button3.Enabled && button1.Text == button3.Text && button1.Text == "O"
                )
            {
                button2.Text = "O";
                button2.Enabled = false;
                return;
            }
            else if
                (
                button4.Enabled && !button5.Enabled && !button6.Enabled && button5.Text == button6.Text && button5.Text == "O"
                )
            {
                button4.Text = "O";
                button4.Enabled = false;
                return;
            }

            else if
                (
                !button4.Enabled && button5.Enabled && !button6.Enabled && button5.Text == button6.Text && button5.Text == "O"
                )
            {
                button5.Text = "O";
                button5.Enabled = false;
                return;
            }

            else if
                (
                !button4.Enabled && !button5.Enabled && button6.Enabled && button4.Text == button5.Text && button4.Text == "O"
                )
            {
                button6.Text = "O";
                button6.Enabled = false;
                return;
            }

            else if
                (
                button7.Enabled && !button8.Enabled && !button9.Enabled && button8.Text == button9.Text && button8.Text == "O"
                )
            {
                button7.Text = "O";
                button7.Enabled = false;
                return;
            }

            else if
                (
                !button7.Enabled && button8.Enabled && !button9.Enabled && button8.Text == button9.Text && button8.Text == "O"
                )
            {
                button8.Text = "O";
                button8.Enabled = false;
                return;
            }

            else if
                (
                !button7.Enabled && !button8.Enabled && button9.Enabled && button7.Text == button8.Text && button7.Text == "O"
                )
            {
                button9.Text = "O";
                button9.Enabled = false;
                return;
            }
            else if
                (
                !button1.Enabled && !button4.Enabled && button7.Enabled && button1.Text == button4.Text && button1.Text == "O"
                )
            {
                button7.Text = "O";
                button7.Enabled = false;
                return;
            }
            else if
                (
                button1.Enabled && !button4.Enabled && !button7.Enabled && button4.Text == button7.Text && button4.Text == "O"
                )
            {
                button1.Text = "O";
                button1.Enabled = false;
                return;
            }

            else if
                (
                !button1.Enabled && button4.Enabled && !button7.Enabled && button1.Text == button7.Text && button1.Text == "O"
                )
            {
                button4.Text = "O";
                button4.Enabled = false;
                return;
            }
            else if
                (
                !button2.Enabled && !button5.Enabled && button8.Enabled && button2.Text == button5.Text && button5.Text == "O"
                )
            {
                button8.Text = "O";
                button8.Enabled = false;
                return;
            }
            else if
                (
                !button2.Enabled && button5.Enabled && !button8.Enabled && button2.Text == button8.Text && button5.Text == "O"
                )
            {
                button5.Text = "O";
                button5.Enabled = false;
                return;
            }
            else if
                (
                button2.Enabled && !button5.Enabled && !button8.Enabled && button5.Text == button8.Text && button5.Text == "O"
                )
            {
                button2.Text = "O";
                button2.Enabled = false;
                return;
            }
            else if
                (
                !button3.Enabled && !button6.Enabled && button9.Enabled && button3.Text == button6.Text && button3.Text == "O"
                )
            {
                button9.Text = "O";
                button9.Enabled = false;
                return;
            }
            else if
                (
                !button3.Enabled && button6.Enabled && !button9.Enabled && button3.Text == button9.Text && button3.Text == "O"
                )
            {
                button6.Text = "O";
                button6.Enabled = false;
                return;
            }
            else if
                (
                button3.Enabled && !button6.Enabled && !button9.Enabled && button6.Text == button9.Text && button6.Text == "O"
                )
            {
                button3.Text = "O";
                button3.Enabled = false;
                return;
            }




            if (
                !button1.Enabled && !button2.Enabled && button3.Enabled && button1.Text == button2.Text && button1.Text == "X"
                )
            {
                button3.Text = "O";
                button3.Enabled = false;
                return;
            }
            else if
                (
                button1.Enabled && !button2.Enabled && !button3.Enabled && button2.Text == button3.Text && button2.Text == "X"
                )
            {
                button1.Text = "O";
                button1.Enabled = false;
                return;
            }
            else if
                (
                !button1.Enabled && button2.Enabled && !button3.Enabled && button1.Text == button3.Text && button1.Text == "X"
                )
            {
                button2.Text = "O";
                button2.Enabled = false;
                return;
            }
            else if
                (
                button4.Enabled && !button5.Enabled && !button6.Enabled && button5.Text == button6.Text && button5.Text == "X"
                )
            {
                button4.Text = "O";
                button4.Enabled = false;
                return;
            }

            else if
                (
                !button4.Enabled && button5.Enabled && !button6.Enabled && button5.Text == button6.Text && button5.Text == "X"
                )
            {
                button5.Text = "O";
                button5.Enabled = false;
                return;
            }

            else if
                (
                !button4.Enabled && !button5.Enabled && button6.Enabled && button4.Text == button5.Text && button4.Text == "X"
                )
            {
                button6.Text = "O";
                button6.Enabled = false;
                return;
            }

            else if
                (
                button7.Enabled && !button8.Enabled && !button9.Enabled && button8.Text == button9.Text && button8.Text == "X"
                )
            {
                button7.Text = "O";
                button7.Enabled = false;
                return;
            }

            else if
                (
                !button7.Enabled && button8.Enabled && !button9.Enabled && button8.Text == button9.Text && button8.Text == "X"
                )
            {
                button8.Text = "O";
                button8.Enabled = false;
                return;
            }

            else if
                (
                !button7.Enabled && !button8.Enabled && button9.Enabled && button7.Text == button8.Text && button7.Text == "X"
                )
            {
                button9.Text = "O";
                button9.Enabled = false;
                return;
            }
            else if
                (
                !button1.Enabled && !button4.Enabled && button7.Enabled && button1.Text == button4.Text && button1.Text == "X"
                )
            {
                button7.Text = "O";
                button7.Enabled = false;
                return;
            }
            else if
                (
                button1.Enabled && !button4.Enabled && !button7.Enabled && button4.Text == button7.Text && button4.Text == "X"
                )
            {
                button1.Text = "O";
                button1.Enabled = false;
                return;
            }

            else if
                (
                !button1.Enabled && button4.Enabled && !button7.Enabled && button1.Text == button7.Text && button1.Text == "X"
                )
            {
                button4.Text = "O";
                button4.Enabled = false;
                return;
            }
            else if
                (
                !button2.Enabled && !button5.Enabled && button8.Enabled && button2.Text == button5.Text && button5.Text == "X"
                )
            {
                button8.Text = "O";
                button8.Enabled = false;
                return;
            }
            else if
                (
                !button2.Enabled && button5.Enabled && !button8.Enabled && button2.Text == button8.Text && button5.Text == "X"
                )
            {
                button5.Text = "O";
                button5.Enabled = false;
                return;
            }
            else if
                (
                button2.Enabled && !button5.Enabled && !button8.Enabled && button5.Text == button8.Text && button5.Text == "X"
                )
            {
                button2.Text = "O";
                button2.Enabled = false;
                return;
            }
            else if
                (
                !button3.Enabled && !button6.Enabled && button9.Enabled && button3.Text == button6.Text && button3.Text == "X"
                )
            {
                button9.Text = "O";
                button9.Enabled = false;
                return;
            }
            else if
                (
                !button3.Enabled && button6.Enabled && !button9.Enabled && button3.Text == button9.Text && button3.Text == "X"
                )
            {
                button6.Text = "O";
                button6.Enabled = false;
                return;
            }
            else if
                (
                button3.Enabled && !button6.Enabled && !button9.Enabled && button6.Text == button9.Text && button6.Text == "X"
                )
            {
                button3.Text = "O";
                button3.Enabled = false;
                return;
            }
            robotEasy();
        }

        private void robotHard()
        {
            if (
                !button1.Enabled && !button2.Enabled && button3.Enabled && button1.Text == button2.Text && button1.Text == "O"
                )
            {
                button3.Text = "O";
                button3.Enabled = false;
                return;
            }
            else if
                (
                button1.Enabled && !button2.Enabled && !button3.Enabled && button2.Text == button3.Text && button2.Text == "O"
                )
            {
                button1.Text = "O";
                button1.Enabled = false;
                return;
            }
            else if
                (
                !button1.Enabled && button2.Enabled && !button3.Enabled && button1.Text == button3.Text && button1.Text == "O"
                )
            {
                button2.Text = "O";
                button2.Enabled = false;
                return;
            }
            else if
                (
                button4.Enabled && !button5.Enabled && !button6.Enabled && button5.Text == button6.Text && button5.Text == "O"
                )
            {
                button4.Text = "O";
                button4.Enabled = false;
                return;
            }

            else if
                (
                !button4.Enabled && button5.Enabled && !button6.Enabled && button5.Text == button6.Text && button5.Text == "O"
                )
            {
                button5.Text = "O";
                button5.Enabled = false;
                return;
            }

            else if
                (
                !button4.Enabled && !button5.Enabled && button6.Enabled && button4.Text == button5.Text && button4.Text == "O"
                )
            {
                button6.Text = "O";
                button6.Enabled = false;
                return;
            }

            else if
                (
                button7.Enabled && !button8.Enabled && !button9.Enabled && button8.Text == button9.Text && button8.Text == "O"
                )
            {
                button7.Text = "O";
                button7.Enabled = false;
                return;
            }

            else if
                (
                !button7.Enabled && button8.Enabled && !button9.Enabled && button8.Text == button9.Text && button8.Text == "O"
                )
            {
                button8.Text = "O";
                button8.Enabled = false;
                return;
            }

            else if
                (
                !button7.Enabled && !button8.Enabled && button9.Enabled && button7.Text == button8.Text && button7.Text == "O"
                )
            {
                button9.Text = "O";
                button9.Enabled = false;
                return;
            }
            else if
                (
                !button1.Enabled && !button4.Enabled && button7.Enabled && button1.Text == button4.Text && button1.Text == "O"
                )
            {
                button7.Text = "O";
                button7.Enabled = false;
                return;
            }
            else if
                (
                button1.Enabled && !button4.Enabled && !button7.Enabled && button4.Text == button7.Text && button4.Text == "O"
                )
            {
                button1.Text = "O";
                button1.Enabled = false;
                return;
            }

            else if
                (
                !button1.Enabled && button4.Enabled && !button7.Enabled && button1.Text == button7.Text && button1.Text == "O"
                )
            {
                button4.Text = "O";
                button4.Enabled = false;
                return;
            }
            else if
                (
                !button2.Enabled && !button5.Enabled && button8.Enabled && button2.Text == button5.Text && button5.Text == "O"
                )
            {
                button8.Text = "O";
                button8.Enabled = false;
                return;
            }
            else if
                (
                !button2.Enabled && button5.Enabled && !button8.Enabled && button2.Text == button8.Text && button5.Text == "O"
                )
            {
                button5.Text = "O";
                button5.Enabled = false;
                return;
            }
            else if
                (
                button2.Enabled && !button5.Enabled && !button8.Enabled && button5.Text == button8.Text && button5.Text == "O"
                )
            {
                button2.Text = "O";
                button2.Enabled = false;
                return;
            }
            else if
                (
                !button3.Enabled && !button6.Enabled && button9.Enabled && button3.Text == button6.Text && button3.Text == "O"
                )
            {
                button9.Text = "O";
                button9.Enabled = false;
                return;
            }
            else if
                (
                !button3.Enabled && button6.Enabled && !button9.Enabled && button3.Text == button9.Text && button3.Text == "O"
                )
            {
                button6.Text = "O";
                button6.Enabled = false;
                return;
            }
            else if
                (
                button3.Enabled && !button6.Enabled && !button9.Enabled && button6.Text == button9.Text && button6.Text == "O"
                )
            {
                button3.Text = "O";
                button3.Enabled = false;
                return;
            }


            if
                (
                button1.Enabled && !button5.Enabled && !button9.Enabled && button5.Text == button9.Text && button9.Text == "O"
                )
            {
                button1.Text = "O";
                button1.Enabled = false;
                return;
            }
            else if
               (
               !button1.Enabled && button5.Enabled && !button9.Enabled && button1.Text == button9.Text && button9.Text == "O"
               )
            {
                button5.Text = "O";
                button5.Enabled = false;
                return;
            }
            else if
               (
               !button1.Enabled && !button5.Enabled && button9.Enabled && button1.Text == button5.Text && button1.Text == "O"
               )
            {
                button9.Text = "O";
                button9.Enabled = false;
                return;
            }

            else if
             (
             !button3.Enabled && !button5.Enabled && button7.Enabled && button3.Text == button5.Text && button3.Text == "O"
             )
            {
                button7.Text = "O";
                button7.Enabled = false;
                return;
            }
            else if
            (
            !button3.Enabled && button5.Enabled && !button7.Enabled && button3.Text == button7.Text && button3.Text == "O"
            )
            {
                button5.Text = "O";
                button5.Enabled = false;
                return;
            }
            else if
            (
            button3.Enabled && !button5.Enabled && !button7.Enabled && button7.Text == button5.Text && button7.Text == "O"
            )
            {
                button3.Text = "O";
                button3.Enabled = false;
                return;
            }


            if (
                !button1.Enabled && !button2.Enabled && button3.Enabled && button1.Text == button2.Text && button1.Text == "X"
                )
            {
                button3.Text = "O";
                button3.Enabled = false;
                return;
            }
            else if
                (
                button1.Enabled && !button2.Enabled && !button3.Enabled && button2.Text == button3.Text && button2.Text == "X"
                )
            {
                button1.Text = "O";
                button1.Enabled = false;
                return;
            }
            else if
                (
                !button1.Enabled && button2.Enabled && !button3.Enabled && button1.Text == button3.Text && button1.Text == "X"
                )
            {
                button2.Text = "O";
                button2.Enabled = false;
                return;
            }
            else if
                (
                button4.Enabled && !button5.Enabled && !button6.Enabled && button5.Text == button6.Text && button5.Text == "X"
                )
            {
                button4.Text = "O";
                button4.Enabled = false;
                return;
            }

            else if
                (
                !button4.Enabled && button5.Enabled && !button6.Enabled && button5.Text == button6.Text && button5.Text == "X"
                )
            {
                button5.Text = "O";
                button5.Enabled = false;
                return;
            }
            else if
                (
                !button4.Enabled && !button5.Enabled && button6.Enabled && button4.Text == button5.Text && button4.Text == "X"
                )
            {
                button6.Text = "O";
                button6.Enabled = false;
                return;
            }

            else if
                (
                button7.Enabled && !button8.Enabled && !button9.Enabled && button8.Text == button9.Text && button8.Text == "X"
                )
            {
                button7.Text = "O";
                button7.Enabled = false;
                return;
            }

            else if
                (
                !button7.Enabled && button8.Enabled && !button9.Enabled && button8.Text == button9.Text && button8.Text == "X"
                )
            {
                button8.Text = "O";
                button8.Enabled = false;
                return;
            }

            else if
                (
                !button7.Enabled && !button8.Enabled && button9.Enabled && button7.Text == button8.Text && button7.Text == "X"
                )
            {
                button9.Text = "O";
                button9.Enabled = false;
                return;
            }
            else if
                (
                !button1.Enabled && !button4.Enabled && button7.Enabled && button1.Text == button4.Text && button1.Text == "X"
                )
            {
                button7.Text = "O";
                button7.Enabled = false;
                return;
            }
            else if
                (
                button1.Enabled && !button4.Enabled && !button7.Enabled && button4.Text == button7.Text && button4.Text == "X"
                )
            {
                button1.Text = "O";
                button1.Enabled = false;
                return;
            }

            else if
                (
                !button1.Enabled && button4.Enabled && !button7.Enabled && button1.Text == button7.Text && button1.Text == "X"
                )
            {
                button4.Text = "O";
                button4.Enabled = false;
                return;
            }
            else if
                (
                !button2.Enabled && !button5.Enabled && button8.Enabled && button2.Text == button5.Text && button5.Text == "X"
                )
            {
                button8.Text = "O";
                button8.Enabled = false;
                return;
            }
            else if
                (
                !button2.Enabled && button5.Enabled && !button8.Enabled && button2.Text == button8.Text && button5.Text == "X"
                )
            {
                button5.Text = "O";
                button5.Enabled = false;
                return;
            }
            else if
                (
                button2.Enabled && !button5.Enabled && !button8.Enabled && button5.Text == button8.Text && button5.Text == "X"
                )
            {
                button2.Text = "O";
                button2.Enabled = false;
                return;
            }
            else if
                (
                !button3.Enabled && !button6.Enabled && button9.Enabled && button3.Text == button6.Text && button3.Text == "X"
                )
            {
                button9.Text = "O";
                button9.Enabled = false;
                return;
            }
            else if
                (
                !button3.Enabled && button6.Enabled && !button9.Enabled && button3.Text == button9.Text && button3.Text == "X"
                )
            {
                button6.Text = "O";
                button6.Enabled = false;
                return;
            }
            else if
                (
                button3.Enabled && !button6.Enabled && !button9.Enabled && button6.Text == button9.Text && button6.Text == "X"
                )
            {
                button3.Text = "O";
                button3.Enabled = false;
                return;
            }

            if
                (
                button1.Enabled && !button5.Enabled && !button9.Enabled && button5.Text == button9.Text && button9.Text == "X"
                )
            {
                button1.Text = "O";
                button1.Enabled = false;
                return;
            }
            else if
               (
               !button1.Enabled && button5.Enabled && !button9.Enabled && button1.Text == button9.Text && button9.Text == "X"
               )
            {
                button5.Text = "O";
                button5.Enabled = false;
                return;
            }
            else if
               (
               !button1.Enabled && !button5.Enabled && button9.Enabled && button1.Text == button5.Text && button1.Text == "X"
               )
            {
                button9.Text = "O";
                button9.Enabled = false;
                return;
            }
            else if
             (
             !button3.Enabled && !button5.Enabled && button7.Enabled && button3.Text == button5.Text && button3.Text == "X"
             )
            {
                button7.Text = "O";
                button7.Enabled = false;
                return;
            }
            else if
            (
            !button3.Enabled && button5.Enabled && !button7.Enabled && button3.Text == button7.Text && button3.Text == "X"
            )
            {
                button5.Text = "O";
                button5.Enabled = false;
                return;
            }
            else if
            (
            button3.Enabled && !button5.Enabled && !button7.Enabled && button7.Text == button5.Text && button7.Text == "X"
            )
            {
                button3.Text = "O";
                button3.Enabled = false;
                return;
            }
            robotNormal();            
        }
        private void robots()
        {         
            if(!hardBtn.Enabled)
            {
                robotHard();
            }
            else if(!normalBtn.Enabled)
            {
                robotNormal();
            }
            else if(!easyBtn.Enabled)
            {
                robotEasy();
            } 
        }
        private void easyBtn_Click(object sender, EventArgs e)
        {
            easyBtn.Enabled = false;
            easyBtn.BackColor = Color.Green;
            normalBtn.Enabled = true;
            normalBtn.BackColor = Color.White;
            hardBtn.Enabled = true;
            hardBtn.BackColor = Color.White;
        }

        private void normalBtn_Click(object sender, EventArgs e)
        {
            easyBtn.Enabled = true;
            easyBtn.BackColor = Color.White;
            normalBtn.Enabled = false;
            normalBtn.BackColor = Color.Yellow;
            hardBtn.Enabled = true;
            hardBtn.BackColor = Color.White;
        }
        private void hardBtn_Click(object sender, EventArgs e)
        {
            easyBtn.Enabled = true;
            easyBtn.BackColor = Color.White;
            normalBtn.Enabled = true;
            normalBtn.BackColor = Color.White;
            hardBtn.Enabled = false;
            hardBtn.BackColor = Color.Red;
        }        private void Form1_Load(object sender, EventArgs e)
        {
            SoundPlayer sp = new SoundPlayer(Properties.Resources.intro);
            sp.Play();
        }
    }    
}
