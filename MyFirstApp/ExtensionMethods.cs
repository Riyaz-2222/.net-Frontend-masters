// 1. The class must be static
public static class ExtensionMethods
{
    // 2. The method must be static
    // 3. 'this string str' tells C# to attach this to all strings
    public static int WordCount(this string str)
    {
        if (string.IsNullOrWhiteSpace(str)) return 0;

        return str.Split([' ', '.', '?'], 
                         StringSplitOptions.RemoveEmptyEntries).Length;
    }
}


public interface ILogger
{
    void Log(LogLevel level, string message);
}

public enum LogLevel
{
    Information,
    Warning,
    Error
}

public static class LoggerExtensions
{
    public static void LogInformation(this ILogger logger, string message)
    {
        logger.Log(LogLevel.Information, message);
    }

    public static void LogWarning(this ILogger logger, string message)
    {
        logger.Log(LogLevel.Warning, message);
    }

    public static void LogError(this ILogger logger, string message)
    {
        logger.Log(LogLevel.Error, message);
    }
}


public class ClassLogger : ILogger
{
    public void Log(LogLevel level , string message)
    {
        Console.WriteLine($"{level} : {message}");
    }
}

// Usage in Main