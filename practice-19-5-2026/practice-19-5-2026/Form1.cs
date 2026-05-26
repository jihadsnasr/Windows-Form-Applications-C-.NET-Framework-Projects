using Markdig;
using Microsoft.Web.WebView2;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrayNotify;

namespace practice_19_5_2026
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            messages.Add(new ChatMessage
            {
                role = "system",
                content = "You are a smart local AI desktop assistant specialized in coding and productivity. Keep responses concise."
            });
        }
        private void RenderChat(string htmlContent)
        {
            string fullHtml = $@"
    <html>

    <head>

    <style>

    body {{
        background-color: #181818;
        color: #e4e4e4;
        font-family: Segoe UI;
        margin: 0;
        padding: 20px;

        display: flex;
        flex-direction: column;
        gap: 16px;
    }}

    .user-message {{
        background-color: #2563eb;
        padding: 14px;
        border-radius: 14px;

        align-self: flex-end;

        width: fit-content;
        max-width: 75%;
    }}

    .ai-message {{
        background-color: #2a2a2a;
        padding: 14px;
        border-radius: 14px;

        align-self: flex-start;

        width: fit-content;
        max-width: 75%;
    }}

    .message-title {{
        font-size: 12px;
        font-weight: bold;
        opacity: 0.7;
        margin-bottom: 8px;
    }}

    pre {{
        background-color: #111111;
        padding: 12px;
        border-radius: 10px;
        overflow-x: auto;
    }}

    code {{
        font-family: Consolas;
        color: #00ffcc;
    }}

    p {{
        margin: 0;
        line-height: 1.5;
    }}

    h1,h2,h3 {{
        margin-top: 10px;
    }}

    </style>

    </head>

    <body>

    {htmlContent}

    </body>

    </html>";

            webView21.NavigateToString(fullHtml);
        }
        private async void Form1_Load(object sender, EventArgs e)
        {
            await webView21.EnsureCoreWebView2Async(null);

            
        }

        string chatHtml = "";

        List<ChatMessage> messages = new List<ChatMessage>();
        HttpClient client = new HttpClient();


        private async void button1_Click(object sender, EventArgs e)
        {
            
            string prompt = textBox1.Text;
            if (string.IsNullOrWhiteSpace(prompt))
            {
                return;
            }
            textBox1.Text = "";
           
            button1.Enabled = false;
            button1.BackColor = Color.BurlyWood;
            this.Text = "Ai is thinking...";

            messages.Add(new ChatMessage
            {
                role = "user",
                content = prompt
            });

            var requestData = new
            {
                model = "qwen2.5-coder:7b",
                messages = messages,
                stream = true
            };

            string json = JsonConvert.SerializeObject(requestData);

            var content = new StringContent(
                json,
                Encoding.UTF8, 
                "application/json"
            );

            var response = await client.PostAsync(
                "http://localhost:11434/api/chat",
                content
            );
            try
            {
                string fullResponse = "";
                using (var stream = await response.Content.ReadAsStreamAsync())
                using (var reader = new StreamReader(stream))
                {
                    

                    while (!reader.EndOfStream)
                    {
                        string line = await reader.ReadLineAsync();

                        if (!string.IsNullOrWhiteSpace(line))
                        {
                            dynamic jsonResponse = JsonConvert.DeserializeObject(line);

                            string token = jsonResponse.message.content;

                           
                            fullResponse += token;
                        }
                    }
                }
                messages.Add(new ChatMessage
                {
                    role = "assistant",
                    content = fullResponse
                });
                chatHtml += $@"

<div class='user-message'>
    <div class='message-title'>YOU</div>
    <div>{Markdown.ToHtml(prompt)}</div>
</div>

<div class='ai-message'>
    <div class='message-title'>AI</div>
    <div>{Markdown.ToHtml(fullResponse)}</div>
</div>

";

                RenderChat(chatHtml);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {

                
                button1.Enabled = true;
                button1.BackColor = Color.White;
                this.Text = "Local Ai Qwen";
            }
            
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                button1.PerformClick(); // very important
                e.SuppressKeyPress = true;
            }
        }
    }
}
