using System.ComponentModel;
using System.Numerics;
using System.Text;

namespace AdventOfCode.Y2023.Challenges;

/// <summary>
/// Day 18 scenario: Lavaduct Lagoon.
/// This class implements Advent of Code 2023 Day 18 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 18: Lavaduct Lagoon")]
public class Day18LavaductLagoon
{
    private static int PartOneExpectedResult => 31171;

    private static double PartTwoExpectedResult => 131431655002266;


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


    private static readonly string Input = File.ReadAllText(Path.Combine("Y2023", "Inputs", "Day18LavaductLagoon-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>double</c>.</returns>
    private static double ExecutePartOne()
    {
        var output = Area(Steps1(Input));
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>double</c>.</returns>
    private static double ExecutePartTwo()
    {
        var output = Area(Steps2(Input));
        return output;
    }


    /// <summary>
    /// Executes helper logic for Steps1.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<Complex></c>.</returns>
    private static IEnumerable<Complex> Steps1(string input) =>
        from line in input.Split('\n')
        let parts = line.Split(' ')
        let dir = parts[0] switch
        {
            "R" => Complex.One,
            "U" => -Complex.ImaginaryOne,
            "L" => -Complex.One,
            "D" => Complex.ImaginaryOne,
            _ => throw new Exception()
        }
        let dist = int.Parse(parts[1])
        select dir * dist;

    /// <summary>
    /// Executes helper logic for Steps2.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<Complex></c>.</returns>
    private static IEnumerable<Complex> Steps2(string input) =>
        from line in input.Split('\n')
        let hex = line.Split(' ')[2]
        let dir = hex[7] switch
        {
            '0' => Complex.One,
            '1' => -Complex.ImaginaryOne,
            '2' => -Complex.One,
            '3' => Complex.ImaginaryOne,
            _ => throw new Exception()
        }
        let dist = Convert.ToInt32(hex[2..7], 16)
        select dir * dist;

    // We are using a combination of the shoelace formula with Pick's theorem
    /// <summary>
    /// Executes helper logic for Area.
    /// </summary>
    /// <param name="steps">The steps parameter.</param>
    /// <returns>Returns the computed value as <c>double</c>.</returns>
    private static double Area(IEnumerable<Complex> steps)
    {
        var vertices = Vertices(steps).ToList();

        // Shoelace formula https://en.wikipedia.org/wiki/Shoelace_formula
        var shiftedVertices = vertices.Skip(1).Append(vertices[0]);
        var shoelaces =
            from points in vertices.Zip(shiftedVertices)
            let p1 = points.First
            let p2 = points.Second
            select p1.Real * p2.Imaginary - p1.Imaginary * p2.Real;
        var area = Math.Abs(shoelaces.Sum()) / 2;

        // Pick's theorem  https://en.wikipedia.org/wiki/Pick%27s_theorem
        var boundary = steps.Select(x => x.Magnitude).Sum();
        var interior = area - boundary / 2 + 1;

        // Integer area
        return boundary + interior;
    }

    /// <summary>
    /// Executes helper logic for Vertices.
    /// </summary>
    /// <param name="steps">The steps parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<Complex></c>.</returns>
    private static IEnumerable<Complex> Vertices(IEnumerable<Complex> steps)
    {
        var pos = Complex.Zero;
        foreach (var step in steps)
        {
            pos += step;
            yield return pos;
        }
    }
}




