using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2024.Challenges;

/// <summary>
/// Day 3 scenario: Mull It Over.
/// This class implements Advent of Code 2024 Day 3 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 3: Mull It Over")]
public class Day03MullItOver
{
    private static int PartOneExpectedResult => 168539636;
    private static int PartTwoExpectedResult => 97529391;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2024", "Inputs", "Day03MullItOver-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var output = Solve(Input, @"mul\((\d{1,3}),(\d{1,3})\)");
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var output = Solve(Input, @"mul\((\d{1,3}),(\d{1,3})\)|don't\(\)|do\(\)");
        return output;
    }

    /// <summary>
    /// Executes helper logic for Solve.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="pattern">The pattern parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long Solve(string input, string pattern)
    {
        var matches = Regex.Matches(input, pattern, RegexOptions.Multiline);
        var enabled = true;
        long total = 0;

        foreach (Match match in matches)
        {
            var token = match.Value;
            if (token == "don't()")
            {
                enabled = false;
                continue;
            }

            if (token == "do()")
            {
                enabled = true;
                continue;
            }

            if (enabled)
            {
                var left = int.Parse(match.Groups[1].Value);
                var right = int.Parse(match.Groups[2].Value);
                total += left * right;
            }
        }

        return total;
    }
}




