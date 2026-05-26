using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using System.Windows.Media;

namespace revision_11_3_2026
{
    public partial class Form1 : Form
    {
        private Dictionary<string, UnmanagedMemoryStream> noteResources;
        private Dictionary<char, string> keyMap;
        private readonly List<MediaPlayer> activePlayers = new List<MediaPlayer>();

        public Form1()
        {
            InitializeComponent();

            this.KeyPreview = true;

            LoadNotes();
            LoadKeyMap();
        }

        private void LoadNotes()
        {
            noteResources = new Dictionary<string, UnmanagedMemoryStream>
            {
                { "C3", Properties.Resources.C3 },
                { "Db3", Properties.Resources.Db3 },
                { "D3", Properties.Resources.D3 },
                { "Eb3", Properties.Resources.Eb3 },
                { "E3", Properties.Resources.E3 },
                { "F3", Properties.Resources.F3 },
                { "Gb3", Properties.Resources.Gb3 },
                { "G3", Properties.Resources.G3 },
                { "Ab3", Properties.Resources.Ab3 },
                { "A3", Properties.Resources.A3 },
                { "Bb3", Properties.Resources.Bb3 },
                { "B3", Properties.Resources.B3 },

                { "C4", Properties.Resources.C4 },
                { "Db4", Properties.Resources.Db4 },
                { "D4", Properties.Resources.D4 },
                { "Eb4", Properties.Resources.Eb4 },
                { "E4", Properties.Resources.E4 },
                { "F4", Properties.Resources.F4 },
                { "Gb4", Properties.Resources.Gb4 },
                { "G4", Properties.Resources.G4 },
                { "Ab4", Properties.Resources.Ab4 },
                { "A4", Properties.Resources.A4 },
                { "Bb4", Properties.Resources.Bb4 },
                { "B4", Properties.Resources.B4 }
            };
        }

        private void LoadKeyMap()
        {
            keyMap = new Dictionary<char, string>
            {
                { 'a', "C3" },
                { 'w', "Db3" },
                { 's', "D3" },
                { 'e', "Eb3" },
                { 'd', "E3" },
                { 'f', "F3" },
                { 't', "Gb3" },
                { 'g', "G3" },
                { 'y', "Ab3" },
                { 'h', "A3" },
                { 'u', "Bb3" },
                { 'j', "B3" },

                { 'k', "C4" },
                { 'o', "Db4" },
                { 'l', "D4" },
                { 'p', "Eb4" },
                { ';', "E4" },
                { '\'', "F4" },
                { ']', "Gb4" },
                { '\\', "G4" }
            };
        }

        private void PlayNote(string noteName)
        {
            if (!noteResources.ContainsKey(noteName))
                return;

            string tempFile = Path.Combine(
                Path.GetTempPath(),
                Guid.NewGuid().ToString() + "_" + noteName + ".wav"
            );

            var resourceStream = noteResources[noteName];
            resourceStream.Position = 0;

            using (var fileStream = new FileStream(tempFile, FileMode.Create, FileAccess.Write))
            {
                resourceStream.CopyTo(fileStream);
            }

            MediaPlayer player = new MediaPlayer();
            activePlayers.Add(player);

            player.Open(new Uri(tempFile, UriKind.Absolute));
            player.Volume = 1.0;
            player.Play();

            player.MediaEnded += (s, e) =>
            {
                player.Close();
                activePlayers.Remove(player);

                try
                {
                    if (File.Exists(tempFile))
                        File.Delete(tempFile);
                }
                catch
                {
                }
            };
        }

        private void c_Click(object sender, EventArgs e) => PlayNote("C3");
        private void cd_Click(object sender, EventArgs e) => PlayNote("Db3");
        private void d_Click(object sender, EventArgs e) => PlayNote("D3");
        private void de_Click(object sender, EventArgs e) => PlayNote("Eb3");
        private void e_Click(object sender, EventArgs e) => PlayNote("E3");
        private void f_Click(object sender, EventArgs e) => PlayNote("F3");
        private void fg_Click(object sender, EventArgs e) => PlayNote("Gb3");
        private void g_Click(object sender, EventArgs e) => PlayNote("G3");
        private void ga_Click(object sender, EventArgs e) => PlayNote("Ab3");
        private void a_Click(object sender, EventArgs e) => PlayNote("A3");
        private void ab_Click(object sender, EventArgs e) => PlayNote("Bb3");
        private void b_Click(object sender, EventArgs e) => PlayNote("B3");

        private void c4_Click(object sender, EventArgs e) => PlayNote("C4");
        private void cd4_Click(object sender, EventArgs e) => PlayNote("Db4");
        private void d4_Click(object sender, EventArgs e) => PlayNote("D4");
        private void de4_Click(object sender, EventArgs e) => PlayNote("Eb4");
        private void e4_Click(object sender, EventArgs e) => PlayNote("E4");
        private void f4_Click(object sender, EventArgs e) => PlayNote("F4");
        private void fg4_Click(object sender, EventArgs e) => PlayNote("Gb4");
        private void g4_Click(object sender, EventArgs e) => PlayNote("G4");
        private void ga4_Click(object sender, EventArgs e) => PlayNote("Ab4");
        private void a4_Click(object sender, EventArgs e) => PlayNote("A4");
        private void ab4_Click(object sender, EventArgs e) => PlayNote("Bb4");
        private void b4_Click(object sender, EventArgs e) => PlayNote("B4");

        private void Form1_KeyPress(object sender, KeyPressEventArgs e)
        {
            char pressedKey = char.ToLower(e.KeyChar);

            if (keyMap.ContainsKey(pressedKey))
            {
                PlayNote(keyMap[pressedKey]);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;
        }
    }
}