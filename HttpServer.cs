using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace SocketServer
{
    public class HttpServer
    {
        private readonly TcpListener _listener;
        private readonly Func<HttpRequest, HttpResponse> _handler;

        public HttpServer(int port, Func<HttpRequest, HttpResponse> handler)
        {
            _listener = new TcpListener(IPAddress.Any, port);
            _handler = handler;
        }

        public async Task StartAsync()
        {
            _listener.Start();
            Console.WriteLine($"Server started on port {((IPEndPoint)_listener.LocalEndpoint).Port}...");

            while (true)
            {
                var client = await _listener.AcceptTcpClientAsync();
                _ = HandleClientAsync(client);
            }
        }

        private async Task HandleClientAsync(TcpClient client)
        {
            try
            {
                using var stream = client.GetStream();
                byte[] buffer = new byte[8192];
                int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                if (bytesRead == 0) return;

                string rawRequest = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                var request = HttpRequest.Parse(rawRequest);

                if (request != null)
                {
                    var response = _handler(request);
                    byte[] responseBytes = response.GetBytes();
                    await stream.WriteAsync(responseBytes, 0, responseBytes.Length);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error handling client: {ex.Message}");
            }
            finally
            {
                client.Close();
            }
        }
    }
}
