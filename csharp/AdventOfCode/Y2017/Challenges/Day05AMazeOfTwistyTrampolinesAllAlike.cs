using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2017.Challenges;

/// <summary>
/// Day 5 scenario: A Maze Of Twisty Trampolines All Alike.
/// This class implements Advent of Code 2017 Day 5 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 5: A Maze Of Twisty Trampolines All Alike")]
public class Day05AMazeOfTwistyTrampolinesAllAlike
{
    private static int PartOneExpectedResult => 375042;
    private static int PartTwoExpectedResult => 28707598;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2017", "Inputs", "Day05AMazeOfTwistyTrampolinesAllAlike-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = GetStepCount(Input, x => x + 1);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = GetStepCount(Input, x => x < 3 ? x + 1 : x - 1);
        return output;
    }


    /// <summary>
    /// Gets step Count.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="int">The int parameter.</param>
    /// <param name="update">The update parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int GetStepCount(string input, Func<int, int> update)
    {
        var numbers = input.Split('\n').Select(int.Parse).ToArray();
        var i = 0;
        var stepCount = 0;
        while (i < numbers.Length && i >= 0)
        {
            var jmp = numbers[i];
            numbers[i] = update(numbers[i]);
            i += jmp;
            stepCount++;
        }

        return stepCount;
    }
}



