using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using Cache = System.Collections.Concurrent.ConcurrentDictionary<(char currentKey, char nextKey, int depth), long>;
using Keypad = System.Collections.Generic.Dictionary<AdventOfCode.Y2024.Challenges.Day21KeypadConundrum.Vec2, char>;

namespace AdventOfCode.Y2024.Challenges;

/// <summary>
/// Day 21 scenario: Keypad Conundrum.
/// This class implements Advent of Code 2024 Day 21 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 21: Keypad Conundrum")]
public class Day21KeypadConundrum
{
    private static long PartOneExpectedResult => 231564;
    private static long PartTwoExpectedResult => 281212077733592;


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

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2024", "Inputs", "Day21KeypadConundrum-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var output = CalculateTotalCost(Lines, 2);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var output = CalculateTotalCost(Lines, 25);
        return output;
    }

    /// <summary>
    /// Calculates total Cost.
    /// </summary>
    /// <param name="lines">The lines parameter.</param>
    /// <param name="depth">The depth parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long CalculateTotalCost(IEnumerable<string> lines, int depth)
    {
        var keypad1 = ParseKeypad("789\n456\n123\n 0A");
        var keypad2 = ParseKeypad(" ^A\n<v>");
        var keypads = Enumerable.Repeat(keypad2, depth).Prepend(keypad1).ToArray();

        var cache = new Cache();
        var res = 0L;

        foreach (var line in lines)
        {
            var num = int.Parse(line[..^1]);
            res += num * EncodeKeys(line, keypads, cache);
        }

        return res;
    }

    /// <summary>
    /// Executes helper logic for Encode Keys.
    /// </summary>
    /// <param name="keys">The keys parameter.</param>
    /// <param name="keypads">The keypads parameter.</param>
    /// <param name="cache">The cache parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long EncodeKeys(string keys, Keypad[] keypads, Cache cache)
    {
        if (keypads.Length == 0)
        {
            return keys.Length;
        }
        else
        {
            var currentKey = 'A';
            var length = 0L;

            foreach (var nextKey in keys)
            {
                length += EncodeKey(currentKey, nextKey, keypads, cache);
                currentKey = nextKey;
            }

            Debug.Assert(currentKey == 'A', "The robot should point at the 'A' key");
            return length;
        }
    }

    /// <summary>
    /// Executes helper logic for Encode Key.
    /// </summary>
    /// <param name="currentKey">The currentKey parameter.</param>
    /// <param name="nextKey">The nextKey parameter.</param>
    /// <param name="keypads">The keypads parameter.</param>
    /// <param name="cache">The cache parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long EncodeKey(char currentKey, char nextKey, Keypad[] keypads, Cache cache) =>
        cache.GetOrAdd((currentKey, nextKey, keypads.Length), _ =>
        {
            var keypad = keypads[0];

            var currentPos = keypad.Single(kvp => kvp.Value == currentKey).Key;
            var nextPos = keypad.Single(kvp => kvp.Value == nextKey).Key;

            var deltaY = nextPos.Y - currentPos.Y;
            var vert = new string(deltaY < 0 ? 'v' : '^', Math.Abs(deltaY));

            var deltaX = nextPos.X - currentPos.X;
            var horiz = new string(deltaX < 0 ? '<' : '>', Math.Abs(deltaX));

            var cost = long.MaxValue;
            if (keypad[new Vec2(currentPos.X, nextPos.Y)] != ' ')
            {
                cost = Math.Min(cost, EncodeKeys($"{vert}{horiz}A", keypads[1..], cache));
            }

            if (keypad[new Vec2(nextPos.X, currentPos.Y)] != ' ')
            {
                cost = Math.Min(cost, EncodeKeys($"{horiz}{vert}A", keypads[1..], cache));
            }

            return cost;
        });

    /// <summary>
    /// Parses keypad.
    /// </summary>
    /// <param name="keypad">The keypad parameter.</param>
    /// <returns>Returns the computed value as <c>Keypad</c>.</returns>
    private static Keypad ParseKeypad(string keypad)
    {
        var lines = keypad.Split("\n");
        return (
            from y in Enumerable.Range(0, lines.Length)
            from x in Enumerable.Range(0, lines[0].Length)
            select new KeyValuePair<Vec2, char>(new Vec2(x, -y), lines[y][x])
        ).ToDictionary();
    }

    internal record struct Vec2(int X, int Y);
}




