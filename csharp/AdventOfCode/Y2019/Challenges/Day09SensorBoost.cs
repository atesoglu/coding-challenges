using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2019.Challenges;

/// <summary>
/// Day 9 scenario: Sensor Boost.
/// This class implements Advent of Code 2019 Day 9 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 9: Sensor Boost")]
public class Day09SensorBoost
{
    private static long PartOneExpectedResult => 2494485073;
    private static long PartTwoExpectedResult => 44997;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2019", "Inputs", "Day09SensorBoost-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var output = new IntCodeMachine(Input).Run(1).Single();
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var output = new IntCodeMachine(Input).Run(2).Single();
        return output;
    }
}


