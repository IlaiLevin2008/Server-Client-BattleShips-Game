using BattleShipServer2;
using Server.AppData;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattleShipServer2
{
    class Server
    {
        private ClientHandler client;         // reference to the client who owns this handler
        private DataHandler dh;            // data handler for score management

        // Shared game state - static to be common across clients
        private static Hashtable AllClients => ClientHandler.AllClients; // central client list
        private static Queue<string> players = new Queue<string>(); // Player turn queue
        private static string currentTurn;                // The nickname of the player whose turn it is
        private static bool tryToStartRunning = false;    // Prevents concurrent TryToStart loops
        private static object syncLock = new object();    // Used to prevent multiple threads trying to run start game

        public Server(ClientHandler hangClient)
        {
            this.client = hangClient;
            dh = new DataHandler();
        }
        /// <summary>
        /// handles the messages received from the server in the GameHandler class
        /// </summary>
        /// <param name="message"></param>
        public void OnClientMessage(string message)
        {
            // Parses and handles incoming messages from the client
            string[] mesrec = message.Split('#');
            Console.WriteLine($"Server received message: {message} from {client._ClientNick}");
            if (mesrec[0] == "RDY")
            {
                // Client signals readiness
                client.isReady = true;
                Console.WriteLine($"Client {client._ClientNick} is ready");
                // Start game attempt if not already in progress
                if (!tryToStartRunning)
                {
                    tryToStartRunning = true;
                    _ = TryToStart(); // Start async wait loop to try and start the game
                }
            }
            else if (mesrec[0] == "MOVE")
            {
                // Handle move action - mesrec[1]=X, mesrec[2]=Y, mesrec[3]=hit (True/False)
                Console.WriteLine($"Processing MOVE from {client._ClientNick}: {message}");

                // Only process moves if it's the player's turn
                if (client._ClientNick == currentTurn)
                {
                    ProcessAttack(mesrec[1], mesrec[2], mesrec[3], client._ClientNick);
                    NextTurn(); // Move to next player's turn
                }
                else
                {
                    Console.WriteLine($"Ignored move from {client._ClientNick} - not their turn (current turn: {currentTurn})");
                }
            }
            else if (mesrec[0] == "SHIP")
            {
                // Format the message properly to broadcast ship positions to other players
                string shipPositionsStr = mesrec[1];
                string playerName = mesrec[2];

                Console.WriteLine($"Got SHIP message from {playerName} with positions: {shipPositionsStr}");

                // Send properly formatted message to other players
                client.Defcast($"SHIP#{shipPositionsStr}#Form", playerName);

                Console.WriteLine($"Broadcasting ship positions from {playerName} to other players");
            }
        }
        /// <summary>
        /// a function that tries to start the game.
        /// </summary>
        /// <returns></returns>
        private async Task TryToStart()
        {
            // Waits for all clients to be ready before starting a game
            while (true)
            {
                bool allReady = PlayersAllReady();//checks for all players ready

                if (allReady)
                {//if everyone is ready
                    lock (syncLock)//using lock to prevent multiple start attempts from different threads
                    {
                        // Reset ready state before starting
                        foreach (DictionaryEntry e in AllClients)
                            ((ClientHandler)(e.Value)).isReady = false;

                        StartGame();//starts the game
                        tryToStartRunning = false; // allow next game cycle
                    }
                    break;//stops the loop for TryToStart so it wont endlessly start the game
                }
                // Wait 1 second before checking again
                await Task.Delay(1000);
            }
        }

        private bool PlayersAllReady()
        {
            // Checks if all players in the session are marked ready
            foreach (DictionaryEntry d in AllClients)
            {
                if (!((ClientHandler)(d.Value)).isReady)
                    return false;
            }
            return true;
        }
        /// <summary>
        /// initialize the game in the server side
        /// </summary>
        private void StartGame()
        {
            //players.Clear();// clear all the players so new players can join in turn

            // Enqueue all players in turn order
            foreach (DictionaryEntry d in AllClients)
                players.Enqueue(((ClientHandler)(d.Value))._ClientNick);

            // Broadcast game start and word length
            client.Broadcast($"GS#Form");
            NextTurn();
        }
        /// <summary>
        /// a function that sends the next player's turn
        /// </summary>
        private void NextTurn()
        {
            // Moves to the next player's turn
            if (players.Count == 0)
            {
                Console.WriteLine("No players in queue!");
                return;
            }
            currentTurn = players.Dequeue(); // Get current player
            players.Enqueue(currentTurn);    // Rotate to end

            Console.WriteLine($"Next turn: {currentTurn}");
            client.Broadcast($"TURN#{currentTurn}#Form"); // Notify clients
        }
        /// <summary>
        /// a function that processes the attack of the player
        /// </summary>
        /// <param name="guess"></param>
        /// <param name="playerName"></param>
        private void ProcessAttack(string posX, string posY, string hit, string playerName)
        {
            Console.WriteLine($"Broadcasting MOVE: {posX},{posY},{hit} from {playerName}");
            // Make sure to include the Form suffix for Form2 to recognize it
            client.Broadcast($"MOVE#{posX}#{posY}#{hit}#{playerName}#Form");
        }
        /// <summary>
        /// a function to reset the game in the server works async as a task
        /// </summary>
        /// <returns></returns>
        public void ResetGame()
        {
            // Prepares server for a new round after a game ends
            foreach (DictionaryEntry d in AllClients)
                ((ClientHandler)(d.Value)).isReady = false;
            tryToStartRunning = false;
            // Notify all clients the game is resetting
            client.Broadcast("NER#");
            // Instead of awaiting TryToStart, just call it directly
            // This starts the async operation without waiting for it
            _ = TryToStart();
        }
    }
}
