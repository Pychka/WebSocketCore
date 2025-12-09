namespace AdditionalHelpers;

public interface ILogService
{
    public void LogInfo(LogType logType, string message, string? prefix = null);
}
