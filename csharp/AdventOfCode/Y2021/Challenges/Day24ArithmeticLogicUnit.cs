using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2021.Challenges;

/// <summary>
/// Day 24 scenario: Arithmetic Logic Unit.
/// This class implements Advent of Code 2021 Day 24 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 24: Arithmetic Logic Unit")]
public class Day24ArithmeticLogicUnit
{
    private static string PartOneExpectedResult => "49917929934999";

    private static string PartTwoExpectedResult => "11911316711816";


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2021", "Inputs", "Day24ArithmeticLogicUnit-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>string</c>.</returns>
    private static string ExecutePartOne()
    {
        var output = GetSerials(Input).max;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>string</c>.</returns>
    private static string ExecutePartTwo()
    {
        var output = GetSerials(Input).min;
        return output;
    }


    /// <summary>
    /// Gets serials.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>(string min, string max)</c>.</returns>
    private static (string min, string max) GetSerials(string input)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        var digits = Enumerable.Range(1, 9).ToArray();

        // The input has 14 code blocks, each dealing with one digit.
        // The blocks define 7 pairs of `a`, `b` digits and a `shift` between them.
        // The input is valid if for each pair the condition `a + shift = b` holds.
        var stmBlocks = input.Split("inp w\n")[1..];

        // Extracts the numeric argument of a statement:
        var getArgFromLine = (int iblock, Index iline) =>
            int.Parse(stmBlocks[iblock].Split('\n')[iline].Split(' ')[^1]);

        // A stack will contain the index of an `a` digit when we find its corresponding `b`.
        var stack = new Stack<int>();

        // We will fill up the result when `b` is found.
        var max = Enumerable.Repeat(int.MinValue, 14).ToArray();
        var min = Enumerable.Repeat(int.MaxValue, 14).ToArray();

        for (var j = 0; j < 14; j++)
        {
            if (stmBlocks[j].Contains("div z 1"))
            {
                // j points to an `a` digit.
                stack.Push(j);
            }
            else
            {
                // j points to a `b` digit. 

                // `a` is at i.
                var i = stack.Pop();

                // A part of shift is hidden in each of the two blocks:
                var shift = getArgFromLine(i, ^4) + getArgFromLine(j, 4);

                // Find the best a and b so that the equation holds
                foreach (var a in digits)
                {
                    var pairedDigit = a + shift;

                    if (digits.Contains(pairedDigit))
                    {
                        if (a > max[i])
                        {
                            (max[i], max[j]) = (a, pairedDigit);
                        }

                        if (a < min[i])
                        {
                            (min[i], min[j]) = (a, pairedDigit);
                        }
                    }
                }
            }
        }

        // That's all folks
        return (string.Join("", min), string.Join("", max));
    }
}



