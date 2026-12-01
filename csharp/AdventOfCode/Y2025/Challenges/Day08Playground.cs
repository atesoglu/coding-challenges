using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2025.Challenges;

/// <summary>
/// Day 8 scenario: Playground.
/// This class implements Advent of Code 2025 Day 8 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 8: Playground")]
public class Day08Playground
{
    private static int PartOneExpectedResult => 352584;

    private static decimal PartTwoExpectedResult => 9617397716;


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


    private static readonly string Input = File.ReadAllText(Path.Combine("Y2025", "Inputs", "Day08Playground-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var points = Parse(Input);
        var setOf = points.ToDictionary(point => point, point => new HashSet<Point>([point]));
        foreach (var (first, second) in GetOrderedPairs(points).Take(1000))
        {
            if (setOf[first] != setOf[second])
            {
                Connect(first, second, setOf);
            }
        }

        var output = setOf.Values.Distinct()
            .OrderByDescending(set => set.Count)
            .Take(3)
            .Aggregate(1, (product, component) => product * component.Count);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>decimal</c>.</returns>
    private static decimal ExecutePartTwo()
    {
        var points = Parse(Input);
        var componentCount = points.Length;
        var setOf = points.ToDictionary(point => point, point => new HashSet<Point>([point]));
        var res = 0m;
        foreach (var (first, second) in GetOrderedPairs(points).TakeWhile(_ => componentCount > 1))
        {
            if (setOf[first] != setOf[second])
            {
                Connect(first, second, setOf);
                res = first.X * second.X;
                componentCount--;
            }
        }

        var output = res;
        return output;
    }

    static void Connect(Point first, Point second, Dictionary<Point, HashSet<Point>> setOf)
    {
        setOf[first].UnionWith(setOf[second]);
        foreach (var point in setOf[second])
        {
            setOf[point] = setOf[first];
        }
    }

    static IEnumerable<(Point first, Point second)> GetOrderedPairs(Point[] points) =>
        from first in points
        from second in points
        where (x: first.X, y: first.Y, z: first.Z).CompareTo((second.X, second.Y, second.Z)) < 0
        orderby Metric(first, second)
        select (first, second);

    static decimal Metric(Point first, Point second) =>
        (first.X - second.X) * (first.X - second.X) +
        (first.Y - second.Y) * (first.Y - second.Y) +
        (first.Z - second.Z) * (first.Z - second.Z);

    static Point[] Parse(string input) => (
        from line in input.Split("\n")
        let parts = line.Split(",").Select(int.Parse).ToArray()
        select new Point(parts[0], parts[1], parts[2])
    ).ToArray();


    record Point(decimal X, decimal Y, decimal Z);
}


