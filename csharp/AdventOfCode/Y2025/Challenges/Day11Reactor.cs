using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2025.Challenges;

/// <summary>
/// Day 11 scenario: Reactor.
/// This class implements Advent of Code 2025 Day 11 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 11: Reactor")]
public class Day11Reactor
{
    private static long PartOneExpectedResult => 585;
    private static long PartTwoExpectedResult => 349322478796032;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2025", "Inputs", "Day11Reactor-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var graph = Parse(Input);
        return PathCount(graph, "you", "out");
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var graph = Parse(Input);

        var result =
            PathCount(graph, "svr", "fft") * PathCount(graph, "fft", "dac") * PathCount(graph, "dac", "out") +
            PathCount(graph, "svr", "dac") * PathCount(graph, "dac", "fft") * PathCount(graph, "fft", "out");
        return result;
    }

    /// <summary>
    /// Executes helper logic for Path Count.
    /// </summary>
    /// <param name="string">The string parameter.</param>
    /// <param name="graph">The graph parameter.</param>
    /// <param name="from">The from parameter.</param>
    /// <param name="destination">The destination parameter.</param>
    /// <param name="string">The string parameter.</param>
    /// <param name="null">The null parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long PathCount(Dictionary<string, string[]> graph, string from, string destination, Dictionary<string, long>? cache = null)
    {
        cache ??= new Dictionary<string, long>();

        if (cache.TryGetValue(from, out var cachedCount))
        {
            return cachedCount;
        }

        var pathCount = from == destination ? 1 : graph.GetValueOrDefault(from, Array.Empty<string>()).Sum(next => PathCount(graph, next, destination, cache));

        return cache[from] = pathCount;
    }

    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="RemoveEmptyEntries">The RemoveEmptyEntries parameter.</param>
    /// <returns>Returns the computed value as <c>Dictionary<string, string[]></c>.</returns>
    private static Dictionary<string, string[]> Parse(string input) => input.Split('\n', StringSplitOptions.RemoveEmptyEntries)
        .Select(line =>
        {
            var parts = line.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return new KeyValuePair<string, string[]>(parts[0].TrimEnd(':'), parts[1..].Select(p => p.Trim()).ToArray());
        })
        .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
}




