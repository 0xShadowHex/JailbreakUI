using System;
using System.IO;
using System.Windows;
using System.Windows.Input;
using Microsoft.Web.WebView2.Core;

namespace JailbreakUI
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            InitializeWebView();
        }

        private async void InitializeWebView()
        {
            await WebView.EnsureCoreWebView2Async();
            
            // Set up message handling between WebView and WPF
            WebView.CoreWebView2.WebMessageReceived += CoreWebView2_WebMessageReceived;
            
            // Load the HTML content
            LoadHtmlContent();
        }

        private void LoadHtmlContent()
        {
            var htmlPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "index.html");
            
            if (File.Exists(htmlPath))
            {
                WebView.Source = new Uri($"file:///{htmlPath.Replace('\\', '/')}");
            }
            else
            {
                // Load embedded HTML if file doesn't exist
                var html = GetEmbeddedHtml();
                WebView.NavigateToString(html);
            }
        }

        private void CoreWebView2_WebMessageReceived(object sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            var message = e.TryGetWebMessageAsString();
            
            // Handle messages from the web content
            if (message.StartsWith("upload:"))
            {
                var fileName = message.Substring(7);
                HandleFileUpload(fileName);
            }
            else if (message == "minimize")
            {
                this.WindowState = WindowState.Minimized;
            }
            else if (message == "close")
            {
                this.Close();
            }
        }

        private void HandleFileUpload(string fileName)
        {
            var openFileDialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "IPA Files (*.ipa)|*.ipa|All Files (*.*)|*.*",
                Title = "Select IPA File"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                var sourceFile = openFileDialog.FileName;
                var ipasFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ".ipas");
                var destinationFile = Path.Combine(ipasFolder, Path.GetFileName(sourceFile));

                try
                {
                    File.Copy(sourceFile, destinationFile, true);
                    
                    // Notify the web content that upload was successful
                    WebView.CoreWebView2.PostWebMessageAsString($"upload_success:{Path.GetFileName(sourceFile)}");
                }
                catch (Exception ex)
                {
                    WebView.CoreWebView2.PostWebMessageAsString($"upload_error:{ex.Message}");
                }
            }
        }

        private string GetEmbeddedHtml()
        {
            return @"<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>Jailbreak UI</title>
    <style>
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }
        
        body {
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            background: linear-gradient(135deg, #1a1a1a 0%, #2d1b69 50%, #1a1a1a 100%);
            color: #ffffff;
            height: 100vh;
            overflow: hidden;
        }
        
        .container {
            display: flex;
            flex-direction: column;
            height: 100vh;
            padding: 20px;
        }
        
        .header {
            text-align: center;
            margin-bottom: 30px;
        }
        
        .header h1 {
            font-size: 2.5em;
            font-weight: bold;
            text-shadow: 0 0 20px #ff00ff;
            margin-bottom: 10px;
        }
        
        .header p {
            color: #cccccc;
            font-size: 1.1em;
        }
        
        .main-content {
            flex: 1;
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 30px;
            max-width: 1000px;
            margin: 0 auto;
            width: 100%;
        }
        
        .panel {
            background: rgba(45, 45, 48, 0.8);
            border-radius: 10px;
            padding: 25px;
            border: 1px solid #333333;
            backdrop-filter: blur(10px);
        }
        
        .panel h2 {
            color: #ff00ff;
            margin-bottom: 20px;
            font-size: 1.4em;
            text-shadow: 0 0 10px #ff00ff;
        }
        
        .btn {
            background: linear-gradient(45deg, #ff00ff, #00ffff);
            border: none;
            color: white;
            padding: 12px 24px;
            font-size: 16px;
            border-radius: 6px;
            cursor: pointer;
            margin: 8px 0;
            width: 100%;
            transition: all 0.3s ease;
            font-weight: 600;
        }
        
        .btn:hover {
            transform: translateY(-2px);
            box-shadow: 0 5px 15px rgba(255, 0, 255, 0.4);
        }
        
        .btn:active {
            transform: translateY(0);
        }
        
        .btn-secondary {
            background: linear-gradient(45deg, #333333, #555555);
        }
        
        .btn-secondary:hover {
            box-shadow: 0 5px 15px rgba(85, 85, 85, 0.4);
        }
        
        .file-drop {
            border: 2px dashed #ff00ff;
            border-radius: 8px;
            padding: 30px;
            text-align: center;
            margin: 15px 0;
            transition: all 0.3s ease;
            cursor: pointer;
        }
        
        .file-drop:hover {
            border-color: #00ffff;
            background: rgba(255, 0, 255, 0.1);
        }
        
        .status {
            background: rgba(0, 0, 0, 0.5);
            border-radius: 6px;
            padding: 15px;
            margin-top: 15px;
            font-family: 'Courier New', monospace;
            font-size: 14px;
            max-height: 150px;
            overflow-y: auto;
        }
        
        .status-success {
            border-left: 4px solid #00ff00;
        }
        
        .status-error {
            border-left: 4px solid #ff0000;
        }
        
        .status-info {
            border-left: 4px solid #00ffff;
        }
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>JAILBREAK UI</h1>
            <p>Modern iOS Jailbreak Tool Interface</p>
        </div>
        
        <div class='main-content'>
            <div class='panel'>
                <h2>📱 IPA Management</h2>
                <div class='file-drop' onclick='uploadIPA()'>
                    <p>📁 Click to Upload IPA File</p>
                    <small>Drag & drop or click to select</small>
                </div>
                <button class='btn' onclick='installIPA()'>🚀 Install IPA</button>
                <button class='btn btn-secondary' onclick='listIPAs()'>📋 List Installed IPAs</button>
            </div>
            
            <div class='panel'>
                <h2>⚡ Jailbreak Tools</h2>
                <button class='btn' onclick='runExploit()'>🔓 Run Exploit</button>
                <button class='btn btn-secondary' onclick='checkStatus()'>📊 Check Device Status</button>
                <button class='btn btn-secondary' onclick='openSettings()'>⚙️ Settings</button>
                <button class='btn btn-secondary' onclick='openLogs()'>📝 View Logs</button>
            </div>
        </div>
        
        <div class='status status-info' id='statusPanel'>
            <div>Ready. Select an action to begin.</div>
        </div>
    </div>
    
    <script>
        function addStatus(message, type = 'info') {
            const statusPanel = document.getElementById('statusPanel');
            const timestamp = new Date().toLocaleTimeString();
            const statusDiv = document.createElement('div');
            statusDiv.innerHTML = `[${timestamp}] ${message}`;
            statusPanel.appendChild(statusDiv);
            statusPanel.scrollTop = statusPanel.scrollHeight;
            
            // Update panel class
            statusPanel.className = `status status-${type}`;
        }
        
        function uploadIPA() {
            window.chrome.webview.postMessage('upload:ipa');
            addStatus('Opening file dialog...', 'info');
        }
        
        function installIPA() {
            addStatus('Installing IPA...', 'info');
            // Simulate installation process
            setTimeout(() => {
                addStatus('IPA installation completed successfully!', 'success');
            }, 2000);
        }
        
        function listIPAs() {
            addStatus('Listing installed IPAs...', 'info');
            // This would normally list actual IPAs
            setTimeout(() => {
                addStatus('Found 3 installed IPAs: App1.ipa, App2.ipa, App3.ipa', 'success');
            }, 1000);
        }
        
        function runExploit() {
            addStatus('Initializing exploit...', 'info');
            setTimeout(() => {
                addStatus('Exploit executed successfully! Device is now jailbroken.', 'success');
            }, 3000);
        }
        
        function checkStatus() {
            addStatus('Checking device status...', 'info');
            setTimeout(() => {
                addStatus('Device: iPhone 14 Pro, iOS 16.5, Jailbroken: Yes', 'success');
            }, 1500);
        }
        
        function openSettings() {
            addStatus('Opening settings panel...', 'info');
        }
        
        function openLogs() {
            addStatus('Opening log viewer...', 'info');
        }
        
        // Listen for messages from WPF
        window.chrome.webview.addEventListener('message', event => {
            const message = event.data;
            if (message.startsWith('upload_success:')) {
                const fileName = message.substring(15);
                addStatus(`Successfully uploaded: ${fileName}`, 'success');
            } else if (message.startsWith('upload_error:')) {
                const error = message.substring(13);
                addStatus(`Upload failed: ${error}`, 'error');
            }
        });
        
        // Add some initial status messages
        setTimeout(() => {
            addStatus('Jailbreak UI initialized successfully', 'success');
            addStatus('WebView2 integration active', 'info');
        }, 500);
    </script>
</body>
</html>";
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                this.DragMove();
            }
        }

        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void WebView_NavigationCompleted(object sender, CoreWebView2NavigationCompletedEventArgs e)
        {
            // Navigation completed
        }
    }
}

