using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2020.Challenges;

/// <summary>
/// Day 5 scenario: Binary Boarding.
/// This class implements Advent of Code 2020 Day 5 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 5: Binary Boarding")]
public class Day05BinaryBoarding
{
    private static int PartOneExpectedResult => 822;
    private static int PartTwoExpectedResult => 705;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2020", "Inputs", "Day05BinaryBoarding-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Seats(Input).Max();
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var seats = Seats(Input);
        var (min, max) = (seats.Min(), seats.Max());

        var output = Enumerable.Range(min, max - min + 1).Single(id => !seats.Contains(id));
        return output;
    }

    /// <summary>
    /// Executes helper logic for Seats.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>HashSet<int></c>.</returns>
    private static HashSet<int> Seats(string input) =>
        input
            .Replace("B", "1")
            .Replace("F", "0")
            .Replace("R", "1")
            .Replace("L", "0")
            .Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries)
            .Select(row => Convert.ToInt32(row, 2))
            .ToHashSet();
}




