using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2021.Challenges;

/// <summary>
/// Day 13 scenario: Transparent Origami.
/// This class implements Advent of Code 2021 Day 13 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 13: Transparent Origami")]
public class Day13TransparentOrigami
{
    private static int PartOneExpectedResult => 802;

    private static string PartTwoExpectedResult => "RKHFZGUB";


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2021", "Inputs", "Day13TransparentOrigami-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = GetFolds(Input).First().Count;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>string</c>.</returns>
    private static string ExecutePartTwo()
    {
        var output = ToString(GetFolds(Input).Last()).ToScreenText().ToString();
        return output;
    }


    /// <summary>
    /// Gets folds.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<HashSet<Point>></c>.</returns>
    private static IEnumerable<HashSet<Point>> GetFolds(string input)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        var blocks = input.Split("\n\n");
        // parse points into a hashset
        var points = (
            from line in blocks[0].Split("\n")
            let coords = line.Split(",")
            select new Point(int.Parse(coords[0]), int.Parse(coords[1]))
        ).ToHashSet();

        // fold line by line, yielding a new hashset
        foreach (var line in blocks[1].Split("\n"))
        {
            var rule = line.Split("=");
            points = rule[0].EndsWith("x") ? FoldX(int.Parse(rule[1]), points) : FoldY(int.Parse(rule[1]), points);

            yield return points;
        }
    }

    /// <summary>
    /// Executes helper logic for To String.
    /// </summary>
    /// <param name="points">The points parameter.</param>
    /// <returns>Returns the computed value as <c>string</c>.</returns>
    private static string ToString(HashSet<Point> points)
    {
        var res = "";
        var height = points.MaxBy(point => point.Y).Y;
        var width = points.MaxBy(point => point.X).X;
        for (var y = 0; y <= height; y++)
        {
            for (var x = 0; x <= width; x++)
            {
                res += points.Contains(new Point(x, y)) ? '#' : ' ';
            }

            res += "\n";
        }

        return res;
    }

    private static HashSet<Point> FoldX(int x, HashSet<Point> points) => points.Select(point => point.X > x ? point with { X = 2 * x - point.X } : point).ToHashSet();

    private static HashSet<Point> FoldY(int y, HashSet<Point> points) => points.Select(point => point.Y > y ? point with { Y = 2 * y - point.Y } : point).ToHashSet();

    private record Point(int X, int Y);
}




