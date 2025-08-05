
using System.Collections.Generic;
using System.Data.SQLite;
using AiResearchAgent.Models;

namespace AiResearchAgent.Data
{
    public static class ResearchPlanRepository
    {
        private const string DbFile = "research.db";

        private static SQLiteConnection GetConnection()
        {
            var conn = new SQLiteConnection($"Data Source={DbFile};Version=3;");
            conn.Open();
            return conn;
        }

        public static void InitDb()
        {
            using var conn = GetConnection();
            using var cmd = new SQLiteCommand(@"
                CREATE TABLE IF NOT EXISTS research_plans (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    short_summary TEXT NOT NULL,
                    details TEXT NOT NULL
                )", conn);
            cmd.ExecuteNonQuery();
        }

        public static List<ResearchPlan> GetAll()
        {
            var plans = new List<ResearchPlan>();
            using var conn = GetConnection();
            using var cmd = new SQLiteCommand("SELECT * FROM research_plans", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                plans.Add(new ResearchPlan
                {
                    Id = reader.GetInt32(0),
                    ShortSummary = reader.GetString(1),
                    Details = reader.GetString(2)
                });
            }
            return plans;
        }

        public static ResearchPlan Add(string summary, string details)
        {
            using var conn = GetConnection();
            using var cmd = new SQLiteCommand("INSERT INTO research_plans (short_summary, details) VALUES (@summary, @details); SELECT last_insert_rowid();", conn);
            cmd.Parameters.AddWithValue("@summary", summary);
            cmd.Parameters.AddWithValue("@details", details);
            var id = (long)cmd.ExecuteScalar();

            return new ResearchPlan { Id = (int)id, ShortSummary = summary, Details = details };
        }

        public static void Delete(int id)
        {
            using var conn = GetConnection();
            using var cmd = new SQLiteCommand("DELETE FROM research_plans WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
