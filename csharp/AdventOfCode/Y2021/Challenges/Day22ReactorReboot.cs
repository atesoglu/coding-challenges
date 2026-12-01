using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2021.Challenges;

/// <summary>
/// Day 22 scenario: Reactor Reboot.
/// This class implements Advent of Code 2021 Day 22 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 22: Reactor Reboot")]
public class Day22ReactorReboot
{
    private static int PartOneExpectedResult => 587097;
    private static long PartTwoExpectedResult => 1359673068597669;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2021", "Inputs", "Day22ReactorReboot-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var output = ActiveCubesInRange(Input, 50);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var output = ActiveCubesInRange(Input, int.MaxValue);
        return output;
    }


    /// <summary>
    /// Executes helper logic for Active Cubes In Range.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="range">The range parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long ActiveCubesInRange(string input, int range)
    {
        var cmds = Parse(input);

        // Recursive approach

        // If we can determine the number of active cubes in subregions
        // we can compute the effect of the i-th cmd as well:
        long ActiveCubesAfterIcmd(int icmd, Region region)
        {
            if (region.IsEmpty || icmd < 0)
            {
                return 0; // empty is empty
            }
            else
            {
                var intersection = region.Intersect(cmds[icmd].Region);
                var activeInRegion = ActiveCubesAfterIcmd(icmd - 1, region);
                var activeInIntersection = ActiveCubesAfterIcmd(icmd - 1, intersection);
                var activeOutsideIntersection = activeInRegion - activeInIntersection;

                // outside the intersection is unaffected, the rest is either on or off:
                return cmds[icmd].TurnOff ? activeOutsideIntersection : activeOutsideIntersection + intersection.Volume;
            }
        }

        return ActiveCubesAfterIcmd(
            cmds.Length - 1,
            new Region(
                new Segment(-range, range),
                new Segment(-range, range),
                new Segment(-range, range)));
    }

    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>Cmd[]</c>.</returns>
    private static Cmd[] Parse(string input)
    {
        var res = new List<Cmd>();
        foreach (var line in input.Split("\n"))
        {
            var turnOff = line.StartsWith("off");
            // get all the numbers with a regexp:
            var values = Regex.Matches(line, "-?[0-9]+").Select(match => int.Parse(match.Value)).ToArray();
            res.Add(new Cmd(turnOff, new Region(new Segment(values[0], values[1]), new Segment(values[2], values[3]), new Segment(values[4], values[5]))));
        }

        return res.ToArray();
    }
}

internal record Cmd(bool TurnOff, Region Region);

internal record Segment(int From, int To)
{
    public bool IsEmpty => From > To;
    public long Length => IsEmpty ? 0 : To - From + 1;

    public Segment Intersect(Segment that) =>
        new Segment(Math.Max(From, that.From), Math.Min(To, that.To));
}

internal record Region(Segment X, Segment Y, Segment Z)
{
    public bool IsEmpty => X.IsEmpty || Y.IsEmpty || Z.IsEmpty;
    public long Volume => X.Length * Y.Length * Z.Length;

    public Region Intersect(Region that) =>
        new Region(X.Intersect(that.X), Y.Intersect(that.Y), Z.Intersect(that.Z));
}




