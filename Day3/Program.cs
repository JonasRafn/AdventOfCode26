namespace Day3;

class Program
{
    static void Main(string[] args)
    {
        var path = args.Length > 0 ? args[0] : "input.txt";
        var map = Map.Load(path);
        Console.WriteLine($"Loaded map: {map.Width} x {map.Height}");

        var alignedSquares = CalculateGridAlignedSquares(map);
        Console.WriteLine($"Grid-aligned squares in map: {alignedSquares}");

        var squares = CalculateAllSquares(map);
        Console.WriteLine($"All squares in map: {squares}");
    }


    private static int CalculateGridAlignedSquares(Map map)
    {
        var result = 0;

        for (int y = 0; y < map.Height - 1; y++)
        {
            for (int x = 0; x < map.Width - 1; x++)
            {
                if (map.Grid[y, x] == Map.Ground)
                    continue;

                int maxDist = int.Min(map.Height - y, map.Width - x);
                for (int i = 1; i < maxDist; i++)
                {
                    if (map.Grid[y + i, x + i] == Map.Ground)
                        continue;

                    if (map.Grid[y, x + i] == Map.Tree && map.Grid[y + i, x] == Map.Tree)
                        result++;
                }
            }
        }

        return result;
    }

    private static int CalculateAllSquares(Map map)
    {
        int result = 0;

        for (int y = 0; y < map.Height - 1; y++)
        {
            for (int x = 0; x < map.Width - 1; x++)
            {
                int maxDist = int.Min(map.Height - y, map.Width - x);
                for (int i = 1; i < maxDist; i++)
                {
                    int sx = x + i;
                    int sy = y + i;

                    for (int j = 0; j < i; j++)
                    {
                        if (map.Grid[y, x + j] == Map.Ground)
                            continue;
                        if (map.Grid[y + j, sx] == Map.Ground)
                            continue;
                        if (map.Grid[sy, sx - j] == Map.Ground)
                            continue;
                        if (map.Grid[sy - j, x] == Map.Ground)
                            continue;

                        result++;
                    }
                }
            }
        }

        return result;
    }
}