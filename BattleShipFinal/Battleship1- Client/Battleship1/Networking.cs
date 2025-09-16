using Battleship1;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;

public class Networking
{
    private TcpClient client;
    private TcpListener server;
    private NetworkStream stream;
    private bool isHost;
    private Form1 form;
    private List<Point> opponentShipPositions = new List<Point>();
    private string receiveBuffer = "";
    public event Action OpponentShipsReceived;
    public event Action<bool> GameOverReceived;
    public event Action<Point> AttackReceived;
    public event Action<Point, bool> MoveReceived;
    public event Action<bool> TurnChanged;
    public event Action<string> StatusMessageReceived;

    public Networking(Form1 f)
    {
        form = f;
    }
    public void StartServer()
    {
        try
        {
            server = new TcpListener(IPAddress.Any, 5000);
            server.Start();
            server.BeginAcceptTcpClient(AcceptClient, null);
            Console.WriteLine("Server started, waiting for client...");
            isHost = true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error starting server: {ex.Message}");
        }
    }

    public void ConnectToServer(string ipAddress)
    {
        try
        {
            client = new TcpClient();
            client.BeginConnect(IPAddress.Parse(ipAddress), 5000, ConnectedToServer, null);
            isHost = false;
            Console.WriteLine("Connecting to server...");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error connecting to server: {ex.Message}");
        }
    }

    private void AcceptClient(IAsyncResult ar)
    {
        try
        {
            client = server.EndAcceptTcpClient(ar);
            stream = client.GetStream();
            BeginReceive();
            Console.WriteLine("Client connected.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error accepting client: {ex.Message}");
        }
    }

    private void ConnectedToServer(IAsyncResult ar)
    {
        client.EndConnect(ar);
        stream = client.GetStream();
        BeginReceive();
        Console.WriteLine("Connected to server.");

        if (Application.OpenForms["Form1"] is Form1 form)
            form.Invoke(new Action(form.InitializeClientGame));
    }
    public bool IsConnected => client?.Connected ?? false;
    public bool IsShipAtOpponentPlacement(Point position)
    {
        return opponentShipPositions.Contains(position);
    }

    public void UpdateOpponentShipPositions(List<Point> positions)
    {
        opponentShipPositions = positions;
    }


    public void SendShips(List<Point> shipPositions)
    {
        string message = "ships";
        foreach (var pos in shipPositions)
        {
            message += $",{pos.X},{pos.Y}";
        }
        SendMessage(message);
    }

    public void SendTurn(bool isMyTurn)
    {
        string message = $"turn,{isMyTurn}";
        SendMessage(message);
    }

    public void SendMove(Point position, bool hit)
    {
        string message = $"move,{position.X},{position.Y}," + hit;
        SendMessage(message);
    }

    public void SendMessage(string message)
    {
        if (stream == null || !stream.CanWrite)
        {
            Console.WriteLine("Error: Stream is not writable or null.");
            return;
        }

        try
        {
            byte[] data = Encoding.ASCII.GetBytes(message + "\n");
            stream.Write(data, 0, data.Length);
            Console.WriteLine($"Sent: {message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error sending message: {ex.Message}");
        }
    }

    private void BeginReceive()
    {
        if (stream == null) return;
        byte[] buffer = new byte[256];
        stream.BeginRead(buffer, 0, buffer.Length, ReceiveCallback, buffer);
    }

    private void ReceiveCallback(IAsyncResult ar)
    {
        try
        {
            byte[] buffer = (byte[])ar.AsyncState;
            if (!(stream != null && stream.CanRead && client != null && client.Connected))
            {
                MessageBox.Show("Your Opponent has forfeited");
                return;
            }
            int bytesRead = stream.EndRead(ar);

            if (bytesRead > 0)
            {
                receiveBuffer += Encoding.ASCII.GetString(buffer, 0, bytesRead);
                string[] messages = receiveBuffer.Split('\n');
                receiveBuffer = messages.Last();

                for (int i = 0; i < messages.Length - 1; i++)
                {
                    string message = messages[i].Trim();
                    string[] parts = message.Split(',');

                    if (parts[0] == "attack")
                    {
                        if (parts.Length == 3 &&
                            int.TryParse(parts[1], out int atkX) &&
                            int.TryParse(parts[2], out int atkY))
                        {
                            AttackReceived?.Invoke(new Point(atkX, atkY));
                        }
                    }
                    else if (parts[0] == "ships")
                    {
                        if (parts.Length % 2 == 1 && parts.Length > 1)
                        {
                            List<Point> opponentShips = new List<Point>();
                            for (int j = 1; j < parts.Length; j += 2)
                            {
                                if (int.TryParse(parts[j], out int x) && int.TryParse(parts[j + 1], out int y))
                                {
                                    opponentShips.Add(new Point(x, y));
                                }
                                else
                                {
                                    StatusMessageReceived?.Invoke($"Error parsing ship coordinates: {message}");
                                    break;
                                }
                            }
                            UpdateOpponentShipPositions(opponentShips);
                            OpponentShipsReceived?.Invoke(); // Notify Form1 that opponent ships are received
                        }
                        else
                        {
                            StatusMessageReceived?.Invoke($"Invalid ships message format: {message}");
                        }
                    }
                    else if (parts[0] == "move")
                    {
                        if (parts.Length == 4 &&
                            int.TryParse(parts[1], out int moveX) &&
                            int.TryParse(parts[2], out int moveY))
                        {
                            bool hit = (parts[3] == "True");
                            MoveReceived?.Invoke(new Point(moveX, moveY), hit);
                        }
                    }
                    else if (parts[0] == "turn")
                    {
                        if (parts.Length == 2 && bool.TryParse(parts[1], out bool isMyTurn))
                        {
                            TurnChanged?.Invoke(isMyTurn);
                        }
                    }
                    else if (parts[0] == "gameover")
                    {
                        if (parts.Length == 2 && bool.TryParse(parts[1], out bool won))
                        {
                            GameOverReceived?.Invoke(won);
                        }
                        else
                        {
                            StatusMessageReceived?.Invoke($"Invalid gameover message: {message}");
                        }
                    }
                    else if (parts[0] == "forfeit")
                    {
                        GameOverReceived?.Invoke(true);
                    }
                    else
                    {
                        StatusMessageReceived?.Invoke($"Unknown message received: {message}");
                    }
                }
            }

            BeginReceive();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error receiving data: {ex.Message}");
        }
    }

    public void SendGameOver(bool won)
    {
        string message = $"gameover,{won}";
        SendMessage(message);
    }

    public void Close()
    {
        stream?.Close();
        stream = null;
        client?.Close();
        client = null;
        server?.Stop();
        server = null;
    }
}