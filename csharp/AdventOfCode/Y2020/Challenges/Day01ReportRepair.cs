using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2020.Challenges;

/// <summary>
/// Day 1 scenario: Report Repair.
/// This class implements Advent of Code 2020 Day 1 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 1: Report Repair")]
public class Day01ReportRepair
{
    private static int PartOneExpectedResult => 787776;
    private static int PartTwoExpectedResult => 262738554;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2020", "Inputs", "Day01ReportRepair-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var numbers = Numbers(Input);

        var output = (
            from x in numbers
            let y = 2020 - x
            where numbers.Contains(y)
            select x * y
        ).First();
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var numbers = Numbers(Input);

        var output = (
            from x in numbers
            from y in numbers
            let z = 2020 - x - y
            where numbers.Contains(z)
            select x * y * z
        ).First();
        return output;
    }

    /// <summary>
    /// Executes helper logic for Numbers.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>HashSet<int></c>.</returns>
    private static HashSet<int> Numbers(string input)
    {
        return input.Split('\n').Select(int.Parse).ToHashSet<int>();
    }
}




