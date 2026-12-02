string path = "creatures.txt";

List<Creature> creatures = new List<Creature>
{
    new Creature("Mora", "Lumen Fox", 72),
    new Creature("Kip", "Dust Eel", 18),
    new Creature("Senn", "Cloud Moth", 41)
};

List<string> lines = new();
foreach (Creature creature in creatures)
{
    lines.Add(creature.ToFileLine());
}

File.WriteAllLines(path, lines);

List<Creature> loaded = new();

foreach (string line in File.ReadAllLines(path))
{
    Creature? creature = Creature.FromFileLine(line);
    if (creature is null)
    {
        continue;
    }
    loaded.Add(creature);
}

foreach (Creature creature in loaded)
{
    System.Console.WriteLine($"{creature.Name} ({creature.Species}) - Energy: {creature.Energy}");
}