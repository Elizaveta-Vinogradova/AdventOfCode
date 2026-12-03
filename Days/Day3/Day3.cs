namespace AdventOfCode.Days.Day3;

public class Day3
{
    private bool[,] forest;
    private int height;

    private void FormMatrix()
    {
        var file = File.ReadAllLines("C:/Users/Лиза/RiderProjects/AdventOfCode/AdventOfCode/Days/Day3/input.txt");
        height = file.Length;
        forest = new bool[height, height];
        for (var i = 0; i < height; i++)
        {
            for (var j = 0; j < height; j++)
            {
                forest[i, j] = file[i][j] == '#';
            }
        }
    }
    
    private bool Check(int x, int y, int dx, int dy)
    {
        if (dx == 0 && dy == 0)
        {
            return false;
        }
        if (x + dx >= height && y + dy >= height && x - dy < 0 && y + dx + dy >= height)
        {
            return false;
        }

        return forest[x, y] && forest[x + dx, y + dy] 
                            && forest[x - dy, y + dx] && 
                            forest[x + dx - dy, y + dy + dx];
    }
    
    private bool CheckQuadratic(int x, int y, int dx)
    {
        if (dx == 0)
        {
            return false;
        }
        if (x + dx >= height || y + dx >= height)
        {
            return false;
        }

        return forest[x, y] && forest[x + dx, y + dx] 
                            && forest[x + dx, y] && 
                            forest[x, y+ dx];
    }

    public void Solve()
    {
        FormMatrix();
        var count = 0;
        for (var i = 0; i < height; i++)
        {
            for (var j = 0; j < height; j++)
            {
                for (var dx = 0; dx < height; dx++)
                {
                    if (CheckQuadratic(i, j, dx))
                    {
                        count += 1;
                    }
                }
            }
        }
        
        for (var i = 0; i < height; i++)
        {
            for (var j = 0; j < height; j++)
            {
                for (var dx = 0; dx < height; dx++)
                {
                    for (var dy = 0; dy < height; dy++)
                    {
                        if (!Check(i, j, dx, dy)) continue;
                        count++;
                    }
                }
            }
        }
        Console.WriteLine(count);
    }
}