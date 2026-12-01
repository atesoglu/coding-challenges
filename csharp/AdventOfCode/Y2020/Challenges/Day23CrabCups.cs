using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2020.Challenges;

/// <summary>
/// Day 23 scenario: Crab Cups.
/// This class implements Advent of Code 2020 Day 23 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 23: Crab Cups")]
public class Day23CrabCups
{
    private static string PartOneExpectedResult => "46978532";
    private static long PartTwoExpectedResult => 163035127721;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2020", "Inputs", "Day23CrabCups-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>string</c>.</returns>
    private static string ExecutePartOne()
    {
        var output = string.Join("", Solve(Input, 9, 100).Take(8));
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var labels = Solve(Input, 1000000, 10000000).Take(2).ToArray();
        var output = labels[0] * labels[1];
        return output;
    }

    /// <summary>
    /// Executes helper logic for Solve.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="maxLabel">The maxLabel parameter.</param>
    /// <param name="rotate">The rotate parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<long></c>.</returns>
    private static IEnumerable<long> Solve(string input, int maxLabel, int rotate)
    {
        var digits = input.Select(d => int.Parse(d.ToString())).ToArray();

        // A compact linked list representation. The cup's label can be used as the index into the array. 
        var next = Enumerable.Range(1, maxLabel + 1).ToArray();
        next[0] = -1; // not used

        for (var i = 0; i < digits.Length; i++)
        {
            next[digits[i]] = digits[(i + 1) % digits.Length];
        }

        if (maxLabel > input.Length)
        {
            next[maxLabel] = next[digits.Last()];
            next[digits.Last()] = input.Length + 1;
        }

        var current = digits.First();

        for (var i = 0; i < rotate; i++)
        {
            var removed1 = next[current];
            var removed2 = next[removed1];
            var removed3 = next[removed2];
            next[current] = next[removed3];

            // omg
            var destination = current;
            do destination = destination == 1 ? maxLabel : destination - 1;
            while (destination == removed1 || destination == removed2 || destination == removed3);

            next[removed3] = next[destination];
            next[destination] = removed1;
            current = next[current];
        }

        // return the labels starting from the first cup.
        var cup = next[1];
        while (true)
        {
            yield return cup;
            cup = next[cup];
        }
    }
}




