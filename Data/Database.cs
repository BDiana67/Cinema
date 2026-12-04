using System;
using System.Data;
using System.Data.SQLite;
using System.IO;

namespace Cinema.Data
{
    public static class Database
    {
        private static readonly string DbPath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "cinema.db");

        public static string ConnectionString =>
            $"Data Source={DbPath};Version=3;";

        public static void Initialize()
        {
            if (!File.Exists(DbPath))
                SQLiteConnection.CreateFile(DbPath);

            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                string sql = @"
                CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Login TEXT NOT NULL UNIQUE,
                    Password TEXT NOT NULL,
                    Role TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Movies (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title TEXT NOT NULL,
                    Genre TEXT,
                    Duration INTEGER NOT NULL,
                    AgeRating TEXT
                );

                CREATE TABLE IF NOT EXISTS Halls (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Rows INTEGER NOT NULL,
                    SeatsPerRow INTEGER NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Sessions (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    MovieId INTEGER NOT NULL,
                    HallId INTEGER NOT NULL,
                    StartTime TEXT NOT NULL,
                    Price REAL NOT NULL,
                    FOREIGN KEY(MovieId) REFERENCES Movies(Id),
                    FOREIGN KEY(HallId) REFERENCES Halls(Id)
                );

               CREATE TABLE IF NOT EXISTS Tickets (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    SessionId INTEGER NOT NULL,
                    Row INTEGER NOT NULL,
                    Seat INTEGER NOT NULL,
                    CustomerName TEXT,
                    PurchaseTime TEXT NOT NULL,
                    IsReturned INTEGER DEFAULT 0, -- 0 = продан, 1 = возвращён
                    FOREIGN KEY(SessionId) REFERENCES Sessions(Id)
                );
                ";
                using (var cmd = new SQLiteCommand(sql, conn))
                    cmd.ExecuteNonQuery();

                using (var check = new SQLiteCommand("SELECT COUNT(*) FROM Users", conn))
                {
                    long count = (long)check.ExecuteScalar();
                    if (count == 0)
                    {
                        using (var seed = new SQLiteCommand(@"
                            INSERT INTO Users (Login, Password, Role) VALUES ('admin','123','Admin');
                            INSERT INTO Users (Login, Password, Role) VALUES ('cash','321','Cash');
                            INSERT INTO Halls (Name, Rows, SeatsPerRow) VALUES ('Зал 1', 6, 5);
                            INSERT INTO Halls (Name, Rows, SeatsPerRow) VALUES ('Зал 2', 4, 5);
                        ", conn))
                        {
                            seed.ExecuteNonQuery();
                        }
                    }
                }
            }
        }

        public static DataTable Query(string sql, params SQLiteParameter[] parameters)
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);
                    using (var adapter = new SQLiteDataAdapter(cmd))
                    {
                        var table = new DataTable();
                        adapter.Fill(table);
                        return table;
                    }
                }
            }
        }

        public static int Execute(string sql, params SQLiteParameter[] parameters)
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static object Scalar(string sql, params SQLiteParameter[] parameters)
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);
                    return cmd.ExecuteScalar();
                }
            }
        }

        public static SQLiteParameter P(string name, object value)
            => new SQLiteParameter(name, value);
    }
}