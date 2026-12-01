using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2020.Challenges;

/// <summary>
/// Day 24 scenario: Lobby Layout.
/// This class implements Advent of Code 2020 Day 24 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 24: Lobby Layout")]
public class Day24LobbyLayout
{
    private static int PartOneExpectedResult => 465;
    private static int PartTwoExpectedResult => 4078;


    [Fact]
    public void VerifyPartOneResult()
    {
        var actual = ExecutePartOne();
        Assert.Equal(PartOneExpectedResult, actual);
    }

    [Fact]
    public void VerifyPartTwoResult()
    {
        var actual = ExecutePartTwo();
        Assert.Equal(PartTwoExpectedResult, actual);
    }

    //------------------------------------- Solution -------------------------------------//

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2020", "Inputs", "Day24LobbyLayout-input.txt"), Encoding.UTF8);

    private static readonly Dictionary<string, (int x, int y)> HexDirections = new Dictionary<string, (int x, int y)>
    {
        { "o", (0, 0) },
        { "ne", (1, 1) },
        { "nw", (-1, 1) },
        { "e", (2, 0) },
        { "w", (-2, 0) },
        { "se", (1, -1) },
        { "sw", (-1, -1) },
    };
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = ParseBlackTiles(Input).Count;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Enumerable.Range(0, 100)
            .Aggregate(ParseBlackTiles(Input), (blackTiles, _) => Flip(blackTiles)).Count;
        return output;
    }


    /// <summary>
    /// Executes helper logic for Neighbourhood.
    /// </summary>
    /// <param name="tile">The tile parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<Tile></c>.</returns>
    private static IEnumerable<Tile> Neighbourhood(Tile tile) =>
        from dir in HexDirections.Values select new Tile(tile.X + dir.x, tile.Y + dir.y);

    /// <summary>
    /// Executes helper logic for Flip.
    /// </summary>
    /// <param name="blackTiles">The blackTiles parameter.</param>
    /// <returns>Returns the computed value as <c>HashSet<Tile></c>.</returns>
    private static HashSet<Tile> Flip(HashSet<Tile> blackTiles)
    {
        var tiles = (
            from black in blackTiles
            from tile in Neighbourhood(black)
            select tile
        ).ToHashSet();

        return (
            from tile in tiles
            let blacks = Neighbourhood(tile).Count(n => blackTiles.Contains(n))
            where blacks == 2 || blacks == 3 && blackTiles.Contains(tile)
            select tile
        ).ToHashSet();
    }

    /// <summary>
    /// Parses black Tiles.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>HashSet<Tile></c>.</returns>
    private static HashSet<Tile> ParseBlackTiles(string input)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        var tiles = new Dictionary<Tile, bool>();

        foreach (var line in input.Split("\n"))
        {
            var tile = Walk(line);
            tiles[tile] = !tiles.GetValueOrDefault(tile);
        }

        return (from kvp in tiles where kvp.Value select kvp.Key).ToHashSet();
    }

    /// <summary>
    /// Executes helper logic for Walk.
    /// </summary>
    /// <param name="line">The line parameter.</param>
    /// <returns>Returns the computed value as <c>Tile</c>.</returns>
    private static Tile Walk(string line)
    {
        var (x, y) = (0, 0);
        while (line != "")
        {
            foreach (var kvp in HexDirections)
            {
                if (line.StartsWith(kvp.Key))
                {
                    line = line.Substring(kvp.Key.Length);
                    (x, y) = (x + kvp.Value.x, y + kvp.Value.y);
                }
            }
        }

        return new Tile(x, y);
    }

    private record Tile(int X, int Y);
}




