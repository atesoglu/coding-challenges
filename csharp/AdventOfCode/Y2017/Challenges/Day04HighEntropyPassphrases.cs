using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2017.Challenges;

/// <summary>
/// Day 4 scenario: High Entropy Passphrases.
/// This class implements Advent of Code 2017 Day 4 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 4: High Entropy Passphrases")]
public class Day04HighEntropyPassphrases
{
    private static int PartOneExpectedResult => 451;
    private static int PartTwoExpectedResult => 223;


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

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2017", "Inputs", "Day04HighEntropyPassphrases-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = ValidLineCount(word => word);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = ValidLineCount(word => string.Concat(word.OrderBy(ch => ch)));
        return output;
    }


    private static int ValidLineCount(Func<string, string> normalizer) => Lines.Count(line => IsValidLine(line.Split(' '), normalizer));

    private static bool IsValidLine(string[] words, Func<string, string> normalizer) => words.Select(normalizer).Distinct().Count() == words.Length;
}


