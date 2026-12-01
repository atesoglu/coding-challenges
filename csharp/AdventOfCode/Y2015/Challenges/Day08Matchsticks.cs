using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2015.Challenges;

/// <summary>
/// Day 8 scenario: compare string literal code length with in-memory and re-encoded lengths.
/// Part 1 computes code-minus-memory total; Part 2 computes encoded-minus-code total.
/// </summary>
[DisplayName("Day 8: Matchsticks")]
public class Day08Matchsticks
{
    private static int PartOneExpectedResult => 1333;
    private static int PartTwoExpectedResult => 2046;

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

    private static readonly IEnumerable<string> Lines;

    static Day08Matchsticks()
    {
        Lines = File.ReadAllLines(Path.Combine("Y2015", "Inputs", "Day08Matchsticks-input.txt"), Encoding.UTF8);
    }

    /// <summary>
    /// Calculates the total difference between the lengths of string literals
    /// and their corresponding in-memory representations for the input lines.
    /// </summary>
    /// <returns>
    /// The accumulated difference between the code length of each string literal
    /// and the in-memory length of the corresponding unescaped string.
    /// </returns>
    private static int ExecutePartOne()
    {
        var output = 0;
        foreach (var line in Lines)
        {
            var unescapedLine = Regex.Unescape(line.Substring(1, line.Length - 2));
            output += line.Length - unescapedLine.Length;
        }

        return output;
    }

    /// <summary>
    /// Calculates the total difference between the encoded lengths of string literals
    /// and their corresponding code lengths for the input lines.
    /// </summary>
    /// <returns>
    /// The accumulated difference between the length of each encoded string literal
    /// and the code length of the corresponding original string.
    /// </returns>
    private static int ExecutePartTwo()
    {
        var output = 0;
        foreach (var line in Lines)
        {
            var escapedLine = "\"" + line.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
            output += escapedLine.Length - line.Length;
        }

        return output;
    }
}