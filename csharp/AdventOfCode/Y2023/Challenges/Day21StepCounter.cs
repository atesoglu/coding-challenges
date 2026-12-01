using System.ComponentModel;
using System.Numerics;
using System.Text;

namespace AdventOfCode.Y2023.Challenges;

/// <summary>
/// Day 21 scenario: Step Counter.
/// This class implements Advent of Code 2023 Day 21 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 21: Step Counter")]
public class Day21StepCounter
{
    private static int PartOneExpectedResult => 3682;

    private static decimal PartTwoExpectedResult => 609012263058042;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2023", "Inputs", "Day21StepCounter-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var output = Steps(ParseMap(Input)).ElementAt(64);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>decimal</c>.</returns>
    private static decimal ExecutePartTwo()
    {
// Exploiting some nice properties of the input it reduces to quadratic
        // interpolation over 3 points: k * 131 + 65 for k = 0, 1, 2
        // I used the Newton method.
        var steps = Steps(ParseMap(Input)).Take(328).ToArray();

        (decimal x0, decimal y0) = (65, steps[65]);
        (decimal x1, decimal y1) = (196, steps[196]);
        (decimal x2, decimal y2) = (327, steps[327]);

        var y01 = (y1 - y0) / (x1 - x0);
        var y12 = (y2 - y1) / (x2 - x1);
        var y012 = (y12 - y01) / (x2 - x0);

        var targetStepCount = 26501365;

        var output = decimal.Round(y0 + y01 * (targetStepCount - x0) + y012 * (targetStepCount - x0) * (targetStepCount - x1));
        return output;
    }

    // walks around and returns the number of available positions at each step
    /// <summary>
    /// Executes helper logic for Steps.
    /// </summary>
    /// <param name="map">The map parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<long></c>.</returns>
    private static IEnumerable<long> Steps(HashSet<Complex> map)
    {
        var positions = new HashSet<Complex> { new Complex(65, 65) };
        while (true)
        {
            yield return positions.Count;
            positions = Step(map, positions);
        }
    }

    /// <summary>
    /// Executes helper logic for Step.
    /// </summary>
    /// <param name="map">The map parameter.</param>
    /// <param name="positions">The positions parameter.</param>
    /// <returns>Returns the computed value as <c>HashSet<Complex></c>.</returns>
    private static HashSet<Complex> Step(HashSet<Complex> map, HashSet<Complex> positions)
    {
        Complex[] dirs = [1, -1, Complex.ImaginaryOne, -Complex.ImaginaryOne];

        var nextPositions = new HashSet<Complex>();
        foreach (var pos in positions)
        {
            foreach (var dir in dirs)
            {
                var nextPos = pos + dir;
                var tileCol = Mod(nextPos.Real, 131);
                var tileRow = Mod(nextPos.Imaginary, 131);
                if (map.Contains(new Complex(tileCol, tileRow)))
                {
                    nextPositions.Add(nextPos);
                }
            }
        }

        return nextPositions;
    }

    // the double % takes care of negative numbers
    private static double Mod(double value, int modulus) => (value % modulus + modulus) % modulus;

    /// <summary>
    /// Parses map.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>HashSet<Complex></c>.</returns>
    private static HashSet<Complex> ParseMap(string input)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        var lines = input.Split("\n");
        return (
            from irow in Enumerable.Range(0, lines.Length)
            from icol in Enumerable.Range(0, lines[0].Length)
            where lines[irow][icol] != '#'
            select new Complex(icol, irow)
        ).ToHashSet();
    }
}




