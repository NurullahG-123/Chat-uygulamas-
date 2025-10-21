using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace ChatApp
{
    public partial class ServerWindow : Window
    {
        private ChatServer _chatServer;
        private ObservableCollection<string> _logs;
        private DispatcherTimer _scrollTimer;

        public ServerWindow()
        {
            InitializeComponent();
            _logs = new ObservableCollection<string>();
            LogContainer.ItemsSource = _logs;
            
            // Scroll timer'ı başlat
            _scrollTimer = new DispatcherTimer();
            _scrollTimer.Interval = TimeSpan.FromMilliseconds(100);
            _scrollTimer.Tick += ScrollTimer_Tick;
            
            AddLog("Sunucu hazır. Başlatmak için 'Sunucuyu Başlat' butonuna tıklayın.");
        }

        private async void StartStopButton_Click(object sender, RoutedEventArgs e)
        {
            if (_chatServer != null)
            {
                // Sunucuyu durdur
                _chatServer.Stop();
                _chatServer = null;
                
                StartStopButton.Content = "Sunucuyu Başlat";
                AddLog("Sunucu durduruldu.");
                return;
            }

            // Sunucuyu başlat
            var portText = PortTextBox.Text.Trim();
            if (!int.TryParse(portText, out int port))
            {
                MessageBox.Show("Geçerli bir port numarası girin!", "Hata", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            StartStopButton.IsEnabled = false;
            AddLog($"Sunucu başlatılıyor... Port: {port}");

            _chatServer = new ChatServer(port);
            _chatServer.MessageReceived += OnMessageReceived;
            _chatServer.ClientConnected += OnClientConnected;
            _chatServer.ClientDisconnected += OnClientDisconnected;

            try
            {
                await _chatServer.StartAsync();
            }
            catch (Exception ex)
            {
                AddLog($"Sunucu hatası: {ex.Message}");
                _chatServer = null;
                StartStopButton.Content = "Sunucuyu Başlat";
            }

            StartStopButton.IsEnabled = true;
        }

        private void OnMessageReceived(string sender, string message)
        {
            Dispatcher.Invoke(() =>
            {
                AddLog($"Mesaj [{sender}]: {message}");
            });
        }

        private void OnClientConnected(string clientInfo)
        {
            Dispatcher.Invoke(() =>
            {
                AddLog($"Yeni bağlantı: {clientInfo}");
            });
        }

        private void OnClientDisconnected(string clientInfo)
        {
            Dispatcher.Invoke(() =>
            {
                AddLog($"Bağlantı kesildi: {clientInfo}");
            });
        }

        private void AddLog(string message)
        {
            var timestamp = DateTime.Now.ToString("HH:mm:ss");
            var logMessage = $"[{timestamp}] {message}";
            
            _logs.Add(logMessage);
            
            // Otomatik scroll için timer'ı başlat
            _scrollTimer.Start();
        }

        private void ScrollTimer_Tick(object sender, EventArgs e)
        {
            LogScrollViewer.ScrollToEnd();
            _scrollTimer.Stop();
        }

        protected override void OnClosed(EventArgs e)
        {
            _chatServer?.Stop();
            _scrollTimer?.Stop();
            base.OnClosed(e);
        }
    }
}
