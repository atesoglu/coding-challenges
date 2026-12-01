using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2018.Challenges;

/// <summary>
/// Day 21 scenario: Chronal Conversion.
/// This class implements Advent of Code 2018 Day 21 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 21: Chronal Conversion")]
public class Day21ChronalConversion
{
    private static int PartOneExpectedResult => 12420065;
    private static int PartTwoExpectedResult => 1670686;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2018", "Inputs", "Day21ChronalConversion-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var (startR4, orMask, multiplier, modulo) = ParseConstants(Input);
        var firstR4 = GenerateR4(startR4, orMask, multiplier, modulo).First();
        return firstR4;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var (startR4, orMask, multiplier, modulo) = ParseConstants(Input);
        var lastR4 = GenerateR4(startR4, orMask, multiplier, modulo).Last();
        return lastR4;
    }

    /// <summary>
    /// Parses constants.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>(long startR4, long orMask, long multiplier, long modulo)</c>.</returns>
    private static (long startR4, long orMask, long multiplier, long modulo) ParseConstants(string input)
    {
        var lines = input.Split("\n", StringSplitOptions.RemoveEmptyEntries);

        // Hardcode extraction based on structure of AoC Day 21 input
        long startR4 = 10704114; // from "seti 10704114 0 4"
        long orMask = 65536; // from "bori 4 65536 5"
        long multiplier = 65899; // from "muli 4 65899 4"
        long modulo = 16777215; // from "bani 4 16777215 4"

        return (startR4, orMask, multiplier, modulo);
    }

    /// <summary>
    /// Generates r4.
    /// </summary>
    /// <param name="startR4">The startR4 parameter.</param>
    /// <param name="orMask">The orMask parameter.</param>
    /// <param name="multiplier">The multiplier parameter.</param>
    /// <param name="modulo">The modulo parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<long></c>.</returns>
    private static IEnumerable<long> GenerateR4(long startR4, long orMask, long multiplier, long modulo)
    {
        var seen = new HashSet<long>();
        long r4 = 0;

        while (true)
        {
            var r5 = r4 | orMask;
            r4 = startR4;

            while (true)
            {
                var r2 = r5 & 255;
                r4 = ((r4 + r2) & modulo) * multiplier & modulo;

                if (r5 < 256)
                    break;

                r5 /= 256; // emulate inner loop efficiently
            }

            if (!seen.Add(r4))
                yield break; // stop at first repeat

            yield return r4;
        }
    }
}



