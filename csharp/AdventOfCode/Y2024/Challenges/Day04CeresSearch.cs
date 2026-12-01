using System.Collections.Immutable;
using System.ComponentModel;
using System.Numerics;
using System.Text;
using Map = System.Collections.Immutable.ImmutableDictionary<System.Numerics.Complex, char>;

namespace AdventOfCode.Y2024.Challenges;

/// <summary>
/// Day 4 scenario: Ceres Search.
/// This class implements Advent of Code 2024 Day 4 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 4: Ceres Search")]
public class Day04CeresSearch
{
    private static int PartOneExpectedResult => 2406;
    private static int PartTwoExpectedResult => 1807;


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

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2024", "Inputs", "Day04CeresSearch-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var grid = BuildGrid(Lines);

        var directions = new[] { _right, _right + _down, _down + _left, _down };
        var output = grid.Keys
            .SelectMany(point => directions, (point, dir) => (point, dir))
            .Count(pair => Matches(grid, pair.point, pair.dir, "XMAS"));
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var grid = BuildGrid(Lines);

        var output = grid.Keys.Count(point =>
            Matches(grid, point + _up + _left, _down + _right, "MAS") &&
            Matches(grid, point + _down + _left, _up + _right, "MAS")
        );
        return output;
    }


    private static Complex _up = -Complex.ImaginaryOne;

    private static Complex _down = Complex.ImaginaryOne;

    private static Complex _left = -1;

    private static Complex _right = 1;

    /// <summary>
    /// Executes helper logic for Matches.
    /// </summary>
    /// <param name="map">The map parameter.</param>
    /// <param name="startPoint">The startPoint parameter.</param>
    /// <param name="dir">The dir parameter.</param>
    /// <param name="pattern">The pattern parameter.</param>
    /// <returns>Returns the computed value as <c>bool</c>.</returns>
    private static bool Matches(Map map, Complex startPoint, Complex dir, string pattern)
    {
        var characters = Enumerable.Range(0, pattern.Length)
            .Select(i => map.GetValueOrDefault(startPoint + i * dir))
            .ToArray();
        return characters.SequenceEqual(pattern) || characters.SequenceEqual(pattern.Reverse());
    }

    /// <summary>
    /// Builds grid.
    /// </summary>
    /// <param name="lines">The lines parameter.</param>
    /// <returns>Returns the computed value as <c>Map</c>.</returns>
    private static Map BuildGrid(string[] lines)
    {
        return (
            from y in Enumerable.Range(0, lines.Length)
            from x in Enumerable.Range(0, lines[0].Length)
            select new KeyValuePair<Complex, char>(Complex.ImaginaryOne * y + x, lines[y][x])
        ).ToImmutableDictionary();
    }
}




