using System.ComponentModel;
using System.Text;
using Cache = System.Collections.Concurrent.ConcurrentDictionary<(string, int), long>;

namespace AdventOfCode.Y2024.Challenges;

/// <summary>
/// Day 11 scenario: Plutonian Pebbles.
/// This class implements Advent of Code 2024 Day 11 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 11: Plutonian Pebbles")]
public class Day11PlutonianPebbles
{
    private static long PartOneExpectedResult => 218079;
    private static long PartTwoExpectedResult => 259755538429618;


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


    private static readonly string Input = File.ReadAllText(Path.Combine("Y2024", "Inputs", "Day11PlutonianPebbles-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var output = CalculateStoneCount(Input, 25);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var output = CalculateStoneCount(Input, 75);
        return output;
    }

    /// <summary>
    /// Calculates stone Count.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="blinks">The blinks parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long CalculateStoneCount(string input, int blinks)
    {
        var cache = new Cache();
        return input.Split(" ").Sum(number => EvaluateEngraving(long.Parse(number), blinks, cache));
    }

    /// <summary>
    /// Executes helper logic for Evaluate Engraving.
    /// </summary>
    /// <param name="number">The number parameter.</param>
    /// <param name="blinks">The blinks parameter.</param>
    /// <param name="cache">The cache parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long EvaluateEngraving(long number, int blinks, Cache cache) =>
        cache.GetOrAdd((number.ToString(), blinks), key =>
            key switch
            {
                (_, 0) => 1,

                ("0", _) =>
                    EvaluateEngraving(1, blinks - 1, cache),

                (var stringValue, _) when stringValue.Length % 2 == 0 =>
                    EvaluateEngraving(long.Parse(stringValue[0..(stringValue.Length / 2)]), blinks - 1, cache) +
                    EvaluateEngraving(long.Parse(stringValue[(stringValue.Length / 2)..]), blinks - 1, cache),

                _ =>
                    EvaluateEngraving(2024 * number, blinks - 1, cache)
            }
        );
}




