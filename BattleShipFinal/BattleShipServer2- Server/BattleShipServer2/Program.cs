using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BattleShipServer2
{
    class Program
    {
        const int portNo = 8697;//port number for listining to
        static void Main(string[] args)
        {
            //initilizes a tcp listener to listen to any ip address on a specific port within a network
            TcpListener listener = new TcpListener(IPAddress.Any, portNo);

            Console.WriteLine("Simple TCP Server");
            Console.WriteLine("Listening to any ip on port: {0}", portNo);
            Console.WriteLine("Server is ready.");

            // Start listen to incoming connection requests
            listener.Start();

            // infinite loop.
            while (true)
            {
                // AcceptTcpClient - waits unitl a tcpClient tries to connect and then activates
                // We create an instance of HangClient so the server will be able to handle
                TcpClient tcp = listener.AcceptTcpClient();
                if (tcp != null)
                {
                    //starting a new thread for every client so they can run together at once
                    Thread t = new Thread(() => StartClient(tcp));
                    t.Start();//starts the thread
                }
            }
        }
        public static void StartClient(TcpClient tcp)
        {
            ClientHandler user = new ClientHandler(tcp);
        }
    }
}
