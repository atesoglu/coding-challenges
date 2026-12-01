using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2021.Challenges;

/// <summary>
/// Day 6 scenario: Lanternfish.
/// This class implements Advent of Code 2021 Day 6 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 6: Lanternfish")]
public class Day06Lanternfish
{
    private static int PartOneExpectedResult => 375482;
    private static long PartTwoExpectedResult => 1689540415957;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2021", "Inputs", "Day06Lanternfish-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var output = FishCountAfterNDays(Input, 80);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var output = FishCountAfterNDays(Input, 256);
        return output;
    }


    /// <summary>
    /// Executes helper logic for Fish Count After NDays.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="days">The days parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long FishCountAfterNDays(string input, int days)
    {
        // group the fish by their timer, no need to deal with them one by one:
        var fishCountByInternalTimer = new long[9];
        foreach (var ch in input.Split(','))
        {
            fishCountByInternalTimer[int.Parse(ch)]++;
        }

        // we will model a circular shift register, with an additional feedback:
        //       0123456           78 
        //   â”Œâ”€â”€[.......]â”€<â”€(+)â”€â”€â”€[..]â”€â”€â”
        //   â””â”€â”€â”€â”€â”€â”€>â”€â”€â”€â”€â”€â”€â”€â”€â”´â”€â”€â”€â”€â”€>â”€â”€â”€â”€â”˜
        //     reproduction     newborn

        for (var day = 0; day < days; day++)
        {
            fishCountByInternalTimer[(day + 7) % 9] += fishCountByInternalTimer[day % 9];
        }

        return fishCountByInternalTimer.Sum();
    }
}




