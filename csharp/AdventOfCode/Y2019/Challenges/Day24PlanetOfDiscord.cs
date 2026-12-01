using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2019.Challenges;

/// <summary>
/// Day 24 scenario: Planet Of Discord.
/// This class implements Advent of Code 2019 Day 24 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 24: Planet Of Discord")]
public class Day24PlanetOfDiscord
{
    private static int PartOneExpectedResult => 7543003;
    private static int PartTwoExpectedResult => 1975;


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

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2019", "Inputs", "Day24PlanetOfDiscord-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var levels = Parse();

        var seen = new HashSet<int>();
        var biodiversity = levels[0];
        while (!seen.Contains(biodiversity))
        {
            seen.Add(biodiversity);
            levels = Step(levels, FlatNeighbours);
            biodiversity = levels[levels.Length >> 1];
        }

        var output = biodiversity;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var levels = Parse();

        for (var i = 0; i < 200; i++)
        {
            levels = Step(levels, RecursiveNeighbours);
        }

        var output = (
            from level in levels
            from pos in Positions()
            where pos != (2, 2) && HasBug(level, pos.irow, pos.icol)
            select 1
        ).Count();
        return output;
    }

    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <returns>Returns the computed value as <c>int[]</c>.</returns>
    private static int[] Parse()
    {
        var biodiversity = 0;
        var bitWeight = 1;
        foreach (var ch in string.Join(string.Empty, Lines))
        {
            if (ch == '#')
            {
                biodiversity += bitWeight;
            }

            bitWeight <<= 1;
        }

        return new[] { biodiversity };
    }

    /// <summary>
    /// Executes helper logic for Positions.
    /// </summary>
    /// <returns>Returns the computed value as <c>IEnumerable<(int irow, int icol)></c>.</returns>
    private static IEnumerable<(int irow, int icol)> Positions()
    {
        for (var irow = 0; irow < 5; irow++)
        {
            for (var icol = 0; icol < 5; icol++)
            {
                yield return (irow, icol);
            }
        }
    }

    /// <summary>
    /// Executes helper logic for Has Bug.
    /// </summary>
    /// <param name="biodiversity">The biodiversity parameter.</param>
    /// <param name="irow">The irow parameter.</param>
    /// <param name="icol">The icol parameter.</param>
    /// <returns>Returns the computed value as <c>bool</c>.</returns>
    private static bool HasBug(int biodiversity, int irow, int icol)
    {
        return ((biodiversity >> (irow * 5 + icol)) & 1) == 1;
    }

    /// <summary>
    /// Executes helper logic for Set Bug.
    /// </summary>
    /// <param name="biodiversity">The biodiversity parameter.</param>
    /// <param name="irow">The irow parameter.</param>
    /// <param name="icol">The icol parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int SetBug(int biodiversity, int irow, int icol)
    {
        return biodiversity | (1 << (irow * 5 + icol));
    }

    /// <summary>
    /// Executes helper logic for Step.
    /// </summary>
    /// <param name="oldLevelsT">The oldLevelsT parameter.</param>
    /// <param name="Position">The Position parameter.</param>
    /// <param name="neighbours">The neighbours parameter.</param>
    /// <returns>Returns the computed value as <c>int[]</c>.</returns>
    private static int[] Step(int[] oldLevelsT, Func<Position, IEnumerable<Position>> neighbours)
    {
        var oldLevels = oldLevelsT.ToList();
        oldLevels.Insert(0, 0);
        oldLevels.Add(0);

        var newLevels = new List<int>();
        for (var ilevel = 0; ilevel < oldLevels.Count; ilevel++)
        {
            var newLevel = 0;
            foreach (var (irow, icol) in Positions())
            {
                var bugCount = 0;
                foreach (var (ilevelT, irowT, icolT) in neighbours(new Position(ilevel, irow, icol)))
                {
                    if (ilevelT >= 0 && ilevelT < oldLevels.Count)
                    {
                        bugCount += HasBug(oldLevels[ilevelT], irowT, icolT) ? 1 : 0;
                    }
                }

                if (!HasBug(oldLevels[ilevel], irow, icol))
                {
                    if (bugCount == 1 || bugCount == 2)
                    {
                        newLevel = SetBug(newLevel, irow, icol);
                    }
                }
                else
                {
                    if (bugCount == 1)
                    {
                        newLevel = SetBug(newLevel, irow, icol);
                    }
                }
            }

            newLevels.Add(newLevel);
        }

        return newLevels.ToArray();
    }


    /// <summary>
    /// Executes helper logic for Flat Neighbours.
    /// </summary>
    /// <param name="pos">The pos parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<Position></c>.</returns>
    private static IEnumerable<Position> FlatNeighbours(Position pos)
    {
        foreach (var (drow, dcol) in new[] { (0, 1), (0, -1), (-1, 0), (1, 0) })
        {
            var (irowT, icolT) = (pos.Irow + drow, pos.Icol + dcol);
            if (icolT >= 0 && icolT <= 4 && irowT >= 0 && irowT <= 4)
            {
                yield return new Position(pos.Ilevel, irowT, icolT);
            }
        }
    }

    /// <summary>
    /// Executes helper logic for Recursive Neighbours.
    /// </summary>
    /// <param name="pos">The pos parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<Position></c>.</returns>
    private static IEnumerable<Position> RecursiveNeighbours(Position pos)
    {
        var (ilevel, irow, icol) = pos;
        foreach (var (drow, dcol) in new[] { (0, 1), (0, -1), (-1, 0), (1, 0) })
        {
            var posMin = (irow: irow + drow, icol: icol + dcol);
            var posMax = (irow: irow + drow, icol: icol + dcol);
            var ilevelT = ilevel;

            if (posMin.irow == -1)
            {
                ilevelT = ilevel - 1;
                posMin = posMax = (1, 2);
            }
            else if (posMin.irow == 5)
            {
                ilevelT = ilevel - 1;
                posMin = posMax = (3, 2);
            }
            else if (posMin.icol == -1)
            {
                ilevelT = ilevel - 1;
                posMin = posMax = (2, 1);
            }
            else if (posMin.icol == 5)
            {
                ilevelT = ilevel - 1;
                posMin = posMax = (2, 3);
            }
            else if (posMin == (2, 2))
            {
                ilevelT = ilevel + 1;
                if (dcol == 0)
                {
                    posMin = (drow == 1 ? 0 : 4, 0);
                    posMax = (drow == 1 ? 0 : 4, 4);
                }
                else if (drow == 0)
                {
                    posMin = (0, dcol == 1 ? 0 : 4);
                    posMax = (4, dcol == 1 ? 0 : 4);
                }
            }

            for (var irowT = posMin.irow; irowT <= posMax.irow; irowT++)
            {
                for (var icolT = posMin.icol; icolT <= posMax.icol; icolT++)
                {
                    yield return new Position(ilevelT, irowT, icolT);
                }
            }
        }
    }
}

internal record Position(int Ilevel, int Irow, int Icol);




