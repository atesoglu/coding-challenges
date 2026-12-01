using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2016.Challenges;

/// <summary>
/// Day 6 scenario: Signals And Noise.
/// This class implements Advent of Code 2016 Day 6 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 6: Signals And Noise")]
public class Day06SignalsAndNoise
{
    private static string PartOneExpectedResult => "wkbvmikb";

    private static string PartTwoExpectedResult => "evakwaga";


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

    private static readonly IEnumerable<string> Lines = File.ReadAllLines(Path.Combine("Y2016", "Inputs", "Day06SignalsAndNoise-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>string</c>.</returns>
    private static string ExecutePartOne()
    {
        var output = Decode().MostFrequent;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>string</c>.</returns>
    private static string ExecutePartTwo()
    {
        var output = Decode().LeastFrequent;
        return output;
    }


    /// <summary>
    /// Executes helper logic for Decode.
    /// </summary>
    /// <returns>Returns the computed value as <c>(string MostFrequent, string LeastFrequent)</c>.</returns>
    private static (string MostFrequent, string LeastFrequent) Decode()
    {
        var columnCount = Lines.First().Length;
        var mostFrequentBuilder = new StringBuilder();
        var leastFrequentBuilder = new StringBuilder();

        for (var columnIndex = 0; columnIndex < columnCount; columnIndex++)
        {
            // Get all characters at the current column
            var charactersInColumn = Lines.Select(line => line[columnIndex]);

            // Group by character and sort by frequency
            var frequencyGroups = charactersInColumn
                .GroupBy(c => c)
                .OrderBy(g => g.Count()) // ascending by frequency
                .ToList();

            // Least frequent is first, most frequent is last
            var leastFrequentChar = frequencyGroups.First().Key;
            var mostFrequentChar = frequencyGroups.Last().Key;

            leastFrequentBuilder.Append(leastFrequentChar);
            mostFrequentBuilder.Append(mostFrequentChar);
        }

        return (mostFrequentBuilder.ToString(), leastFrequentBuilder.ToString());
    }
}




