using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2017.Challenges;

/// <summary>
/// Day 15 scenario: Dueling Generators.
/// This class implements Advent of Code 2017 Day 15 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 15: Dueling Generators")]
public class Day15DuelingGenerators
{
    private static int PartOneExpectedResult => 592;
    private static int PartTwoExpectedResult => 320;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2017", "Inputs", "Day15DuelingGenerators-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = MatchCount(Combine(ParseGenerators(Input)).Take(40000000));
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var generators = ParseGenerators(Input);

        var output = MatchCount(Combine((generators.first.Where(value => (value & 3) == 0), generators.second.Where(value => (value & 7) == 0))).Take(5000000));
        return output;
    }

    private static IEnumerable<(long, long)> Combine((IEnumerable<long> first, IEnumerable<long> second) items) => Enumerable.Zip(items.first, items.second, (left, right) => (left, right));

    private static int MatchCount(IEnumerable<(long first, long second)> items) => items.Count(item => (item.first & 0xffff) == (item.second & 0xffff));

    /// <summary>
    /// Parses generators.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>(IEnumerable<long> first, IEnumerable<long> second)</c>.</returns>
    private static (IEnumerable<long> first, IEnumerable<long> second) ParseGenerators(string input)
    {
        var lines = input.Split('\n');
        var startA = int.Parse(lines[0].Substring("Generator A starts with ".Length));
        var startB = int.Parse(lines[1].Substring("Generator B starts with ".Length));

        return (Generator(startA, 16807), Generator(startB, 48271));
    }

    /// <summary>
    /// Executes helper logic for Generator.
    /// </summary>
    /// <param name="start">The start parameter.</param>
    /// <param name="multiplier">The multiplier parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<long></c>.</returns>
    private static IEnumerable<long> Generator(int start, int multiplier)
    {
        var modulus = 2147483647;

        long state = start;
        while (true)
        {
            state = state * multiplier % modulus;
            yield return state;
        }
    }
}




