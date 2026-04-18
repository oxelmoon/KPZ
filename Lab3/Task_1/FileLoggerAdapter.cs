public class FileLoggerAdapter : ILogger
{
    private readonly FileWriter _writer;

    public FileLoggerAdapter(string path)
    {
        _writer = new FileWriter(path);
    }

    public void Log(string message)
    {
        _writer.WriteLine("[INFO]: " + message);
    }

    public void Error(string message)
    {
        _writer.WriteLine("[ERROR]: " + message);
    }

    public void Warn(string message)
    {
        _writer.WriteLine("[WARNING]: " + message);
    }
}
