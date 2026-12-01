using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2018.Challenges;

/// <summary>
/// Day 1 scenario: Chronal Calibration.
/// This class implements Advent of Code 2018 Day 1 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 1: Chronal Calibration")]
public class Day01ChronalCalibration
{
    private static int PartOneExpectedResult => 459;
    private static int PartTwoExpectedResult => 65474;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2018", "Inputs", "Day01ChronalCalibration-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Frequencies(Input).ElementAt(Input.Split("\n").Length - 1);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = 0;

        var seen = new HashSet<int>();
        foreach (var frequency in Frequencies(Input))
        {
            if (seen.Contains(frequency))
            {
                output = frequency;
                break;
            }

            seen.Add(frequency);
        }

        return output;
    }

    /// <summary>
    /// Executes helper logic for Frequencies.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<int></c>.</returns>
    private static IEnumerable<int> Frequencies(string input)
    {
        var frequency = 0;
        while (true)
        {
            foreach (var d in input.Split("\n").Select(int.Parse))
            {
                frequency += d;
                yield return frequency;
            }
        }
    }
}




