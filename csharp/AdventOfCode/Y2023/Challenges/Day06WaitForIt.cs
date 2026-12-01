using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2023.Challenges;

/// <summary>
/// Day 6 scenario: Wait For It.
/// This class implements Advent of Code 2023 Day 6 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 6: Wait For It")]
public class Day06WaitForIt
{
    private static int PartOneExpectedResult => 32076;
    private static int PartTwoExpectedResult => 34278221;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2023", "Inputs", "Day06WaitForIt-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var output = Solve(Input);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var output = Solve(Input.Replace(" ", ""));
        return output;
    }


    /// <summary>
    /// Executes helper logic for Solve.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long Solve(string input)
    {
        var rows = input.Split("\n");
        var times = Parse(rows[0]);
        var records = Parse(rows[1]);

        var result = 1L;
        for (var i = 0; i < times.Length; i++)
        {
            result *= WinningMoves(times[i], records[i]);
        }

        return result;
    }

    /// <summary>
    /// Executes helper logic for Winning Moves.
    /// </summary>
    /// <param name="time">The time parameter.</param>
    /// <param name="record">The record parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long WinningMoves(long time, long record)
    {
        // If we wait x ms, our boat moves `(time - x) * x` millimeters.
        // This breaks the record when `(time - x) * x > record`
        // or `-x^2  + time * x - record > 0`.

        // get the roots first
        var (x1, x2) = SolveEq(-1, time, -record);

        // integers in between the roots
        var maxX = (long)Math.Ceiling(x2) - 1;
        var minX = (long)Math.Floor(x1) + 1;
        return maxX - minX + 1;
    }

    // solves ax^2 + bx + c = 0 (supposing two different roots)
    /// <summary>
    /// Executes helper logic for Solve Eq.
    /// </summary>
    /// <param name="coefficientA">The coefficientA parameter.</param>
    /// <param name="coefficientB">The coefficientB parameter.</param>
    /// <param name="coefficientC">The coefficientC parameter.</param>
    /// <returns>Returns the computed value as <c>(double, double)</c>.</returns>
    private static (double, double) SolveEq(long coefficientA, long coefficientB, long coefficientC)
    {
        var discriminant = Math.Sqrt(coefficientB * coefficientB - 4 * coefficientA * coefficientC);
        var root1 = (-coefficientB - discriminant) / (2 * coefficientA);
        var root2 = (-coefficientB + discriminant) / (2 * coefficientA);
        return (Math.Min(root1, root2), Math.Max(root1, root2));
    }

    private static long[] Parse(string input) => (
        from match in Regex.Matches(input, @"\d+")
        select long.Parse(match.Value)
    ).ToArray();
}




