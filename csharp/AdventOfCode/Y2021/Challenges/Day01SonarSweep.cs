using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2021.Challenges;

/// <summary>
/// Day 1 scenario: Sonar Sweep.
/// This class implements Advent of Code 2021 Day 1 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 1: Sonar Sweep")]
public class Day01SonarSweep
{
    private static int PartOneExpectedResult => 1655;
    private static int PartTwoExpectedResult => 1683;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2021", "Inputs", "Day01SonarSweep-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = DepthIncrease(Numbers(Input));
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = DepthIncrease(ThreeMeasurements(Numbers(Input)));
        return output;
    }


    private static int DepthIncrease(IEnumerable<int> values) => (
        from pair in Enumerable.Zip(values, values.Skip(1))
        where pair.First < pair.Second
        select 1
    ).Count();

    // the sum of elements in a sliding window of 3
    /// <summary>
    /// Executes helper logic for Three Measurements.
    /// </summary>
    /// <param name="values">The values parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<int></c>.</returns>
    private static IEnumerable<int> ThreeMeasurements(IEnumerable<int> values) =>
        from triple in Enumerable.Zip(values, values.Skip(1), values.Skip(2)) // â­ .Net 6 comes with three way zip
        select triple.First + triple.Second + triple.Third;

    // parse input to array of numbers
    /// <summary>
    /// Executes helper logic for Numbers.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<int></c>.</returns>
    private static IEnumerable<int> Numbers(string input) =>
        from valueText in input.Split('\n')
        select int.Parse(valueText);
}




