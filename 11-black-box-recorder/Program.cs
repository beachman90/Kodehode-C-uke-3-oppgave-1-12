string path = "blackbox.txt";


if (!File.Exists(path))
{
    string[] exampleLines ={
        "jeg er en linje med tekst",
        "jeg er en annen linje med tekst",
        "jeg er enda en linje med tekst gitt.."
    };

    File.WriteAllLines(path, exampleLines);
    System.Console.WriteLine("No texst found. Here is some norwegian words for you.");
}

string[] lines = File.ReadAllLines(path);

foreach (string line in lines)
{
    System.Console.WriteLine(line);
}