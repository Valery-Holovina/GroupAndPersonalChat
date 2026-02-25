using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace tcp_chat_server_app
{
    public class ChatServer
    {
        private readonly Dictionary<TcpClient, string> clients = new();
        private readonly object locker = new();
        private TcpListener listener;
        private readonly int Port;

        public ChatServer(int port)
        {
            Port = port;
        }

        public void Listen()
        {
            listener = new TcpListener(IPAddress.Parse("127.0.0.1"), Port);
            listener.Start();
            Console.WriteLine($"Server started on port {Port}");

            while (true)
            {
                TcpClient client = listener.AcceptTcpClient();
                new Thread(() => RegisterClient(client)).Start();
            }
        }

        private void RegisterClient(TcpClient client)
        {
            try
            {
                NetworkStream stream = client.GetStream();
                byte[] buffer = new byte[1024];

                // Receive username
                int bytesRead = stream.Read(buffer, 0, buffer.Length);
                string username = Encoding.UTF8.GetString(buffer, 0, bytesRead).Trim();

                lock (locker)
                {
                    clients.Add(client, username);
                }

                Console.WriteLine($"{username} joined the chat");
                BroadcastSystemMessage($"{username} joined the chat");

                HandleClient(client);
            }
            catch
            {
                client.Close();
            }
        }

        private void HandleClient(TcpClient client)
        {
            try
            {
                NetworkStream stream = client.GetStream();
                byte[] buffer = new byte[1024];
                int bytesRead;

                while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                    string fullMessage;
                    lock (locker)
                    {
                        fullMessage = $"{clients[client]}: {message}";
                    }

                    Console.WriteLine(fullMessage);
                    BroadcastMessage(fullMessage, client);
                }
            }
            catch { }
            finally
            {
                string username;

                lock (locker)
                {
                    if (!clients.ContainsKey(client));
                    username = clients[client];
                    clients.Remove(client);
                }

                Console.WriteLine($"{username} left the chat");
                BroadcastSystemMessage($"{username} left the chat");
                client.Close();
            }
        }

        private void BroadcastMessage(string message, TcpClient sender)
        {
            byte[] data = Encoding.UTF8.GetBytes(message);

            lock (locker)
            {
                foreach (var c in clients.Keys)
                {
                    if (c != sender)
                    {
                        try
                        {
                            c.GetStream().Write(data, 0, data.Length);
                        }
                        catch { }
                    }
                }
            }
        }

        private void BroadcastSystemMessage(string message)
        {
            byte[] data = Encoding.UTF8.GetBytes("[SYSTEM] " + message);

            lock (locker)
            {
                foreach (var c in clients.Keys)
                {
                    try
                    {
                        c.GetStream().Write(data, 0, data.Length);
                    }
                    catch { }
                }
            }
        }
    }

    class Program
    {
        static void Main()
        {
            ChatServer server = new ChatServer(5000);
            server.Listen();
        }
    }
}