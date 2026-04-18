using System;
using System.IO;

public class Program
{
    public static void Main(string[] args)
    {
        string testFile = "test.txt";
        File.WriteAllLines(testFile, new[]
        {
            "Hello, world!",
            "This is a test file.",
            "C# Proxy Pattern example."
        });

        ISmartTextReader baseReader = new SmartTextReader();
        ISmartTextReader checker = new SmartTextChecker(baseReader);
        checker.ReadText(testFile);

        ISmartTextReader locker = new SmartTextReaderLocker(baseReader, @"secret|forbidden|.*\.lock");

        locker.ReadText("secret.txt");       
        locker.ReadText(testFile);           
    }
}
