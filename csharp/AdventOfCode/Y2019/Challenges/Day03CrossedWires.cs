using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2019.Challenges;

/// <summary>
/// Day 3 scenario: Crossed Wires.
/// This class implements Advent of Code 2019 Day 3 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 3: Crossed Wires")]
public class Day03CrossedWires
{
    private static int PartOneExpectedResult => 1211;
    private static int PartTwoExpectedResult => 101386;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2019", "Inputs", "Day03CrossedWires-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Solve(Input, (x) => Math.Abs(x.irow) + Math.Abs(x.icol));
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Solve(Input, (x) => x.distance1 + x.distance2);
        return output;
    }


    /// <summary>
    /// Executes helper logic for Solve.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="irow">The irow parameter.</param>
    /// <param name="icol">The icol parameter.</param>
    /// <param name="distance1">The distance1 parameter.</param>
    /// <param name="distance">The distance parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int Solve(string input, Func<(int irow, int icol, int distance1, int distance2), int> distance)
    {
        var paths = input.Split("\n");
        var trace1 = Trace(paths[0]);
        var trace2 = Trace(paths[1]);

        var distances =
            from pos in trace1.Keys
            where trace2.ContainsKey(pos)
            select distance((pos.irow, pos.icol, trace1[pos], trace2[pos]));
        return distances.Min();
    }

    /// <summary>
    /// Executes helper logic for Trace.
    /// </summary>
    /// <param name="path">The path parameter.</param>
    /// <returns>Returns the computed value as <c>Dictionary<(int irow, int icol), int></c>.</returns>
    private static Dictionary<(int irow, int icol), int> Trace(string path)
    {
        var res = new Dictionary<(int irow, int icol), int>();

        var (irow, icol, distance) = (0, 0, 0);
        foreach (var step in path.Split(","))
        {
            var (drow, dcol) = step[0] switch
            {
                'U' => (-1, 0),
                'D' => (1, 0),
                'R' => (0, -1),
                'L' => (0, 1),
                _ => throw new ArgumentException()
            };

            for (var i = 0; i < int.Parse(step.Substring(1)); i++)
            {
                (irow, icol, distance) = (irow + drow, icol + dcol, distance + 1);

                if (!res.ContainsKey((irow, icol)))
                {
                    res[(irow, icol)] = distance;
                }
            }
        }

        return res;
    }
}




