using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2017.Challenges;

/// <summary>
/// Day 1 scenario: Inverse Captcha.
/// This class implements Advent of Code 2017 Day 1 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 1: Inverse Captcha")]
public class Day01InverseCaptcha
{
    private static int PartOneExpectedResult => 1216;
    private static int PartTwoExpectedResult => 1072;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2017", "Inputs", "Day01InverseCaptcha-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = InverseCaptcha(Input, 1);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = InverseCaptcha(Input, Input.Length / 2);
        return output;
    }


    /// <summary>
    /// Executes helper logic for Inverse Captcha.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="skip">The skip parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int InverseCaptcha(string input, int skip)
    {
        return (
            from i in Enumerable.Range(0, input.Length)
            where input[i] == input[(i + skip) % input.Length]
            select int.Parse(input[i].ToString())
        ).Sum();
    }
}




