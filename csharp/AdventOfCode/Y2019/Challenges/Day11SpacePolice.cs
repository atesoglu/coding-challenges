using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2019.Challenges;

/// <summary>
/// Day 11 scenario: Space Police.
/// This class implements Advent of Code 2019 Day 11 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 11: Space Police")]
public class Day11SpacePolice
{
    private static int PartOneExpectedResult => 2511;

    private static string PartTwoExpectedResult => "HJKJKGPH";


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2019", "Inputs", "Day11SpacePolice-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Run(Input, 0).Count;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>string</c>.</returns>
    private static string ExecutePartTwo()
    {
        var dict = Run(Input, 1);
        var irowMin = dict.Keys.Select(pos => pos.irow).Min();
        var icolMin = dict.Keys.Select(pos => pos.icol).Min();
        var irowMax = dict.Keys.Select(pos => pos.irow).Max();
        var icolMax = dict.Keys.Select(pos => pos.icol).Max();
        var crow = irowMax - irowMin + 1;
        var ccol = icolMax - icolMin + 1;
        var registrationText = "";
        for (var irow = 0; irow < crow; irow++)
        {
            for (var icol = 0; icol < ccol; icol++)
            {
                registrationText += " #"[dict.GetValueOrDefault((irowMin + irow, icolMin + icol), 0)];
            }

            registrationText += "\n";
        }

        var output = registrationText.ToScreenText().ToString();
        return output;
    }

    /// <summary>
    /// Runs this helper operation.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="startColor">The startColor parameter.</param>
    /// <returns>Returns the computed value as <c>Dictionary<(int irow, int icol), int></c>.</returns>
    private static Dictionary<(int irow, int icol), int> Run(string input, int startColor)
    {
        var mtx = new Dictionary<(int irow, int icol), int>();
        (int irow, int icol) pos = (0, 0);
        (int drow, int dcol) dir = (-1, 0);
        mtx[(0, 0)] = startColor;
        var icm = new IntCodeMachine(input);
        while (true)
        {
            var output = icm.Run(mtx.GetValueOrDefault(pos, 0));
            if (icm.Halted())
            {
                return mtx;
            }

            mtx[pos] = (int)output[0];
            dir = output[1] switch
            {
                0 => (-dir.dcol, dir.drow),
                1 => (dir.dcol, -dir.drow),
                _ => throw new ArgumentException()
            };
            pos = (pos.irow + dir.drow, pos.icol + dir.dcol);
        }
    }
}



