using System.ComponentModel;
using System.Numerics;
using System.Text;

namespace AdventOfCode.Y2025.Challenges;

/// <summary>
/// Day 9 scenario: Movie Theater.
/// This class implements Advent of Code 2025 Day 9 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 9: Movie Theater")]
public class Day09MovieTheater
{
    private static long PartOneExpectedResult => 4750176210;
    private static long PartTwoExpectedResult => 1574684850;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2025", "Inputs", "Day09MovieTheater-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var points = Parse(Input);
        var result = RectanglesByDescendingArea(points).First().Area;
        return result;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var points = Parse(Input);
        var boundarySegments = BuildBoundary(points).ToArray();

        var result = RectanglesByDescendingArea(points).First(r => boundarySegments.All(b => !r.Intersects(b))).Area;
        return result;
    }

    /// <summary>
    /// Executes helper logic for Rectangles By Descending Area.
    /// </summary>
    /// <param name="pts">The pts parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<Rectangle></c>.</returns>
    private static IEnumerable<Rectangle> RectanglesByDescendingArea(Complex[] pts) =>
        from first in pts
        from second in pts
        let rectangle = Rectangle.FromPoints(first, second)
        orderby rectangle.Area descending
        select rectangle;

    // Simple closed-loop edges between consecutive points
    /// <summary>
    /// Builds boundary.
    /// </summary>
    /// <param name="pts">The pts parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<Rectangle></c>.</returns>
    private static IEnumerable<Rectangle> BuildBoundary(Complex[] pts)
    {
        for (var i = 0; i < pts.Length; i++)
        {
            var start = pts[i];
            var end = pts[(i + 1) % pts.Length];
            yield return Rectangle.FromPoints(start, end);
        }
    }

    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="RemoveEmptyEntries">The RemoveEmptyEntries parameter.</param>
    /// <returns>Returns the computed value as <c>Complex[]</c>.</returns>
    private static Complex[] Parse(string input) => input.Split('\n', StringSplitOptions.RemoveEmptyEntries)
        .Select(line =>
        {
            var parts = line.Split(',');
            return new Complex(int.Parse(parts[0]), int.Parse(parts[1]));
        })
        .ToArray();

    private record Rectangle(long Top, long Left, long Bottom, long Right)
    {
        public long Area => (Bottom - Top + 1) * (Right - Left + 1);

        public bool Intersects(Rectangle other) =>
            !(Right <= other.Left || // entirely left
              Left >= other.Right || // entirely right
              Bottom <= other.Top || // entirely above
              Top >= other.Bottom); // entirely below

        public static Rectangle FromPoints(Complex first, Complex second)
        {
            var top = (long)Math.Min(first.Imaginary, second.Imaginary);
            var bottom = (long)Math.Max(first.Imaginary, second.Imaginary);
            var left = (long)Math.Min(first.Real, second.Real);
            var right = (long)Math.Max(first.Real, second.Real);
            return new Rectangle(top, left, bottom, right);
        }
    }
}




