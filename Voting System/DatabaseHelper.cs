using System;
using System.Data.SQLite;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Voting_System
{
    public static class DatabaseHelper  // ✅ Changed from "public partial class DatabaseHelper : Form"
    {
        private static string dbFile = "voting.db";
        public static string ConnectionString = $"Data Source={dbFile};Version=3;";

        public static void InitializeDatabase()
        {
            // Create database if it doesn't exist
            if (!File.Exists(dbFile))
                SQLiteConnection.CreateFile(dbFile);

            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();

                // Candidates Table
                string createCandidatesTable = @"
                    CREATE TABLE IF NOT EXISTS Candidates (
                        CandidateID INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        Position TEXT NOT NULL,
                        Votes INTEGER DEFAULT 0
                    );
                ";

                // Votes Table
                string createVotesTable = @"
                    CREATE TABLE IF NOT EXISTS Votes (
                        VoteID INTEGER PRIMARY KEY AUTOINCREMENT,
                        VoterID INTEGER NOT NULL,
                        PresidentID INTEGER,
                        SecretaryID INTEGER,
                        VoteDate DATETIME DEFAULT CURRENT_TIMESTAMP,
                        FOREIGN KEY(VoterID) REFERENCES Voters(VoterID)
                    );
                ";

                // Voters Table (New)
                string createVotersTable = @"
                    CREATE TABLE IF NOT EXISTS Voters (
                        VoterID INTEGER PRIMARY KEY AUTOINCREMENT,
                        FullName TEXT NOT NULL,
                        Username TEXT UNIQUE NOT NULL,
                        Password TEXT NOT NULL,
                        Email TEXT,
                        PhoneNumber TEXT,
                        HasVoted INTEGER DEFAULT 0,
                        RegistrationDate DATETIME DEFAULT CURRENT_TIMESTAMP
                    );
                ";

                // Admins Table (New)
                string createAdminsTable = @"
                    CREATE TABLE IF NOT EXISTS Admins (
                        AdminID INTEGER PRIMARY KEY AUTOINCREMENT,
                        Username TEXT UNIQUE NOT NULL,
                        Password TEXT NOT NULL,
                        FullName TEXT NOT NULL
                    );
                ";

                using (var cmd = new SQLiteCommand(createCandidatesTable, conn))
                    cmd.ExecuteNonQuery();
                using (var cmd = new SQLiteCommand(createVotesTable, conn))
                    cmd.ExecuteNonQuery();
                using (var cmd = new SQLiteCommand(createVotersTable, conn))
                    cmd.ExecuteNonQuery();
                using (var cmd = new SQLiteCommand(createAdminsTable, conn))
                    cmd.ExecuteNonQuery();
            }
        }

        public static void SeedCandidates()
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                string check = "SELECT COUNT(*) FROM Candidates;";
                using (var cmd = new SQLiteCommand(check, conn))
                {
                    long count = (long)cmd.ExecuteScalar();
                    if (count == 0)
                    {
                        string insert =
                            "INSERT INTO Candidates (Name, Position) VALUES " +
                            "('Ricky Raah', 'President'), ('Mist Shubo', 'President'), " +
                            "('Annel Shitu', 'President'), ('Dali Botu', 'President')," +
                            "('Sasha Juja', 'Secretary'), ('Sim Kuno', 'Secretary'), " +
                            "('Lisp Handy', 'Secretary'), ('Kinsa Lapa', 'Secretary');";
                        new SQLiteCommand(insert, conn).ExecuteNonQuery();
                    }
                }
            }
        }

        public static void SeedDefaultAdmin()
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                string check = "SELECT COUNT(*) FROM Admins;";
                using (var cmd = new SQLiteCommand(check, conn))
                {
                    long count = (long)cmd.ExecuteScalar();
                    if (count == 0)
                    {
                        // Create default admin (username: admin, password: admin123)
                        string hashedPassword = HashPassword("admin123");
                        string insert = "INSERT INTO Admins (Username, Password, FullName) VALUES (@user, @pass, @name)";
                        using (var insertCmd = new SQLiteCommand(insert, conn))
                        {
                            insertCmd.Parameters.AddWithValue("@user", "admin");
                            insertCmd.Parameters.AddWithValue("@pass", hashedPassword);
                            insertCmd.Parameters.AddWithValue("@name", "System Administrator");
                            insertCmd.ExecuteNonQuery();
                        }
                    }
                }
            }
        }

        // Hash password using SHA256
        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }

        // Register new voter
        public static bool RegisterVoter(string fullName, string username, string password, string email, string phone)
        {
            try
            {
                using (var conn = new SQLiteConnection(ConnectionString))
                {
                    conn.Open();

                    // Check if username already exists
                    string checkQuery = "SELECT COUNT(*) FROM Voters WHERE Username = @username";
                    using (var cmd = new SQLiteCommand(checkQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        long count = (long)cmd.ExecuteScalar();
                        if (count > 0)
                            return false; // Username already exists
                    }

                    // Insert new voter
                    string hashedPassword = HashPassword(password);
                    string insertQuery = @"INSERT INTO Voters (FullName, Username, Password, Email, PhoneNumber) 
                                          VALUES (@fullName, @username, @password, @email, @phone)";
                    using (var cmd = new SQLiteCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@fullName", fullName);
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", hashedPassword);
                        cmd.Parameters.AddWithValue("@email", email);
                        cmd.Parameters.AddWithValue("@phone", phone);
                        cmd.ExecuteNonQuery();
                    }
                    return true;
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Database Error: " + ex.Message);
                return false;
            }
        }

        // Authenticate voter login
        public static int? AuthenticateVoter(string username, string password)
        {
            try
            {
                using (var conn = new SQLiteConnection(ConnectionString))
                {
                    conn.Open();
                    string hashedPassword = HashPassword(password);
                    string query = "SELECT VoterID FROM Voters WHERE Username = @username AND Password = @password";
                    using (var cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", hashedPassword);
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                            return Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Database Error: " + ex.Message);
            }
            return null;
        }

        // Authenticate admin login
        public static bool AuthenticateAdmin(string username, string password)
        {
            try
            {
                using (var conn = new SQLiteConnection(ConnectionString))
                {
                    conn.Open();
                    string hashedPassword = HashPassword(password);
                    string query = "SELECT COUNT(*) FROM Admins WHERE Username = @username AND Password = @password";
                    using (var cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", hashedPassword);
                        long count = (long)cmd.ExecuteScalar();
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Database Error: " + ex.Message);
            }
            return false;
        }

        // Check if voter has already voted
        public static bool HasVoterVoted(int voterID)
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                string query = "SELECT HasVoted FROM Voters WHERE VoterID = @id";
                using (var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", voterID);
                    object result = cmd.ExecuteScalar();
                    return result != null && Convert.ToInt32(result) == 1;
                }
            }
        }

        // Record vote
        public static void RecordVote(int voterID, int presidentID, int secretaryID)
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();

                // Insert vote record
                string insertVote = "INSERT INTO Votes (VoterID, PresidentID, SecretaryID) VALUES (@voter, @pres, @sec)";
                using (var cmd = new SQLiteCommand(insertVote, conn))
                {
                    cmd.Parameters.AddWithValue("@voter", voterID);
                    cmd.Parameters.AddWithValue("@pres", presidentID);
                    cmd.Parameters.AddWithValue("@sec", secretaryID);
                    cmd.ExecuteNonQuery();
                }

                // Mark voter as having voted
                string updateVoter = "UPDATE Voters SET HasVoted = 1 WHERE VoterID = @id";
                using (var cmd = new SQLiteCommand(updateVoter, conn))
                {
                    cmd.Parameters.AddWithValue("@id", voterID);
                    cmd.ExecuteNonQuery();
                }

                // Update candidate vote counts
                string updateCandidate = "UPDATE Candidates SET Votes = Votes + 1 WHERE CandidateID = @id";
                using (var cmd = new SQLiteCommand(updateCandidate, conn))
                {
                    cmd.Parameters.AddWithValue("@id", presidentID);
                    cmd.ExecuteNonQuery();
                }
                using (var cmd = new SQLiteCommand(updateCandidate, conn))
                {
                    cmd.Parameters.AddWithValue("@id", secretaryID);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}