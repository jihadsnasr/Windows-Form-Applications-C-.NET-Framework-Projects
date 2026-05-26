using Markdig;
using Microsoft.Web.WebView2;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace practice_19_5_2026
{
    public partial class Form1 : Form
    {
        private List<ChatMessage> messages = new List<ChatMessage>();
        private HttpClient client = new HttpClient();
        private bool isStreaming = false;
        private CancellationTokenSource cancellationTokenSource;
        public Form1()
        {
            InitializeComponent();



            messages.Add(new ChatMessage
            {
                role = "system",
                content = "You are a smart local AI desktop assistant specialized in coding and productivity. Keep responses concise."
            });
        }


        private async void Form1_Load(object sender, EventArgs e)
        {
            await webView21.EnsureCoreWebView2Async(null);
            InitializeChatInterface();
            textBox1.Focus();
        }

        private void InitializeChatInterface()
        {
            string html = GetChatInterfaceHtml();
            webView21.NavigateToString(html);
        }

        private string GetChatInterfaceHtml()
        {
            return @"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <style>
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }

        body {
            background: linear-gradient(135deg, #0f0c29, #302b63, #24243e);
            font-family: 'Segoe UI', system-ui, sans-serif;
            padding: 20px;
            min-height: 100vh;
            overflow-x: hidden;
        }

        #chat-container {
            max-width: 950px;
            margin: 0 auto;
            display: flex;
            flex-direction: column;
            gap: 24px;
            padding-bottom: 20px;
        }

        .message {
            display: flex;
            gap: 14px;
            animation: messageSlide 0.4s cubic-bezier(0.34, 1.56, 0.64, 1);
        }

        @keyframes messageSlide {
            from {
                opacity: 0;
                transform: translateY(20px);
            }
            to {
                opacity: 1;
                transform: translateY(0);
            }
        }

        .message.user {
            flex-direction: row-reverse;
        }

        .avatar {
            width: 42px;
            height: 42px;
            border-radius: 50%;
            display: flex;
            align-items: center;
            justify-content: center;
            font-weight: 700;
            font-size: 14px;
            flex-shrink: 0;
            box-shadow: 0 4px 12px rgba(0, 0, 0, 0.3);
        }

        .message.user .avatar {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
        }

        .message.assistant .avatar {
            background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);
            color: white;
        }

        .message-bubble {
            max-width: 70%;
            padding: 18px 22px;
            border-radius: 20px;
            position: relative;
            box-shadow: 0 4px 16px rgba(0, 0, 0, 0.2);
        }

        .message.user .message-bubble {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            border-bottom-right-radius: 4px;
        }

        .message.assistant .message-bubble {
            background: rgba(255, 255, 255, 0.08);
            backdrop-filter: blur(20px);
            border: 1px solid rgba(255, 255, 255, 0.15);
            color: #e8e8e8;
            border-bottom-left-radius: 4px;
        }

        /* Markdown Styling */
        .message-content h1,
        .message-content h2,
        .message-content h3 {
            color: #5dade2;
            margin-top: 18px;
            margin-bottom: 12px;
            font-weight: 600;
            line-height: 1.3;
        }

        .message.user .message-content h1,
        .message.user .message-content h2,
        .message.user .message-content h3 {
            color: rgba(255, 255, 255, 0.95);
        }

        .message-content h1 { font-size: 1.6em; }
        .message-content h2 { font-size: 1.35em; }
        .message-content h3 { font-size: 1.15em; }

        .message-content p {
            margin: 12px 0;
            line-height: 1.7;
            font-size: 15px;
        }

        .message-content ul,
        .message-content ol {
            margin: 14px 0;
            padding-left: 28px;
        }

        .message-content li {
            margin: 8px 0;
            line-height: 1.6;
        }

        .message-content pre {
            background: #0d1117;
            padding: 18px;
            border-radius: 10px;
            overflow-x: auto;
            margin: 16px 0;
            border: 1px solid rgba(255, 255, 255, 0.1);
            box-shadow: inset 0 2px 8px rgba(0, 0, 0, 0.3);
        }

        .message-content code {
            font-family: 'Consolas', 'Monaco', 'Courier New', monospace;
            font-size: 0.92em;
        }

        .message-content pre code {
            color: #79c0ff;
            display: block;
            line-height: 1.6;
        }

        .message-content :not(pre) > code {
            background: rgba(255, 255, 255, 0.15);
            padding: 3px 8px;
            border-radius: 5px;
            color: #ffa657;
            font-weight: 500;
        }

        .message.user .message-content :not(pre) > code {
            background: rgba(255, 255, 255, 0.25);
            color: #fff;
        }

        .message-content blockquote {
            border-left: 4px solid #5dade2;
            padding-left: 18px;
            margin: 14px 0;
            color: #b8b8b8;
            font-style: italic;
        }

        .message-content a {
            color: #5dade2;
            text-decoration: none;
            font-weight: 500;
            transition: color 0.2s;
        }

        .message-content a:hover {
            color: #85c1e9;
            text-decoration: underline;
        }

        .message-content table {
            border-collapse: collapse;
            width: 100%;
            margin: 16px 0;
            border-radius: 8px;
            overflow: hidden;
        }

        .message-content th,
        .message-content td {
            border: 1px solid rgba(255, 255, 255, 0.15);
            padding: 10px 14px;
            text-align: left;
        }

        .message-content th {
            background: rgba(93, 173, 226, 0.2);
            font-weight: 600;
        }

        .message-content tr:nth-child(even) {
            background: rgba(255, 255, 255, 0.03);
        }

        .message-content strong {
            font-weight: 600;
            color: #fff;
        }

        .message-content em {
            font-style: italic;
            color: #d0d0d0;
        }

        /* Thinking Animation */
        .thinking-animation {
            display: inline-flex;
            gap: 6px;
            padding: 10px 0;
        }

        .thinking-dot {
            width: 10px;
            height: 10px;
            border-radius: 50%;
            background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);
            animation: thinkingPulse 1.4s ease-in-out infinite;
        }

        .thinking-dot:nth-child(2) {
            animation-delay: 0.2s;
        }

        .thinking-dot:nth-child(3) {
            animation-delay: 0.4s;
        }

        @keyframes thinkingPulse {
            0%, 60%, 100% {
                transform: scale(0.8);
                opacity: 0.5;
            }
            30% {
                transform: scale(1.2);
                opacity: 1;
            }
        }

        .timestamp {
            font-size: 0.75em;
            color: rgba(255, 255, 255, 0.45);
            margin-top: 8px;
            font-weight: 500;
        }

        /* Custom Scrollbar */
        ::-webkit-scrollbar {
            width: 10px;
        }

        ::-webkit-scrollbar-track {
            background: rgba(255, 255, 255, 0.05);
            border-radius: 5px;
        }

        ::-webkit-scrollbar-thumb {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            border-radius: 5px;
        }

        ::-webkit-scrollbar-thumb:hover {
            background: linear-gradient(135deg, #764ba2 0%, #667eea 100%);
        }

        /* Fade-in for first load */
        @keyframes fadeIn {
            from { opacity: 0; }
            to { opacity: 1; }
        }

        #chat-container {
            animation: fadeIn 0.6s ease-out;
        }
    </style>
</head>
<body>
    <div id='chat-container'></div>
    <script>
        function addUserMessage(text) {
            const container = document.getElementById('chat-container');
            const messageDiv = document.createElement('div');
            messageDiv.className = 'message user';
            messageDiv.innerHTML = `
                <div class='message-bubble'>
                    <div class='message-content'>${escapeHtml(text)}</div>
                    <div class='timestamp'>${getFormattedTime()}</div>
                </div>
                <div class='avatar'>YOU</div>
            `;
            container.appendChild(messageDiv);
            scrollToBottom();
        }

        function addAssistantMessage(html, messageId) {
            const container = document.getElementById('chat-container');
            const messageDiv = document.createElement('div');
            messageDiv.className = 'message assistant';
            messageDiv.id = messageId;
            messageDiv.innerHTML = `
                <div class='avatar'>AI</div>
                <div class='message-bubble'>
                    <div class='message-content'>${html}</div>
                    <div class='timestamp'>${getFormattedTime()}</div>
                </div>
            `;
            container.appendChild(messageDiv);
            scrollToBottom();
        }

        function updateAssistantMessage(html, messageId) {
            const messageDiv = document.getElementById(messageId);
            if (messageDiv) {
                const contentDiv = messageDiv.querySelector('.message-content');
                if (contentDiv) {
                    contentDiv.innerHTML = html;
                    scrollToBottom();
                }
            }
        }

        function showThinkingIndicator() {
            const container = document.getElementById('chat-container');
            const thinkingDiv = document.createElement('div');
            thinkingDiv.className = 'message assistant';
            thinkingDiv.id = 'thinking-indicator';
            thinkingDiv.innerHTML = `
                <div class='avatar'>AI</div>
                <div class='message-bubble'>
                    <div class='thinking-animation'>
                        <div class='thinking-dot'></div>
                        <div class='thinking-dot'></div>
                        <div class='thinking-dot'></div>
                    </div>
                </div>
            `;
            container.appendChild(thinkingDiv);
            scrollToBottom();
        }

        function removeThinkingIndicator() {
            const thinking = document.getElementById('thinking-indicator');
            if (thinking) {
                thinking.remove();
            }
        }

        function escapeHtml(text) {
            const div = document.createElement('div');
            div.textContent = text;
            return div.innerHTML.replace(/\n/g, '<br>');
        }

        function getFormattedTime() {
            const now = new Date();
            return now.toLocaleTimeString('en-US', { 
                hour: '2-digit', 
                minute: '2-digit',
                hour12: true 
            });
        }

        function scrollToBottom(force = false) {

            const isNearBottom =
                (window.innerHeight + window.scrollY)
                >= (document.body.offsetHeight - 200);

            if (force || isNearBottom) {

                if (force) {
                    window.scrollTo({
                        top: document.body.scrollHeight,
                        behavior: 'smooth'
                    });
                }
                else {
                    window.scrollTo(0, document.body.scrollHeight);
                }
            }
        }

    </script>
</body>
</html>";
        }
        private bool isClosing = false;
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            isClosing = true;

            cancellationTokenSource?.Cancel();

            client?.Dispose();

            base.OnFormClosing(e);
        }
        private async void button1_Click(object sender, EventArgs e)
        {
            if (isStreaming)
            {
                cancellationTokenSource?.Cancel();

                isStreaming = false;

                button1.Text = "Send";
                button1.BackColor = Color.White;
                button1.ForeColor = Color.Black;

                this.Text = "Generation stopped";

                return;
            }

            string prompt = textBox1.Text.Trim();
            if (string.IsNullOrWhiteSpace(prompt))
            {
                return;
            }

            textBox1.Text = "";
            
          
            this.Text = "AI is thinking...";
            isStreaming = true;
            button1.Text = "Stop";
            button1.BackColor = Color.DarkRed;
            button1.ForeColor = Color.White;
            cancellationTokenSource = new CancellationTokenSource();
            try
            {
                // Display user message
                if (isClosing || webView21.CoreWebView2 == null)
                    return;
                await webView21.CoreWebView2.ExecuteScriptAsync(
                    $"addUserMessage({JsonConvert.SerializeObject(prompt)});"
                );

                // Add to conversation history
                messages.Add(new ChatMessage
                {
                    role = "user",
                    content = prompt
                });

                // Show thinking indicator
                if (isClosing || webView21.CoreWebView2 == null)
                    return;
                await webView21.CoreWebView2.ExecuteScriptAsync("showThinkingIndicator();");

                // Prepare API request
                var requestData = new
                {
                    model = "qwen2.5-coder:7b",
                    messages = messages,
                    stream = true
                };

                string json = JsonConvert.SerializeObject(requestData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PostAsync(
                    "http://localhost:11434/api/chat",
                    content,
                    cancellationTokenSource.Token
                );
                response.EnsureSuccessStatusCode();
                string fullResponse = "";
                string messageId = $"msg-{DateTime.Now.Ticks}";
                bool isFirstToken = true;

                // Remove thinking indicator
                if (isClosing || webView21.CoreWebView2 == null)
                    return;
                await webView21.CoreWebView2.ExecuteScriptAsync("removeThinkingIndicator();");

                // Stream the response
                using (var stream = await response.Content.ReadAsStreamAsync())
                using (var reader = new StreamReader(stream))
                {
                    while (!reader.EndOfStream)
                    {
                        if (cancellationTokenSource.Token.IsCancellationRequested)
                        {
                            break;
                        }
                        string line = await reader.ReadLineAsync();

                        if (string.IsNullOrWhiteSpace(line))
                            continue;

                        try
                        {
                            dynamic jsonResponse = JsonConvert.DeserializeObject(line);

                            if (jsonResponse == null)
                                continue;

                            if (jsonResponse.message == null)
                                continue;

                            if (jsonResponse.message.content == null)
                                continue;

                            string token = jsonResponse.message.content.ToString();

                            if (string.IsNullOrEmpty(token))
                                continue;

                            fullResponse += token;

                            string htmlContent = Markdown.ToHtml(fullResponse);

                            if (isFirstToken)
                            {
                                if (isClosing || webView21.CoreWebView2 == null)
                                    return;
                                await webView21.CoreWebView2.ExecuteScriptAsync(
                                    $"addAssistantMessage({JsonConvert.SerializeObject(htmlContent)}, {JsonConvert.SerializeObject(messageId)});"
                                );

                                isFirstToken = false;
                            }
                            else
                            {
                                if (isClosing || webView21.CoreWebView2 == null)
                                    return;
                                await webView21.CoreWebView2.ExecuteScriptAsync(
                                    $"updateAssistantMessage({JsonConvert.SerializeObject(htmlContent)}, {JsonConvert.SerializeObject(messageId)});"
                                );
                            }

                            await Task.Delay(2);
                        }
                        catch
                        {

                        }
                    }
                }

                // Save assistant response to history
                messages.Add(new ChatMessage
                {
                    role = "assistant",
                    content = fullResponse
                });
            }
            catch (HttpRequestException ex)
            {
                if (isClosing || webView21.CoreWebView2 == null)
                    return;
                await webView21.CoreWebView2.ExecuteScriptAsync("removeThinkingIndicator();");
                MessageBox.Show(
                    $"Cannot connect to Ollama. Make sure it's running at http://localhost:11434\n\nError: {ex.Message}",
                    "Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            catch (Exception ex)
            {
                if (isClosing)
                    return;

                try
                {
                    if (webView21.CoreWebView2 != null)
                    {
                        await webView21.CoreWebView2.ExecuteScriptAsync("removeThinkingIndicator();");
                    }
                }
                catch
                {

                }

                MessageBox.Show(
                    $"An error occurred: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                button1.Enabled = true;

                button1.Text = "Send";
                button1.BackColor = Color.White;
                button1.ForeColor = Color.Black;

                this.Text = "Local AI Qwen";

                isStreaming = false;

                cancellationTokenSource?.Dispose();
                cancellationTokenSource = null;

                if (!isClosing)
                {
                    textBox1.Focus();
                }
            }
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                button1.PerformClick();

                e.SuppressKeyPress = true;
            }
        }
        private bool listening = false;



    }
}