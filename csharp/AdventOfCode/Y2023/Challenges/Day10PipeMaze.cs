using System.ComponentModel;
using System.Numerics;
using System.Text;
using Map = System.Collections.Generic.Dictionary<System.Numerics.Complex, char>;

namespace AdventOfCode.Y2023.Challenges;

/// <summary>
/// Day 10 scenario: Pipe Maze.
/// This class implements Advent of Code 2023 Day 10 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 10: Pipe Maze")]
public class Day10PipeMaze
{
    private static int PartOneExpectedResult => 6927;
    private static int PartTwoExpectedResult => 467;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2023", "Inputs", "Day10PipeMaze-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var map = ParseMap(Input);
        var loop = LoopPositions(map);

        var output = loop.Count / 2;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var map = ParseMap(Input);
        var loop = LoopPositions(map);
        var output = map.Keys.Count(position => Inside(position, map, loop));
        return output;
    }


    private static readonly Complex Up = -Complex.ImaginaryOne;

    private static readonly Complex Down = Complex.ImaginaryOne;

    private static readonly Complex Left = -Complex.One;

    private static readonly Complex Right = Complex.One;

    private static readonly Complex[] Dirs = [Up, Right, Down, Left];

    private static readonly Dictionary<char, Complex[]> Exits = new Dictionary<char, Complex[]>
    {
        { '7', [Left, Down] },
        { 'F', [Right, Down] },
        { 'L', [Up, Right] },
        { 'J', [Up, Left] },
        { '|', [Up, Down] },
        { '-', [Left, Right] },
        { 'S', [Up, Down, Left, Right] },
        { '.', [] },
    };

    // Returns the positions that make up the loop containing 'S'
    /// <summary>
    /// Executes helper logic for Loop Positions.
    /// </summary>
    /// <param name="map">The map parameter.</param>
    /// <returns>Returns the computed value as <c>HashSet<Complex></c>.</returns>
    private static HashSet<Complex> LoopPositions(Map map)
    {
        var position = map.Keys.Single(k => map[k] == 'S');
        var positions = new HashSet<Complex>();

        // pick a direction connected to a neighbour
        var dir = Dirs.First(dir => Exits[map[position + dir]].Contains(-dir));

        for (;;)
        {
            positions.Add(position);
            position += dir;
            if (map[position] == 'S')
            {
                break;
            }

            dir = Exits[map[position]].Single(exit => exit != -dir);
        }

        return positions;
    }

    // Check if position is inside the loop using ray casting algorithm
    /// <summary>
    /// Executes helper logic for Inside.
    /// </summary>
    /// <param name="position">The position parameter.</param>
    /// <param name="map">The map parameter.</param>
    /// <param name="loop">The loop parameter.</param>
    /// <returns>Returns the computed value as <c>bool</c>.</returns>
    private static bool Inside(Complex position, Map map, HashSet<Complex> loop)
    {
        // Imagine a small elf starting from the top half of a cell and moving 
        // to the left jumping over the pipes it encounters. It needs to jump 
        // over only 'vertically' oriented pipes leading upwards, since it runs 
        // in the top of the row. Each jump flips the "inside" variable.

        if (loop.Contains(position))
        {
            return false;
        }

        var inside = false;
        position += Left;
        while (map.ContainsKey(position))
        {
            if (loop.Contains(position) && Exits[map[position]].Contains(Up))
            {
                inside = !inside;
            }

            position += Left;
        }

        return inside;
    }

    /// <summary>
    /// Parses map.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>Map</c>.</returns>
    private static Map ParseMap(string input)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        var rows = input.Split("\n");
        return (
            from irow in Enumerable.Range(0, rows.Length)
            from icol in Enumerable.Range(0, rows[0].Length)
            let pos = new Complex(icol, irow)
            let cell = rows[irow][icol]
            select new KeyValuePair<Complex, char>(pos, cell)
        ).ToDictionary();
    }
}




