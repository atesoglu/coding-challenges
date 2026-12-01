using System.ComponentModel;
using System.Numerics;
using System.Text;
using Map = System.Collections.Generic.Dictionary<System.Numerics.Complex, char>;

namespace AdventOfCode.Y2023.Challenges;

/// <summary>
/// Day 13 scenario: Point Of Incidence.
/// This class implements Advent of Code 2023 Day 13 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 13: Point Of Incidence")]
public class Day13PointOfIncidence
{
    private static int PartOneExpectedResult => 27202;
    private static int PartTwoExpectedResult => 41566;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2023", "Inputs", "Day13PointOfIncidence-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>double</c>.</returns>
    private static double ExecutePartOne()
    {
        var output = Solve(Input, 0);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>double</c>.</returns>
    private static double ExecutePartTwo()
    {
        var output = Solve(Input, 1);
        return output;
    }


    private static Complex _right = 1;

    private static Complex _down = Complex.ImaginaryOne;

    private static Complex Ortho(Complex dir) => dir == _right ? _down : _right;

    /// <summary>
    /// Executes helper logic for Solve.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="allowedSmudges">The allowedSmudges parameter.</param>
    /// <returns>Returns the computed value as <c>double</c>.</returns>
    private static double Solve(string input, int allowedSmudges)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        return (
            from block in input.Split("\n\n")
            let map = ParseMap(block)
            select GetScore(map, allowedSmudges)
        ).Sum();
    }

    // place a mirror along the edges of the map, find the one with the allowed smudges 
    private static double GetScore(Map map, int allowedSmudges) => (
        from dir in new Complex[] { _right, _down }
        from mirror in Positions(map, dir, dir)
        where FindSmudges(map, mirror, dir) == allowedSmudges
        select mirror.Real + 100 * mirror.Imaginary
    ).First();

    // cast a ray from each postion along the mirror and count the smudges
    private static int FindSmudges(Map map, Complex mirror, Complex rayDir) => (
        from ray0 in Positions(map, mirror, Ortho(rayDir))
        let rayA = Positions(map, ray0, rayDir)
        let rayB = Positions(map, ray0 - rayDir, -rayDir)
        select Enumerable.Zip(rayA, rayB).Count(p => map[p.First] != map[p.Second])
    ).Sum();

    // allowed positions of the map from 'start' going in 'dir'
    /// <summary>
    /// Executes helper logic for Positions.
    /// </summary>
    /// <param name="map">The map parameter.</param>
    /// <param name="start">The start parameter.</param>
    /// <param name="dir">The dir parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<Complex></c>.</returns>
    private static IEnumerable<Complex> Positions(Map map, Complex start, Complex dir)
    {
        for (var pos = start; map.ContainsKey(pos); pos += dir)
        {
            yield return pos;
        }
    }

    /// <summary>
    /// Parses map.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>Map</c>.</returns>
    private static Map ParseMap(string input)
    {
        var rows = input.Split("\n");
        return (
            from irow in Enumerable.Range(0, rows.Length)
            from icol in Enumerable.Range(0, rows[0].Length)
            let pos = new Complex(icol, irow)
            let cell = rows[irow][icol]
            select new KeyValuePair<Complex, char>(pos, cell)
        ).ToDictionary();
    }
}




