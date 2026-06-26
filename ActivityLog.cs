using System;
using System.Collections.Generic;

namespace Mor_Cybersec_ChatbotP3
{
    public static class ActivityLog
    {
        private static List<string> _entries = new List<string>();

        public static void Add(string action)
        {
            string entry = $"[{DateTime.Now:HH:mm:ss}] {action}";
            _entries.Add(entry);
        }

        public static string GetLog()
        {
            if (_entries.Count == 0)
                return "No activity recorded yet.";

            return string.Join("\n", _entries);
        }

        public static void Clear() => _entries.Clear();
    }
}