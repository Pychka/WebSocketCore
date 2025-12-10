namespace AdditionalHelpers;

public class LogServiceConsole : ILogService
{
    private readonly Dictionary<LogType, ConsoleColor> colors = new()
    {
        [LogType.Error] = ConsoleColor.Red,
        [LogType.Info] = ConsoleColor.DarkGreen,
        [LogType.Warning] = ConsoleColor.Yellow
    };

    public void LogInfo(LogType logType, string message, string? prefix = null)
    {
        Print(logType, message);
    }

    private void Print(LogType logType, string message, string? postfix = null)
    {
        ConsoleColor oldColor = Console.ForegroundColor;
        if (colors.TryGetValue(logType, out ConsoleColor color))
            Console.ForegroundColor = color;
        else
            Console.ForegroundColor = ConsoleColor.Blue;
        Console.Write($"[{logType}{(postfix is not null ? $" {postfix}" : "")}]");
        Console.ForegroundColor = oldColor;
        Console.WriteLine($": {message}");
    }
}