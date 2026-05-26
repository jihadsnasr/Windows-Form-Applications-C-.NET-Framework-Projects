using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace encode_decode_images
{
    public partial class Form1 : Form
    {
        private string imagePath = "";
        private string textPath = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Image files (*.jpg;*.jpeg)|*.jpg;*.jpeg";
                dialog.Title = "Select Image File";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    imagePath = dialog.FileName;
                     
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Text files (*.txt)|*.txt";
                dialog.Title = "Select Text File";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    textPath = dialog.FileName;
                  
                }
            }
        }

        private string ConvertToWslPath(string windowsPath)
        {
            if (string.IsNullOrWhiteSpace(windowsPath))
                throw new ArgumentException("Invalid path");

            string root = Path.GetPathRoot(windowsPath).ToLower().Replace(":\\", "");
            string pathWithoutDrive = windowsPath.Substring(3).Replace("\\", "/");

            return $"/mnt/{root}/{pathWithoutDrive}";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string password = textBox1.Text.Trim();
            MessageBox.Show("Image: " + imagePath +
                "\nText: " + textPath +
                "\nPass: " + password);
            if (string.IsNullOrWhiteSpace(imagePath) ||
                string.IsNullOrWhiteSpace(textPath) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Select an image, select a text file, and enter a password.",
                    "Missing input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string imgWsl = ConvertToWslPath(imagePath);
                string txtWsl = ConvertToWslPath(textPath);

                string command = $"steghide embed -cf \"{imgWsl}\" -ef \"{txtWsl}\" -p \"{password}\" -f";
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = "wsl",
                    Arguments = command,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using (Process process = Process.Start(psi))
                {
                    string output = process.StandardOutput.ReadToEnd();
                    string error = process.StandardError.ReadToEnd();

                    process.WaitForExit();

                    if (process.ExitCode == 0)
                    {
                        MessageBox.Show("Encoding completed successfully.\n\n" + output);
                    }
                    else
                    {
                        MessageBox.Show(error, "Steghide Error");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Application Error");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string password = textBox1.Text.Trim();

            if (string.IsNullOrWhiteSpace(imagePath) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Select an image and enter the password.");
                return;
            }

            try
            {
                string imgWsl = ConvertToWslPath(imagePath);

                string folder = Path.GetDirectoryName(imagePath);
                string outputFile = Path.Combine(folder, "extracted.txt");

                string outputWsl = ConvertToWslPath(outputFile);

                string command = $"steghide extract -sf \"{imgWsl}\" -p \"{password}\" -xf \"{outputWsl}\" -f";

                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = "wsl",
                    Arguments = command,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using (Process process = Process.Start(psi))
                {
                    string output = process.StandardOutput.ReadToEnd();
                    string error = process.StandardError.ReadToEnd();

                    process.WaitForExit();

                    if (process.ExitCode != 0)
                    {
                        MessageBox.Show(error, "Steghide Error");
                        return;
                    }

                    if (File.Exists(outputFile))
                    {
                        textBoxOutput.Text = File.ReadAllText(outputFile);
                    }
                    else
                    {
                        MessageBox.Show("Extraction completed but file not found.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBoxOutput.Clear();
        }
    }
}