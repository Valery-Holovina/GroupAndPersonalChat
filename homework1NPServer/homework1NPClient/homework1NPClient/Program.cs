// using System.Net.Sockets;
// using System.Text;

// internal class Program
// {
//     public static void Main(string[] args)
//     {
//         TcpClient tcpClient = new TcpClient("127.0.0.1", 12345);
//         NetworkStream stream = tcpClient.GetStream();



//          Console.WriteLine($"Enter name:");
//         string name = Console.ReadLine();

//         while (true)
//         {

           

//             Console.WriteLine($"Enter message:");
//             string message = Console.ReadLine();

//             string nameMessage = $"{name}: {message}";

//             byte[] buffer_message = Encoding.UTF8.GetBytes(nameMessage);
//             stream.Write(buffer_message, 0, buffer_message.Length);
//             Console.WriteLine($"{nameMessage}");

//             byte[] buffer_from_server = new byte[1024];

//             int bytesRead = stream.Read(buffer_from_server, 0, buffer_from_server.Length);

//             if (bytesRead == 0) break; 

           
//             string message_from_server = Encoding.UTF8.GetString(buffer_from_server, 0, bytesRead);
//             Console.WriteLine($"{message_from_server}");

//             Console.WriteLine($"Exit? Enter y:");
//             string exit = Console.ReadLine();
//             if (exit == "y") break;
//         }




//     }
// }