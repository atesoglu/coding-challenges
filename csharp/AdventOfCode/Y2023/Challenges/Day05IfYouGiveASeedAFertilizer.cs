using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2023.Challenges;

/// <summary>
/// Day 5 scenario: If You Give A Seed A Fertilizer.
/// This class implements Advent of Code 2023 Day 5 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 5: If You Give A Seed A Fertilizer")]
public class Day05IfYouGiveASeedAFertilizer
{
    private static int PartOneExpectedResult => 218513636;
    private static int PartTwoExpectedResult => 81956384;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2023", "Inputs", "Day05IfYouGiveASeedAFertilizer-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var output = Solve(Input, PartOneRanges);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var output = Solve(Input, PartTwoRanges);
        return output;
    }


    /// <summary>
    /// Executes helper logic for Solve.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="parseSeeds">The parseSeeds parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long Solve(string input, Func<IEnumerable<long>, IEnumerable<Range>> parseSeeds)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        var blocks = input.Split("\n\n");
        var seedRanges = parseSeeds(ParseNumbers(blocks[0])).ToList();
        var maps = blocks.Skip(1).Select(ParseMap).ToArray();

        return maps.Aggregate(seedRanges, Project).Select(r => r.Begin).Min();
    }

    /// <summary>
    /// Executes helper logic for Project.
    /// </summary>
    /// <param name="inputRanges">The inputRanges parameter.</param>
    /// <param name="Range">The Range parameter.</param>
    /// <param name="map">The map parameter.</param>
    /// <returns>Returns the computed value as <c>List<Range></c>.</returns>
    private static List<Range> Project(List<Range> inputRanges, Dictionary<Range, Range> map)
    {
        var input = new Queue<Range>(inputRanges);
        var output = new List<Range>();

        while (input.Any())
        {
            var range = input.Dequeue();
            var src = map.Keys.FirstOrDefault(src => Intersects(src, range));
            if (src == null)
            {
                output.Add(range);
            }
            else if (src.Begin <= range.Begin && range.End <= src.End)
            {
                var dst = map[src];
                var shift = dst.Begin - src.Begin;
                output.Add(new Range(range.Begin + shift, range.End + shift));
            }
            else if (range.Begin < src.Begin)
            {
                input.Enqueue(new Range(range.Begin, src.Begin - 1));
                input.Enqueue(new Range(src.Begin, range.End));
            }
            else
            {
                input.Enqueue(new Range(range.Begin, src.End));
                input.Enqueue(new Range(src.End + 1, range.End));
            }
        }

        return output;
    }

    // see https://stackoverflow.com/a/3269471
    private static bool Intersects(Range r1, Range r2) => r1.Begin <= r2.End && r2.Begin <= r1.End;

    // consider each number as a range of 1 length
    /// <summary>
    /// Executes helper logic for Part One Ranges.
    /// </summary>
    /// <param name="numbers">The numbers parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<Range></c>.</returns>
    private static IEnumerable<Range> PartOneRanges(IEnumerable<long> numbers) =>
        from n in numbers select new Range(n, n);

    // chunk is a great way to iterate over the pairs of numbers
    /// <summary>
    /// Executes helper logic for Part Two Ranges.
    /// </summary>
    /// <param name="numbers">The numbers parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<Range></c>.</returns>
    private static IEnumerable<Range> PartTwoRanges(IEnumerable<long> numbers) =>
        from n in numbers.Chunk(2) select new Range(n[0], n[0] + n[1] - 1);

    /// <summary>
    /// Parses numbers.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<long></c>.</returns>
    private static IEnumerable<long> ParseNumbers(string input) =>
        from m in Regex.Matches(input, @"\d+") select long.Parse(m.Value);

    private static Dictionary<Range, Range> ParseMap(string input) => (
        from line in input.Split("\n").Skip(1)
        let parts = ParseNumbers(line).ToArray()
        select new KeyValuePair<Range, Range>(
            new Range(parts[1], parts[2] + parts[1] - 1),
            new Range(parts[0], parts[2] + parts[0] - 1))
    ).ToDictionary();
}

internal record Range(long Begin, long End);




