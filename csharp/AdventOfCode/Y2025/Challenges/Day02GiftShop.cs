using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2025.Challenges;

/// <summary>
/// Day 2 scenario: Gift Shop.
/// This class implements Advent of Code 2025 Day 2 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 2: Gift Shop")]
public class Day02GiftShop
{
    private static long PartOneExpectedResult => 12850231731;
    private static long PartTwoExpectedResult => 24774350322;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2025", "Inputs", "Day02GiftShop-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var output = Solve(Input, text => 2);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var output = Solve(Input, text => text.Length);
        return output;
    }

    /// <summary>
    /// Executes helper logic for Solve.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="string">The string parameter.</param>
    /// <param name="maxRepetition">The maxRepetition parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long Solve(string input, Func<string, int> maxRepetition)
    {
        long sum = 0;

        foreach (var id in GetIds(input))
        {
            var text = id.ToString();
            var maxRep = maxRepetition(text);

            // Check repetition counts from 2 up to maxRep
            for (var repetitionCount = 2; repetitionCount <= maxRep; repetitionCount++)
            {
                if (IsPeriodic(text, repetitionCount))
                {
                    sum += id;
                    break; // no need to check more repetitions for this id
                }
            }
        }

        return sum;
    }

    /// <summary>
    /// Gets ids.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<long></c>.</returns>
    private static IEnumerable<long> GetIds(string input)
    {
        var ranges = input.Split(",");

        foreach (var range in ranges)
        {
            var parts = range.Split("-");
            var start = long.Parse(parts[0]);
            var end = long.Parse(parts[1]);

            for (var i = start; i <= end; i++)
                yield return i;
        }
    }

    /// <summary>
    /// Determines whether Periodic.
    /// </summary>
    /// <param name="text">The text parameter.</param>
    /// <param name="count">The count parameter.</param>
    /// <returns>Returns the computed value as <c>bool</c>.</returns>
    private static bool IsPeriodic(string text, int count)
    {
        // Must divide evenly
        if (text.Length % count != 0)
            return false;

        var chunkSize = text.Length / count;
        var chunk = text.Substring(0, chunkSize);

        for (var i = chunkSize; i < text.Length; i += chunkSize)
        {
            if (text.Substring(i, chunkSize) != chunk)
                return false;
        }

        return true;
    }
}




