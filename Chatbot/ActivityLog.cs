using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chatbot
{
    public class ActivityLog
    {
        private List<string> logs = new List<string>();
        private const int MaxLogEntries = 10; // Limit the log to the last 10 actions

        // Method to add a log entry
        public void AddLog(string description)
        {
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string logEntry = $"{timestamp}: {description}";

            // Add the new log entry
            logs.Insert(0, logEntry);  // Insert at the start to maintain most recent at the top

            // Ensure the list doesn't exceed the max limit
            if (logs.Count > MaxLogEntries)
            {
                logs.RemoveAt(logs.Count - 1); // Remove the oldest log entry
            }
        }

        // Method to get the log entries
        public List<string> GetLogEntries()
        {
            return logs;
        }
    }

}
