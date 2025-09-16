using System;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Linq;

namespace Server.AppData
{
    internal class DataHandler
    {
        string connectString;
        SqlCommand SqlCommand;
        SqlConnection Connection;
        public DataHandler()
        {
            
            string dbFileName = "Users.mdf";//name of the database
            connectString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\Niv Levin\\source\\repos\\BattleShipServer2\\BattleShipServer2\\Database1.mdf\";Integrated Security=True";
            Connection = new SqlConnection(connectString);
            SqlCommand = new SqlCommand();

        }
        /// <summary>
        /// returns if user is in the database
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <returns>if user exsists</returns>
        public bool userExsists(string username, string password)
        {
            const string query = "SELECT Password FROM Users WHERE Username = @Username";
            try
            {
                using (SqlConnection connection = new SqlConnection(connectString))
                {
                    connection.Open(); // Open database connection
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@Username", username);
                        object result = cmd.ExecuteScalar();// Get the password if user exists
                        if (result != null)
                        {
                            string storedPassword = result.ToString();
                            return storedPassword == password; // Compare passwords
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"Database error: {ex.Message}");
            }
            return false;
        }
        /// <summary>
        /// adds a user to the database
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <param name="email"></param>
        /// <param name="addres"></param>
        public Tuple<bool, string> AddUser(string username, string password,string firstname, string lastname, string email, string city)
        {//using tuple to send if the register worked to the client and if not the reason why
            SqlCommand.Connection = Connection;
            //using MailAddress class to check for a real valid mail adrress
            MailAddress address = new MailAddress(email);
            bool isVaildMai = address.Address == email;
            Connection.Open();
            if (username.Length < 5 || username.Length > 16)
            {//checks for username
                Connection.Close();//closing the connection so it wont run without reason and use memeory
                return new Tuple<bool, string>(false, "invalid Username");
            }
            if (!(password.Length >= 8 && password.Length <= 16 &&
            password.Any(Char.IsNumber) &&
            password.Any(Char.IsLower) &&
            password.Any(Char.IsUpper) &&
            (password.Any(Char.IsPunctuation) || password.Any(Char.IsSymbol))))
            {//password checks
                Connection.Close();//closing the connection so it wont run without reason and use memeory
                return new Tuple<bool, string>(false, "invalid Password");
            }
            if (!isVaildMai)
            {//mail checks
                Connection.Close();//closing the connection so it wont run without reason and use memeory
                return new Tuple<bool, string>(false, "invalid Mail");
            }
            try
            {//if all checks passed trying to register here
                SqlCommand.CommandText = $"INSERT INTO Users (Username, Password, Wins, Loses, FirstName, LastName, Email, City) VALUES('{username}','{password}','{0}','{0}','{firstname}','{lastname}','{email}','{city}')";
                SqlCommand.ExecuteNonQuery();
                Connection.Close();//closing the connection so it wont run without reason and use memeory
                return new Tuple<bool, string>(true, "OK");//returning true for reg and ok
            }
            catch (Exception e)
            {
                return new Tuple<bool, string>(false, $"{e.ToString()}");//returning error type in case of error
            }
        }
        /// <summary>
        /// a function that gets the username of a player and adds +1 to their current Wins count
        /// </summary>
        /// <param name="username"></param>
        public void addScore(string username)
        {
            SqlCommand.Connection = Connection;
            SqlCommand.CommandText = $"UPDATE Users SET Wins = Wins + 1 WHERE username = '{username}'";
            Connection.Open();
            SqlCommand.ExecuteNonQuery();
            Connection.Close();
        }
        /// <summary>
        /// a function that gets the username of a player and adds +1 to their current Loses count
        /// </summary>
        /// <param name="username"></param>
        public void addLose(string username)
        {
            SqlCommand.Connection = Connection;
            SqlCommand.CommandText = $"UPDATE Users SET Loses = Loses + 1 WHERE username = '{username}'";
            Connection.Open();
            SqlCommand.ExecuteNonQuery();
            Connection.Close();
        }
    }
}