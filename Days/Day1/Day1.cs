namespace AdventOfCode.Days.Day1;

public class Day1
{
    public void Solve()
    {
        var file = File.ReadAllLines("C:/Users/lizai/RiderProjects/AdventOfCode/AdventOfCode/input.txt");
        var sortedDict = new SortedDictionary<string, int>();
        foreach (var line in file)
        {
            if (!sortedDict.TryAdd(line, 1))
                sortedDict[line] += 1;
        }

        var numbers = sortedDict.OrderBy(x => x.Value)
            .Select(x => int.Parse(x.Key))
            .Take(3);
        var result = numbers.Aggregate(1, (current, key) => current * key);
        Console.WriteLine(result);
    }
}