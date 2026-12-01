using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2024.Challenges;

/// <summary>
/// Day 25 scenario: Code Chronicle.
/// This class implements Advent of Code 2024 Day 25 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 25: Code Chronicle")]
public class Day25CodeChronicle
{
    private static int PartOneExpectedResult => 3317;


    [Fact]
    public void VerifyPartOneResult()
    {
        var actual = ExecutePartOne();
        Assert.Equal(PartOneExpectedResult, actual);
    }

    //------------------------------------- Solution -------------------------------------//

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2024", "Inputs", "Day25CodeChronicle-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var patterns = string.Join("\n", Lines).Split("\n\n").Select(block => block.Split("\n"));
        var keys = patterns.Where(pattern => pattern[0][0] == '.').Select(ParsePattern).ToList();
        var locks = patterns.Where(pattern => pattern[0][0] == '#').Select(ParsePattern).ToList();


        var output = keys.Sum(keyPattern => locks.Count(lockPattern => Match(lockPattern, keyPattern)));
        return output;
    }

    private static bool Match(int[] keyPattern, int[] lockPattern) => Enumerable.Range(0, keyPattern.Length).All(i => keyPattern[i] + lockPattern[i] <= 7);

    private static int[] ParsePattern(string[] lines) => Enumerable.Range(0, lines[0].Length).Select(columnIndex => Enumerable.Range(0, lines.Length).Count(rowIndex => lines[rowIndex][columnIndex] == '#')).ToArray();
}


