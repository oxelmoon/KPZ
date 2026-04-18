using System;
using System.Text.RegularExpressions;

public class SmartTextReaderLocker : ISmartTextReader
{
    private readonly ISmartTextReader _reader;
    private readonly Regex _blockedPattern;

    public SmartTextReaderLocker(ISmartTextReader reader, string pattern)
    {
        _reader = reader;
        _blockedPattern = new Regex(pattern, RegexOptions.IgnoreCase);
    }

    public char[][] ReadText(string filePath)
    {
        if (_blockedPattern.IsMatch(filePath))
        {
            Console.WriteLine("Access denied!");
            return null;
        }

        return _reader.ReadText(filePath);
    }
}
