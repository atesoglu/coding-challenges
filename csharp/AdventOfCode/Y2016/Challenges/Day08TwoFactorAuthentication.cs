using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2016.Challenges;

/// <summary>
/// Day 8 scenario: Two Factor Authentication.
/// This class implements Advent of Code 2016 Day 8 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 8: Two Factor Authentication")]
public class Day08TwoFactorAuthentication
{
    private static int PartOneExpectedResult => 110;

    private static string PartTwoExpectedResult => "ZJHRKCPLYJ";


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2016", "Inputs", "Day08TwoFactorAuthentication-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var mtx = Execute(Input);
        var output = (
            from irow in Enumerable.Range(0, mtx.GetLength(0))
            from icol in Enumerable.Range(0, mtx.GetLength(1))
            where mtx[irow, icol]
            select 1
        ).Count();
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>string</c>.</returns>
    private static string ExecutePartTwo()
    {
        var mtx = Execute(Input);
        var displayText = "";
        foreach (var irow in Enumerable.Range(0, mtx.GetLength(0)))
        {
            foreach (var icol in Enumerable.Range(0, mtx.GetLength(1)))
            {
                displayText += mtx[irow, icol] ? "#" : " ";
            }

            displayText += "\n";
        }

        var output = displayText.ToScreenText().ToString();
        return output;
    }

    /// <summary>
    /// Executes helper logic for Execute.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>bool[,]</c>.</returns>
    private static bool[,] Execute(string input)
    {
        var (crow, ccol) = (6, 50);
        var mtx = new bool[crow, ccol];
        foreach (var line in input.Split('\n'))
        {
            if (Match(line, @"rect (\d+)x(\d+)", out var matches))
            {
                var (rectColCount, rectRowCount) = (int.Parse(matches[0]), int.Parse(matches[1]));
                for (var irow = 0; irow < rectRowCount; irow++)
                {
                    for (var icol = 0; icol < rectColCount; icol++)
                    {
                        mtx[irow, icol] = true;
                    }
                }
            }
            else if (Match(line, @"rotate row y=(\d+) by (\d+)", out matches))
            {
                var (rowIndex, offset) = (int.Parse(matches[0]), int.Parse(matches[1]));
                for (var i = 0; i < offset; i++)
                {
                    var tailValue = mtx[rowIndex, ccol - 1];
                    for (var icol = ccol - 1; icol >= 1; icol--)
                    {
                        mtx[rowIndex, icol] = mtx[rowIndex, icol - 1];
                    }

                    mtx[rowIndex, 0] = tailValue;
                }
            }
            else if (Match(line, @"rotate column x=(\d+) by (\d+)", out matches))
            {
                var (colIndex, offset) = (int.Parse(matches[0]), int.Parse(matches[1]));
                for (var i = 0; i < offset; i++)
                {
                    var tailValue = mtx[crow - 1, colIndex];
                    for (var irow = crow - 1; irow >= 1; irow--)
                    {
                        mtx[irow, colIndex] = mtx[irow - 1, colIndex];
                    }

                    mtx[0, colIndex] = tailValue;
                }
            }
        }

        return mtx;
    }

    /// <summary>
    /// Executes helper logic for Match.
    /// </summary>
    /// <param name="statement">The statement parameter.</param>
    /// <param name="pattern">The pattern parameter.</param>
    /// <param name="matches">The matches parameter.</param>
    /// <returns>Returns the computed value as <c>bool</c>.</returns>
    private static bool Match(string statement, string pattern, out string[] matches)
    {
        var match = Regex.Match(statement, pattern);
        matches = null;
        if (match.Success)
        {
            matches = match.Groups.Cast<Group>().Skip(1).Select(group => group.Value).ToArray();
            return true;
        }
        else
        {
            return false;
        }
    }
}




