using System.IO;

public class FileWriter
{
    private string _path;

    public FileWriter(string path)
    {
        _path = path;
    }

    public void Write(string text)
    {
        File.AppendAllText(_path, text);
    }

    public void WriteLine(string text)
    {
        File.AppendAllText(_path, text + Environment.NewLine);
    }
}
