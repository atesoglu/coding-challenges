using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2025.Challenges;

/// <summary>
/// Day 6 scenario: Trash Compactor.
/// This class implements Advent of Code 2025 Day 6 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 6: Trash Compactor")]
public class Day06TrashCompactor
{
    private static long PartOneExpectedResult => 4412382293768;
    private static long PartTwoExpectedResult => 7858808482092;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2025", "Inputs", "Day06TrashCompactor-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var problems = ParseBlocks(Input).Select(block => new Problem(block[^1][0], block[..^1].Select(long.Parse)));
        return Solve(problems);
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var problems = ParseBlocks(Input).Select(Transpose).Select(cols => new Problem(cols[0][^1], cols.Select(c => long.Parse(c[..^1]))));
        return Solve(problems);
    }

    private static long Solve(IEnumerable<Problem> problems) => problems.Sum(problem => problem.Op == '+' ? problem.Numbers.Sum() : problem.Numbers.Aggregate(1L, (left, right) => left * right));

    /// <summary>
    /// Parses blocks.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<string[]></c>.</returns>
    private static IEnumerable<string[]> ParseBlocks(string input)
    {
        var lines = NormalizeLines(input);
        var width = lines[0].Length;

        var from = 0;

        for (var x = 0; x < width; x++)
        {
            if (IsBlankColumn(lines, x))
            {
                yield return Slice(lines, from, x);
                from = x + 1;
            }
        }

        yield return Slice(lines, from, width);
    }

    /// <summary>
    /// Normalizes lines.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>string[]</c>.</returns>
    private static string[] NormalizeLines(string input)
    {
        var lines = input.Split('\n').Select(l => l.TrimEnd('\r')).ToArray();

        var max = lines.Max(l => l.Length);

        for (var i = 0; i < lines.Length; i++)
            lines[i] = lines[i].PadRight(max);

        return lines;
    }

    private static bool IsBlankColumn(string[] lines, int x) => lines.All(line => line[x] == ' ');

    /// <summary>
    /// Executes helper logic for Slice.
    /// </summary>
    /// <param name="lines">The lines parameter.</param>
    /// <param name="from">The from parameter.</param>
    /// <param name="toExclusive">The toExclusive parameter.</param>
    /// <returns>Returns the computed value as <c>string[]</c>.</returns>
    private static string[] Slice(string[] lines, int from, int toExclusive)
    {
        var block = new string[lines.Length];
        var width = toExclusive - from;

        for (var i = 0; i < lines.Length; i++)
            block[i] = lines[i].Substring(from, width);

        return block;
    }

    /// <summary>
    /// Executes helper logic for Transpose.
    /// </summary>
    /// <param name="block">The block parameter.</param>
    /// <returns>Returns the computed value as <c>string[]</c>.</returns>
    private static string[] Transpose(string[] block)
    {
        var height = block.Length;
        var width = block[0].Length;

        var result = new string[width];
        var builder = new StringBuilder(height);

        for (var x = 0; x < width; x++)
        {
            builder.Clear();
            for (var y = 0; y < height; y++)
                builder.Append(block[y][x]);
            result[x] = builder.ToString();
        }

        return result;
    }

    private record Problem(char Op, IEnumerable<long> Numbers);
}




