using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Sockets;
using System.Text;

namespace Frontend.Pages.MyTcp
{
    public class IndexModel : PageModel
    {
        private static TcpClient _client;
        private static NetworkStream _stream;
        private static bool IsConnected = false;

        [TempData]
        public string StatusMessage { get; set; } = "";

        [BindProperty]
        public string Message { get; set; } = "";

        public void OnGet() { }

        public async Task<IActionResult> OnPostConnect()
        {
            try
            {
                if (_client == null || !_client.Connected)
                {
                    _client = new TcpClient();
                    await _client.ConnectAsync("127.0.0.1", 5000);
                    _stream = _client.GetStream();
                    IsConnected = true;
                    _ = Task.Run(ReceiveMessageFromServer);
                    StatusMessage = "Connected.";
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Connection failed: {ex.Message}";
            }

            return RedirectToPage();
        }

        public IActionResult OnPostDisconnect()
        {
            IsConnected = false;
            _stream?.Close();
            _client?.Close();
            _client = null;
            _stream = null;
            StatusMessage = "TCP connection Closed";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostSendMessage()
        {
            if (IsConnected && _stream != null)
            {
                var data = Encoding.UTF8.GetBytes(Message);
                await _stream.WriteAsync(data, 0, data.Length);
                StatusMessage = $"Sent: {Message}";
            }
            else
            {
                StatusMessage = "Not connected.";
            }

            return RedirectToPage();
        }

        private async Task ReceiveMessageFromServer()
        {
            var buffer = new byte[1024];
            while (IsConnected && _stream != null)
            {
                try
                {
                    int read = await _stream.ReadAsync(buffer, 0, buffer.Length);
                    if (read > 0)
                    {
                        var received = Encoding.UTF8.GetString(buffer, 0, read);
                        Console.WriteLine($"Received: {received}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error receiving: {ex.Message}");
                    IsConnected = false;
                }
            }
        }
    }

}
