using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2023.Challenges;

/// <summary>
/// Day 11 scenario: Cosmic Expansion.
/// This class implements Advent of Code 2023 Day 11 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 11: Cosmic Expansion")]
public class Day11CosmicExpansion
{
    private static int PartOneExpectedResult => 9769724;
    private static long PartTwoExpectedResult => 603020563700;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2023", "Inputs", "Day11CosmicExpansion-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var output = Solve(Input, 1);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var output = Solve(Input, 999999);
        return output;
    }


    /// <summary>
    /// Executes helper logic for Solve.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="expansion">The expansion parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long Solve(string input, int expansion)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        var map = input.Split("\n");

        var isRowEmpty = EmptyRows(map).ToHashSet().Contains;
        var isColEmpty = EmptyCols(map).ToHashSet().Contains;

        var galaxies = FindAll(map, '#');
        return (
            from g1 in galaxies
            from g2 in galaxies
            select
                Distance(g1.Irow, g2.Irow, expansion, isRowEmpty) +
                Distance(g1.Icol, g2.Icol, expansion, isColEmpty)
        ).Sum() / 2;
    }

    /// <summary>
    /// Executes helper logic for Distance.
    /// </summary>
    /// <param name="i1">The i1 parameter.</param>
    /// <param name="i2">The i2 parameter.</param>
    /// <param name="expansion">The expansion parameter.</param>
    /// <param name="int">The int parameter.</param>
    /// <param name="isEmpty">The isEmpty parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long Distance(int i1, int i2, int expansion, Func<int, bool> isEmpty)
    {
        var minIndex = Math.Min(i1, i2);
        var span = Math.Abs(i1 - i2);
        return span + expansion * Enumerable.Range(minIndex, span).Count(isEmpty);
    }

    /// <summary>
    /// Executes helper logic for Empty Rows.
    /// </summary>
    /// <param name="map">The map parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<int></c>.</returns>
    private static IEnumerable<int> EmptyRows(string[] map) =>
        from irow in Enumerable.Range(0, map.Length)
        where map[irow].All(ch => ch == '.')
        select irow;

    /// <summary>
    /// Executes helper logic for Empty Cols.
    /// </summary>
    /// <param name="map">The map parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<int></c>.</returns>
    private static IEnumerable<int> EmptyCols(string[] map) =>
        from icol in Enumerable.Range(0, map[0].Length)
        where map.All(row => row[icol] == '.')
        select icol;

    /// <summary>
    /// Finds all.
    /// </summary>
    /// <param name="map">The map parameter.</param>
    /// <param name="marker">The marker parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<Position></c>.</returns>
    private static IEnumerable<Position> FindAll(string[] map, char marker) =>
        from irow in Enumerable.Range(0, map.Length)
        from icol in Enumerable.Range(0, map[0].Length)
        where map[irow][icol] == marker
        select new Position(irow, icol);
}

internal record Position(int Irow, int Icol);




