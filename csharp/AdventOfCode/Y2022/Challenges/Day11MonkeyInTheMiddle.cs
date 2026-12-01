using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2022.Challenges;

/// <summary>
/// Day 11 scenario: Monkey In The Middle.
/// This class implements Advent of Code 2022 Day 11 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 11: Monkey In The Middle")]
public class Day11MonkeyInTheMiddle
{
    private static int PartOneExpectedResult => 102399;
    private static long PartTwoExpectedResult => 23641658401;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2022", "Inputs", "Day11MonkeyInTheMiddle-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var monkeys = ParseMonkeys(Input);
        Run(20, monkeys, worryLevel => worryLevel / 3);

        var output = GetMonkeyBusinessLevel(monkeys);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var monkeys = ParseMonkeys(Input);
        var mod = monkeys.Aggregate(1, (mod, monkey) => mod * monkey.Mod);
        Run(10_000, monkeys, worryLevel => worryLevel % mod);

        var output = GetMonkeyBusinessLevel(monkeys);
        return output;
    }

    /// <summary>
    /// Parses monkeys.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>Monkey[]</c>.</returns>
    private static Monkey[] ParseMonkeys(string input)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        return input.Split("\n\n").Select(ParseMonkey).ToArray();
    }

    /// <summary>
    /// Parses monkey.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>Monkey</c>.</returns>
    private static Monkey ParseMonkey(string input)
    {
        var monkey = new Monkey();

        foreach (var line in input.Split("\n"))
        {
            var tryParse = LineParser(line);
            if (tryParse(@"Monkey (\d+)", out var arg))
            {
                // pass
            }
            else if (tryParse("Starting items: (.*)", out arg))
            {
                monkey.Items = new Queue<long>(arg.Split(", ").Select(long.Parse));
            }
            else if (tryParse(@"Operation: new = old \* old", out _))
            {
                monkey.Operation = old => old * old;
            }
            else if (tryParse(@"Operation: new = old \* (\d+)", out arg))
            {
                monkey.Operation = old => old * int.Parse(arg);
            }
            else if (tryParse(@"Operation: new = old \+ (\d+)", out arg))
            {
                monkey.Operation = old => old + int.Parse(arg);
            }
            else if (tryParse(@"Test: divisible by (\d+)", out arg))
            {
                monkey.Mod = int.Parse(arg);
            }
            else if (tryParse(@"If true: throw to monkey (\d+)", out arg))
            {
                monkey.PassToMonkeyIfDivides = int.Parse(arg);
            }
            else if (tryParse(@"If false: throw to monkey (\d+)", out arg))
            {
                monkey.PassToMonkeyOtherwise = int.Parse(arg);
            }
            else
            {
                throw new ArgumentException(line);
            }
        }

        return monkey;
    }

    /// <summary>
    /// Gets monkey Business Level.
    /// </summary>
    /// <param name="monkeys">The monkeys parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long GetMonkeyBusinessLevel(IEnumerable<Monkey> monkeys) =>
        monkeys
            .OrderByDescending(monkey => monkey.InspectedItems)
            .Take(2)
            .Aggregate(1L, (res, monkey) => res * monkey.InspectedItems);

    /// <summary>
    /// Runs this helper operation.
    /// </summary>
    /// <param name="rounds">The rounds parameter.</param>
    /// <param name="monkeys">The monkeys parameter.</param>
    /// <param name="long">The long parameter.</param>
    /// <param name="updateWorryLevel">The updateWorryLevel parameter.</param>
    private static void Run(int rounds, Monkey[] monkeys, Func<long, long> updateWorryLevel)
    {
        for (var i = 0; i < rounds; i++)
        {
            foreach (var monkey in monkeys)
            {
                while (monkey.Items.Any())
                {
                    monkey.InspectedItems++;

                    var item = monkey.Items.Dequeue();
                    item = monkey.Operation(item);
                    item = updateWorryLevel(item);

                    var targetMonkey = item % monkey.Mod == 0 ? monkey.PassToMonkeyIfDivides : monkey.PassToMonkeyOtherwise;

                    monkeys[targetMonkey].Items.Enqueue(item);
                }
            }
        }
    }

    private class Monkey
    {
        public Queue<long> Items;
        public Func<long, long> Operation;
        public int InspectedItems;
        public int Mod;
        public int PassToMonkeyIfDivides, PassToMonkeyOtherwise;
    }

    // converts a line into a tryParse-style parser function
    /// <summary>
    /// Executes helper logic for Line Parser.
    /// </summary>
    /// <param name="line">The line parameter.</param>
    /// <returns>Returns the computed value as <c>TryParse</c>.</returns>
    private static TryParse LineParser(string line)
    {
        bool Match(string pattern, out string arg)
        {
            var matchResult = Regex.Match(line, pattern);
            if (matchResult.Success)
            {
                arg = matchResult.Groups[matchResult.Groups.Count - 1].Value;
                return true;
            }
            else
            {
                arg = "";
                return false;
            }
        }

        return Match;
    }

    private delegate bool TryParse(string pattern, out string arg);
}




