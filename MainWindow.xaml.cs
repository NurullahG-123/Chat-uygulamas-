using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using System.Threading.Tasks;
using System.Windows.Shapes;

namespace ChatApp
{
    public partial class MainWindow : Window
    {
        private ChatClient _chatClient;
        private ObservableCollection<string> _messages;
        private DispatcherTimer _scrollTimer;

        public MainWindow()
        {
            InitializeComponent();
            _messages = new ObservableCollection<string>();
            ChatMessagesContainer.ItemsSource = _messages;
            
            // Scroll timer'ı başlat
            _scrollTimer = new DispatcherTimer();
            _scrollTimer.Interval = TimeSpan.FromMilliseconds(100);
            _scrollTimer.Tick += ScrollTimer_Tick;
            
            // Başlangıç mesajı
            AddMessage("Sistem", "Chat uygulamasına hoş geldiniz! Bağlanmak için ayarları doldurun.");
        }

        private async void ConnectButton_Click(object sender, RoutedEventArgs e)
        {
            if (_chatClient?.IsConnected == true)
            {
                // Bağlantıyı kes
                _chatClient.Disconnect();
                UpdateConnectionStatus("Bağlantı kesildi", false);
                ConnectButton.Content = "Bağlan";
                SendButton.IsEnabled = false;
                return;
            }

            // Bağlantı kur
            var serverIP = ServerIPTextBox.Text.Trim();
            var portText = PortTextBox.Text.Trim();
            var username = UsernameTextBox.Text.Trim();

            if (string.IsNullOrEmpty(serverIP) || string.IsNullOrEmpty(portText) || string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!", "Hata", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(portText, out int port))
            {
                MessageBox.Show("Geçerli bir port numarası girin!", "Hata", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            ConnectButton.IsEnabled = false;
            UpdateConnectionStatus("Bağlanıyor...", false);

            _chatClient = new ChatClient();
            _chatClient.MessageReceived += OnMessageReceived;
            _chatClient.ConnectionStatusChanged += OnConnectionStatusChanged;
            _chatClient.ErrorOccurred += OnErrorOccurred;

            var connected = await _chatClient.ConnectAsync(serverIP, port, username);
            
            if (connected)
            {
                UpdateConnectionStatus("Bağlandı", true);
                ConnectButton.Content = "Bağlantıyı Kes";
                SendButton.IsEnabled = true;
                AddMessage("Sistem", $"Sunucuya bağlandınız: {serverIP}:{port}");
            }
            else
            {
                UpdateConnectionStatus("Bağlantı başarısız", false);
            }

            ConnectButton.IsEnabled = true;
        }

        private async void SendButton_Click(object sender, RoutedEventArgs e)
        {
            await SendMessage();
        }

        private async void MessageTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && !Keyboard.Modifiers.HasFlag(ModifierKeys.Shift))
            {
                e.Handled = true;
                await SendMessage();
            }
        }

        private async Task SendMessage()
        {
            var message = MessageTextBox.Text.Trim();
            if (string.IsNullOrEmpty(message) || _chatClient?.IsConnected != true)
                return;

            await _chatClient.SendMessageAsync(message);
            MessageTextBox.Clear();
        }

        private void OnMessageReceived(string message)
        {
            Dispatcher.Invoke(() =>
            {
                AddMessage("", message);
            });
        }

        private void OnConnectionStatusChanged(string status)
        {
            Dispatcher.Invoke(() =>
            {
                UpdateConnectionStatus(status, _chatClient?.IsConnected == true);
            });
        }

        private void OnErrorOccurred(string error)
        {
            Dispatcher.Invoke(() =>
            {
                MessageBox.Show(error, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                UpdateConnectionStatus("Bağlantı hatası", false);
            });
        }

        private void AddMessage(string sender, string message)
        {
            var timestamp = DateTime.Now.ToString("HH:mm");
            var fullMessage = string.IsNullOrEmpty(sender) 
                ? $"[{timestamp}] {message}"
                : $"[{timestamp}] {sender}: {message}";
            
            _messages.Add(fullMessage);
            
            // Otomatik scroll için timer'ı başlat
            _scrollTimer.Start();
        }

        private void UpdateConnectionStatus(string status, bool isConnected)
        {
            StatusText.Text = status;
            
            // Bağlantı durumu göstergesi
            var statusIndicator = (Ellipse)this.FindName("StatusIndicator");
            if (statusIndicator != null)
            {
                statusIndicator.Fill = isConnected ? 
                    System.Windows.Media.Brushes.Green : 
                    System.Windows.Media.Brushes.Red;
            }
        }

        private void ScrollTimer_Tick(object sender, EventArgs e)
        {
            ChatScrollViewer.ScrollToEnd();
            _scrollTimer.Stop();
        }

        protected override void OnClosed(EventArgs e)
        {
            _chatClient?.Disconnect();
            _scrollTimer?.Stop();
            base.OnClosed(e);
        }
    }
}
// 