namespace SchoolManagement.API.Services;

/// <summary>
/// Logger class without Singleton
/// </summary>
public sealed class Logger
{
    // Lazy<T> ensures thread-safe lazy initialization
    private static readonly Lazy<Logger> _instance = new Lazy<Logger>(() => new Logger());

    public Logger()
    {
        Console.WriteLine($"Logger initialized at {DateTime.Now:HH:mm:ss}");
    }
    
    public static Logger Instance => _instance.Value;
    public void Log(string message)
    {
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {message}");
    }
}