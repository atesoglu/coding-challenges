using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2017.Challenges;

/// <summary>
/// Day 9 scenario: Stream Processing.
/// This class implements Advent of Code 2017 Day 9 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 9: Stream Processing")]
public class Day09StreamProcessing
{
    private static int PartOneExpectedResult => 11898;
    private static int PartTwoExpectedResult => 5601;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2017", "Inputs", "Day09StreamProcessing-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = BlockScores(Input).Sum();
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Classify(Input).Where((x) => x.garbage).Count();
        return output;
    }

    /// <summary>
    /// Executes helper logic for Block Scores.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<int></c>.</returns>
    private static IEnumerable<int> BlockScores(string input)
    {
        var score = 0;
        foreach (var currentChar in Classify(input).Where((x) => !x.garbage).Select(x => x.character))
        {
            if (currentChar == '}')
            {
                score--;
            }
            else if (currentChar == '{')
            {
                score++;
                yield return score;
            }
        }
    }

    /// <summary>
    /// Executes helper logic for Classify.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<(char character, bool garbage)></c>.</returns>
    private static IEnumerable<(char character, bool garbage)> Classify(string input)
    {
        var skip = false;
        var garbage = false;
        foreach (var ch in input)
        {
            if (garbage)
            {
                if (skip)
                {
                    skip = false;
                }
                else
                {
                    if (ch == '>')
                    {
                        garbage = false;
                    }
                    else if (ch == '!')
                    {
                        skip = true;
                    }
                    else
                    {
                        yield return (ch, garbage);
                    }
                }
            }
            else
            {
                if (ch == '<')
                {
                    garbage = true;
                }
                else
                {
                    yield return (ch, garbage);
                }
            }
        }
    }
}




