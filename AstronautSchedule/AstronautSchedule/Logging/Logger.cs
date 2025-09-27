using System;
using System.IO;

namespace AstronautSchedule.Logging
{
    public static class Logger
    {
        private static readonly string logFile = "log.txt";

        public static void Log(string message)
        {
            string entry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}";
            File.AppendAllText(logFile, entry + Environment.NewLine);
        }
    }
}
