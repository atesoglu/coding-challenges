using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2017.Challenges;

/// <summary>
/// Day 17 scenario: Spinlock.
/// This class implements Advent of Code 2017 Day 17 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 17: Spinlock")]
public class Day17Spinlock
{
    private static int PartOneExpectedResult => 808;
    private static int PartTwoExpectedResult => 47465686;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2017", "Inputs", "Day17Spinlock-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var step = int.Parse(Input);
        var nums = new List<int>() { 0 };
        var pos = 0;
        for (var i = 1; i < 2018; i++)
        {
            pos = (pos + step) % nums.Count + 1;
            nums.Insert(pos, i);
        }

        var output = nums[(pos + 1) % nums.Count];
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var step = int.Parse(Input);
        var pos = 0;
        var numsCount = 1;
        var res = 0;
        for (var i = 1; i < 50000001; i++)
        {
            pos = (pos + step) % numsCount + 1;
            if (pos == 1)
            {
                res = i;
            }

            numsCount++;
        }

        var output = res;
        return output;
    }
}


