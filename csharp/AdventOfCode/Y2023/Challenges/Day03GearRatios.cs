using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2023.Challenges;

/// <summary>
/// Day 3 scenario: Gear Ratios.
/// This class implements Advent of Code 2023 Day 3 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 3: Gear Ratios")]
public class Day03GearRatios
{
    private static int PartOneExpectedResult => 531561;
    private static int PartTwoExpectedResult => 83279367;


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

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2023", "Inputs", "Day03GearRatios-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var rows = Lines;
        var symbols = Parse(rows, new Regex(@"[^.0-9]"));
        var nums = Parse(rows, new Regex(@"\d+"));

        var output = (
            from numberPart in nums
            where symbols.Any(symbolPart => Adjacent(symbolPart, numberPart))
            select numberPart.Int
        ).Sum();
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var rows = Lines;
        var gears = Parse(rows, new Regex(@"\*"));
        var numbers = Parse(rows, new Regex(@"\d+"));

        var output = (
            from gear in gears
            let neighbours = from number in numbers where Adjacent(number, gear) select number.Int
            where neighbours.Count() == 2
            select neighbours.First() * neighbours.Last()
        ).Sum();
        return output;
    }

    /// <summary>
    /// Executes helper logic for Adjacent.
    /// </summary>
    /// <param name="p1">The p1 parameter.</param>
    /// <param name="p2">The p2 parameter.</param>
    /// <returns>Returns the computed value as <c>bool</c>.</returns>
    private static bool Adjacent(Part p1, Part p2) =>
        Math.Abs(p2.Irow - p1.Irow) <= 1 &&
        p1.Icol <= p2.Icol + p2.Text.Length &&
        p2.Icol <= p1.Icol + p1.Text.Length;

    private static Part[] Parse(string[] rows, Regex regex) => (
        from irow in Enumerable.Range(0, rows.Length)
        from match in regex.Matches(rows[irow])
        select new Part(match.Value, irow, match.Index)
    ).ToArray();
}

internal record Part(string Text, int Irow, int Icol)
{
    public int Int => int.Parse(Text);
}




