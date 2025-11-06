namespace SchoolManagement.API.Services;

/// <summary>
/// Logger class without Singleton
/// </summary>
public sealed class Logger
{
    public Logger()
    {
        Console.WriteLine($"Logger initialized at {DateTime.Now:HH:mm:ss}");
    }
    public void Log(string message)
    {
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {message}");
    }
}