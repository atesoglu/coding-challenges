using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2016.Challenges;

/// <summary>
/// Day 9 scenario: Explosives In Cyberspace.
/// This class implements Advent of Code 2016 Day 9 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 9: Explosives In Cyberspace")]
public class Day09ExplosivesInCyberspace
{
    private static long PartOneExpectedResult => 150914;
    private static long PartTwoExpectedResult => 11052855125;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2016", "Inputs", "Day09ExplosivesInCyberspace-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var output = Expand(Input, 0, Input.Length, false);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var output = Expand(Input, 0, Input.Length, true);
        return output;
    }

    /// <summary>
    /// Expands this helper operation.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="i">The i parameter.</param>
    /// <param name="lim">The lim parameter.</param>
    /// <param name="recursive">The recursive parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long Expand(string input, int i, int lim, bool recursive)
    {
        var res = 0L;
        while (i < lim)
        {
            if (input[i] == '(')
            {
                var j = input.IndexOf(')', i + 1);
                var markerMatch = Regex.Match(input.Substring(i + 1, j - i - 1), @"(\d+)x(\d+)");
                var length = int.Parse(markerMatch.Groups[1].Value);
                var mul = int.Parse(markerMatch.Groups[2].Value);
                res += recursive ? Expand(input, j + 1, j + length + 1, recursive) * mul : length * mul;
                i = j + length + 1;
            }
            else
            {
                res++;
                i++;
            }
        }

        return res;
    }
}



