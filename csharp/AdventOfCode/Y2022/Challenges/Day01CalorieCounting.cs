using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2022.Challenges;

/// <summary>
/// Day 1 scenario: Calorie Counting.
/// This class implements Advent of Code 2022 Day 1 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 1: Calorie Counting")]
public class Day01CalorieCounting
{
    private static int PartOneExpectedResult => 71023;
    private static int PartTwoExpectedResult => 206289;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2022", "Inputs", "Day01CalorieCounting-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = GetCaloriesPerElf(Input).First();
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = GetCaloriesPerElf(Input).Take(3).Sum();
        return output;
    }


    // Returns the calories carried by the elves in descending order.
    /// <summary>
    /// Gets calories Per Elf.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<int></c>.</returns>
    private static IEnumerable<int> GetCaloriesPerElf(string input)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        return from elf in input.Split("\n\n")
            let calories = elf.Split('\n').Select(int.Parse).Sum()
            orderby calories descending
            select calories;
    }
}



