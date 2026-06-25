using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace CheckersMaster2026
{
    public class GameSession
    {
        public int SessionId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public TimeSpan Duration { get; set; }
        public string WhitePlayerType { get; set; }
        public string BlackPlayerType { get; set; }
        public string Winner { get; set; }
        public List<string> MoveHistory { get; set; }
        public int BoardSize { get; set; }
        public bool AllowBackwardCapture { get; set; }
        public bool AllowQueenLongMove { get; set; }

        public GameSession()
        {
            MoveHistory = new List<string>();
            StartTime = DateTime.Now;
        }
    }

    public class SessionManager
    {
        private List<GameSession> sessions;
        private string dataFile;

        public SessionManager()
        {
            dataFile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                                   "CheckersMaster2026_sessions.json");
            sessions = new List<GameSession>();
            LoadSessions();
        }

        public void LoadSessions()
        {
            try
            {
                if (File.Exists(dataFile))
                {
                    string json = File.ReadAllText(dataFile);
                    sessions = JsonSerializer.Deserialize<List<GameSession>>(json) ?? new List<GameSession>();
                }
            }
            catch
            {
                sessions = new List<GameSession>();
            }
        }

        public void SaveSessions()
        {
            try
            {
                string json = JsonSerializer.Serialize(sessions, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(dataFile, json);
            }
            catch { }
        }

        public void AddSession(GameSession session)
        {
            session.SessionId = sessions.Count > 0 ? sessions.Max(s => s.SessionId) + 1 : 1;
            sessions.Add(session);
            SaveSessions();
        }

        public List<GameSession> GetSessions()
        {
            return sessions.OrderByDescending(s => s.StartTime).ToList();
        }

        public void ClearSessions()
        {
            sessions.Clear();
            SaveSessions();
        }
    }
}