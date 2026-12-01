using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2018.Challenges;

/// <summary>
/// Day 11 scenario: Chronal Charge.
/// This class implements Advent of Code 2018 Day 11 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 11: Chronal Charge")]
public class Day11ChronalCharge
{
    private static string PartOneExpectedResult => "21,53";

    private static string PartTwoExpectedResult => "233,250,12";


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2018", "Inputs", "Day11ChronalCharge-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>string</c>.</returns>
    private static string ExecutePartOne()
    {
        var solution = Solver(int.Parse(Input), 3);

        var output = $"{solution.xMax},{solution.yMax}";
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>string</c>.</returns>
    private static string ExecutePartTwo()
    {
        var solution = Solver(int.Parse(Input), 300);
        var output = $"{solution.xMax},{solution.yMax},{solution.dMax}";
        return output;
    }

    /// <summary>
    /// Executes helper logic for Solver.
    /// </summary>
    /// <param name="gridSerialNumber">The gridSerialNumber parameter.</param>
    /// <param name="d">The d parameter.</param>
    /// <returns>Returns the computed value as <c>(int xMax, int yMax, int dMax)</c>.</returns>
    private static (int xMax, int yMax, int dMax) Solver(int gridSerialNumber, int d)
    {
        var gridOriginal = new int[300, 300];
        for (var irow = 0; irow < 300; irow++)
        {
            for (var icol = 0; icol < 300; icol++)
            {
                var x = icol + 1;
                var y = irow + 1;
                //  Find the fuel cell's *rack ID*, which is its *X coordinate plus 10*.
                var rackId = x + 10;
                // - Begin with a power level of the *rack ID* times the *Y coordinate*.
                var powerLevel = rackId * y;
                // - Increase the power level by the value of the *grid serial number* (your puzzle input).
                powerLevel += gridSerialNumber;
                // - Set the power level to itself multiplied by the *rack ID*.
                powerLevel *= rackId;
                // - Keep only the *hundreds digit* of the power level (so `12*3*45` becomes `3`; numbers with no hundreds digit become `0`).
                powerLevel = powerLevel % 1000 / 100;
                // - *Subtract 5* from the power level.
                powerLevel -= 5;

                gridOriginal[irow, icol] = powerLevel;
            }
        }

        var maxTotalPower = int.MinValue;
        var yMax = int.MinValue;
        var xMax = int.MinValue;
        var dMax = int.MinValue;

        var grid = new int[300, 300];
        for (var squareSize = 1; squareSize <= d; squareSize++)
        {
            for (var irow = 0; irow < 300 - squareSize; irow++)
            {
                for (var icol = 0; icol < 300; icol++)
                {
                    grid[irow, icol] += gridOriginal[irow + squareSize - 1, icol];
                }
            }

            for (var irow = 0; irow < 300 - squareSize; irow++)
            {
                for (var icol = 0; icol < 300 - squareSize; icol++)
                {
                    var totalPower = 0;

                    for (var i = 0; i < squareSize; i++)
                    {
                        totalPower += grid[irow, icol + i];
                    }

                    if (totalPower > maxTotalPower)
                    {
                        maxTotalPower = totalPower;
                        yMax = irow + 1;
                        xMax = icol + 1;
                        dMax = squareSize;
                    }
                }
            }
        }

        return (xMax, yMax, dMax);
    }
}




