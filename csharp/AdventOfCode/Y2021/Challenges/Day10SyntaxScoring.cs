using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2021.Challenges;

/// <summary>
/// Day 10 scenario: Syntax Scoring.
/// This class implements Advent of Code 2021 Day 10 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 10: Syntax Scoring")]
public class Day10SyntaxScoring
{
    private static int PartOneExpectedResult => 345441;
    private static long PartTwoExpectedResult => 3235371166;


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


    private static readonly string Input = File.ReadAllText(Path.Combine("Y2021", "Inputs", "Day10SyntaxScoring-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var output = GetScores(Input, getSyntaxErrorScore: true).Sum();
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var output = Median(GetScores(Input, getSyntaxErrorScore: false));
        return output;
    }


    /// <summary>
    /// Executes helper logic for Median.
    /// </summary>
    /// <param name="items">The items parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long Median(IEnumerable<long> items) =>
        items.OrderBy(x => x).ElementAt(items.Count() / 2);

    /// <summary>
    /// Gets scores.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="getSyntaxErrorScore">The getSyntaxErrorScore parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<long></c>.</returns>
    private static IEnumerable<long> GetScores(string input, bool getSyntaxErrorScore) =>
        input.Split("\n").Select(line => GetScore(line, getSyntaxErrorScore)).Where(score => score > 0);

    /// <summary>
    /// Gets score.
    /// </summary>
    /// <param name="line">The line parameter.</param>
    /// <param name="getSyntaxErrorScore">The getSyntaxErrorScore parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long GetScore(string line, bool getSyntaxErrorScore)
    {
        // standard stack based approach
        var stack = new Stack<char>();

        foreach (var ch in line)
        {
            switch ((stack.FirstOrDefault(), ch))
            {
                // matching closing parenthesis:
                case ('(', ')'): stack.Pop(); break;
                case ('[', ']'): stack.Pop(); break;
                case ('{', '}'): stack.Pop(); break;
                case ('<', '>'): stack.Pop(); break;
                // return early if syntax error found:
                case (_, ')'): return getSyntaxErrorScore ? 3 : 0;
                case (_, ']'): return getSyntaxErrorScore ? 57 : 0;
                case (_, '}'): return getSyntaxErrorScore ? 1197 : 0;
                case (_, '>'): return getSyntaxErrorScore ? 25137 : 0;
                // otherwise, it's an opening parenthesis:
                case (_, _): stack.Push(ch); break;
            }
        }

        if (getSyntaxErrorScore)
        {
            return 0;
        }
        else
        {
            return stack
                .Select(item => 1 + "([{<".IndexOf(item)) // convert chars to digits
                .Aggregate(0L, (acc, item) => acc * 5 + item); // get base 5 number
        }
    }
}




