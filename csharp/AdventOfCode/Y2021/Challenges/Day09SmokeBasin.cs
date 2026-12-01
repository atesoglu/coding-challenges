using System.Collections.Immutable;
using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2021.Challenges;

/// <summary>
/// Day 9 scenario: Smoke Basin.
/// This class implements Advent of Code 2021 Day 9 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 9: Smoke Basin")]
public class Day09SmokeBasin
{
    private static int PartOneExpectedResult => 462;
    private static int PartTwoExpectedResult => 1397760;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2021", "Inputs", "Day09SmokeBasin-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var map = GetMap(Input);

        // find the 'low points' and return a hash computed from their heights:
        var output = GetLowPoints(map).Select(point => 1 + map[point]).Sum();
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var map = GetMap(Input);

        // find the 3 biggest basins and return a hash computed from their size:
        var output = GetLowPoints(map)
            .Select(p => BasinSize(map, p))
            .OrderByDescending(basinSize => basinSize)
            .Take(3)
            .Aggregate(1, (m, basinSize) => m * basinSize);
        return output;
    }

    // store the points in a dictionary so that we can iterate over them and 
    // to easily deal with points outside the area using GetValueOrDefault
    /// <summary>
    /// Gets map.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>ImmutableDictionary<Point, int></c>.</returns>
    private static ImmutableDictionary<Point, int> GetMap(string input)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        var map = input.Split("\n");
        return (
            from y in Enumerable.Range(0, map.Length)
            from x in Enumerable.Range(0, map[0].Length)
            select new KeyValuePair<Point, int>(new Point(x, y), map[y][x] - '0')
        ).ToImmutableDictionary();
    }

    /// <summary>
    /// Executes helper logic for Neighbours.
    /// </summary>
    /// <param name="point">The point parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<Point></c>.</returns>
    private static IEnumerable<Point> Neighbours(Point point) =>
    [
        point with { Y = point.Y + 1 },
        point with { Y = point.Y - 1 },
        point with { X = point.X + 1 },
        point with { X = point.X - 1 }
    ];

    /// <summary>
    /// Gets low Points.
    /// </summary>
    /// <param name="Point">The Point parameter.</param>
    /// <param name="map">The map parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<Point></c>.</returns>
    private static IEnumerable<Point> GetLowPoints(ImmutableDictionary<Point, int> map) =>
        from point in map.Keys
        // point is low if each of its neighbours is higher:
        where Neighbours(point).All(neighbour => map[point] < map.GetValueOrDefault(neighbour, 9))
        select point;

    /// <summary>
    /// Executes helper logic for Basin Size.
    /// </summary>
    /// <param name="Point">The Point parameter.</param>
    /// <param name="map">The map parameter.</param>
    /// <param name="point">The point parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int BasinSize(ImmutableDictionary<Point, int> map, Point point)
    {
        // flood fill algorithm
        var filled = new HashSet<Point> { point };
        var queue = new Queue<Point>(filled);

        while (queue.Any())
        {
            foreach (var neighbour in Neighbours(queue.Dequeue()).Except(filled))
            {
                if (map.GetValueOrDefault(neighbour, 9) != 9)
                {
                    queue.Enqueue(neighbour);
                    filled.Add(neighbour);
                }
            }
        }

        return filled.Count;
    }

    private record Point(int X, int Y);
}




