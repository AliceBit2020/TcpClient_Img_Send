using System.Net;
using System.Net.Http.Json;
using System.Net.Sockets;
using System.Text;
using Newtonsoft.Json;



namespace ClientQuote
{
    public struct Message
    {
        public string mes; // текст сообщения
        public string host; // имя хоста
        public string user; // имя пользователя
    }
    public class Program
    {
       
        static void Main(string[] args)
        {
            TcpClient tcpClient = new TcpClient(IPAddress.Loopback.ToString(),49200);



            NetworkStream netstream = tcpClient.GetStream();

            FileStream fs = new FileStream("OSI.jpg", FileMode.Open,FileAccess.ReadWrite);

           fs.CopyTo(netstream);
    
            netstream.Close();
            tcpClient.Close();
           
            fs.Close();

        }
    }
}




//MemoryStream ms= new MemoryStream();
//fs.CopyTo(ms);

//long size = fs.Length;
//byte[] bytes = new byte[size];
//bytes=ms.ToArray();

//netstream.Write(bytes, 0, bytes.Length); 
//ms.Close();