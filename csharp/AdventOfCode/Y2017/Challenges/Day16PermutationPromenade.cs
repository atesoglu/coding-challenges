using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2017.Challenges;

/// <summary>
/// Day 16 scenario: Permutation Promenade.
/// This class implements Advent of Code 2017 Day 16 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 16: Permutation Promenade")]
public class Day16PermutationPromenade
{
    private static string PartOneExpectedResult => "kpbodeajhlicngmf";

    private static string PartTwoExpectedResult => "ahgpjdkcbfmneloi";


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2017", "Inputs", "Day16PermutationPromenade-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>string</c>.</returns>
    private static string ExecutePartOne()
    {
        var output = ParseStep(Input)("abcdefghijklmnop");
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>string</c>.</returns>
    private static string ExecutePartTwo()
    {
        var step = ParseStep(Input);
        var startState = "abcdefghijklmnop";

        var mod = Mod(step, startState);

        var state = startState;
        for (var i = 0; i < 1000000000 % mod; i++)
        {
            state = step(state);
        }

        var output = state;
        return output;
    }


    /// <summary>
    /// Executes helper logic for Mod.
    /// </summary>
    /// <param name="string">The string parameter.</param>
    /// <param name="step">The step parameter.</param>
    /// <param name="startState">The startState parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int Mod(Func<string, string> step, string startState)
    {
        var state = startState;
        for (var i = 0;; i++)
        {
            state = step(state);
            if (startState == state)
            {
                return i + 1;
            }
        }
    }

    /// <summary>
    /// Parses step.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>Func<string, string></c>.</returns>
    private static Func<string, string> ParseStep(string input)
    {
        var moves = (
            from stm in input.Split(',')
            select
                ParseMove(stm, "s([0-9]+)", captures =>
                {
                    var spinSize = int.Parse(captures[0]);
                    return (order) => { return order.Skip(order.Count - spinSize).Concat(order.Take(order.Count - spinSize)).ToList(); };
                }) ??
                ParseMove(stm, "x([0-9]+)/([0-9]+)", captures =>
                {
                    var idx1 = int.Parse(captures[0]);
                    var idx2 = int.Parse(captures[1]);
                    return (order) =>
                    {
                        (order[idx1], order[idx2]) = (order[idx2], order[idx1]);
                        return order;
                    };
                }) ??
                ParseMove(stm, "p([a-z])/([a-z])", captures =>
                {
                    var (c1, c2) = (captures[0].Single(), captures[1].Single());
                    return order =>
                    {
                        var (idx1, idx2) = (order.IndexOf(c1), order.IndexOf(c2));
                        order[idx1] = c2;
                        order[idx2] = c1;
                        return order;
                    };
                }) ??
                throw new Exception("Cannot parse " + stm)
        ).ToArray();

        return startOrder =>
        {
            var order = startOrder.ToList();
            foreach (var move in moves)
            {
                order = move(order);
            }

            return string.Join("", order);
        };
    }

    /// <summary>
    /// Parses move.
    /// </summary>
    /// <param name="stm">The stm parameter.</param>
    /// <param name="pattern">The pattern parameter.</param>
    /// <param name="parser">The parser parameter.</param>
    /// <returns>Returns the computed value as <c>Func<List<char>, List<char>></c>.</returns>
    private static Func<List<char>, List<char>> ParseMove(string stm, string pattern, Func<string[], Func<List<char>, List<char>>> parser)
    {
        var match = Regex.Match(stm, pattern);
        if (match.Success)
        {
            return parser(match.Groups.Cast<Group>().Skip(1).Select(group => group.Value).ToArray());
        }
        else
        {
            return null;
        }
    }
}




