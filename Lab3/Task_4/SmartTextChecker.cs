using System;

public class SmartTextChecker : ISmartTextReader
{
    private readonly ISmartTextReader _reader;

    public SmartTextChecker(ISmartTextReader reader)
    {
        _reader = reader;
    }

    public char[][] ReadText(string filePath)
    {
        Console.WriteLine($"[LOG] Opening file: {filePath}");

        try
        {
            char[][] result = _reader.ReadText(filePath);

            int lineCount = result.Length;
            int charCount = 0;
            foreach (var line in result)
            {
                charCount += line.Length;
            }

            Console.WriteLine($"[LOG] File read successfully.");
            Console.WriteLine($"[LOG] Total lines: {lineCount}, Total characters: {charCount}");
            Console.WriteLine($"[LOG] Closing file: {filePath}");

            return result;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] {ex.Message}");
            return null;
        }
    }
}
