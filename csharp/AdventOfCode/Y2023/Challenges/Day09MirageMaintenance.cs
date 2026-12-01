using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2023.Challenges;

/// <summary>
/// Day 9 scenario: Mirage Maintenance.
/// This class implements Advent of Code 2023 Day 9 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 9: Mirage Maintenance")]
public class Day09MirageMaintenance
{
    private static int PartOneExpectedResult => 1842168671;
    private static int PartTwoExpectedResult => 903;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2023", "Inputs", "Day09MirageMaintenance-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var output = Solve(Input, ExtrapolateRight);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var output = Solve(Input, ExtrapolateLeft);
        return output;
    }

    /// <summary>
    /// Executes helper logic for Solve.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="extrapolate">The extrapolate parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long Solve(string input, Func<long[], long> extrapolate) =>
        input.Split("\n").Select(ParseNumbers).Select(extrapolate).Sum();

    /// <summary>
    /// Parses numbers.
    /// </summary>
    /// <param name="line">The line parameter.</param>
    /// <returns>Returns the computed value as <c>long[]</c>.</returns>
    private static long[] ParseNumbers(string line) =>
        line.Split(" ").Select(long.Parse).ToArray();

    // It's a common trick to zip a sequence with the skipped version of itself
    /// <summary>
    /// Executes helper logic for Diff.
    /// </summary>
    /// <param name="numbers">The numbers parameter.</param>
    /// <returns>Returns the computed value as <c>long[]</c>.</returns>
    private static long[] Diff(long[] numbers) =>
        numbers.Zip(numbers.Skip(1)).Select(p => p.Second - p.First).ToArray();

    // I went a bit further and recurse until there are no numbers left. It's
    // more compact this way and doesn't affect the runtime much.
    /// <summary>
    /// Executes helper logic for Extrapolate Right.
    /// </summary>
    /// <param name="numbers">The numbers parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long ExtrapolateRight(long[] numbers) =>
        !numbers.Any() ? 0 : ExtrapolateRight(Diff(numbers)) + numbers.Last();

    /// <summary>
    /// Executes helper logic for Extrapolate Left.
    /// </summary>
    /// <param name="numbers">The numbers parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long ExtrapolateLeft(long[] numbers) =>
        ExtrapolateRight(numbers.Reverse().ToArray());
}




