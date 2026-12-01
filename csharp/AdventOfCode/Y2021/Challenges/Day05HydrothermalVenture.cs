using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2021.Challenges;

/// <summary>
/// Day 5 scenario: Hydrothermal Venture.
/// This class implements Advent of Code 2021 Day 5 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 5: Hydrothermal Venture")]
public class Day05HydrothermalVenture
{
    private static int PartOneExpectedResult => 6007;
    private static int PartTwoExpectedResult => 19349;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2021", "Inputs", "Day05HydrothermalVenture-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = GetIntersections(ParseLines(Input, skipDiagonals: true)).Count();
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = GetIntersections(ParseLines(Input, skipDiagonals: false)).Count();
        return output;
    }


    /// <summary>
    /// Gets intersections.
    /// </summary>
    /// <param name="lines">The lines parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<Vec2></c>.</returns>
    private static IEnumerable<Vec2> GetIntersections(IEnumerable<IEnumerable<Vec2>> lines) =>
        // group all the points and return the intersections:
        lines.SelectMany(points => points).GroupBy(point => point).Where(group => group.Count() > 1).Select(group => group.Key);

    /// <summary>
    /// Parses lines.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="skipDiagonals">The skipDiagonals parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<IEnumerable<Vec2>></c>.</returns>
    private static IEnumerable<IEnumerable<Vec2>> ParseLines(string input, bool skipDiagonals) =>
        from line in input.Split("\n")
        // parse out numbers first:
        let ns = (
            from numberText in line.Split(", ->".ToArray(), StringSplitOptions.RemoveEmptyEntries)
            select int.Parse(numberText)
        ).ToArray()

        // line properties:
        let start = new Vec2(ns[0], ns[1])
        let end = new Vec2(ns[2], ns[3])
        let displacement = new Vec2(end.X - start.X, end.Y - start.Y)
        let length = 1 + Math.Max(Math.Abs(displacement.X), Math.Abs(displacement.Y))
        let dir = new Vec2(Math.Sign(displacement.X), Math.Sign(displacement.Y))

        // represent lines with a set of points:
        let points =
            from i in Enumerable.Range(0, length)
            select new Vec2(start.X + i * dir.X, start.Y + i * dir.Y)

        // skip diagonals in part 1:
        where !skipDiagonals || dir.X == 0 || dir.Y == 0
        select points;
}

internal record Vec2(int X, int Y);



