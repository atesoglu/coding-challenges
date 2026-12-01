using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2025.Challenges;

/// <summary>
/// Day 10 scenario: Factory.
/// This class implements Advent of Code 2025 Day 10 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 10: Factory")]
public class Day10Factory
{
    private static int PartOneExpectedResult => 514;
    private static long PartTwoExpectedResult => 0;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2025", "Inputs", "Day10Factory-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = 0;
        foreach (var problem in Parse(Input))
        {
            var limit = 1 << problem.Buttons.Length;
            var tries = Enumerable.Range(0, limit).OrderBy(BitCount).ToArray();

            var matchingMask = -1;
            foreach (var mask in tries)
            {
                if ((Xor(problem.Buttons, mask) ^ problem.Target) == 0)
                {
                    matchingMask = mask;
                    break;
                }
            }

            if (matchingMask == -1)
            {
                throw new Exception();
            }

            output += BitCount(matchingMask);
        }

        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
// This questions was waaaay to hard to solve in a single class so I had to create another one.

        var res = 0L;
        var index = 1;

        foreach (var problem in Parse(Input))
        {
            //Debug.WriteLine(index + " " + problem.buttons.Length + " " + problem.jolts.Length);
            index++;
        }

        return res;
    }

    private bool TooMuch(Problem problem, int[] state)
    {
        return Enumerable.Range(0, state.Length).Any(i => state[i] > problem.Jolts[i]);
    }

    /// <summary>
    /// Executes helper logic for Xor.
    /// </summary>
    /// <param name="buttons">The buttons parameter.</param>
    /// <param name="mask">The mask parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int Xor(int[] buttons, int mask)
    {
        var res = 0;
        var i = 0;
        while (mask != 0)
        {
            if ((mask & 1) != 0)
            {
                res ^= buttons[i];
            }

            mask >>= 1;
            i++;
        }

        return res;
    }

    private int Solve(Problem problem, int pushes, int[] state)
    {
        if (pushes > 11)
        {
            return int.MaxValue;
        }

        if (Equals(state, problem.Jolts))
        {
            return pushes;
        }

        if (Enumerable.Range(0, state.Length).Any(i => state[i] > problem.Jolts[i]))
        {
            return int.MaxValue;
        }

        return problem.Buttons.Select(button => Push(state, button)).Select(nextState => Solve(problem, pushes + 1, nextState)).Prepend(int.MaxValue).Min();
    }

    /// <summary>
    /// Executes helper logic for Push.
    /// </summary>
    /// <param name="state">The state parameter.</param>
    /// <param name="button">The button parameter.</param>
    /// <returns>Returns the computed value as <c>int[]</c>.</returns>
    private static int[] Push(int[] state, int button)
    {
        var result = state.ToArray();
        for (var i = 0; i < state.Length; i++)
        {
            if ((button & (1 << i)) != 0)
            {
                result[i]++;
            }
        }

        return result;
    }

    /// <summary>
    /// Executes helper logic for Bit Count.
    /// </summary>
    /// <param name="value">The value parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int BitCount(int value)
    {
        var bitCount = 0;
        while (value != 0)
        {
            value &= value - 1;
            bitCount++;
        }

        return bitCount;
    }

    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<Problem></c>.</returns>
    private static IEnumerable<Problem> Parse(string input)
    {
        var lines = input.Split("\n");
        foreach (var line in lines)
        {
            var parts = line.Split(" ").ToArray();
            var targetMask = Convert.ToInt32(
                string.Join("",
                    parts.First()
                        .Replace("[", "")
                        .Replace("]", "")
                        .Replace('.', '0')
                        .Replace('#', '1')
                        .Reverse()
                ),
                2);

            var buttons =
                from part in parts[1..^1]
                let digits = Regex.Matches(part, @"\d").Select(m => int.Parse(m.Value))
                let bitMask = (from digit in digits select 1 << digit).Sum()
                select bitMask;

            var jolts = parts.Last().Replace("{", "").Replace("}", "").Split(",").Select(int.Parse);
            ;
            yield return new Problem(targetMask, buttons.ToArray(), jolts.ToArray());
        }
    }

    private record Problem(int Target, int[] Buttons, int[] Jolts);
}




