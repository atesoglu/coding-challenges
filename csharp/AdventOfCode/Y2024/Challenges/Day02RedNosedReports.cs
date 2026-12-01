using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2024.Challenges;

/// <summary>
/// Day 2 scenario: Red Nosed Reports.
/// This class implements Advent of Code 2024 Day 2 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 2: Red Nosed Reports")]
public class Day02RedNosedReports
{
    private static int PartOneExpectedResult => 639;
    private static int PartTwoExpectedResult => 674;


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

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2024", "Inputs", "Day02RedNosedReports-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = ParseSamples(Lines).Count(IsMonotonicWithStepWithinRange);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = ParseSamples(Lines).Count(samples => GenerateSingleRemovalVariations(samples).Any(IsMonotonicWithStepWithinRange));
        return output;
    }

    /// <summary>
    /// Parses samples.
    /// </summary>
    /// <param name="lines">The lines parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<int[]></c>.</returns>
    private static IEnumerable<int[]> ParseSamples(IEnumerable<string> lines) =>
        lines.Select(line => line.Split(" ").Select(int.Parse).ToArray());

    /// <summary>
    /// Generates single Removal Variations.
    /// </summary>
    /// <param name="samples">The samples parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<int[]></c>.</returns>
    private static IEnumerable<int[]> GenerateSingleRemovalVariations(int[] samples) =>
        Enumerable.Range(0, samples.Length + 1)
            .Select(i => samples.Take(i - 1).Concat(samples.Skip(i)).ToArray());

    /// <summary>
    /// Determines whether Monotonic With Step Within Range.
    /// </summary>
    /// <param name="samples">The samples parameter.</param>
    /// <returns>Returns the computed value as <c>bool</c>.</returns>
    private static bool IsMonotonicWithStepWithinRange(int[] samples)
    {
        var consecutivePairs = Enumerable.Zip(samples, samples.Skip(1)).ToArray();
        var nonDecreasingValid = consecutivePairs.All(pair =>
            1 <= pair.Second - pair.First && pair.Second - pair.First <= 3);
        var nonIncreasingValid = consecutivePairs.All(pair =>
            1 <= pair.First - pair.Second && pair.First - pair.Second <= 3);
        return nonDecreasingValid || nonIncreasingValid;
    }
}



