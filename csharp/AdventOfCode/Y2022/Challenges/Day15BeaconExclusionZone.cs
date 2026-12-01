using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2022.Challenges;

/// <summary>
/// Day 15 scenario: Beacon Exclusion Zone.
/// This class implements Advent of Code 2022 Day 15 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 15: Beacon Exclusion Zone")]
public class Day15BeaconExclusionZone
{
    private static int PartOneExpectedResult => 5394423;
    private static long PartTwoExpectedResult => 11840879211051;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2022", "Inputs", "Day15BeaconExclusionZone-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var pairing = Parse(Input).ToArray();

        var rects = pairing.Select(pair => pair.ToRect()).ToArray();
        var left = rects.Select(r => r.Left).Min();
        var right = rects.Select(r => r.Right).Max();

        var y = 2000000;
        var res = 0;
        for (var x = left; x <= right; x++)
        {
            var pos = new Pos(x, y);
            if (pairing.Any(pair => pair.Beacon != pos && pair.InRange(pos)))
            {
                res++;
            }
        }

        var output = res;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var pairing = Parse(Input).ToArray();
        var area = GetUncoveredAreas(pairing, new Rect(0, 0, 4000001, 4000001)).First();

        var output = area.X * 4000000L + area.Y;
        return output;
    }


    // Parse the 4 numbers with regex from each line and return the list of pairings
    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<Pair></c>.</returns>
    private static IEnumerable<Pair> Parse(string input)
    {
        foreach (var line in input.Split("\n"))
        {
            var numbers = Regex.Matches(line, @"-?\d+").Select(m => int.Parse(m.Value)).ToArray();
            yield return new Pair(
                Sensor: new Pos(numbers[0], numbers[1]),
                Beacon: new Pos(numbers[2], numbers[3])
            );
        }
    }

    // Do a quadtree style recursive check for uncovered areas with early exit
    // when there is proof that the rectangle is fully covered / uncovered
    /// <summary>
    /// Gets uncovered Areas.
    /// </summary>
    /// <param name="pairing">The pairing parameter.</param>
    /// <param name="rect">The rect parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<Rect></c>.</returns>
    private static IEnumerable<Rect> GetUncoveredAreas(Pair[] pairing, Rect rect)
    {
        // empty rectangle -> doesn't have uncovered areas ðŸ‘
        if (rect.Width == 0 || rect.Height == 0)
        {
            yield break;
        }

        // if all 4 corners of the rectangle are in range of one of the sensors -> it's covered ðŸ‘
        foreach (var pair in pairing)
        {
            if (rect.Corners.All(corner => pair.InRange(corner)))
            {
                yield break;
            }
        }

        // if the rectangle is 1x1 -> we just proved that it's uncovered ðŸ‘
        if (rect.Width == 1 && rect.Height == 1)
        {
            yield return rect;
            yield break;
        }

        // otherwise split the rectangle into smaller parts and recurse
        foreach (var rectT in rect.Split())
        {
            foreach (var area in GetUncoveredAreas(pairing, rectT))
            {
                yield return area;
            }
        }
    }

    // ---------

    private record struct Pos(int X, int Y);

    // I don't have a better name for a sensor-bacon pair
    private record struct Pair(Pos Sensor, Pos Beacon)
    {
        public int Radius = Manhattan(Sensor, Beacon);

        public bool InRange(Pos pos) => Manhattan(pos, Sensor) <= Radius;

        // The smallest rectangle that covers the whole range of the pairing:
        // ............................
        // ..........====#====.........
        // ..........===B##===.........
        // ..........==#####==.........
        // ..........=#######=.........
        // ..........####S####.........
        // ..........=#######=.........
        // ..........==#####==.........
        // ..........===###===.........
        // ..........====#====.........
        // ............................
        public Rect ToRect() =>
            new Rect(Sensor.X - Radius, Sensor.Y - Radius, 2 * Radius + 1, 2 * Radius + 1);

        /// <summary>
        /// Executes helper logic for Manhattan.
        /// </summary>
        /// <param name="p1">The p1 parameter.</param>
        /// <param name="p2">The p2 parameter.</param>
        /// <returns>Returns the computed value as <c>int</c>.</returns>
        private static int Manhattan(Pos p1, Pos p2) =>
            Math.Abs(p1.X - p2.X) + Math.Abs(p1.Y - p2.Y);
    }

    private record struct Rect(int X, int Y, int Width, int Height)
    {
        public int Left => X;
        public int Right => X + Width - 1;
        public int Top => Y;
        public int Bottom => Y + Height - 1;

        public IEnumerable<Pos> Corners
        {
            get
            {
                yield return new Pos(Left, Top);
                yield return new Pos(Right, Top);
                yield return new Pos(Right, Bottom);
                yield return new Pos(Left, Bottom);
            }
        }

        // Creates 4 smaller rectangles, might return empty ones with width or height == 0
        public IEnumerable<Rect> Split()
        {
            var w0 = Width / 2;
            var w1 = Width - w0;
            var h0 = Height / 2;
            var h1 = Height - h0;
            yield return new Rect(Left, Top, w0, h0);
            yield return new Rect(Left + w0, Top, w1, h0);
            yield return new Rect(Left, Top + h0, w0, h1);
            yield return new Rect(Left + w0, Top + h0, w1, h1);
        }
    }
}




