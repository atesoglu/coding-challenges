using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2018.Challenges;

/// <summary>
/// Day 18 scenario: Settlers Of The North Pole.
/// This class implements Advent of Code 2018 Day 18 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 18: Settlers Of The North Pole")]
public class Day18SettlersOfTheNorthPole
{
    private static int PartOneExpectedResult => 483840;
    private static int PartTwoExpectedResult => 219919;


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

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2018", "Inputs", "Day18SettlersOfTheNorthPole-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Iterate(10);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Iterate(1000000000);
        return output;
    }


    /// <summary>
    /// Executes helper logic for Iterate.
    /// </summary>
    /// <param name="lim">The lim parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int Iterate(int lim)
    {
        var seen = new Dictionary<string, int>();
        var mtx = Lines;

        for (var minute = 0; minute < lim; minute++)
        {
            var hash = string.Join("", mtx);
            if (seen.ContainsKey(hash))
            {
                var loopLength = minute - seen[hash];
                var remainingSteps = lim - minute - 1;
                var remainingLoops = remainingSteps / loopLength;
                minute += remainingLoops * loopLength;
            }
            else
            {
                seen[hash] = minute;
            }

            mtx = Step(mtx);
        }

        var res = string.Join("", mtx);
        return Regex.Matches(res, @"\#").Count * Regex.Matches(res, @"\|").Count;
    }

    /// <summary>
    /// Executes helper logic for Step.
    /// </summary>
    /// <param name="mtx">The mtx parameter.</param>
    /// <returns>Returns the computed value as <c>string[]</c>.</returns>
    private static string[] Step(string[] mtx)
    {
        var res = new List<string>();
        var crow = mtx.Length;
        var ccol = mtx[0].Length;

        for (var irow = 0; irow < crow; irow++)
        {
            var line = "";
            for (var icol = 0; icol < ccol; icol++)
            {
                var (tree, lumberyard, empty) = (0, 0, 0);
                foreach (var drow in new[] { -1, 0, 1 })
                {
                    foreach (var dcol in new[] { -1, 0, 1 })
                    {
                        if (drow != 0 || dcol != 0)
                        {
                            var (icolT, irowT) = (icol + dcol, irow + drow);
                            if (icolT >= 0 && icolT < ccol && irowT >= 0 && irowT < crow)
                            {
                                switch (mtx[irowT][icolT])
                                {
                                    case '#': lumberyard++; break;
                                    case '|': tree++; break;
                                    case '.': empty++; break;
                                }
                            }
                        }
                    }
                }

                line += mtx[irow][icol] switch
                {
                    '#' when lumberyard >= 1 && tree >= 1 => '#',
                    '|' when lumberyard >= 3 => '#',
                    '.' when tree >= 3 => '|',
                    '#' => '.',
                    var c => c
                };
            }

            res.Add(line);
        }

        return res.ToArray();
    }
}




