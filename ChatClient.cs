using System;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace ChatApp
{
    public class ChatClient
    {
        private TcpClient _tcpClient;
        private NetworkStream _stream;
        private string _username;
        private bool _isConnected;

        public event Action<string> MessageReceived;
        public event Action<string> ConnectionStatusChanged;
        public event Action<string> ErrorOccurred;

        public bool IsConnected => _isConnected;

        public async Task<bool> ConnectAsync(string serverIP, int port, string username)
        {
            try
            {
                _username = username;
                _tcpClient = new TcpClient();
                await _tcpClient.ConnectAsync(serverIP, port);
                _stream = _tcpClient.GetStream();
                _isConnected = true;

                ConnectionStatusChanged?.Invoke("Bağlandı");
                
                // Mesaj dinleme görevini başlat
                _ = Task.Run(ReceiveMessagesAsync);
                
                return true;
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke($"Bağlantı hatası: {ex.Message}");
                return false;
            }
        }

        public async Task SendMessageAsync(string message)
        {
            if (!_isConnected || _stream == null)
            {
                ErrorOccurred?.Invoke("Sunucuya bağlı değilsiniz");
                return;
            }

            try
            {
                var fullMessage = $"{_username}: {message}";
                var data = Encoding.UTF8.GetBytes(fullMessage);
                await _stream.WriteAsync(data, 0, data.Length);
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke($"Mesaj gönderme hatası: {ex.Message}");
            }
        }

        private async Task ReceiveMessagesAsync()
        {
            try
            {
                var buffer = new byte[1024];
                
                while (_isConnected)
                {
                    var bytesRead = await _stream.ReadAsync(buffer, 0, buffer.Length);
                    
                    if (bytesRead == 0)
                    {
                        break;
                    }
                    
                    var message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    MessageReceived?.Invoke(message);
                }
            }
            catch (Exception ex)
            {
                if (_isConnected)
                {
                    ErrorOccurred?.Invoke($"Mesaj alma hatası: {ex.Message}");
                }
            }
            finally
            {
                Disconnect();
            }
        }

        public void Disconnect()
        {
            if (_isConnected)
            {
                _isConnected = false;
                _stream?.Close();
                _tcpClient?.Close();
                ConnectionStatusChanged?.Invoke("Bağlantı kesildi");
            }
        }
    }
}
