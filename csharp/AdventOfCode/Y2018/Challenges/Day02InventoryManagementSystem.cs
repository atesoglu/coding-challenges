using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2018.Challenges;

/// <summary>
/// Day 2 scenario: Inventory Management System.
/// This class implements Advent of Code 2018 Day 2 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 2: Inventory Management System")]
public class Day02InventoryManagementSystem
{
    private static int PartOneExpectedResult => 9139;

    private static string PartTwoExpectedResult => "uqcidadzwtnhsljvxyobmkfyr";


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

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2018", "Inputs", "Day02InventoryManagementSystem-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var doubles = (from line in Lines where CheckLine(line, 2) select line).Count();
        var tripples = (from line in Lines where CheckLine(line, 3) select line).Count();

        var output = doubles * tripples;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>string</c>.</returns>
    private static string ExecutePartTwo()
    {
        var output = (from i in Enumerable.Range(0, Lines.Length)
                from j in Enumerable.Range(i + 1, Lines.Length - i - 1)
                let line1 = Lines[i]
                let line2 = Lines[j]
                where Diff(line1, line2) == 1
                select Common(line1, line2)
            ).Single();
        return output;
    }

    /// <summary>
    /// Executes helper logic for Check Line.
    /// </summary>
    /// <param name="line">The line parameter.</param>
    /// <param name="repeatCount">The repeatCount parameter.</param>
    /// <returns>Returns the computed value as <c>bool</c>.</returns>
    private static bool CheckLine(string line, int repeatCount)
    {
        return (from ch in line
            group ch by ch
            into g
            select g.Count()).Any(charCount => charCount == repeatCount);
    }

    /// <summary>
    /// Executes helper logic for Diff.
    /// </summary>
    /// <param name="line1">The line1 parameter.</param>
    /// <param name="line2">The line2 parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int Diff(string line1, string line2)
    {
        return line1.Zip(line2,
            (chA, chB) => chA == chB
        ).Count(x => x == false);
    }

    /// <summary>
    /// Executes helper logic for Common.
    /// </summary>
    /// <param name="line1">The line1 parameter.</param>
    /// <param name="line2">The line2 parameter.</param>
    /// <returns>Returns the computed value as <c>string</c>.</returns>
    private static string Common(string line1, string line2)
    {
        return string.Join("", line1.Zip(line2, (chA, chB) => chA == chB ? chA.ToString() : ""));
    }
}




