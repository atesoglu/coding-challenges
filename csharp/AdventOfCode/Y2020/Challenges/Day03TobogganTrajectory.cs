using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2020.Challenges;

/// <summary>
/// Day 3 scenario: Toboggan Trajectory.
/// This class implements Advent of Code 2020 Day 3 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 3: Toboggan Trajectory")]
public class Day03TobogganTrajectory
{
    private static int PartOneExpectedResult => 209;
    private static int PartTwoExpectedResult => 1574890240;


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

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2020", "Inputs", "Day03TobogganTrajectory-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var output = TreeCount((1, 3));
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var output = TreeCount((1, 1), (1, 3), (1, 5), (1, 7), (2, 1));
        return output;
    }


    /// <summary>
    /// Executes helper logic for Tree Count.
    /// </summary>
    /// <param name="drow">The drow parameter.</param>
    /// <param name="slopes">The slopes parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long TreeCount(params (int drow, int dcol)[] slopes)
    {
        var (rowCount, columnCount) = (Lines.Length, Lines[0].Length);
        var mul = 1L;

        foreach (var (drow, dcol) in slopes)
        {
            var (irow, icol) = (drow, dcol);
            var trees = 0;
            while (irow < rowCount)
            {
                if (Lines[irow][icol % columnCount] == '#')
                {
                    trees++;
                }

                (irow, icol) = (irow + drow, icol + dcol);
            }

            mul *= trees;
        }

        return mul;
    }
}




