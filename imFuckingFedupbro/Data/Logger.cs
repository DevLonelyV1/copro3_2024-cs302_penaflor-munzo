using System;
using System.IO;

public static class Logger
{
    private const string LogFile = "game_log.txt";
    private static readonly object _lock = new object();

    public static void Info(string message)
    {
        Write("INFO", message);
    }

    public static void Error(string message)
    {
        Write("ERROR", message);
    }

    private static void Write(string level, string message)
    {
        try
        {
            var line = $"[{DateTime.UtcNow:O}] [{level}] {message}";
            lock (_lock)
            {
                File.AppendAllText(LogFile, line + Environment.NewLine);
            }
        }
        catch
        {
            
        }
    }
}
