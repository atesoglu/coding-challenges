using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2020.Challenges;

/// <summary>
/// Day 2 scenario: Password Philosophy.
/// This class implements Advent of Code 2020 Day 2 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 2: Password Philosophy")]
public class Day02PasswordPhilosophy
{
    private static int PartOneExpectedResult => 465;
    private static int PartTwoExpectedResult => 294;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2020", "Inputs", "Day02PasswordPhilosophy-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = ValidCount(Input, (PasswordEntry entry) =>
        {
            var count = entry.Password.Count(ch => ch == entry.Ch);
            return entry.A <= count && count <= entry.B;
        });
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = ValidCount(Input, (PasswordEntry entry) => (entry.Password[entry.A - 1] == entry.Ch) ^ (entry.Password[entry.B - 1] == entry.Ch));
        return output;
    }


    /// <summary>
    /// Executes helper logic for Valid Count.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="PasswordEntry">The PasswordEntry parameter.</param>
    /// <param name="isValid">The isValid parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int ValidCount(string input, Func<PasswordEntry, bool> isValid) =>
        input
            .Split("\n")
            .Select(line =>
            {
                var parts = line.Split(' ');
                var range = parts[0].Split('-').Select(int.Parse).ToArray();
                var requiredChar = parts[1][0];
                return new PasswordEntry(range[0], range[1], requiredChar, parts[2]);
            })
            .Count(isValid);
}

internal record PasswordEntry(int A, int B, char Ch, string Password);




