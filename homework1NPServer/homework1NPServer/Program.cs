// using System.Net;
// using System.Net.Sockets;
// using System.Text;

// internal class Program
// {
//     public static void Main(string[] args)
//     {

//         TcpListener server = new TcpListener(IPAddress.Any, 12345);
//         server.Start();
//         System.Console.WriteLine("Listening....");

//         TcpClient tcpClient = server.AcceptTcpClient();
//         NetworkStream stream = tcpClient.GetStream();

//         while (true)
//         {


//                 //Get message from client
//             byte[] requestBuffer = new byte[1024];
//             int bytesRead = stream.Read(requestBuffer, 0, requestBuffer.Length);

//             string message = Encoding.UTF8.GetString(requestBuffer,0, bytesRead);
//             System.Console.WriteLine(message);



//               //Send message to client
//             System.Console.WriteLine("Enter message: ");
//             string response = Console.ReadLine();
//             string responseServer = $"Server: {response}";

//             byte[] responseBuffer = Encoding.UTF8.GetBytes(responseServer);
//             stream.Write(responseBuffer, 0, responseBuffer.Length);

         

//             Console.WriteLine($"Exit? Enter y:");
//             string exit = Console.ReadLine();
//             if (exit == "y") break;

//         }

//     }
    
// }
