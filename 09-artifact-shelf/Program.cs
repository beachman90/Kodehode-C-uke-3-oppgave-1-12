List<Artifact> artifacts = new();

artifacts.Add(new("The one ring", "Mordor", 100));
artifacts.Add(new("Used fork", "The trash", 9));
artifacts.Add(new("Teddybear", "Store", 5));
artifacts.Add(new("A rake", "The backyard", 10000));

System.Console.WriteLine($"Count: {artifacts.Count()}");

foreach (Artifact artifact in artifacts)
{
    System.Console.WriteLine(artifact.ToString());
}

artifacts.Add(new("Harry's wand", "On the ground", 1));

Console.WriteLine($"Count: {artifacts.Count}");