using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2019.Challenges;

/// <summary>
/// Day 19 scenario: Tractor Beam.
/// This class implements Advent of Code 2019 Day 19 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 19: Tractor Beam")]
public class Day19TractorBeam
{
    private static int PartOneExpectedResult => 186;
    private static int PartTwoExpectedResult => 9231141;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2019", "Inputs", "Day19TractorBeam-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var detector = Detector(Input);

        var output = (from x in Enumerable.Range(0, 50)
            from y in Enumerable.Range(0, 50)
            where detector(x, y)
            select 1).Count();
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var output = DetectPartTwo(Input);
        return output;
    }


    /// <summary>
    /// Executes helper logic for Detector.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>Func<int, int, bool></c>.</returns>
    private static Func<int, int, bool> Detector(string input)
    {
        var icm = new ImmutableIntCodeMachine(input);
        return (int x, int y) =>
        {
            var (_, output) = icm.Run(x, y);
            return output[0] == 1;
        };
    }

    /// <summary>
    /// Executes helper logic for Detect Part Two.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long DetectPartTwo(string input)
    {
        var detector = Detector(input);

        var (xStart, y) = (0, 100);
        while (true)
        {
            while (!detector(xStart, y))
            {
                xStart++;
            }

            var x = xStart;
            while (detector(x + 99, y))
            {
                if (detector(x, y + 99) && detector(x + 99, y + 99))
                {
                    return x * 10000 + y;
                }

                x++;
            }

            y++;
        }
    }
}




