using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2016.Challenges;

/// <summary>
/// Day 20 scenario: Firewall Rules.
/// This class implements Advent of Code 2016 Day 20 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 20: Firewall Rules")]
public class Day20FirewallRules
{
    private static int PartOneExpectedResult => 22887907;
    private static int PartTwoExpectedResult => 109;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2016", "Inputs", "Day20FirewallRules-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var candidate = 0L;
        foreach (var range in Parse(Input))
        {
            if (candidate < range.min)
            {
                break;
            }
            else if (range.min <= candidate && candidate <= range.max)
            {
                candidate = range.max + 1;
            }
        }

        var output = candidate;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var candidate = 0L;
        var sum = 0L;
        foreach (var range in Parse(Input))
        {
            if (candidate < range.min)
            {
                sum += range.min - candidate;
                candidate = range.max + 1;
            }
            else if (range.min <= candidate && candidate <= range.max)
            {
                candidate = range.max + 1;
            }
        }

        var lim = 4294967296L;
        if (lim > candidate)
        {
            sum += lim - candidate;
        }

        var output = sum;
        return output;
    }

    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<(long min, long max)></c>.</returns>
    private static IEnumerable<(long min, long max)> Parse(string input) => (
        from line in input.Split('\n')
        let parts = line.Split('-')
        let min = long.Parse(parts[0])
        let max = long.Parse(parts[1])
        orderby min
        select (min, max)
    ).AsEnumerable();
}




