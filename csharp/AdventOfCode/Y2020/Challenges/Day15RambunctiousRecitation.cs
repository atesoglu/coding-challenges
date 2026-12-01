using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2020.Challenges;

/// <summary>
/// Day 15 scenario: Rambunctious Recitation.
/// This class implements Advent of Code 2020 Day 15 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 15: Rambunctious Recitation")]
public class Day15RambunctiousRecitation
{
    private static int PartOneExpectedResult => 234;
    private static int PartTwoExpectedResult => 8984;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2020", "Inputs", "Day15RambunctiousRecitation-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = NumberAt(Input, 2020);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = NumberAt(Input, 30000000);
        return output;
    }

    /// <summary>
    /// Executes helper logic for Number At.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="count">The count parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int NumberAt(string input, int count)
    {
        var numbers = input.Split(",").Select(int.Parse).ToArray();
        var (lastSeen, number) = (new int[count], numbers[0]);
        for (var round = 0; round < count; round++)
        {
            (lastSeen[number], number) = (round,
                round < numbers.Length ? numbers[round] :
                lastSeen[number] == 0 ? 0 :
                /* otherwise */ round - lastSeen[number]);
        }

        return number;
    }
}




