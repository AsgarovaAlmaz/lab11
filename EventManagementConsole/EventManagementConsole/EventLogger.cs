using System.Text;

namespace EventManagementConsole;

/// <summary>
/// Əməliyyatları events-log.txt faylına yazır. Format:
/// 2026-11-28 10:30 | Add Event | Success
/// 2026-11-28 10:35 | Find Event | Error: Event not found
/// </summary>
public class EventLogger
{
    private readonly string _filePath;

    public EventLogger(string filePath = "events-log.txt")
    {
        _filePath = filePath;
    }

    public void Log(string operation, string? error = null)
    {
        string result = error == null ? "Success" : $"Error: {error}";
        string line = $"{DateTime.Now:yyyy-MM-dd HH:mm} | {operation} | {result}";

        try
        {
            File.AppendAllText(_filePath, line + Environment.NewLine, Encoding.UTF8);
        }
        catch (IOException)
        {
            // Fayla yazmaq alınmasa, proqram işləməyə davam etsin.
            Console.WriteLine("Xəbərdarlıq: log faylına yazmaq mümkün olmadı.");
        }
    }
}
