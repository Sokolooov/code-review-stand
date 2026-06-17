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

        public bool CheckUser(string login, string password, out string role, out int userId)
        {
            role = string.Empty;
            userId = 0;
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT Id, Role FROM Users WHERE Login = @login AND Password = @password";
            cmd.Parameters.AddWithValue("@login", login);
            cmd.Parameters.AddWithValue("@password", password);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                userId = reader.GetInt32(0);
                role = reader.GetString(1);
                return true;
            }
            return false;
        }

        public bool ChangePassword(int userId, string oldPassword, string newPassword)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var cmdCheck = connection.CreateCommand();
            cmdCheck.CommandText = "SELECT COUNT(*) FROM Users WHERE Id = @id AND Password = @password";
            cmdCheck.Parameters.AddWithValue("@id", userId);
            cmdCheck.Parameters.AddWithValue("@password", oldPassword);
            var count = Convert.ToInt32(cmdCheck.ExecuteScalar());

            if (count == 0) return false;

            var cmdUpdate = connection.CreateCommand();
            cmdUpdate.CommandText = "UPDATE Users SET Password = @newPassword WHERE Id = @id";
            cmdUpdate.Parameters.AddWithValue("@newPassword", newPassword);
            cmdUpdate.Parameters.AddWithValue("@id", userId);
            cmdUpdate.ExecuteNonQuery();

            return true;
        }

        public void SaveCode(string title, string content, int authorId)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = @"INSERT INTO Codes (Title, Content, AuthorId, Status)
                                VALUES (@title, @content, @authorId, 'На проверке')";
            cmd.Parameters.AddWithValue("@title", title);
            cmd.Parameters.AddWithValue("@content", content);
            cmd.Parameters.AddWithValue("@authorId", authorId);
            cmd.ExecuteNonQuery();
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

        public List<(int Id, string Title, string Status, string CreatedAt)> GetRecentCodes(int limit = 5)
        {
            var result = new List<(int, string, string, string)>();
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT Id, Title, Status, CreatedAt FROM Codes ORDER BY CreatedAt DESC LIMIT @limit";
            cmd.Parameters.AddWithValue("@limit", limit);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                result.Add((reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetString(3)));

            return result;
        }

        public List<(int Id, string Title, string Content, string Status, string CreatedAt)> GetCodesByAuthor(int authorId)
        {
            var result = new List<(int, string, string, string, string)>();
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = @"SELECT Id, Title, Content, Status, CreatedAt 
                                FROM Codes 
                                WHERE AuthorId = @authorId 
                                ORDER BY CreatedAt DESC";
            cmd.Parameters.AddWithValue("@authorId", authorId);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                result.Add((reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetString(3), reader.GetString(4)));

            return result;
        }

        public List<(int Id, string Title, string Content, string Status, string CreatedAt, string AuthorLogin)> GetAllCodesForReview()
        {
            var result = new List<(int, string, string, string, string, string)>();
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = @"SELECT c.Id, c.Title, c.Content, c.Status, c.CreatedAt, u.Login 
                                FROM Codes c
                                JOIN Users u ON c.AuthorId = u.Id
                                WHERE c.Status = 'На проверке'
                                ORDER BY c.CreatedAt DESC";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                result.Add((reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetString(3), reader.GetString(4), reader.GetString(5)));

            return result;
        }

        public void UpdateCodeStatus(int codeId, string newStatus, int changedById)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var cmdGet = connection.CreateCommand();
            cmdGet.CommandText = "SELECT Status FROM Codes WHERE Id = @id";
            cmdGet.Parameters.AddWithValue("@id", codeId);
            var oldStatus = cmdGet.ExecuteScalar()?.ToString();

            var cmdUpdate = connection.CreateCommand();
            cmdUpdate.CommandText = "UPDATE Codes SET Status = @status WHERE Id = @id";
            cmdUpdate.Parameters.AddWithValue("@status", newStatus);
            cmdUpdate.Parameters.AddWithValue("@id", codeId);
            cmdUpdate.ExecuteNonQuery();

            var cmdHistory = connection.CreateCommand();
            cmdHistory.CommandText = @"INSERT INTO StatusHistory (CodeId, OldStatus, NewStatus, ChangedById)
                                       VALUES (@codeId, @oldStatus, @newStatus, @changedById)";
            cmdHistory.Parameters.AddWithValue("@codeId", codeId);
            cmdHistory.Parameters.AddWithValue("@oldStatus", oldStatus ?? "");
            cmdHistory.Parameters.AddWithValue("@newStatus", newStatus);
            cmdHistory.Parameters.AddWithValue("@changedById", changedById);
            cmdHistory.ExecuteNonQuery();
        }

        public void AddComment(int codeId, int authorId, int lineNumber, string text)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = @"INSERT INTO Comments (CodeId, AuthorId, LineNumber, Text)
                                VALUES (@codeId, @authorId, @lineNumber, @text)";
            cmd.Parameters.AddWithValue("@codeId", codeId);
            cmd.Parameters.AddWithValue("@authorId", authorId);
            cmd.Parameters.AddWithValue("@lineNumber", lineNumber);
            cmd.Parameters.AddWithValue("@text", text);
            cmd.ExecuteNonQuery();
        }

        public List<(int LineNumber, string Text, string AuthorLogin, string CreatedAt)> GetComments(int codeId)
        {
            var result = new List<(int, string, string, string)>();
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = @"SELECT c.LineNumber, c.Text, u.Login, c.CreatedAt
                                FROM Comments c
                                JOIN Users u ON c.AuthorId = u.Id
                                WHERE c.CodeId = @codeId
                                ORDER BY c.LineNumber";
            cmd.Parameters.AddWithValue("@codeId", codeId);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                result.Add((reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetString(3)));

            return result;
        }
    }
}