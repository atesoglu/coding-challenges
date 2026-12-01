using System.ComponentModel;
using System.Text;
using Cache = System.Collections.Concurrent.ConcurrentDictionary<string, long>;

namespace AdventOfCode.Y2024.Challenges;

/// <summary>
/// Day 19 scenario: Linen Layout.
/// This class implements Advent of Code 2024 Day 19 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 19: Linen Layout")]
public class Day19LinenLayout
{
    private static int PartOneExpectedResult => 236;
    private static long PartTwoExpectedResult => 643685981770598;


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


    private static readonly string Input = File.ReadAllText(Path.Combine("Y2024", "Inputs", "Day19LinenLayout-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = CalculateMatchCounts(Input).Count(count => count != 0);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var output = CalculateMatchCounts(Input).Sum();
        return output;
    }

    /// <summary>
    /// Calculates match Counts.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<long></c>.</returns>
    private static IEnumerable<long> CalculateMatchCounts(string input)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        var blocks = input.Split("\n\n");
        var towelPieces = blocks[0].Split(", ");
        return
            from pattern in blocks[1].Split("\n")
            select CountPatternMatches(towelPieces, pattern, new Cache());
    }

    /// <summary>
    /// Counts pattern Matches.
    /// </summary>
    /// <param name="towelPieces">The towelPieces parameter.</param>
    /// <param name="pattern">The pattern parameter.</param>
    /// <param name="cache">The cache parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long CountPatternMatches(string[] towelPieces, string pattern, Cache cache) =>
        cache.GetOrAdd(pattern, (pattern) =>
            pattern switch
            {
                "" => 1,
                _ => towelPieces
                    .Where(pattern.StartsWith)
                    .Sum(towel => CountPatternMatches(towelPieces, pattern[towel.Length..], cache))
            }
        );
}



