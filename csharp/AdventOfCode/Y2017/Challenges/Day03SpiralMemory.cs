using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2017.Challenges;

/// <summary>
/// Day 3 scenario: Spiral Memory.
/// This class implements Advent of Code 2017 Day 3 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 3: Spiral Memory")]
public class Day03SpiralMemory
{
    private static int PartOneExpectedResult => 326;
    private static int PartTwoExpectedResult => 363010;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2017", "Inputs", "Day03SpiralMemory-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var (x, y) = SpiralCoordinates().ElementAt(int.Parse(Input) - 1);

        var output = Math.Abs(x) + Math.Abs(y);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var num = int.Parse(Input);
        var output = SpiralSums().First(value => value > num);
        return output;
    }

    /// <summary>
    /// Executes helper logic for Spiral Coordinates.
    /// </summary>
    /// <returns>Returns the computed value as <c>IEnumerable<(int, int)></c>.</returns>
    private static IEnumerable<(int, int)> SpiralCoordinates()
    {
        var (x, y) = (0, 0);
        var (stepX, stepY) = (1, 0);

        for (var edgeLength = 1;; edgeLength++)
        {
            for (var run = 0; run < 2; run++)
            {
                for (var step = 0; step < edgeLength; step++)
                {
                    yield return (x, y);
                    (x, y) = (x + stepX, y - stepY);
                }

                (stepX, stepY) = (-stepY, stepX);
            }
        }
    }

    /// <summary>
    /// Executes helper logic for Spiral Sums.
    /// </summary>
    /// <returns>Returns the computed value as <c>IEnumerable<int></c>.</returns>
    private static IEnumerable<int> SpiralSums()
    {
        var mem = new Dictionary<(int, int), int>();
        mem[(0, 0)] = 1;

        foreach (var coord in SpiralCoordinates())
        {
            var sum = (from coordT in Window(coord) where mem.ContainsKey(coordT) select mem[coordT]).Sum();
            mem[coord] = sum;
            yield return sum;
        }
    }

    /// <summary>
    /// Executes helper logic for Window.
    /// </summary>
    /// <param name="x">The x parameter.</param>
    /// <param name="coord">The coord parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<(int, int)></c>.</returns>
    private static IEnumerable<(int, int)> Window((int x, int y) coord) =>
        from deltaX in new[] { -1, 0, 1 }
        from deltaY in new[] { -1, 0, 1 }
        select (coord.x + deltaX, coord.y + deltaY);
}




