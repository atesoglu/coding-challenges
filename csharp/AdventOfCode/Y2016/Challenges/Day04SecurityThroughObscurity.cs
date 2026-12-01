using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2016.Challenges;

/// <summary>
/// Day 4 scenario: Security Through Obscurity.
/// This class implements Advent of Code 2016 Day 4 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 4: Security Through Obscurity")]
public class Day04SecurityThroughObscurity
{
    private static int PartOneExpectedResult => 137896;
    private static int PartTwoExpectedResult => 501;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2016", "Inputs", "Day04SecurityThroughObscurity-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = (
            from i in Parse(Input)
            let name = i.name.Replace("-", "")
            let computedChecksum = string.Join("", (from ch in name group ch by ch into g orderby -g.Count(), g.Key select g.Key).Take(5))
            where computedChecksum == i.checksum
            select i.sectorid
        ).Sum();
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = (
            from i in Parse(Input)
            let name = string.Join("", from ch in i.name select ch == '-' ? ' ' : (char)('a' + (ch - 'a' + i.sectorid) % 26))
            where name.Contains("northpole")
            select i.sectorid
        ).Single();
        return output;
    }

    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<(string name, int sectorid, string checksum)></c>.</returns>
    private static IEnumerable<(string name, int sectorid, string checksum)> Parse(string input)
    {
        var parser = new Regex(@"([^\d]+)\-(\d+)\[(.*)\]");

        return from line in input.Split('\n')
            let match = parser.Match(line)
            select (match.Groups[1].Value, int.Parse(match.Groups[2].Value), match.Groups[3].Value);
    }
}




