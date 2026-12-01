using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2022.Challenges;

/// <summary>
/// Day 6 scenario: Tuning Trouble.
/// This class implements Advent of Code 2022 Day 6 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 6: Tuning Trouble")]
public class Day06TuningTrouble
{
    private static int PartOneExpectedResult => 1651;
    private static int PartTwoExpectedResult => 3837;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2022", "Inputs", "Day06TuningTrouble-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = StartOfBlock(Input, 4);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = StartOfBlock(Input, 14);
        return output;
    }


    // Slides a window of length windowLength over the input and finds the first position
    // where each character is different. Returns the right end of the window.
    /// <summary>
    /// Executes helper logic for Start Of Block.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="windowLength">The windowLength parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int StartOfBlock(string input, int windowLength) =>
        Enumerable.Range(windowLength, input.Length)
            .First(i => input.Substring(i - windowLength, windowLength).ToHashSet().Count == windowLength);
}




