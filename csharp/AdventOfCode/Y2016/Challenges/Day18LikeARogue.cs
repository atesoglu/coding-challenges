using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2016.Challenges;

/// <summary>
/// Day 18 scenario: Like A Rogue.
/// This class implements Advent of Code 2016 Day 18 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 18: Like A Rogue")]
public class Day18LikeARogue
{
    private static int PartOneExpectedResult => 1982;
    private static int PartTwoExpectedResult => 20005203;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2016", "Inputs", "Day18LikeARogue-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = SafeCount(Input, 40);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = SafeCount(Input, 400000);
        return output;
    }


    /// <summary>
    /// Executes helper logic for Safe Count.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="lines">The lines parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int SafeCount(string input, int lines)
    {
        var rowPrev = input;
        var safeCount = rowPrev.Count(ch => ch == '.');
        for (var i = 0; i < lines - 1; i++)
        {
            var builder = new StringBuilder();
            for (var j = 0; j < rowPrev.Length; j++)
            {
                var leftTrap = j != 0 && rowPrev[j - 1] == '^';
                var centerTrap = rowPrev[j] == '^';
                var rightTrap = j != rowPrev.Length - 1 && rowPrev[j + 1] == '^';

                var trap =
                        (leftTrap && centerTrap && !rightTrap) ||
                        (!leftTrap && centerTrap && rightTrap) ||
                        (leftTrap && !centerTrap && !rightTrap) ||
                        (!leftTrap && !centerTrap && rightTrap)
                    ;
                builder.Append(trap ? '^' : '.');
            }

            rowPrev = builder.ToString();
            safeCount += rowPrev.Count(ch => ch == '.');
        }

        return safeCount;
    }
}




