using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2020.Challenges;

/// <summary>
/// Day 18 scenario: Operation Order.
/// This class implements Advent of Code 2020 Day 18 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 18: Operation Order")]
public class Day18OperationOrder
{
    private static long PartOneExpectedResult => 464478013511;
    private static long PartTwoExpectedResult => 85660197232452;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2020", "Inputs", "Day18OperationOrder-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var output = Solve(Input, true);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var output = Solve(Input, false);
        return output;
    }

    /// <summary>
    /// Executes helper logic for Solve.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="part1">The part1 parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long Solve(string input, bool part1)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        var sum = 0L;
        foreach (var line in input.Split("\n"))
        {
            // https://en.wikipedia.org/wiki/Shunting-yard_algorithm

            var opStack = new Stack<char>();
            var valStack = new Stack<long>();

            void EvalUntil(string ops)
            {
                while (!ops.Contains(opStack.Peek()))
                {
                    if (opStack.Pop() == '+')
                    {
                        valStack.Push(valStack.Pop() + valStack.Pop());
                    }
                    else
                    {
                        valStack.Push(valStack.Pop() * valStack.Pop());
                    }
                }
            }

            opStack.Push('(');

            foreach (var ch in line)
            {
                switch (ch)
                {
                    case ' ':
                        break;
                    case '*':
                        EvalUntil("(");
                        opStack.Push('*');
                        break;
                    case '+':
                        EvalUntil(part1 ? "(" : "(*");
                        opStack.Push('+');
                        break;
                    case '(':
                        opStack.Push('(');
                        break;
                    case ')':
                        EvalUntil("(");
                        opStack.Pop();
                        break;
                    default:
                        valStack.Push(long.Parse(ch.ToString()));
                        break;
                }
            }

            EvalUntil("(");

            sum += valStack.Single();
        }

        return sum;
    }
}




