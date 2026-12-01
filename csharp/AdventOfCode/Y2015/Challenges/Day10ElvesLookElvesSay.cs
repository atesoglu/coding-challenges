using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2015.Challenges;

/// <summary>
/// Day 10 scenario: repeatedly apply the look-and-say transform to a digit sequence.
/// Part 1 reports the length after 40 iterations; Part 2 reports the length after 50 iterations.
/// </summary>
[DisplayName("Day 10: Elves Look, Elves Say")]
public class Day10ElvesLookElvesSay
{
    private static int PartOneExpectedResult => 360154;
    private static int PartTwoExpectedResult => 5103798;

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

    private static readonly string Input;

    static Day10ElvesLookElvesSay()
    {
        Input = File.ReadAllText(Path.Combine("Y2015", "Inputs", "Day10ElvesLookElvesSay-input.txt"), Encoding.UTF8);
    }

    /// <summary>
    /// Executes the solution for part one of the Day 10 challenge, which involves
    /// processing the input through a "look-and-say" algorithm for a specified number of iterations
    /// and returning the length of the resulting string.
    /// </summary>
    /// <returns>The length of the resulting string after 40 iterations of the "look-and-say" process.</returns>
    private static int ExecutePartOne()
    {
        var output = LookAndSay(Input).Skip(39).First().Length;

        return output;
    }

    /// <summary>
    /// Executes the solution for part two of the Day 10 challenge, which involves
    /// applying the "look-and-say" algorithm to the input for a greater number of iterations
    /// when compared to part one and returning the length of the resulting string.
    /// </summary>
    /// <returns>The length of the resulting string after 50 iterations of the "look-and-say" process.</returns>
    private static int ExecutePartTwo()
    {
        var output = LookAndSay(Input).Skip(49).First().Length;

        return output;
    }

    /// <summary>
    /// Applies the "look-and-say" algorithm to the input string, generating a sequence of strings
    /// where each string describes the count and value of groups of consecutive identical characters
    /// from the previous string in the sequence.
    /// </summary>
    /// <param name="input">The initial string to which the "look-and-say" algorithm is applied.</param>
    /// <returns>An enumerable sequence of strings produced by applying the "look-and-say" algorithm iteratively.</returns>
    private static IEnumerable<string> LookAndSay(string input)
    {
        while (true)
        {
            var builder = new StringBuilder();
            var ich = 0;
            while (ich < input.Length)
            {
                if (ich < input.Length - 2 && input[ich] == input[ich + 1] && input[ich] == input[ich + 2])
                {
                    builder.Append('3');
                    builder.Append(input[ich]);
                    ich += 3;
                }
                else if (ich < input.Length - 1 && input[ich] == input[ich + 1])
                {
                    builder.Append('2');
                    builder.Append(input[ich]);
                    ich += 2;
                }
                else
                {
                    builder.Append('1');
                    builder.Append(input[ich]);
                    ich += 1;
                }
            }

            input = builder.ToString();
            yield return input;
        }
    }
}