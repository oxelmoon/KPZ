using System;

class Program
{
    static void Main(string[] args)
    {
       

      
        Logger consoleLogger = new();
        consoleLogger.Log("Application started");
        consoleLogger.Warn("Low memory warning");
        consoleLogger.Error("Unhandled exception");

        ILogger fileLogger = new FileLoggerAdapter("log.txt");
        fileLogger.Log("File log: Application started");
        fileLogger.Warn("File log: Possible memory issue");
        fileLogger.Error("File log: Application crashed");

        Console.WriteLine("Logs written to log.txt");

        
    }
}
