public sealed class Logger : ILogger
{
    private static readonly Logger _instance = new Logger();

    private Logger() { }

    public static Logger Instance => _instance;

    public void LogInfo(string message)
    {
        Console.WriteLine("[INFO] " + message);
    }

    public void LogError(string message)
    {
        Console.WriteLine("[ERROR] " + message);
    }
}
