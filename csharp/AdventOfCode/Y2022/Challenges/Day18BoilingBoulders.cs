using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2022.Challenges;

/// <summary>
/// Day 18 scenario: Boiling Boulders.
/// This class implements Advent of Code 2022 Day 18 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 18: Boiling Boulders")]
public class Day18BoilingBoulders
{
    private static int PartOneExpectedResult => 4536;
    private static int PartTwoExpectedResult => 2606;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2022", "Inputs", "Day18BoilingBoulders-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var lavaLocations = GetLavaLocations(Input).ToHashSet();
        var output = lavaLocations.SelectMany(Neighbours).Count(point => !lavaLocations.Contains(point));
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var lavaLocations = GetLavaLocations(Input).ToHashSet();
        var bounds = GetBounds(lavaLocations);
        var waterLocations = FillWithWater(bounds.Min, bounds, lavaLocations);
        var output = lavaLocations.SelectMany(Neighbours).Count(point => waterLocations.Contains(point));
        return output;
    }


    private record class Point(int X, int Y, int Z);

    private record class Bounds(Point Min, Point Max);

    // fills a region with water starting from the given point and avoiding lavalLocations
    // standard flood fill algorithm
    /// <summary>
    /// Executes helper logic for Fill With Water.
    /// </summary>
    /// <param name="from">The from parameter.</param>
    /// <param name="bounds">The bounds parameter.</param>
    /// <param name="lavaLocations">The lavaLocations parameter.</param>
    /// <returns>Returns the computed value as <c>HashSet<Point></c>.</returns>
    private static HashSet<Point> FillWithWater(Point from, Bounds bounds, HashSet<Point> lavaLocations)
    {
        var result = new HashSet<Point>();
        var queue = new Queue<Point>();

        result.Add(from);
        queue.Enqueue(from);
        while (queue.Any())
        {
            var water = queue.Dequeue();
            foreach (var neighbour in Neighbours(water))
            {
                if (!result.Contains(neighbour) &&
                    Within(bounds, neighbour) &&
                    !lavaLocations.Contains(neighbour)
                   )
                {
                    result.Add(neighbour);
                    queue.Enqueue(neighbour);
                }
            }
        }

        return result;
    }

    /// <summary>
    /// Gets lava Locations.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<Point></c>.</returns>
    private static IEnumerable<Point> GetLavaLocations(string input) =>
        from line in input.Split("\n")
        let coords = line.Split(",").Select(int.Parse).ToArray()
        select new Point(coords[0], coords[1], coords[2]);

    // returns the enclosing box of a point set, the min and max values are padded by one
    /// <summary>
    /// Gets bounds.
    /// </summary>
    /// <param name="points">The points parameter.</param>
    /// <returns>Returns the computed value as <c>Bounds</c>.</returns>
    private static Bounds GetBounds(IEnumerable<Point> points)
    {
        var minX = points.Select(point => point.X).Min() - 1;
        var maxX = points.Select(point => point.X).Max() + 1;

        var minY = points.Select(point => point.Y).Min() - 1;
        var maxY = points.Select(point => point.Y).Max() + 1;

        var minZ = points.Select(point => point.Z).Min() - 1;
        var maxZ = points.Select(point => point.Z).Max() + 1;

        return new Bounds(new Point(minX, minY, minZ), new Point(maxX, maxY, maxZ));
    }

    /// <summary>
    /// Executes helper logic for Within.
    /// </summary>
    /// <param name="bounds">The bounds parameter.</param>
    /// <param name="point">The point parameter.</param>
    /// <returns>Returns the computed value as <c>bool</c>.</returns>
    private static bool Within(Bounds bounds, Point point) =>
        bounds.Min.X <= point.X && point.X <= bounds.Max.X &&
        bounds.Min.Y <= point.Y && point.Y <= bounds.Max.Y &&
        bounds.Min.Z <= point.Z && point.Z <= bounds.Max.Z;

    /// <summary>
    /// Executes helper logic for Neighbours.
    /// </summary>
    /// <param name="point">The point parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<Point></c>.</returns>
    private static IEnumerable<Point> Neighbours(Point point) =>
        new[]
        {
            point with { X = point.X - 1 },
            point with { X = point.X + 1 },
            point with { Y = point.Y - 1 },
            point with { Y = point.Y + 1 },
            point with { Z = point.Z - 1 },
            point with { Z = point.Z + 1 }
        };
}




