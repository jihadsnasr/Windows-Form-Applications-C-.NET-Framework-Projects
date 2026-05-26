using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab1Exercise_home
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double amount = (double)(numericUpDown1.Value);
            double annuity = (double)(numericUpDown2.Value);
            double interest = (double)(numericUpDown3.Value);
            
            double balance = amount;
            double totalInterest = 0;
            for(int year=0; year <6; year++)
            {
                balance += annuity;
                double interestAmount = balance * (interest / 100.0);
                totalInterest+= interestAmount;
                balance += interestAmount;
            }

            textBox2.Text = totalInterest.ToString();
            textBox3.Text = balance.ToString();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string year = textBox1.Text;
            if (year != "" && Convert.ToInt16(year) > 1000)
            {
                try
                {
                    label7.Text = (Convert.ToInt16(year) + 1).ToString();
                    label8.Text = (Convert.ToInt16(year) + 2).ToString();
                    label9.Text = (Convert.ToInt16(year) + 3).ToString();
                    label10.Text = (Convert.ToInt16(year) + 4).ToString();
                    label11.Text = (Convert.ToInt16(year) + 5).ToString();
                    label12.Text = (Convert.ToInt16(year) + 6).ToString();

                    double amount = (double)(numericUpDown1.Value);
                    double annuity = (double)(numericUpDown2.Value);
                    double interest = (double)(numericUpDown3.Value);

                    double balance = amount;
                    double totalInterest = 0;
                    TextBox[] textBoxes = new TextBox[] { txtBox1, txtBox2, txtBox3, txtBox4, txtBox5, txtBox6};
                    for (int i = 0; i < 6; i++)
                    {
                        balance += annuity;
                        double interestAmount = balance * (interest / 100.0);
                        totalInterest += interestAmount;
                        balance += interestAmount;
                        textBoxes[i].Text = balance.ToString();
                    }

                }
                catch
                {
                    MessageBox.Show("Please enter a valid year");
                }
            }
            else
            {
                MessageBox.Show("Please enter a year");
            }
        }


        private void button3_Click(object sender, EventArgs e)
        {
            if (listBox1.Items.Count>0)
            {
                MessageBox.Show("Please clear the list before adding new items");
                return;
            }
            TextBox[] textBoxes = new TextBox[] { txtBox1, txtBox2, txtBox3, txtBox4, txtBox5, txtBox6 };
            ArrayList years = new ArrayList();
            years.Add(label7.Text);
            years.Add(label8.Text);
            years.Add(label9.Text);
            years.Add(label10.Text);
            years.Add(label11.Text);
            years.Add(label12.Text);

            for (int i = 0;i < 6; i++)
            {
                listBox1.Items.Add(years[i] + " : " +textBoxes[i].Text);
                
            }
        }

        private void btn_sort_Click(object sender, EventArgs e)
        {
            if (listBox1.Items.Count > 0)
            {

                ArrayList arr = new ArrayList();
                for (int i = 0; i < listBox1.Items.Count; i++)
                {
                    arr.Add(listBox1.Items[i]);
                }
                arr.Sort();
                arr.Reverse();
                listBox1.Items.Clear();
                for (int i = 0; i < arr.Count; i++)
                {
                    listBox1.Items.Add(arr[i]);
                }
            }
            else
            {
                MessageBox.Show("Please add some items to the list before sorting");
            }

        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
        }

        private void btn_minus_Click(object sender, EventArgs e)
        {
            if(listBox1.SelectedIndex < 0)
            listBox1.Items.RemoveAt(listBox1.Items.Count - 1);
            else
                listBox1.Items.RemoveAt(listBox1.SelectedIndex);
        }

        private void btn_plus_Click(object sender, EventArgs e)
        {
            if (textBox4.Text.Length > 0 && textBox5.Text.Length > 0)
            {
                string year = textBox4.Text;
                string amount = textBox5.Text;

                listBox1.Items.Add(year + " : " + amount);
                textBox4.Text = "";
                textBox5.Text = "";
            }
            else
            {
                MessageBox.Show("Please enter a year and an amount");
            }
        }

        private void btn_first_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex > 0)
            {
                listBox1.SelectedIndex = 0;
            }          
                
        }

        private void btn_prev_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex > 0)
            {
                listBox1.SelectedIndex--;
            }
        }

        private void btn_next_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex < listBox1.Items.Count-1)
            {
                listBox1.SelectedIndex++;
            }
        }

        private void btn_last_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex < listBox1.Items.Count-1)
            {
                listBox1.SelectedIndex= listBox1.Items.Count-1;
            }
        }

        private void btn_index_Click(object sender, EventArgs e)
        {
            for(int i = 0; i < listBox1.Items.Count; i++)
            {
                listBox1.Items[i] = i + " : " + listBox1.Items[i];
            }
        }

        private void btn_text_Click(object sender, EventArgs e)
        {
            if(listBox1.SelectedIndex >= 0)
            {
                MessageBox.Show(listBox1.SelectedItem.ToString());
            }
            else
                MessageBox.Show("Please select an item from the list"); 
        }
    }
}
