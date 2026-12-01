using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2017.Challenges;

/// <summary>
/// Day 2 scenario: Corruption Checksum.
/// This class implements Advent of Code 2017 Day 2 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 2: Corruption Checksum")]
public class Day02CorruptionChecksum
{
    private static int PartOneExpectedResult => 42378;
    private static int PartTwoExpectedResult => 246;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2017", "Inputs", "Day02CorruptionChecksum-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = (
            from line in Input.Split('\n')
            let numbers = line.Split('\t').Select(int.Parse)
            select numbers.Max() - numbers.Min()
        ).Sum();
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = (
            from line in Input.Split('\n')
            let numbers = line.Split('\t').Select(int.Parse)
            from a in numbers
            from b in numbers
            where a > b && a % b == 0
            select a / b
        ).Sum();
        return output;
    }
}


