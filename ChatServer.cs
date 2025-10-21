using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

namespace ChatApp
{
    public class ChatServer
    {
        private TcpListener _listener;
        private List<ClientHandler> _clients;
        private bool _isRunning;
        private int _port;

        public event Action<string, string> MessageReceived;
        public event Action<string> ClientConnected;
        public event Action<string> ClientDisconnected;

        public ChatServer(int port = 8888)
        {
            _port = port;
            _clients = new List<ClientHandler>();
        }

        public async Task StartAsync()
        {
            try
            {
                _listener = new TcpListener(IPAddress.Any, _port);
                _listener.Start();
                _isRunning = true;

                Console.WriteLine($"Sunucu {_port} portunda başlatıldı...");

                while (_isRunning)
                {
                    var tcpClient = await _listener.AcceptTcpClientAsync();
                    var clientHandler = new ClientHandler(tcpClient);
                    
                    clientHandler.MessageReceived += OnMessageReceived;
                    clientHandler.ClientDisconnected += OnClientDisconnected;
                    
                    _clients.Add(clientHandler);
                    
                    var clientInfo = $"Kullanıcı {_clients.Count}";
                    ClientConnected?.Invoke(clientInfo);
                    
                    _ = Task.Run(() => clientHandler.HandleClientAsync());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Sunucu hatası: {ex.Message}");
            }
        }

        public void Stop()
        {
            _isRunning = false;
            _listener?.Stop();
            
            foreach (var client in _clients)
            {
                client.Disconnect();
            }
            _clients.Clear();
        }

        private void OnMessageReceived(string sender, string message)
        {
            // Mesajı tüm istemcilere gönder
            var broadcastMessage = $"{sender}: {message}";
            
            foreach (var client in _clients.ToList())
            {
                try
                {
                    client.SendMessage(broadcastMessage);
                }
                catch
                {
                    // Bağlantı kopmuşsa istemciyi listeden çıkar
                    _clients.Remove(client);
                }
            }
            
            MessageReceived?.Invoke(sender, message);
        }

        private void OnClientDisconnected(string clientInfo)
        {
            ClientDisconnected?.Invoke(clientInfo);
        }
    }

    public class ClientHandler
    {
        private TcpClient _tcpClient;
        private NetworkStream _stream;
        private string _clientName;
        private bool _isConnected;

        public event Action<string, string> MessageReceived;
        public event Action<string> ClientDisconnected;

        public ClientHandler(TcpClient tcpClient)
        {
            _tcpClient = tcpClient;
            _stream = tcpClient.GetStream();
            _isConnected = true;
            _clientName = $"Kullanıcı_{DateTime.Now:HHmmss}";
        }

        public async Task HandleClientAsync()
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
                    MessageReceived?.Invoke(_clientName, message);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"İstemci hatası: {ex.Message}");
            }
            finally
            {
                Disconnect();
            }
        }

        public void SendMessage(string message)
        {
            if (_isConnected && _stream.CanWrite)
            {
                var data = Encoding.UTF8.GetBytes(message);
                _stream.Write(data, 0, data.Length);
            }
        }

        public void Disconnect()
        {
            _isConnected = false;
            _stream?.Close();
            _tcpClient?.Close();
            ClientDisconnected?.Invoke(_clientName);
        }
    }
}
