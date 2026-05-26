using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using TagLib;
using TagLib.Mpeg;

namespace musicplayer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();

            if (fbd.ShowDialog() == DialogResult.OK)
            {
                string folderPath = fbd.SelectedPath;

                listBox1.Items.Clear();

                string[] files = Directory.GetFiles(folderPath, "*.mp3");
                int counter = 1;
                foreach (string file in files)
                {
                    listBox1.Items.Add(new FileInfo(file));
                    counter++;
                }
                listBox1.DisplayMember = "Name";
                if (counter > 1)
                    listBox1.SelectedIndex = 0;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (listBox1.Items.Count == 0)
                return;
            int currIndex = listBox1.SelectedIndex;
            if (currIndex == -1 || currIndex == listBox1.Items.Count - 1)
            {
                listBox1.SelectedIndex = 0;
            }
            else
            {
                listBox1.SelectedIndex += 1;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (listBox1.Items.Count == 0)
                return;
            int currIndex = listBox1.SelectedIndex;
            if (currIndex == -1 || currIndex == 0)
            {
                listBox1.SelectedIndex = listBox1.Items.Count - 1;
            }
            else
            {
                listBox1.SelectedIndex -= 1;
            }
        }

        bool playing = false;

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            FileInfo selectedFile = (FileInfo)listBox1.SelectedItem;

            axWindowsMediaPlayer1.URL = selectedFile.FullName;
            axWindowsMediaPlayer1.Ctlcontrols.play();
            timer1.Start();

            playing = true;
            button4.Text = "❚❚";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (axWindowsMediaPlayer1.playState == WMPLib.WMPPlayState.wmppsPlaying)
            {
                axWindowsMediaPlayer1.Ctlcontrols.pause(); // ← pause instead of stop; preserves position
                timer1.Stop();
                button4.Text = "▶";
            }
            else
            {
                axWindowsMediaPlayer1.Ctlcontrols.play();
                timer1.Start();
                button4.Text = "❚❚";
            }
            playing = !playing;
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            axWindowsMediaPlayer1.settings.volume = trackBar1.Value;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string folderPath = @"C:\Users\user\Music\Rnd";
            if (!Directory.Exists(folderPath))
            {
                MessageBox.Show("Create a folder here(C:\\Users\\user\\Music\\Rnd)");
                return;
            }
            axWindowsMediaPlayer1.settings.volume = 50;
            listBox1.Items.Clear();

            string[] files = Directory.GetFiles(folderPath, "*.mp3");
            int counter = 1;
            foreach (string file in files)
            {
                listBox1.Items.Add(new FileInfo(file));
                counter++;
            }
            listBox1.DisplayMember = "Name";
            if (listBox1.Items.Count > 0)
            {
                listBox1.SelectedIndex = 0;
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (isDragging)
                return;

            if (axWindowsMediaPlayer1.currentMedia != null)
            {
                double current = axWindowsMediaPlayer1.Ctlcontrols.currentPosition;
                double total = axWindowsMediaPlayer1.currentMedia.duration;

                if (total > 0)
                    progressBar1.Maximum = (int)total;

                int pos = (int)current;

                if (pos >= progressBar1.Minimum && pos <= progressBar1.Maximum)
                    progressBar1.Value = pos;
            }
        }

        bool isDragging = false;

        private void progressBar1_MouseDown(object sender, MouseEventArgs e)
        {
            isDragging = true;
            progressBar1.Value = (int)((double)e.X / progressBar1.Width * progressBar1.Maximum);
            axWindowsMediaPlayer1.Ctlcontrols.currentPosition = progressBar1.Value;
        }

        private void progressBar1_MouseUp(object sender, MouseEventArgs e)
        {
            isDragging = false;
            axWindowsMediaPlayer1.Ctlcontrols.currentPosition = progressBar1.Value;
        }

        // *** THE MAIN FIX ***
        // WMP fires PlayStateChange on a COM callback — calling UI methods directly
        // from here races against WMP's own state machine and silently fails.
        // BeginInvoke posts the work to the UI message queue so it runs safely
        // after WMP has fully finished its transition.
        private void axWindowsMediaPlayer1_PlayStateChange(object sender, AxWMPLib._WMPOCXEvents_PlayStateChangeEvent e)
        {
            if (e.newState == (int)WMPLib.WMPPlayState.wmppsMediaEnded)
            {
                this.BeginInvoke(new Action(() => button3.PerformClick()));
            }
        }
    }
}