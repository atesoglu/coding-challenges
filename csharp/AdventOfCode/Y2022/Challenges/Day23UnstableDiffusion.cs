using System.ComponentModel;
using System.Numerics;
using System.Text;

namespace AdventOfCode.Y2022.Challenges;

/// <summary>
/// Day 23 scenario: Unstable Diffusion.
/// This class implements Advent of Code 2022 Day 23 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 23: Unstable Diffusion")]
public class Day23UnstableDiffusion
{
    private static int PartOneExpectedResult => 3757;
    private static int PartTwoExpectedResult => 918;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2022", "Inputs", "Day23UnstableDiffusion-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>double</c>.</returns>
    private static double ExecutePartOne()
    {
// I used complex numbers for a change. The map is represented with a hashset of positions.
        var output = Simulate(Parse(Input)).Select(Area).ElementAt(9);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Simulate(Parse(Input)).Count();
        return output;
    }


    /// <summary>
    /// Executes helper logic for Simulate.
    /// </summary>
    /// <param name="elves">The elves parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<HashSet<Complex>></c>.</returns>
    private static IEnumerable<HashSet<Complex>> Simulate(HashSet<Complex> elves)
    {
        var lookAround = new Queue<Complex>(new[] { _n, _s, _w, _e });

        for (var fixpoint = false; !fixpoint; lookAround.Enqueue(lookAround.Dequeue()))
        {
            // 1) collect proposals; for each position (key) compute the list of the elves 
            //    who want to step there
            var proposals = new Dictionary<Complex, List<Complex>>();

            foreach (var elf in elves)
            {
                var lonely = _directions.All(dir => !elves.Contains(elf + dir));
                if (lonely)
                {
                    continue;
                }

                foreach (var dir in lookAround)
                {
                    // elf proposes a postion if nobody stands in that direction
                    var proposes = ExtendDir(dir).All(d => !elves.Contains(elf + d));
                    if (proposes)
                    {
                        var pos = elf + dir;
                        if (!proposals.ContainsKey(pos))
                        {
                            proposals[pos] = new List<Complex>();
                        }

                        proposals[pos].Add(elf);
                        break;
                    }
                }
            }

            // 2) move elves, compute fixpoint flag
            fixpoint = true;
            foreach (var p in proposals)
            {
                var (to, from) = p;
                if (from.Count == 1)
                {
                    elves.Remove(from.Single());
                    elves.Add(to);
                    fixpoint = false;
                }
            }

            yield return elves;
        }
    }

    /// <summary>
    /// Executes helper logic for Area.
    /// </summary>
    /// <param name="elves">The elves parameter.</param>
    /// <returns>Returns the computed value as <c>double</c>.</returns>
    private static double Area(HashSet<Complex> elves)
    {
        // smallest enclosing rectangle
        var width = elves.Select(position => position.Real).Max() -
            elves.Select(position => position.Real).Min() + 1;

        var height = elves.Select(position => position.Imaginary).Max() -
            elves.Select(position => position.Imaginary).Min() + 1;

        return width * height - elves.Count;
    }

    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>HashSet<Complex></c>.</returns>
    private static HashSet<Complex> Parse(string input)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        var lines = input.Split("\n");
        return (
            from irow in Enumerable.Range(0, lines.Length)
            from icol in Enumerable.Range(0, lines[0].Length)
            where lines[irow][icol] == '#'
            select new Complex(icol, irow)
        ).ToHashSet();
    }

    ///  -------
    private static Complex _n = new Complex(0, -1);

    private static Complex _e = new Complex(1, 0);

    private static Complex _s = new Complex(0, 1);

    private static Complex _w = new Complex(-1, 0);

    private static Complex _nw = _n + _w;

    private static Complex _ne = _n + _e;

    private static Complex _se = _s + _e;

    private static Complex _sw = _s + _w;

    private static Complex[] _directions = new[] { _nw, _n, _ne, _e, _se, _s, _sw, _w };

    // Extends an ordinal position with its intercardinal neighbours
    /// <summary>
    /// Executes helper logic for Extend Dir.
    /// </summary>
    /// <param name="dir">The dir parameter.</param>
    /// <returns>Returns the computed value as <c>Complex[]</c>.</returns>
    private static Complex[] ExtendDir(Complex dir) =>
        dir == _n ? new[] { _nw, _n, _ne } :
        dir == _e ? new[] { _ne, _e, _se } :
        dir == _s ? new[] { _sw, _s, _se } :
        dir == _w ? new[] { _nw, _w, _sw } :
        throw new Exception();
}




