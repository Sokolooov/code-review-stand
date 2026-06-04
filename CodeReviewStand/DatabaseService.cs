using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;

namespace CodeReviewStand
{
    public class DatabaseService
    {
        private const string DbPath = "codereview.db";
        private string ConnectionString => $"Data Source={DbPath}";

        public void InitializeDatabase()
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Login TEXT NOT NULL UNIQUE,
                    Password TEXT NOT NULL,
                    Role TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Codes (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title TEXT NOT NULL,
                    Content TEXT NOT NULL,
                    AuthorId INTEGER NOT NULL,
                    Status TEXT DEFAULT 'На проверке',
                    CreatedAt TEXT DEFAULT (datetime('now')),
                    FOREIGN KEY (AuthorId) REFERENCES Users(Id)
                );

                CREATE TABLE IF NOT EXISTS Comments (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    CodeId INTEGER NOT NULL,
                    AuthorId INTEGER NOT NULL,
                    LineNumber INTEGER,
                    Text TEXT NOT NULL,
                    CreatedAt TEXT DEFAULT (datetime('now')),
                    FOREIGN KEY (CodeId) REFERENCES Codes(Id),
                    FOREIGN KEY (AuthorId) REFERENCES Users(Id)
                );

                CREATE TABLE IF NOT EXISTS StatusHistory (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    CodeId INTEGER NOT NULL,
                    OldStatus TEXT,
                    NewStatus TEXT NOT NULL,
                    ChangedById INTEGER NOT NULL,
                    ChangedAt TEXT DEFAULT (datetime('now')),
                    FOREIGN KEY (CodeId) REFERENCES Codes(Id),
                    FOREIGN KEY (ChangedById) REFERENCES Users(Id)
                );

                INSERT OR IGNORE INTO Users (Login, Password, Role)
                VALUES ('admin', '1234', 'Автор');

                INSERT OR IGNORE INTO Users (Login, Password, Role)
                VALUES ('reviewer', '1234', 'Проверяющий');
            ";
            cmd.ExecuteNonQuery();
        }

        public bool CheckUser(string login, string password, out string role)
        {
            role = string.Empty;
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT Role FROM Users WHERE Login = @login AND Password = @password";
            cmd.Parameters.AddWithValue("@login", login);
            cmd.Parameters.AddWithValue("@password", password);

            var result = cmd.ExecuteScalar();
            if (result != null)
            {
                role = result.ToString();
                return true;
            }
            return false;
        }

        public Dictionary<string, int> GetStatusCounts()
        {
            var result = new Dictionary<string, int>
            {
                { "На проверке", 0 },
                { "Одобрено", 0 },
                { "Отклонено", 0 }
            };

            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT Status, COUNT(*) FROM Codes GROUP BY Status";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var status = reader.GetString(0);
                var count = reader.GetInt32(1);
                if (result.ContainsKey(status))
                    result[status] = count;
            }

            return result;
        }
    }
}