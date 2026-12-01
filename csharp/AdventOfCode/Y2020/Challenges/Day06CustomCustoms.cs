using System.Collections.Immutable;
using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2020.Challenges;

/// <summary>
/// Day 6 scenario: Custom Customs.
/// This class implements Advent of Code 2020 Day 6 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 6: Custom Customs")]
public class Day06CustomCustoms
{
    private static int PartOneExpectedResult => 6775;
    private static int PartTwoExpectedResult => 3356;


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

    private static readonly string Lines = File.ReadAllText(Path.Combine("Y2020", "Inputs", "Day06CustomCustoms-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Solve(Lines, (a, b) => a.Union(b));
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Solve(Lines, (a, b) => a.Intersect(b));
        return output;
    }

    /// <summary>
    /// Executes helper logic for Solve.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="combine">The combine parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int Solve(string input, Func<ImmutableHashSet<char>, ImmutableHashSet<char>, ImmutableHashSet<char>> combine)
    {
        return (
            from grp in input.Split(["\r\n\r\n", "\n\n"], StringSplitOptions.None)
            let answers =
                from line in grp.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries)
                select line.Trim().ToImmutableHashSet()
            select answers.Aggregate(combine).Count
        ).Sum();
    }
}




