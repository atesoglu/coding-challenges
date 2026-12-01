using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2018.Challenges;

/// <summary>
/// Day 5 scenario: Alchemical Reduction.
/// This class implements Advent of Code 2018 Day 5 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 5: Alchemical Reduction")]
public class Day05AlchemicalReduction
{
    private static int PartOneExpectedResult => 9822;
    private static int PartTwoExpectedResult => 5726;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2018", "Inputs", "Day05AlchemicalReduction-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = React(Input);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = (from ch in "abcdefghijklmnopqrstuvwxyz" select React(Input, ch)).Min();
        return output;
    }

    /// <summary>
    /// Executes helper logic for React.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="null">The null parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int React(string input, char? skip = null)
    {
        var stack = new Stack<char>();

        foreach (var ch in input)
        {
            if (skip.HasValue && char.ToLowerInvariant(ch) == skip.Value)
                continue;

            if (stack.Count > 0)
            {
                var top = stack.Peek();
                if (char.ToLowerInvariant(ch) == char.ToLowerInvariant(top) &&
                    ch != top)
                {
                    stack.Pop();
                    continue;
                }
            }

            stack.Push(ch);
        }

        return stack.Count;
    }
}




