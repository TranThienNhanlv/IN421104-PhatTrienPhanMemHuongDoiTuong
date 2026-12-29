namespace EduHub.Ch02.Logging;

public interface IAppLogger
{
    void Info(string message);
}

public class FileLogger(string path) : IAppLogger
{
    public void Info(string message) =>
        File.AppendAllText(path, $"[{DateTime.Now}] {message}{Environment.NewLine}");
}
