using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2024.Challenges;

/// <summary>
/// Day 5 scenario: Print Queue.
/// This class implements Advent of Code 2024 Day 5 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 5: Print Queue")]
public class Day05PrintQueue
{
    private static int PartOneExpectedResult => 6034;
    private static int PartTwoExpectedResult => 6305;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2024", "Inputs", "Day05PrintQueue-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var (updates, comparer) = ParseInput(Input);

        var output = updates
            .Where(pages => Sorted(pages, comparer))
            .Sum(GetMiddlePage);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var (updates, comparer) = ParseInput(Input);

        var output = updates
            .Where(pages => !Sorted(pages, comparer))
            .Select(pages => pages.OrderBy(p => p, comparer).ToArray())
            .Sum(GetMiddlePage);
        return output;
    }

    /// <summary>
    /// Parses input.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>(string[][] updates, Comparer<string>)</c>.</returns>
    private static (string[][] updates, Comparer<string>) ParseInput(string input)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        var parts = input.Split("\n\n");
        var orderingPairs = new HashSet<string>(parts[0].Split("\n"));
        var comparer = Comparer<string>.Create((left, right) => orderingPairs.Contains(left + "|" + right) ? -1 : 1);
        var updates = parts[1].Split("\n").Select(line => line.Split(",")).ToArray();
        return (updates, comparer);
    }

    private static int GetMiddlePage(string[] nums) => int.Parse(nums[nums.Length / 2]);

    /// <summary>
    /// Sorts ed.
    /// </summary>
    /// <param name="pages">The pages parameter.</param>
    /// <param name="comparer">The comparer parameter.</param>
    /// <returns>Returns the computed value as <c>bool</c>.</returns>
    private static bool Sorted(string[] pages, Comparer<string> comparer) =>
        Enumerable.SequenceEqual(pages, pages.OrderBy(x => x, comparer));
}



