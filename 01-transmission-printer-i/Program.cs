class Program
{
    static void Main()
    {
        PrintTransmission("Calibration complete");
        PrintTransmission("Relay-7", "Signal acquired");
    }
    static void PrintTransmission(string message)
    {
        System.Console.WriteLine($"[UNKNOWN] {message}");
    }
    static void PrintTransmission(string sender, string message)
    {
        System.Console.WriteLine($"[{sender}] {message}");
    }
}