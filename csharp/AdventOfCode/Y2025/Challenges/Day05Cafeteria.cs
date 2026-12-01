using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2025.Challenges;

/// <summary>
/// Day 5 scenario: Cafeteria.
/// This class implements Advent of Code 2025 Day 5 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 5: Cafeteria")]
public class Day05Cafeteria
{
    private static int PartOneExpectedResult => 529;
    private static long PartTwoExpectedResult => 344260049617193;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2025", "Inputs", "Day05Cafeteria-input.txt"), Encoding.UTF8);

    private static List<Range> _ranges;

    private static long[] _numbers;

    public Day05Cafeteria()
    {
        (_ranges, _numbers) = Parse(Input);
    }
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = _numbers.Count(n => _ranges.Any(r => r.Contains(n)));
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
// normalize & merge all ranges
        var merged = MergeRanges(_ranges);

        // sum the lengths
        var output = merged.Sum(r => r.Length);
        return output;
    }

    // -----------------------------
    // Parsing
    // -----------------------------

    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>(List<Range> ranges, long[] numbers)</c>.</returns>
    private static (List<Range> ranges, long[] numbers) Parse(string input)
    {
        var normalized = input.Replace("\r\n", "\n");
        var blocks = normalized.Split("\n\n", StringSplitOptions.RemoveEmptyEntries);

        var ranges = blocks[0]
            .Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(line =>
            {
                var parts = line.Trim().Split('-');
                return new Range(long.Parse(parts[0]), long.Parse(parts[1]));
            })
            .ToList();

        var numbers = blocks[1]
            .Split((char[])null, StringSplitOptions.RemoveEmptyEntries)
            .Select(long.Parse)
            .ToArray();

        return (ranges, numbers);
    }

    // -----------------------------
    // Merge Logic (Part Two)
    // -----------------------------

    /// <summary>
    /// Executes helper logic for Merge Ranges.
    /// </summary>
    /// <param name="ranges">The ranges parameter.</param>
    /// <returns>Returns the computed value as <c>List<Range></c>.</returns>
    private static List<Range> MergeRanges(IEnumerable<Range> ranges)
    {
        var sorted = ranges.OrderBy(r => r.Start).ToList();
        var result = new List<Range>();

        foreach (var range in sorted)
        {
            if (result.Count == 0)
            {
                result.Add(range);
                continue;
            }

            var last = result[^1];

            if (range.Start <= last.End)
            {
                // overlap -> extend last
                result[^1] = new Range(last.Start, Math.Max(last.End, range.End));
            }
            else
            {
                // gap -> add new range
                result.Add(range);
            }
        }

        return result;
    }

    private record Range(long Start, long End)
    {
        public bool Contains(long value) => Start <= value && value <= End;

        public long Length => End - Start + 1;
    }
}




