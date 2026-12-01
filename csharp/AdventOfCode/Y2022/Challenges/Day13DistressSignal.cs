using System.ComponentModel;
using System.Text;
using System.Text.Json.Nodes;

namespace AdventOfCode.Y2022.Challenges;

/// <summary>
/// Day 13 scenario: Distress Signal.
/// This class implements Advent of Code 2022 Day 13 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 13: Distress Signal")]
public class Day13DistressSignal
{
    private static int PartOneExpectedResult => 5013;
    private static int PartTwoExpectedResult => 25038;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2022", "Inputs", "Day13DistressSignal-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = GetPackets(Input)
            .Chunk(2)
            .Select((pair, index) => Compare(pair[0], pair[1]) < 0 ? index + 1 : 0)
            .Sum();
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var divider = GetPackets("[[2]]\n[[6]]").ToList();
        var packets = GetPackets(Input).Concat(divider).ToList();
        packets.Sort(Compare);
        var output = (packets.IndexOf(divider[0]) + 1) * (packets.IndexOf(divider[1]) + 1);
        return output;
    }

    /// <summary>
    /// Gets packets.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<JsonNode></c>.</returns>
    private static IEnumerable<JsonNode> GetPackets(string input)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        return from line in input.Split("\n")
            where !string.IsNullOrEmpty(line)
            select JsonNode.Parse(line);
    }

    /// <summary>
    /// Compares this helper operation.
    /// </summary>
    /// <param name="nodeA">The nodeA parameter.</param>
    /// <param name="nodeB">The nodeB parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int Compare(JsonNode nodeA, JsonNode nodeB)
    {
        if (nodeA is JsonValue && nodeB is JsonValue)
        {
            return (int)nodeA - (int)nodeB;
        }
        else
        {
            // It's AoC time, let's exploit FirstOrDefault! 
            // ðŸ˜ˆ if all items are equal, compare the length of the arrays 
            var arrayA = nodeA as JsonArray ?? new JsonArray((int)nodeA);
            var arrayB = nodeB as JsonArray ?? new JsonArray((int)nodeB);
            return Enumerable.Zip(arrayA, arrayB)
                .Select(p => Compare(p.First, p.Second))
                .FirstOrDefault(c => c != 0, arrayA.Count - arrayB.Count);
        }
    }
}



