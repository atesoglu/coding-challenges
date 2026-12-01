using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2019.Challenges;

/// <summary>
/// Day 1 scenario: The Tyranny Of The Rocket Equation.
/// This class implements Advent of Code 2019 Day 1 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 1: The Tyranny Of The Rocket Equation")]
public class Day01TheTyrannyOfTheRocketEquation
{
    private static int PartOneExpectedResult => 3488702;
    private static int PartTwoExpectedResult => 5230169;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2019", "Inputs", "Day01TheTyrannyOfTheRocketEquation-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Solve(Input, false);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Solve(Input, true);
        return output;
    }


    /// <summary>
    /// Executes helper logic for Solve.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="recursive">The recursive parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int Solve(string input, bool recursive)
    {
        var weights = new Queue<int>(input.Split("\n").Select(x => int.Parse(x)));
        var res = 0;
        while (weights.Any())
        {
            var weight = weights.Dequeue();
            var fuel = (int)(Math.Floor(weight / 3.0) - 2);
            if (fuel > 0)
            {
                if (recursive)
                {
                    weights.Enqueue(fuel);
                }

                res += fuel;
            }
        }

        return res;
    }
}




