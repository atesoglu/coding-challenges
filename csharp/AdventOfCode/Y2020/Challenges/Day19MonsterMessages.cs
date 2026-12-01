using System.ComponentModel;
using System.Text;
using Parser = System.Func<string, System.Collections.Generic.IEnumerable<string>>;

namespace AdventOfCode.Y2020.Challenges;

/// <summary>
/// Day 19 scenario: Monster Messages.
/// This class implements Advent of Code 2020 Day 19 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 19: Monster Messages")]
public class Day19MonsterMessages
{
    private static int PartOneExpectedResult => 222;
    private static int PartTwoExpectedResult => 339;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2020", "Inputs", "Day19MonsterMessages-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Solve(Input, true);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Solve(Input, false);
        return output;
    }


    /// <summary>
    /// Executes helper logic for Solve.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="part1">The part1 parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int Solve(string input, bool part1)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        var blocks = (
            from block in input.Split("\n\n")
            select block.Split("\n")
        ).ToArray();

        var rules = new Dictionary<int, string>(
            from line in blocks[0]
            let parts = line.Split(": ")
            let index = int.Parse(parts[0])
            let rule = parts[1]
            select
                new KeyValuePair<int, string>(index, rule)
        );

        if (!part1)
        {
            rules[8] = "42 | 42 8";
            rules[11] = "42 31 | 42 11 31";
        }

        // a parser will process some prefix of the input and return the possible remainders (nothing in case of error).
        var parsers = new Dictionary<int, Parser>();

        Parser GetParser(int index)
        {
            if (!parsers.ContainsKey(index))
            {
                parsers[index] = (input) => GetParser(index)(input); //avoid stack overflows in case of recursion in the grammar

                parsers[index] =
                    Alt(
                        from sequence in rules[index].Split(" | ")
                        select
                            Seq(
                                from item in sequence.Split(" ")
                                select
                                    int.TryParse(item, out var i) ? GetParser(i) : Literal(item.Trim('"'))
                            )
                    );
            }

            return parsers[index];
        }

        var parser = GetParser(0);
        return blocks[1].Count(data => parser(data).Any(remainingText => remainingText == ""));
    }

    // Parser combinators
    /// <summary>
    /// Executes helper logic for Literal.
    /// </summary>
    /// <param name="text">The text parameter.</param>
    /// <returns>Returns the computed value as <c>Parser</c>.</returns>
    private static Parser Literal(string text) =>
        input => input.StartsWith(text) ? new[] { input.Substring(text.Length) } : new string[0];

    /// <summary>
    /// Executes helper logic for Seq.
    /// </summary>
    /// <param name="parsers">The parsers parameter.</param>
    /// <returns>Returns the computed value as <c>Parser</c>.</returns>
    private static Parser Seq(IEnumerable<Parser> parsers)
    {
        if (parsers.Count() == 1)
        {
            return parsers.Single();
        }

        var parseHead = parsers.First();
        var parseTail = Seq(parsers.Skip(1));

        return input =>
            from tail in parseHead(input)
            from rest in parseTail(tail)
            select rest;
    }

    /// <summary>
    /// Executes helper logic for Alt.
    /// </summary>
    /// <param name="parsers">The parsers parameter.</param>
    /// <returns>Returns the computed value as <c>Parser</c>.</returns>
    private static Parser Alt(IEnumerable<Parser> parsers)
    {
        if (parsers.Count() == 1)
        {
            return parsers.Single();
        }

        var arr = parsers.ToArray(); // don't recalc the enumerable in the parse phase
        return input =>
            from parser in arr
            from rest in parser(input)
            select rest;
    }
}




