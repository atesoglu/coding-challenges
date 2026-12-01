using System.Collections.Immutable;
using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2020.Challenges;

/// <summary>
/// Day 10 scenario: Adapter Array.
/// This class implements Advent of Code 2020 Day 10 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 10: Adapter Array")]
public class Day10AdapterArray
{
    private static int PartOneExpectedResult => 2775;
    private static long PartTwoExpectedResult => 518344341716992;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2020", "Inputs", "Day10AdapterArray-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var jolts = Parse(Input);
        var window = jolts.Skip(1).Zip(jolts).Select(p => (current: p.First, prev: p.Second));

        var output = window.Count(pair => pair.current - pair.prev == 1) *
                     window.Count(pair => pair.current - pair.prev == 3);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var jolts = Parse(Input);

        // dynamic programming with rolling variables a, b, c for the function values at i + 1, i + 2 and i + 3.
        var (a, b, c) = (1L, 0L, 0L);
        for (var i = jolts.Count - 2; i >= 0; i--)
        {
            var waysFromCurrent =
                (i + 1 < jolts.Count && jolts[i + 1] - jolts[i] <= 3 ? a : 0) +
                (i + 2 < jolts.Count && jolts[i + 2] - jolts[i] <= 3 ? b : 0) +
                (i + 3 < jolts.Count && jolts[i + 3] - jolts[i] <= 3 ? c : 0);
            (a, b, c) = (waysFromCurrent, a, b);
        }

        var output = a;
        return output;
    }

    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>ImmutableList<int></c>.</returns>
    private static ImmutableList<int> Parse(string input)
    {
        var num = input.Split("\n").Select(int.Parse).OrderBy(x => x);
        return ImmutableList
            .Create(0)
            .AddRange(num)
            .Add(num.Last() + 3);
    }
}




