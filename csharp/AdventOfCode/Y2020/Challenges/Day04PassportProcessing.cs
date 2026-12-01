using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2020.Challenges;

/// <summary>
/// Day 4 scenario: Passport Processing.
/// This class implements Advent of Code 2020 Day 4 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 4: Passport Processing")]
public class Day04PassportProcessing
{
    private static int PartOneExpectedResult => 233;
    private static int PartTwoExpectedResult => 111;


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

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2020", "Inputs", "Day04PassportProcessing-input.txt"), Encoding.UTF8);

    private static readonly Dictionary<string, string> Rxs = new Dictionary<string, string>()
    {
        { "byr", "19[2-9][0-9]|200[0-2]" },
        { "iyr", "201[0-9]|2020" },
        { "eyr", "202[0-9]|2030" },
        { "hgt", "1[5-8][0-9]cm|19[0-3]cm|59in|6[0-9]in|7[0-6]in" },
        { "hcl", "#[0-9a-f]{6}" },
        { "ecl", "amb|blu|brn|gry|grn|hzl|oth" },
        { "pid", "[0-9]{9}" },
    };
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = ValidCount(cred => Rxs.All(kvp => cred.ContainsKey(kvp.Key)));
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = ValidCount(cred => Rxs.All(kvp => cred.TryGetValue(kvp.Key, out var value) && Regex.IsMatch(value, "^(" + kvp.Value + ")$")));
        return output;
    }

    /// <summary>
    /// Executes helper logic for Valid Count.
    /// </summary>
    /// <param name="string">The string parameter.</param>
    /// <param name="isValid">The isValid parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int ValidCount(Func<Dictionary<string, string>, bool> isValid)
    {
        var passports = string.Join("\n", Lines)
            .Split("\n\n", StringSplitOptions.RemoveEmptyEntries) // split by blank lines
            .Select(block => block
                .Split([' ', '\n'], StringSplitOptions.RemoveEmptyEntries) // split fields
                .Select(part => part.Split(':'))
                .ToDictionary(parts => parts[0], parts => parts[1]));

        return passports.Count(isValid);
    }
}




