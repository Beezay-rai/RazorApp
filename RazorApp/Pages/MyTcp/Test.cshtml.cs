using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Frontend.Pages.MyTcp
{
    public class TestModel : PageModel
    {
        static TcpClient _client2 = new TcpClient();

        [BindProperty]
        public string Message { get; set; } = string.Empty;
        [BindProperty]
        public string Message2 { get; set; } = string.Empty;

        public void OnGet()
        {

        }


        public IActionResult OnPostSendMessageAsync()
        {
            TcpClient client = new TcpClient();
            ConnectClient(client);
            ReadOnNetwork(client, Message);

            return RedirectToPage();
        }


        public void OnPostSendToClient2()
        {
            if (_client2 == null)
            {
                _client2 = new TcpClient();
            }
            if (!_client2.Connected)
            {
                ConnectClient(_client2);
            }
            ReadOnNetwork(_client2, Message2);

        }





        public void ReadOnNetwork(TcpClient client, string message)
        {
            byte[] encbyte = Encoding.UTF8.GetBytes(message);

            NetworkStream stream = client.GetStream();
            //stream.ReadTimeout = dataReadTimeout;
            stream.Write(encbyte, 0, encbyte.Length);
            byte[] myReadBuffer = new byte[4096];

            int numberOfBytesRead = 0;
            MemoryStream messageStream = new MemoryStream();


            do
            {
                numberOfBytesRead = stream.Read(myReadBuffer, 0, myReadBuffer.Length);
                messageStream.Write(myReadBuffer, 0, numberOfBytesRead);
            }
            while (stream.DataAvailable);




            string returndata = Encoding.UTF8.GetString(messageStream.ToArray());
            client.Close();
            //client = null;

            Console.WriteLine(returndata);
        }


        public void ConnectClient(TcpClient client)
        {
            var result = client.BeginConnect(IPAddress.Loopback, 5001, null, null);
            var success = result.AsyncWaitHandle.WaitOne(TimeSpan.FromSeconds(30));
            if (!success)
            {
                throw new Exception();
            }
        }


        public IActionResult OnPostDisconnectClient2()
        {
            _client2?.Close();
            _client2 = null;
            return RedirectToPage();
        }
    }
}
