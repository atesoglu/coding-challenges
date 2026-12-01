using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2019.Challenges;

/// <summary>
/// Day 4 scenario: Secure Container.
/// This class implements Advent of Code 2019 Day 4 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 4: Secure Container")]
public class Day04SecureContainer
{
    private static int PartOneExpectedResult => 966;
    private static int PartTwoExpectedResult => 628;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2019", "Inputs", "Day04SecureContainer-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Solve(Input, true);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Solve(Input, false);
        return output;
    }


    /// <summary>
    /// Executes helper logic for Solve.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="trippletsAllowed">The trippletsAllowed parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int Solve(string input, bool trippletsAllowed)
    {
        var args = input.Split("-").Select(int.Parse).ToArray();
        return (
            from i in Enumerable.Range(args[0], args[1] - args[0] + 1)
            where Ok(i.ToString(), trippletsAllowed)
            select i
        ).Count();
    }

    /// <summary>
    /// Executes helper logic for Ok.
    /// </summary>
    /// <param name="password">The password parameter.</param>
    /// <param name="trippletsAllowed">The trippletsAllowed parameter.</param>
    /// <returns>Returns the computed value as <c>bool</c>.</returns>
    private static bool Ok(string password, bool trippletsAllowed)
    {
        if (string.Join("", password.OrderBy(ch => ch)) != password)
        {
            return false;
        }

        return (
            from sequence in Split(password)
            where sequence.Length >= 2 && (trippletsAllowed || sequence.Length == 2)
            select sequence
        ).Any();
    }

    /// <summary>
    /// Executes helper logic for Split.
    /// </summary>
    /// <param name="text">The text parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<string></c>.</returns>
    private static IEnumerable<string> Split(string text)
    {
        var ich = 0;
        while (ich < text.Length)
        {
            var sequence = Regex.Match(text.Substring(ich), @$"[{text[ich]}]+").Value;
            yield return sequence;
            ich += sequence.Length;
        }
    }
}




