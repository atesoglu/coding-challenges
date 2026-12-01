using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2024.Challenges;

/// <summary>
/// Day 1 scenario: Historian Hysteria.
/// This class implements Advent of Code 2024 Day 1 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 1: Historian Hysteria")]
public class Day01HistorianHysteria
{
    private static int PartOneExpectedResult => 2066446;
    private static int PartTwoExpectedResult => 24931009;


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

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2024", "Inputs", "Day01HistorianHysteria-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Enumerable.Zip(GetSortedColumnValues(Lines, 0), GetSortedColumnValues(Lines, 1))
            .Select(pair => Math.Abs(pair.First - pair.Second))
            .Sum();
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var countsByRightValue = GetSortedColumnValues(Lines, 1).CountBy(value => value).ToDictionary();

        var output = GetSortedColumnValues(Lines, 0)
            .Select(leftValue => countsByRightValue.GetValueOrDefault(leftValue) * leftValue)
            .Sum();
        return output;
    }

    /// <summary>
    /// Gets sorted Column Values.
    /// </summary>
    /// <param name="lines">The lines parameter.</param>
    /// <param name="columnIndex">The columnIndex parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<int></c>.</returns>
    private static IEnumerable<int> GetSortedColumnValues(IEnumerable<string> lines, int columnIndex)
    {
        return lines
            .Select(line => line.Split("   ").Select(int.Parse).ToArray())
            .OrderBy(values => values[columnIndex])
            .Select(values => values[columnIndex]);
    }
}


