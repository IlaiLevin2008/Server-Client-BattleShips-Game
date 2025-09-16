using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Sockets;
using System.Windows.Forms;

namespace Battleship1
{
    public partial class Form1 : Form
    {
        private string ipAddress = "127.0.0.1";
        public Form2 f; // Reference to Form2 (the login form).
        Grid playerGrid;
        Grid attackGrid;
        int shipsToPlace = 5;
        int currentShipLength = 3;
        string PlayerName = "";
        bool placeTurn = true;
        List<Point> playerShipPositions = new List<Point>();
        List<Point> OpponentShipPositions = new List<Point>();
        private TcpClient _client; // connection to the server
        private bool flag = true; // prevents duplicate RDY messages sent after the first one
        bool isPlayer1Turn = true;
        private bool isHost;

        public Form1(Form2 form, string name)
        {
            InitializeComponent();
            this.PlayerName = name;
            this.f = form;
            _client = form.client;
        }

        /// <summary>
        /// Processes messages received from the server and handles different game events
        /// </summary>
        /// <param name="message"></param>
        public void OnServerMessage(string message)
        {
            Console.WriteLine(message);
            // Handles incoming messages from the server
            string[] rep = message.Split('#');//splits the message we recive
            switch (rep[0])
            {
                //for all use cases form delegate since we running the recive message async from main thread
                //on the Client we need to use delegate to run the functions on main thread
                case "NER"://case not all players are ready
                    MessageBox.Show("Not everyone is ready. Please wait.");
                    break;
                case "GS"://case game starts
                    this.Invoke((MethodInvoker)(() => InitializeGame()));
                    break;
                case "SHIP"://case the opponent ships are sent
                    MessageBox.Show("Opponent finished setting up their ships");
                    this.Invoke((MethodInvoker)(() => UpdateOpponentShips(rep[1])));
                    break;
                case "TURN"://case its tour turn
                    this.Invoke((MethodInvoker)(() => OnTurnChanged(rep[1])));
                    break;
                case "MOVE"://case update the board state
                    Point position=new Point();
                    position.X = Int32.Parse(rep[1]);
                    position.Y = Int32.Parse(rep[2]);
                    bool tr = (rep[3] == "True");
                    this.Invoke((MethodInvoker)(() => OnMoveReceived(position, tr, rep[4])));
                    break;
                case "WIN"://case win
                    MessageBox.Show($"{rep[1]} won!");
                    this.Invoke((MethodInvoker)(() => OnGameOver()));
                    break;
            }
        }
        /// <summary>
        /// Initializes the game layout and UI components 
        /// </summary>
        private void InitializeGame()
        {
            button2.Enabled = false;

            if (isHost)
            {
                this.Text = "Battleships - Player's Game (Host)";
            }
            else
            {
                this.Text = "Battleships - Player's Game (Client)";
            }

            this.Size = new Size(700, 400);

            if (playerGrid == null)
            {
                var shipContainer = new Panel { Location = new Point(10, 10), Size = new Size(330, 330) };
                this.Controls.Add(shipContainer);
                playerGrid = new Grid(10, shipContainer);
                playerGrid.ButtonClicked += OnShipGridButtonClicked;
            }
            else
            {
                playerGrid.ClearGrid(); // Clear any existing grid
            }

            if (attackGrid == null)
            {
                var attackContainer = new Panel { Location = new Point(360, 10), Size = new Size(330, 330) };
                this.Controls.Add(attackContainer);
                attackGrid = new Grid(10, attackContainer);
                attackGrid.ButtonClicked += OnAttackGridButtonClicked;
            }
            else
            {
                attackGrid.ClearGrid();
                attackGrid.IsEnabled(false);
            }
            ResetGameVariables();
            button2.Enabled = false;
        }
        /// <summary>
        /// Handles game over state, sending a win message to the server
        /// </summary>
        public void OnGameOver()
        {
            f.SendMessage($"WIN#{PlayerName}");
            ResetGameVariables();
            f.Disconnect();
        }
        /// <summary>
        /// Handles clicks on the attack grid to send attack moves to the opponent
        /// </summary>
        /// <param name="position">The grid coordinates of the attack</param>
        private void OnAttackGridButtonClicked(Point position)
        {
            if (!isPlayer1Turn)
            {
                    MessageBox.Show("It's not your turn to attack!");
                    return;
            }
            bool hit = CheckOpponentShips(position); // Ensure this is non-blocking!
            if (hit) attackGrid.MarkHit(position);
            else attackGrid.MarkMiss(position);

            // Disable attack grid immediately after attack
            attackGrid.IsEnabled(false);
            f.SendMessage($"MOVE#{position.X}#{position.Y}#{hit}#{PlayerName}");//sends move and the player Username
            // Update turn display before sending move
            OnTurnChanged("");
        }
        /// <summary>
        /// Updates opponent ship positions from a comma-separated string of coordinates
        /// </summary>
        /// <param name="list"> separated string of X,Y 
        public void UpdateOpponentShips(string list)
        {
            try
            {
                Console.WriteLine($"Updating opponent ships with: {list}");
                OpponentShipPositions.Clear(); // Clear existing positions

                string[] newlist = list.Split(',');
                Console.WriteLine($"Split into {newlist.Length} coordinate values");
                for (int i = 0; i < newlist.Length - 1; i += 2)
                {
                    try
                    {
                        int x = Int32.Parse(newlist[i]);
                        int y = Int32.Parse(newlist[i + 1]);
                        OpponentShipPositions.Add(new Point(x, y));
                        Console.WriteLine($"Added opponent ship at ({x},{y})");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error parsing coordinate pair at index {i}: {ex.Message}");
                    }
                }

                Console.WriteLine($"Total opponent ship positions stored: {OpponentShipPositions.Count}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in UpdateOpponentShips: {ex.Message}");
            }
        }
        /// <summary>
        /// Checks if an attack position hits any opponent ship
        /// </summary>
        /// <param name="position">The position to check</param>
        /// <returns>True if position hits an opponent ship, false otherwise</returns>
        public bool CheckOpponentShips(Point position)
        {
            // Check if the attack position matches any opponent ship position
            foreach (Point shipPos in OpponentShipPositions)
            {
                if (shipPos.X == position.X && shipPos.Y == position.Y)
                {
                    Console.WriteLine($"Hit found at ({position.X}, {position.Y})!");
                    return true;
                }
            }
            Console.WriteLine($"No hit at ({position.X}, {position.Y})");
            return false;
        }
        /// <summary>
        /// Processes a received move (either player's own or opponent's) and updates the appropriate grid
        /// </summary>
        private void OnMoveReceived(Point position, bool hit, string name)
        {
            Console.WriteLine($"Move received: {position.X},{position.Y} - Hit: {hit}");
            if (playerGrid.Lose())
            {
                f.SendMessage($"LOS#{PlayerName}");
                Console.WriteLine($"{PlayerName} Lose");
                MessageBox.Show("You Lose");
                return;
            }
            // Only update the player's grid if it's NOT the current player's move
            // The issue was that both players were seeing their own attacks on their own grid
            if (!isPlayer1Turn&& name != PlayerName)
            {
                // This is the opponent's move - show it on my placement grid
                if (hit)
                {
                    playerGrid.MarkHit(position);
                    Console.WriteLine("Opponent's hit on my grid");
                }
                else
                {
                    playerGrid.MarkMiss(position);
                    Console.WriteLine("Opponent's miss on my grid");
                }
            }
            else
            {
                Console.WriteLine("My own move - not updating my placement grid");
            }
            OnTurnChanged(PlayerName);
            Console.WriteLine("Turn switched to player - attack grid enabled.");
        }
        /// <summary>
        /// Updates the game state based on whose turn it is
        /// </summary>
        private void OnTurnChanged(string myTurn)
        {
            // Enables or disables attacking UI based on turn
            if (myTurn.StartsWith(PlayerName))
            {//if it is bool isTurn is true since it is your turn and enable the attack Grid and show message its your turn
                isPlayer1Turn = true;
                attackGrid.IsEnabled(true);
            }
            else
            {
                isPlayer1Turn = false;
                attackGrid.IsEnabled(false);
            }
        }
        /// <summary>
        /// Handles clicks on the player's ship grid for placing ships
        /// </summary>
        /// <param name="position">The grid coordinates where to place a ship piece</param>
        private void OnShipGridButtonClicked(Point position)
        {
            if ((!playerGrid.HasShipAt(position)) && shipsToPlace >= 3)
            {
                if (currentShipLength == 0) currentShipLength = 3;
                if ((playerGrid.CheckForShipsX(position) || playerGrid.CheckForShipsY(position)) || placeTurn == true)
                {
                    playerGrid.PlaceShip(position);
                    currentShipLength--;
                    placeTurn = false;
                    playerShipPositions.Add(position);
                    playerGrid.Disable(position);
                    if (currentShipLength == 0)
                    {
                        shipsToPlace--;
                        if (shipsToPlace == 2) currentShipLength = 4;
                        else currentShipLength = 3;
                        placeTurn = true;
                        playerGrid.DisableEnd(position, 3);
                        MessageBox.Show($"Ship placed! Ships remaining: {shipsToPlace}");
                    }
                    return;
                }
                else
                {
                    MessageBox.Show("Invalid position for ship alignment!");
                    return;
                }
            }
            if ((!playerGrid.HasShipAt(position)) && shipsToPlace == 2)
            {
                if ((playerGrid.CheckForShipsX(position) || playerGrid.CheckForShipsY(position)) || placeTurn == true)
                {
                    playerGrid.PlaceShip(position);
                    currentShipLength--;
                    placeTurn = false;
                    playerShipPositions.Add(position);
                    playerGrid.Disable(position);
                    if (currentShipLength == 0)
                    {
                        shipsToPlace--;
                        currentShipLength = 5;
                        placeTurn = true;
                        playerGrid.DisableEnd(position, 4);
                        MessageBox.Show($"Ship placed! Ships remaining: {shipsToPlace}");
                    }
                    return;
                }
                else
                {
                    MessageBox.Show("Invalid position for ship alignment!");
                    return;
                }
            }
            if ((!playerGrid.HasShipAt(position)) && shipsToPlace == 1)
            {
                if ((playerGrid.CheckForShipsX(position) || playerGrid.CheckForShipsY(position)) || placeTurn == true)
                {
                    playerGrid.PlaceShip(position);
                    currentShipLength--;
                    placeTurn = false;
                    playerShipPositions.Add(position);
                    playerGrid.Disable(position);
                    if (currentShipLength == 0)
                    {
                        shipsToPlace--;
                        attackGrid.IsEnabled(true);
                        playerGrid.IsEnabled(false);
                        
                        string shipCoords = "";
                        foreach (Point p in playerShipPositions)
                        {
                            shipCoords += p.X + "," + p.Y + ",";
                        }
                        if (shipCoords.Length > 0)
                            shipCoords = shipCoords.Substring(0, shipCoords.Length - 1);
                        // Send the ship message
                        f.SendMessage($"SHIP#{shipCoords}#{PlayerName}");
                        MessageBox.Show($"Ship placed! Ships remaining: {shipsToPlace}");
                        MessageBox.Show("The attack grid is now available!");
                    }
                    return;
                }
                else
                {
                    MessageBox.Show("Invalid position for ship alignment!");
                    return;
                }
            }
            MessageBox.Show("You already placed a ship here!");
        }
        /// <summary>
        /// Resets game variables to their initial state for a new game
        /// </summary>
        private void ResetGameVariables()
        {
            shipsToPlace = 5;
            currentShipLength = 3;
            placeTurn = true;
            button2.Enabled = true;
            playerShipPositions.Clear();
            OpponentShipPositions.Clear();
            playerGrid.IsEnabled(true);
            attackGrid.IsEnabled(false);
            isPlayer1Turn = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Player clicks "Ready Up" to start
            f.SendMessage("RDY");
            button2.Text = "Ready";
            button2.Enabled = false;
            if (flag)
            {
                f.SendMessage("RDY"); // Ensures at least one RDY is sent
                flag = false;
            }
        }
        /// <summary>
        /// Handles the click event for the Exit button
        /// </summary>
        private void exit_Click(object sender, EventArgs e)
        {
            f.SendMessage($"FOR#{PlayerName}");
            Application.Exit();
        }
    }
}