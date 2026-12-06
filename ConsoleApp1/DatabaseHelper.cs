using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;

namespace ConsoleApp1
{
    internal class DatabaseHelper
    {
        private static string connectionString = "Data Source=notes.db;Version=3;";
        public static void InitializeDatabase()
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string createUsersTable = @"CREATE TABLE IF NOT EXISTS Users (Id INTEGER PRIMARY KEY AUTOINCREMENT,
                PinCode TEXT NOT NULL UNIQUE);";
                string createNotesTable = @"CREATE TABLE IF NOT EXISTS Notes (Id INTEGER PRIMARY KEY AUTOINCREMENT,
                UserId INTEGER NOT NULL, Title TEXT NOT NULL, Content TEXT, IsFavorite INTEGER DEFAULT 0,
                CreatedAt TEXT, UpdatedAt TEXT);";
                using (var command = new SQLiteCommand(createUsersTable, connection))
                {
                    command.ExecuteNonQuery();
                }
                using (var command = new SQLiteCommand(createNotesTable, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }
        public static bool RegisterUsers(string pinCode) {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string checkQuery = "SELECT COUNT(*) FROM Users WHERE PinCode = @pin";
                using (var checkCmd = new SQLiteCommand(checkQuery, connection))
                {
                    checkCmd.Parameters.AddWithValue("@pin", pinCode);
                    long count = (long)checkCmd.ExecuteScalar();
                    if (count > 0) return false;
                }
                string insertQuery = "INSERT INTO Users (PinCode) VALUES (@pin)";
                using (var insertCmd = new SQLiteCommand(insertQuery, connection))
                {
                    insertCmd.Parameters.AddWithValue("@pin", pinCode);
                    insertCmd.ExecuteNonQuery();
                    return true;
                }
            }
        }
        public static int LoginUsers(string pinCode) {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT Id FROM Users WHERE PinCode = @pin";
                using (var command = new SQLiteCommand(query, connection)) {
                    command.Parameters.AddWithValue("@pin", pinCode);
                    var result = command.ExecuteScalar();
                    if (result != null)
                    {
                        return Convert.ToInt32(result);
                    }
                }
            }

            return -1;

        }
    
    public static void SaveNote(int userId, string title, string content)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = @"INSERT INTO Notes (UserId, Title, Content, IsFavorite, CreatedAt, UpdatedAt) 
                                 VALUES (@uid, @title, @content, 0, @date, @date)";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@uid", userId);
                    command.Parameters.AddWithValue("@title", title);
                    command.Parameters.AddWithValue("@content", content);
                    command.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    command.ExecuteNonQuery();
                }
            }
        }
        public static void UpdateNote(int noteId, string title, string content)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = @"UPDATE Notes 
                                 SET Title = @title, Content = @content, UpdatedAt = @date 
                                 WHERE Id = @id";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@title", title);
                    command.Parameters.AddWithValue("@content", content);
                    command.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    command.Parameters.AddWithValue("@id", noteId);
                    command.ExecuteNonQuery();
                }
            }
        }
        public static List<string[]> GetNotes(int userId)
        {
            var notesList = new List<string[]>();
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT Id, Title, Content, IsFavorite, CreatedAt FROM Notes WHERE UserId = @uid ORDER BY IsFavorite DESC, UpdatedAt DESC";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@uid", userId);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string dateStr = reader["CreatedAt"].ToString();
                            string displayStr = $"{dateStr} - {reader["Title"]}";

                            notesList.Add(new string[] {
                                reader["Id"].ToString(),
                                displayStr,
                                reader["Content"].ToString(),
                                reader["IsFavorite"].ToString()
                            });
                        }
                    }
                }
            }
            return notesList;
        }

        public static void DeleteNote(int noteId)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "DELETE FROM Notes WHERE Id = @id";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", noteId);
                    command.ExecuteNonQuery();
                }
            }
        }

        public static void ToggleFavorite(int noteId)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "UPDATE Notes SET IsFavorite = CASE WHEN IsFavorite = 0 THEN 1 ELSE 0 END WHERE Id = @id";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", noteId);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}