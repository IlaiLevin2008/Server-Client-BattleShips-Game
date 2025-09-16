using Server.AppData;
using System;
using System.Collections;
using System.Net.Sockets;

namespace BattleShipServer2
{
    /// <summary>
    /// The ChatClient class represents info about each client connecting to the server.
    /// </summary>
    public class ClientHandler
    {
        // Store list of all clients connecting to the server
        // the list is static so all members of the game will be able to obtain list
        // of current connected client
        public static Hashtable AllClients = new Hashtable();

        // information about the client
        private TcpClient _client;
        private string _clientIP;
        public string _ClientNick;
        private DataHandler dh;
        //if the player is ready, public so can be accssesed in the gameHandler
        public bool isReady = false;
        // used for storing the recived data in byte form
        private byte[] data;
        Server gh;

        /// <summary>
        /// When the client gets connected to the server the server will create an instance of the HangClient and pass the TcpClient
        /// </summary>
        /// <param name="client"></param>
        public ClientHandler(TcpClient client)
        {
            dh = new DataHandler();
            _client = client;

            // get the ip address of the client to register him with our client list
            _clientIP = client.Client.RemoteEndPoint.ToString();

            // Add the new client to our clients collection
            AllClients.Add(_clientIP, this);

            // Read data from the client async in bytes
            data = new byte[_client.ReceiveBufferSize];

            // BeginRead will begin async read from the NetworkStream
            // This allows the server to remain responsive and continue accepting new connections from other clients
            // When reading complete control will be transfered to the ReviveMessage() function.
            _client.GetStream().BeginRead(data,
            0,
            System.Convert.ToInt32(_client.ReceiveBufferSize),
            ReceiveMessage,null);//begining to read the messages from the client
        }

        /// <summary>
        /// allow the server to send message to the client.
        /// </summary>
        /// <param name="message"></param>
        public void SendMessage(string message)
        {
            try
            {
                Console.WriteLine(message + " " + _ClientNick);
                System.Net.Sockets.NetworkStream ns;
                // we use lock to present multiple threads from using the networkstream object
                // this is likely to occur when the server is connected to multiple clients all of
                // them trying to access to the networkstream at the same time.
                lock (_client.GetStream())
                {
                    ns = _client.GetStream();
                }
                // Send data to the client
                byte[] bytesToSend = System.Text.Encoding.ASCII.GetBytes(message);//converting the text to bytes
                ns.Write(bytesToSend, 0, bytesToSend.Length);//using write to write to the stream the bytes offset and length
                ns.Flush();//flushes the data so new data can be inserted
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        //used when inGame and reciveing messages from client
        public event Action<string> ClientMessageReceived;

        /// <summary>
        /// a function that recives messages from all teh clients
        /// </summary>
        /// <param name="ar"></param>
        public void ReceiveMessage(IAsyncResult ar)
        {
            int bytesRead;
            try
            {
                lock (_client.GetStream())
                {
                    bytesRead = _client.GetStream().EndRead(ar);
                }
                if (bytesRead < 1)
                {
                    // Client disconnected
                    AllClients.Remove(_clientIP);
                    _ClientNick = "";
                    return;
                }
                else
                {
                    string messageReceived = System.Text.Encoding.ASCII.GetString(data, 0, bytesRead);
                    Console.WriteLine(messageReceived);
                    string[] rec = messageReceived.Split('#');

                    // Attach game handler before invoking the message
                    if (rec[0].StartsWith("RDY"))
                    {
                        gh = new Server(this);
                        this.ClientMessageReceived += gh.OnClientMessage;

                        ClientMessageReceived?.Invoke(messageReceived);
                    }
                    else
                    {
                        // Other messages go through as normal
                        ClientMessageReceived?.Invoke(messageReceived);
                    }
                    if (rec[0].StartsWith("LOS"))
                    {
                        dh.addLose(rec[1]);
                        Defcast("WIN",rec[1]);
                    }
                    if (rec[0].StartsWith("WIN"))
                    {
                        dh.addScore(rec[1]);
                        gh.ResetGame();
                    }

                    //Login/register handle
                    if (rec[0] == "1")
                    {
                        bool exists = dh.userExsists(rec[1], rec[2]);
                        if (exists)
                        {
                            _ClientNick = rec[1];
                            Unicast("11", _ClientNick);
                        }
                        else if (!exists)
                        {
                            _ClientNick = rec[1];
                            Unicast("10", _ClientNick);
                            AllClients.Remove(_clientIP);
                            _ClientNick = "";
                        }
                    }

                    if (rec[0] == "2")
                    {
                        Console.WriteLine(messageReceived);
                        bool exists = dh.userExsists(rec[1], rec[2]);
                        if (!exists)
                        {
                            Console.WriteLine($"Trying to register user: {rec[1]}, {rec[2]}, {rec[3]}, {rec[4]} , {rec[5]}, {rec[6]}");
                            Tuple<bool, string> temp = dh.AddUser(rec[1], rec[2], rec[3], rec[4], rec[5], rec[6]);
                            if (temp.Item1)
                            {//if the first meanign bool is true meaning sucsses send over confermation of register to the user and delete the client from allClients
                                _ClientNick = rec[1];
                                Unicast($"21#{temp.Item2}", _ClientNick);
                                _ClientNick = "";
                                AllClients.Remove(this);
                            }
                            else
                            {//if the first meaning bool is false meaning problem with login send failed with the problem to the user trying to register
                                //and delete the client from AllClients
                                _ClientNick = rec[1];
                                Unicast($"20#{temp.Item2}", _ClientNick);
                                _ClientNick = "";
                                AllClients.Remove(this);
                            }
                        }
                        if (exists)
                        {//if the user exists send to the user it already exists and delete the client from allClients
                            _ClientNick = rec[1];
                            Unicast($"20#username already exists", _ClientNick);
                            _ClientNick = "";
                            AllClients.Remove(this);
                        }
                    }
                }
                lock (_client.GetStream())
                {//continuing to read from the client after every read 
                    _client.GetStream().BeginRead(data, 0, System.Convert.ToInt32(_client.ReceiveBufferSize), ReceiveMessage, null);
                }
            }
            catch
            { }
        }

        /// <summary>
        /// send message to all the clients that are stored in the allclients hashtable
        /// </summary>
        /// <param name="message"></param>
        public void Broadcast(string message)
        {
            Console.WriteLine(message);
            foreach (DictionaryEntry c in AllClients)
            {
                ((ClientHandler)(c.Value)).SendMessage(message);
            }
        }

        /// <summary>
        /// sends a message to a specific client
        /// </summary>
        /// <param name="message"></param>
        /// <param name="sendTo"></param>
        public void Unicast(string message, string sendTo)
        {
            Console.WriteLine(message);
            foreach (DictionaryEntry c in AllClients)
            {//runs on all users in allclients
                if (((ClientHandler)(c.Value))._ClientNick == sendTo)
                {
                    Console.WriteLine($"Unicast: Found client '{sendTo}', sending message."); // Add this
                    ((ClientHandler)(c.Value)).SendMessage(message);
                    break;//since username is unique theres no need to find more
                }
            }
        }
        /// <summary>
        /// sends a message to everyone but a specific client
        /// </summary>
        /// <param name="message"></param>
        /// <param name="sendTo"></param>
        public void Defcast(string message, string sendTo)
        {
            Console.WriteLine(message);
            foreach (DictionaryEntry c in AllClients)
            {//runs on all users in allclients
                if (((ClientHandler)(c.Value))._ClientNick != sendTo)
                {
                    Console.WriteLine($"Unicast: Found client from '{sendTo}', sending message."); // Add this
                    ((ClientHandler)(c.Value)).SendMessage(message);
                }
            }
        }
    }
}