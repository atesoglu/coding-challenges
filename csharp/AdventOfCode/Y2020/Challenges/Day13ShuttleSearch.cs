using System.ComponentModel;
using System.Numerics;
using System.Text;

namespace AdventOfCode.Y2020.Challenges;

/// <summary>
/// Day 13 scenario: Shuttle Search.
/// This class implements Advent of Code 2020 Day 13 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 13: Shuttle Search")]
public class Day13ShuttleSearch
{
    private static int PartOneExpectedResult => 3246;
    private static long PartTwoExpectedResult => 1010182346291467;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2020", "Inputs", "Day13ShuttleSearch-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var problem = Parse(Input);
        var output = problem.buses.Aggregate(
            (wait: long.MaxValue, bus: long.MaxValue),
            (min, bus) =>
            {
                var wait = bus.period - problem.earliestDepart % bus.period;
                return wait < min.wait ? (wait, bus.period) : min;
            },
            min => min.wait * min.bus
        );
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var output = ChineseRemainderTheorem(
            Parse(Input).buses
                .Select(bus => (mod: bus.period, remainder: bus.period - bus.delay))
                .ToArray()
        );
        return output;
    }


    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>(int earliestDepart, (long period, int delay)[] buses)</c>.</returns>
    private static (int earliestDepart, (long period, int delay)[] buses) Parse(string input)
    {
        var lines = input.Split("\n");
        var earliestDepart = int.Parse(lines[0]);
        var buses = lines[1].Split(",")
            .Select((part, idx) => (part, idx))
            .Where(item => item.part != "x")
            .Select(item => (period: long.Parse(item.part), delay: item.idx))
            .ToArray();
        return (earliestDepart, buses);
    }

    // https://rosettacode.org/wiki/Chinese_remainder_theorem#C.23
    /// <summary>
    /// Executes helper logic for Chinese Remainder Theorem.
    /// </summary>
    /// <param name="mod">The mod parameter.</param>
    /// <param name="items">The items parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long ChineseRemainderTheorem((long mod, long remainder)[] items)
    {
        var prod = items.Aggregate(1L, (acc, item) => acc * item.mod);
        var sum = items.Select((item, i) =>
        {
            var partialProduct = prod / item.mod;
            return item.remainder * ModInv(partialProduct, item.mod) * partialProduct;
        }).Sum();

        return sum % prod;
    }

    private static long ModInv(long value, long modulus) => (long)BigInteger.ModPow(value, modulus - 2, modulus);
}




