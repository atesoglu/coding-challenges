using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2025.Challenges;

/// <summary>
/// Day 3 scenario: Lobby.
/// This class implements Advent of Code 2025 Day 3 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 3: Lobby")]
public class Day03Lobby
{
    private static long PartOneExpectedResult => 17408;
    private static long PartTwoExpectedResult => 172740584266849;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2025", "Inputs", "Day03Lobby-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var output = MaxJoltSum(Input, 2);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var output = MaxJoltSum(Input, 12);
        return output;
    }

    /// <summary>
    /// Executes helper logic for Max Jolt Sum.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="batteryCount">The batteryCount parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long MaxJoltSum(string input, int batteryCount)
    {
        long sum = 0;

        foreach (var bank in input.Split('\n', StringSplitOptions.RemoveEmptyEntries))
            sum += MaxJolt(bank.Trim(), batteryCount);

        return sum;
    }

    /// <summary>
    /// Executes helper logic for Max Jolt.
    /// </summary>
    /// <param name="bank">The bank parameter.</param>
    /// <param name="batteryCount">The batteryCount parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long MaxJolt(string bank, int batteryCount)
    {
        long result = 0;

        for (var remaining = batteryCount; remaining > 0; remaining--)
        {
            var takeUntil = bank.Length - (remaining - 1); // how far we are allowed to look
            var best = '0';
            var bestIndex = 0;

            // Find the highest digit within the allowed prefix
            for (var i = 0; i < takeUntil; i++)
            {
                if (bank[i] > best)
                {
                    best = bank[i];
                    bestIndex = i;
                }
            }

            result = result * 10 + (best - '0');

            // Move bank forward past the chosen digit
            bank = bank.Substring(bestIndex + 1);
        }

        return result;
    }
}




