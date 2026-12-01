using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2023.Challenges;

/// <summary>
/// Day 1 scenario: Trebuchet.
/// This class implements Advent of Code 2023 Day 1 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 1: Trebuchet")]
public class Day01Trebuchet
{
    private static int PartOneExpectedResult => 54667;
    private static int PartTwoExpectedResult => 54203;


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

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2023", "Inputs", "Day01Trebuchet-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = CalculateCalibrationSum(Lines, @"\d");
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = CalculateCalibrationSum(Lines, @"\d|one|two|three|four|five|six|seven|eight|nine");
        return output;
    }

    private static int CalculateCalibrationSum(IEnumerable<string> lines, string pattern) => (
        from line in lines
        let first = Regex.Match(line, pattern)
        let last = Regex.Match(line, pattern, RegexOptions.RightToLeft)
        select ParseToken(first.Value) * 10 + ParseToken(last.Value)
    ).Sum();

    private static int ParseToken(string token) => token switch
    {
        "one" => 1,
        "two" => 2,
        "three" => 3,
        "four" => 4,
        "five" => 5,
        "six" => 6,
        "seven" => 7,
        "eight" => 8,
        "nine" => 9,
        var digits => int.Parse(digits)
    };
}


