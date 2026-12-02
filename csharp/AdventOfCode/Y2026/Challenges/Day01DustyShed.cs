using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2026.Challenges;

/// <summary>
/// Day 1 scenario: Dusty Shed.
/// This class implements Advent of Code 2026 Day 1 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 1: Dusty Shed")]
public class Day01DustyShed
{
    private static int PartOneExpectedResult => 57062816;
    private static int PartTwoExpectedResult => 163021374;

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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2026", "Inputs", "Day01DustyShed-input.txt"), Encoding.UTF8);
    private static IReadOnlyCollection<int> _ids = [];

    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static long ExecutePartOne()
    {
        ParseIds();

        var output = _ids.GroupBy(id => id).OrderByDescending(o => o.Count()).Select(g => g.Key).Take(3).Aggregate((a, b) => a * b);
        return output;
    }

    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static long ExecutePartTwo()
    {
        ParseIds();

        var output = _ids.GroupBy(id => id).OrderBy(o => o.Count()).Select(g => g.Key).Take(3).Aggregate((a, b) => a * b);
        return output;
    }

    private static void ParseIds()
    {
        if (_ids.Count != 0)
        {
            return;
        }
        
        _ids = Input.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
    }
}