using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2022.Challenges;

/// <summary>
/// Day 4 scenario: Camp Cleanup.
/// This class implements Advent of Code 2022 Day 4 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 4: Camp Cleanup")]
public class Day04CampCleanup
{
    private static int PartOneExpectedResult => 556;
    private static int PartTwoExpectedResult => 876;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2022", "Inputs", "Day04CampCleanup-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = DuplicatedWorkCount(Input, Contains);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = DuplicatedWorkCount(Input, Overlaps);
        return output;
    }


    // Each line of the input represents two ranges - job done by two elves.
    // We need to find those lines where the elves did some work twice.
    // Part 1 and 2 differs in how we define 'duplicated work'.
    private record struct Range(int From, int To);

    // True if r1 contains r2 [ { } ]
    private static bool Contains(Range r1, Range r2) => r1.From <= r2.From && r2.To <= r1.To;

    // True if r1 overlaps r2 { [ } ], the other direction is not checked.
    private static bool Overlaps(Range r1, Range r2) => r1.To >= r2.From && r1.From <= r2.To;

    // DuplicatedWorkCount parses each input line into ranges and applies 
    // rangeCheck on them to find duplicated work. RangeCheck doesnt have to be 
    // symmetrical in its arguments, but DuplicatedWorkCount makes it so calling
    // it twice with the arguments swapped.
    private static int DuplicatedWorkCount(
        string input,
        Func<Range, Range, bool> rangeCheck
    )
    {
        // E.g. '36-41,35-40' becomes [Range(36, 41), Range(35, 40)]
        var parseRanges = (string line) =>
            from range in line.Split(',')
            let fromTo = range.Split('-').Select(int.Parse)
            select new Range(fromTo.First(), fromTo.Last());

        return input
            .Split("\n")
            .Select(parseRanges)
            .Count(ranges =>
                rangeCheck(ranges.First(), ranges.Last()) ||
                rangeCheck(ranges.Last(), ranges.First())
            );
    }
}


