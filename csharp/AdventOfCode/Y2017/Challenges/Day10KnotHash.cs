using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2017.Challenges;

/// <summary>
/// Day 10 scenario: Knot Hash.
/// This class implements Advent of Code 2017 Day 10 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 10: Knot Hash")]
public class Day10KnotHash
{
    private static int PartOneExpectedResult => 52070;

    private static string PartTwoExpectedResult => "7f94112db4e32e19cf6502073c66f9bb";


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2017", "Inputs", "Day10KnotHash-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var chars = Input.Split(',').Select(int.Parse);
        var hash = KnotHash(chars, 1);

        var output = hash[0] * hash[1];
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>string</c>.</returns>
    private static string ExecutePartTwo()
    {
        var suffix = new[] { 17, 31, 73, 47, 23 };
        var chars = Input.ToCharArray().Select(b => (int)b).Concat(suffix);

        var hash = KnotHash(chars, 64);

        var output = string.Join("",
            from blockIdx in Enumerable.Range(0, 16)
            let block = hash.Skip(16 * blockIdx).Take(16)
            select block.Aggregate(0, (acc, value) => acc ^ value).ToString("x2"));
        return output;
    }

    /// <summary>
    /// Executes helper logic for Knot Hash.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="rounds">The rounds parameter.</param>
    /// <returns>Returns the computed value as <c>int[]</c>.</returns>
    private static int[] KnotHash(IEnumerable<int> input, int rounds)
    {
        var output = Enumerable.Range(0, 256).ToArray();

        var current = 0;
        var skip = 0;
        for (var round = 0; round < rounds; round++)
        {
            foreach (var len in input)
            {
                for (var i = 0; i < len / 2; i++)
                {
                    var from = (current + i) % output.Length;
                    var targetIndex = (current + len - 1 - i) % output.Length;
                    (output[from], output[targetIndex]) = (output[targetIndex], output[from]);
                }

                current += len + skip;
                skip++;
            }
        }

        return output;
    }
}




