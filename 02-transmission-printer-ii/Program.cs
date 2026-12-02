class Program
{
    static void Main()
    {
        PrintTransmission("System ready");
        PrintTransmission("Dock", "Gate unlocked");
        PrintTransmission("Space", "Incoming!", true);

        // TODO: Kall også din tredje overload.
    }

    static void PrintTransmission(string message)
    {
        Console.WriteLine($"[UNKNOWN] {message}");
    }

    static void PrintTransmission(string sender, string message)
    {
        Console.WriteLine($"[{sender}] {message}");
    }
    static void PrintTransmission(string sender, string message, bool priority)
    {
        string level = priority ? "HIGH" : "LOW";
        System.Console.WriteLine($"{sender}, {message}, {level}");
    }
    // TODO: Lag tredje overload.
}