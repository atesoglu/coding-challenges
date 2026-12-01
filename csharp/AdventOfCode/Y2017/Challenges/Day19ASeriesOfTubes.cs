using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2017.Challenges;

/// <summary>
/// Day 19 scenario: A Series Of Tubes.
/// This class implements Advent of Code 2017 Day 19 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 19: A Series Of Tubes")]
public class Day19ASeriesOfTubes
{
    private static string PartOneExpectedResult => "ITSZCJNMUO";
    private static int PartTwoExpectedResult => 17420;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2017", "Inputs", "Day19ASeriesOfTubes-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>string</c>.</returns>
    private static string ExecutePartOne()
    {
        var output = FollowPath(Input).msg;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = FollowPath(Input).steps;
        return output;
    }

    /// <summary>
    /// Follows path.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>(string msg, int steps)</c>.</returns>
    private static (string msg, int steps) FollowPath(string input)
    {
        var map = input.Split('\n');
        var rows = map.Length;
        var cols = 0;

        foreach (var line in map)
            if (line.Length > cols)
                cols = line.Length;

        // Pad all lines so that indexing is safe
        for (var i = 0; i < map.Length; i++)
            map[i] = map[i].PadRight(cols);

        int irow = 0, icol = map[0].IndexOf('|');
        int drow = 1, dcol = 0; // initial direction: down

        var msg = "";
        var steps = 0;

        while (true)
        {
            // Move
            irow += drow;
            icol += dcol;
            steps++;

            // Check boundaries
            if (irow < 0 || irow >= rows || icol < 0 || icol >= cols)
                break;

            var current = map[irow][icol];

            if (current == ' ')
                break;

            if (current == '+')
            {
                // Try two perpendicular directions
                if (drow != 0)
                {
                    // Coming vertically, try left and right
                    if (icol + 1 < cols && map[irow][icol + 1] != ' ')
                    {
                        dcol = 1;
                        drow = 0;
                    }
                    else if (icol - 1 >= 0 && map[irow][icol - 1] != ' ')
                    {
                        dcol = -1;
                        drow = 0;
                    }
                    else
                    {
                        throw new InvalidOperationException($"No valid turn at {irow},{icol}");
                    }
                }
                else
                {
                    // Coming horizontally, try up and down
                    if (irow + 1 < rows && map[irow + 1][icol] != ' ')
                    {
                        drow = 1;
                        dcol = 0;
                    }
                    else if (irow - 1 >= 0 && map[irow - 1][icol] != ' ')
                    {
                        drow = -1;
                        dcol = 0;
                    }
                    else
                    {
                        throw new InvalidOperationException($"No valid turn at {irow},{icol}");
                    }
                }
            }
            else if (char.IsLetter(current))
            {
                msg += current;
            }
        }

        return (msg, steps);
    }
}



