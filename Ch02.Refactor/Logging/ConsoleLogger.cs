namespace EduHub.Ch02.Logging;

/// <summary>Ghi log ra cửa sổ Console (nơi duy nhất gọi Console.WriteLine cho log).</summary>
public class ConsoleLogger : IAppLogger
{
    /// <inheritdoc />
    public void Info(string message) => Console.WriteLine($"[LOG] {DateTime.Now:HH:mm:ss} {message}");
}
