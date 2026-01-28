using Microsoft.Data.Sqlite;
using JournalApp.Models;
using System;
using System.Collections.Generic;
using System.IO;

namespace JournalApp.Services
{
    public class DatabaseService
    {
        private readonly string _dbPath = Path.Combine(FileSystem.AppDataDirectory, "JournalApp.db3");

        public DatabaseService()
        {
            using var connection = new SqliteConnection($"Data Source={_dbPath}");
            connection.Open();
            var cmd = connection.CreateCommand();
            cmd.CommandText = @"CREATE TABLE IF NOT EXISTS JournalEntries (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Title TEXT, 
                Content TEXT, 
                PrimaryMood TEXT, 
                SecondaryMoods TEXT, 
                Tags TEXT, 
                Category TEXT, 
                CreatedAt TEXT, 
                UpdatedAt TEXT
            );";
            cmd.ExecuteNonQuery();
        }

        public JournalEntry? GetEntryByDate(DateTime date)
        {
            try
            {
                using var connection = new SqliteConnection($"Data Source={_dbPath}");
                connection.Open();
                var cmd = connection.CreateCommand();
                cmd.CommandText = "SELECT * FROM JournalEntries WHERE date(CreatedAt) = date($date) LIMIT 1";
                cmd.Parameters.AddWithValue("$date", date.ToString("yyyy-MM-dd"));

                using var reader = cmd.ExecuteReader();
                if (reader.Read()) return MapReaderToEntry(reader);
            }
            catch (Exception ex) { Console.WriteLine($"Error: {ex.Message}"); }
            return null;
        }

        public void AddEntry(JournalEntry entry)
        {
            // We check if entry for this date exists. 
            // NOTE: If you want multiple entries per day, remove this check.
            var existing = GetEntryByDate(entry.CreatedAt);
            if (existing != null)
            {
                entry.Id = existing.Id;
                UpdateEntry(entry);
                return;
            }

            using var connection = new SqliteConnection($"Data Source={_dbPath}");
            connection.Open();
            var cmd = connection.CreateCommand();
            cmd.CommandText = @"INSERT INTO JournalEntries 
                (Title, Content, PrimaryMood, Category, CreatedAt, UpdatedAt, Tags) 
                VALUES ($t, $c, $pm, $cat, $created, $updated, $tags)";
            
            cmd.Parameters.AddWithValue("$t", entry.Title ?? "");
            cmd.Parameters.AddWithValue("$c", entry.Content ?? "");
            cmd.Parameters.AddWithValue("$pm", entry.PrimaryMood ?? "");
            cmd.Parameters.AddWithValue("$cat", entry.Category ?? "General");
            cmd.Parameters.AddWithValue("$tags", entry.Tags ?? "");
            cmd.Parameters.AddWithValue("$created", entry.CreatedAt.ToString("yyyy-MM-ddTHH:mm:ss")); 
            cmd.Parameters.AddWithValue("$updated", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss"));
            cmd.ExecuteNonQuery();
        }

        public void UpdateEntry(JournalEntry entry)
        {
            using var connection = new SqliteConnection($"Data Source={_dbPath}");
            connection.Open();
            var cmd = connection.CreateCommand();
            cmd.CommandText = "UPDATE JournalEntries SET Title=$t, Content=$c, PrimaryMood=$pm, Tags=$tags, UpdatedAt=$u WHERE Id=$id";
            cmd.Parameters.AddWithValue("$t", entry.Title ?? "");
            cmd.Parameters.AddWithValue("$c", entry.Content ?? "");
            cmd.Parameters.AddWithValue("$pm", entry.PrimaryMood ?? "");
            cmd.Parameters.AddWithValue("$tags", entry.Tags ?? "");
            cmd.Parameters.AddWithValue("$u", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss"));
            cmd.Parameters.AddWithValue("$id", entry.Id);
            cmd.ExecuteNonQuery();
        }

        public void DeleteEntry(int id)
        {
            using var connection = new SqliteConnection($"Data Source={_dbPath}");
            connection.Open();
            var cmd = connection.CreateCommand();
            cmd.CommandText = "DELETE FROM JournalEntries WHERE Id = $id";
            cmd.Parameters.AddWithValue("$id", id);
            cmd.ExecuteNonQuery();
        }

        public List<JournalEntry> GetEntries()
        {
            var entries = new List<JournalEntry>();
            try
            {
                using var connection = new SqliteConnection($"Data Source={_dbPath}");
                connection.Open();
                var cmd = connection.CreateCommand();
                cmd.CommandText = "SELECT * FROM JournalEntries ORDER BY CreatedAt DESC";
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    var entry = MapReaderToEntry(reader);
                    if (entry != null) entries.Add(entry);
                }
            }
            catch (Exception ex) { Console.WriteLine($"Load Error: {ex.Message}"); }
            return entries;
        }

        private JournalEntry? MapReaderToEntry(SqliteDataReader reader)
        {
            try 
            {
                // Using GetOrdinal ensures we get the right column even if order changes
                return new JournalEntry
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Title = reader.IsDBNull(reader.GetOrdinal("Title")) ? "" : reader.GetString(reader.GetOrdinal("Title")),
                    Content = reader.IsDBNull(reader.GetOrdinal("Content")) ? "" : reader.GetString(reader.GetOrdinal("Content")),
                    PrimaryMood = reader.IsDBNull(reader.GetOrdinal("PrimaryMood")) ? "" : reader.GetString(reader.GetOrdinal("PrimaryMood")),
                    Tags = reader.IsDBNull(reader.GetOrdinal("Tags")) ? "" : reader.GetString(reader.GetOrdinal("Tags")),
                    Category = reader.IsDBNull(reader.GetOrdinal("Category")) ? "" : reader.GetString(reader.GetOrdinal("Category")),
                    CreatedAt = DateTime.Parse(reader.GetString(reader.GetOrdinal("CreatedAt")))
                };
            }
            catch (Exception ex)
            { 
                Console.WriteLine($"Mapping error: {ex.Message}");
                return null; 
            }
        }

        // EMERGENCY RESET: Call this once if you want to clear bad data
        public void ResetDatabase()
        {
            if (File.Exists(_dbPath)) File.Delete(_dbPath);
        }
    }
}