using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2022.Challenges;

/// <summary>
/// Day 3 scenario: Rucksack Reorganization.
/// This class implements Advent of Code 2022 Day 3 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 3: Rucksack Reorganization")]
public class Day03RucksackReorganization
{
    private static int PartOneExpectedResult => 7746;
    private static int PartTwoExpectedResult => 2604;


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

    private static string _input = File.ReadAllText(Path.Combine("Y2022", "Inputs", "Day03RucksackReorganization-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
// A line can be divided into two 'compartments' of equal length. We
        // need to find the common item (letter) in them, and convert it to a
        // number called 'priority'. Do this for each line and sum the
        // priorities.
        // We use 'chunk' to split a line in half.

        // Normalize line endings to just "\n"
        _input = _input.Replace("\r\n", "\n").TrimEnd();

        var output = _input.Split("\n")
            .Select(line => line.Chunk(line.Length / 2)) // ðŸ¥©
            .Select(GetCommonItemPriority)
            .Sum();
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
// Normalize line endings to just "\n"
        _input = _input.Replace("\r\n", "\n").TrimEnd();

        // Here we need to find the common item in three consecutive lines,
        // convert it to priority as before, and sum it up along the whole
        // input.
        // This is again conveniently done using the chunk function.
        var output = _input.Split("\n")
            .Chunk(3)
            .Select(GetCommonItemPriority)
            .Sum();
        return output;
    }

    private static int GetCommonItemPriority(IEnumerable<IEnumerable<char>> texts) => (
        from ch in texts.First()
        where texts.All(text => text.Contains(ch))
        select ch < 'a' ? ch - 'A' + 27 : ch - 'a' + 1
    ).First();
}


