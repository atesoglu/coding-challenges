using System.Collections.Immutable;
using System.ComponentModel;
using System.Numerics;
using System.Text;

namespace AdventOfCode.Y2024.Challenges;

/// <summary>
/// Day 6 scenario: Guard Gallivant.
/// This class implements Advent of Code 2024 Day 6 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 6: Guard Gallivant")]
public class Day06GuardGallivant
{
    private static int PartOneExpectedResult => 4722;
    private static int PartTwoExpectedResult => 1602;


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

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2024", "Inputs", "Day06GuardGallivant-input.txt"), Encoding.UTF8);

    private static readonly Complex Up = Complex.ImaginaryOne;

    private static readonly Complex TurnRight = -Complex.ImaginaryOne;
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var (map, start) = BuildMapAndStart(Lines);
        var output = Walk(map, start).positions.Count();
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var (map, start) = BuildMapAndStart(Lines);
        var output = Walk(map, start).positions.AsParallel().Count(pos => Walk(map.SetItem(pos, '#'), start).isLoop);
        return output;
    }

    /// <summary>
    /// Executes helper logic for Walk.
    /// </summary>
    /// <param name="Complex">The Complex parameter.</param>
    /// <param name="map">The map parameter.</param>
    /// <param name="positin">The positin parameter.</param>
    /// <returns>Returns the computed value as <c>(IEnumerable<Complex> positions, bool isLoop)</c>.</returns>
    private static (IEnumerable<Complex> positions, bool isLoop) Walk(ImmutableDictionary<Complex, char> map, Complex positin)
    {
        var seen = new HashSet<(Complex pos, Complex dir)>();
        var direction = Up;
        while (map.ContainsKey(positin) && !seen.Contains((positin, direction)))
        {
            seen.Add((positin, direction));
            if (map.GetValueOrDefault(positin + direction) == '#')
            {
                direction *= TurnRight;
            }
            else
            {
                positin += direction;
            }
        }

        return (positions: seen.Select(s => s.pos).Distinct(), isLoop: seen.Contains((positin, direction)));
    }

    /// <summary>
    /// Builds map And Start.
    /// </summary>
    /// <param name="lines">The lines parameter.</param>
    /// <returns>Returns the computed value as <c>(ImmutableDictionary<Complex, char> map, Complex start)</c>.</returns>
    private static (ImmutableDictionary<Complex, char> map, Complex start) BuildMapAndStart(string[] lines)
    {
        var mapBuilder = ImmutableDictionary.CreateBuilder<Complex, char>();
        Complex start = default;

        for (var row = 0; row < lines.Length; row++)
        {
            for (var column = 0; column < lines[row].Length; column++)
            {
                var position = column - Up * row;
                var tile = lines[row][column];

                mapBuilder[position] = tile;

                if (tile == '^')
                {
                    start = position;
                }
            }
        }

        return (mapBuilder.ToImmutable(), start);
    }
}




