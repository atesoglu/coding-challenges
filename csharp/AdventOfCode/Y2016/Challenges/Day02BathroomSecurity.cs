using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2016.Challenges;

/// <summary>
/// Day 2 scenario: Bathroom Security.
/// This class implements Advent of Code 2016 Day 2 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 2: Bathroom Security")]
public class Day02BathroomSecurity
{
    private static string PartOneExpectedResult => "33444";

    private static string PartTwoExpectedResult => "446A6";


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

    private static readonly IEnumerable<string> Lines = File.ReadLines(Path.Combine("Y2016", "Inputs", "Day02BathroomSecurity-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>string</c>.</returns>
    private static string ExecutePartOne()
    {
        var output = Solve("123\n456\n789");
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>string</c>.</returns>
    private static string ExecutePartTwo()
    {
        var output = Solve("  1  \n 234 \n56789\n ABC \n  D  ");
        return output;
    }

    /// <summary>
    /// Executes helper logic for Solve.
    /// </summary>
    /// <param name="keypad">The keypad parameter.</param>
    /// <returns>Returns the computed value as <c>string</c>.</returns>
    private static string Solve(string keypad)
    {
        var res = "";
        var lines = keypad.Split('\n');
        var (crow, ccol) = (lines.Length, lines[0].Length);
        var (irow, icol) = (crow / 2, ccol / 2);
        foreach (var line in Lines)
        {
            foreach (var ch in line)
            {
                var (drow, dcol) = ch switch
                {
                    'U' => (-1, 0),
                    'D' => (1, 0),
                    'L' => (0, -1),
                    'R' => (0, 1),
                    _ => throw new ArgumentException()
                };

                var (irowT, icolT) = (irow + drow, icol + dcol);
                if (irowT >= 0 && irowT < crow && icolT >= 0 && icolT < ccol && lines[irowT][icolT] != ' ')
                {
                    (irow, icol) = (irowT, icolT);
                }
            }

            res += lines[irow][icol];
        }

        return res;
    }
}




