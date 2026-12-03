namespace Day3;

public class Map
{
    public const char Ground = '.';
    public const char Tree = '#';

    /// <summary>The map as a 2D array, indexed as Grid[row, column] (i.e. Grid[y, x]).</summary>
    public char[,] Grid { get; }

    public int Height => Grid.GetLength(0);
    public int Width => Grid.GetLength(1);

    public Map(char[,] grid)
    {
        Grid = grid;
    }

    /// <summary>Loads a map from a text file where each line is a row of '.' and '#'.</summary>
    public static Map Load(string path)
    {
        var lines = File.ReadAllLines(path)
            .Select(line => line.TrimEnd())
            .Where(line => line.Length > 0)
            .ToArray();

        if (lines.Length == 0)
            throw new InvalidDataException($"Map file '{path}' is empty.");

        var width = lines[0].Length;
        var grid = new char[lines.Length, width];

        for (var y = 0; y < lines.Length; y++)
        {
            if (lines[y].Length != width)
                throw new InvalidDataException(
                    $"Line {y + 1} has length {lines[y].Length}, expected {width}.");

            for (var x = 0; x < width; x++)
            {
                var c = lines[y][x];
                if (c != Ground && c != Tree)
                    throw new InvalidDataException($"Unexpected character '{c}' at line {y + 1}, column {x + 1}.");

                grid[y, x] = c;
            }
        }

        return new Map(grid);
    }


    public override string ToString()
    {
        var sb = new System.Text.StringBuilder();
        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++)
                sb.Append(Grid[y, x]);
            sb.AppendLine();
        }

        return sb.ToString();
    }
}