using System.Runtime.InteropServices;
using System.Text;

namespace AdventOfCode.Days;

public class Day2
{
    private readonly Dictionary<char, int> _line = new ()
    {
        {'r', 0},
        {'v', 5},
        {'b', 4},
        {'g', 3},
        {'y', 2},
        {'o', 1},
    };
    public void Solve()
    {
        var file = File.ReadAllLines("C:/Users/Лиза/RiderProjects/AdventOfCode/AdventOfCode/Days/Day2/input.txt");
        var program = ReArrange(file[0]);
        var result = 0;
        var previousPlace = 0;
        foreach (var position in program
                     .Select(element => _line[element]))
        {
            if (previousPlace == position)
                result += 6;
            if (previousPlace > position)
            {
                result += (6 - previousPlace) + position;
            }
            else
            {
                result += position - previousPlace;
            }
            previousPlace = position;
        }
        Console.WriteLine(result);
    }

    private string ReArrange(string previousProgram)
    {
        var dict = new Dictionary<char, int>();
        foreach (var element in previousProgram)
        {
            dict.TryAdd(element, 0);
            dict[element] += 1;
        }
        var newResult = new StringBuilder();
        foreach (var key in _line.Keys)
        {
            if (dict.TryGetValue(key, out var value))
            {
                newResult.Append(key, value);
            }
        }
        return newResult.ToString();
    }
}