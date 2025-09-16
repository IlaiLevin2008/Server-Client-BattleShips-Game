using System;
using System.Text;
using System.Windows.Forms;
using System.Net.Sockets;

namespace Battleship1
{
    public partial class Form2 : Form
    {
        public Form1 form1; // Reference to the main game form
        int portNo = 8697; // Server port
        private const string ipAddress = "127.0.0.1"; // Server IP
        public TcpClient client; // Client socket
        byte[] data; // Data buffer
        public event Action<string> ServerMessageReceived;

        public Form2()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Sends data to the server by converting it to bytes and writing to the network stream.
        /// </summary>
        public void SendMessage(string message)
        {
            Console.WriteLine(message);
            try
            {
                NetworkStream ns = client.GetStream();
                byte[] data = Encoding.ASCII.GetBytes(message);
                ns.Write(data, 0, data.Length);
                ns.Flush();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        /// <summary>
        /// Asynchronously receives data from the server.
        /// </summary>
        private void ReceiveMessage(IAsyncResult ar)
        {
            Console.WriteLine("Form2.ReceiveMessage called");
            try
            {
                int bytesRead;//the bytes we read from the server

                // read the data from the server and get how many bytes we recived
                bytesRead = client.GetStream().EndRead(ar);

                if (bytesRead < 1)//if no data is read
                {
                    return;
                }
                else
                {
                    //receiving the data and converting it to string format
                    string receivdData = System.Text.Encoding.ASCII.GetString(data, 0, bytesRead);
                    //if not null sends of to the OnServerMessage function in the Game window so we can recive messages there
                    ServerMessageReceived?.Invoke(receivdData);
                    if (receivdData.StartsWith("11"))
                    {//opens the game panel in case of succssesful login
                        this.Invoke((MethodInvoker)delegate//using delegate since runing on a seprate thread and trying to impact main thread
                        {
                            //this.Visible = false;
                            Form1 game = new Form1(this, textBox3.Text);
                            form1 = game;
                            //adding the messages received in the server so the function OnServerMesasge could recive messages from teh server too
                            this.ServerMessageReceived += form1.OnServerMessage;
                            form1.Show();
                        });
                    }

                    else if (receivdData.StartsWith("10"))
                    {//fail login
                        MessageBox.Show("Login failed make sure you have an account");
                    }
                    if (receivdData.StartsWith("21"))
                    {//successful reg
                        MessageBox.Show("successful register");
                    }
                    else if (receivdData.StartsWith("20"))
                    {//fail register and why fail
                        MessageBox.Show($"Unsuccessful register because of error {receivdData.Split('#')[1]}");
                    }
                }
                // continue reading from the server
                client.GetStream().BeginRead(data,
                                         0,
                                         System.Convert.ToInt32(client.ReceiveBufferSize),
                                         ReceiveMessage,
                                         null);
            }
            catch (Exception ex)
            {
                //fired when the user logs off
            }
        }

        /// <summary>
        /// Disconnects from the server.
        /// </summary>
        public void Disconnect()
        {
            try
            {
                client.GetStream().Close();
                client.Close();
            }
            catch (Exception) { }
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            if (!ConnectToServer())
                return;

            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Enter a valid username.");
                return;
            }

            SendMessage($"1#{textBox3.Text}#{searchPassword.Text}");
        }

        private void AddUser(object sender, EventArgs e)
        {
            if (!ConnectToServer())
                return;

            if (!Username.Text.Contains("#") &&
                Username.Text != "" &&
                Password.Text != "" &&
                Firstname.Text != "" &&
                Lastname.Text != "" &&
                email.Text != "" &&
                City.Text != "")
            {
                string message = $"2#{Username.Text}#{Password.Text}#{Firstname.Text}#{Lastname.Text}#{email.Text}#{City.Text}";
                Console.WriteLine("Message sent: " + message);
                SendMessage(message);
            }
            else
            {
                MessageBox.Show("Make sure all fields are filled.");
            }
        }

        private bool ConnectToServer()
        {
            try
            {
                if (client != null && client.Connected)
                    return true;

                client = new TcpClient(ipAddress, portNo);
                data = new byte[client.ReceiveBufferSize];
                client.GetStream().BeginRead(data, 0, data.Length, ReceiveMessage, null);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Connection error: " + ex.Message);
                return false;
            }
        }
    }
}