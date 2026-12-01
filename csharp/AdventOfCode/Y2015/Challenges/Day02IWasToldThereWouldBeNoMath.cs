using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2015.Challenges;

/// <summary>
/// Day 2 scenario: each present is a rectangular box with dimensions l x w x h.
/// Part 1 totals wrapping paper as surface area plus smallest-side slack; Part 2 totals ribbon as smallest perimeter plus bow volume.
/// </summary>
[DisplayName("Day 2: I Was Told There Would Be No Math")]
public class Day02IWasToldThereWouldBeNoMath
{
    private static int PartOneExpectedResult => 1588178;
    private static int PartTwoExpectedResult => 3783758;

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

    private static readonly IEnumerable<string> Lines;
    
    static Day02IWasToldThereWouldBeNoMath()
    {
        Lines = File.ReadAllLines(Path.Combine("Y2015", "Inputs", "Day02IWasToldThereWouldBeNoMath-input.txt"), Encoding.UTF8);
    }

    /// <summary>
    /// Calculates total wrapping paper as surface area plus slack for each box.
    /// Surface area formula: 2*l*w + 2*w*h + 2*h*l.
    /// Slack is the area of the smallest side.
    /// </summary>
    private static int ExecutePartOne()
    {
        var output = 0;
        foreach (var line in Lines)
        {
            var split = line.Split('x');
            var length = int.Parse(split[0]);
            var width = int.Parse(split[1]);
            var height = int.Parse(split[2]);

            var surface = 2 * length * width + 2 * width * height + 2 * height * length;

            var slack = Math.Min(length * width, Math.Min(width * height, height * length));

            output += surface + slack;
        }

        return output;
    }

    /// <summary>
    /// Calculates total ribbon as the smallest perimeter around the present plus bow length.
    /// Ribbon formula: 2*(smallest+secondSmallest) + l*w*h.
    /// </summary>
    private static int ExecutePartTwo()
    {
        var output = 0;
        foreach (var line in Lines)
        {
            var split = line.Split('x');
            var length = int.Parse(split[0]);
            var width = int.Parse(split[1]);
            var height = int.Parse(split[2]);

            var dimensions = new[] { length, width, height };
            Array.Sort(dimensions);

            var smallestPerimeter = dimensions[0] * 2 + dimensions[1] * 2;
            var bowLength = dimensions[0] * dimensions[1] * dimensions[2];

            output += smallestPerimeter + bowLength;
        }

        return output;
    }
}