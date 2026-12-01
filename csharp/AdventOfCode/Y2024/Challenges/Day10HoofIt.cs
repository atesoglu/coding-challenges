using System.Collections.Immutable;
using System.ComponentModel;
using System.Numerics;
using System.Text;
using Map = System.Collections.Immutable.ImmutableDictionary<System.Numerics.Complex, char>;

namespace AdventOfCode.Y2024.Challenges;

/// <summary>
/// Day 10 scenario: Hoof It.
/// This class implements Advent of Code 2024 Day 10 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 10: Hoof It")]
public class Day10HoofIt
{
    private static int PartOneExpectedResult => 550;
    private static int PartTwoExpectedResult => 1255;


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

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2024", "Inputs", "Day10HoofIt-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = GetAllTrails(Lines).Sum(trailEntry => trailEntry.Value.Distinct().Count());
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = GetAllTrails(Lines).Sum(trailEntry => trailEntry.Value.Count);
        return output;
    }


    private static Complex _up = Complex.ImaginaryOne;

    private static Complex _down = -Complex.ImaginaryOne;

    private static Complex _left = -1;

    private static Complex _right = 1;

    /// <summary>
    /// Gets all Trails.
    /// </summary>
    /// <param name="lines">The lines parameter.</param>
    /// <returns>Returns the computed value as <c>Dictionary<Complex, List<Complex>></c>.</returns>
    private static Dictionary<Complex, List<Complex>> GetAllTrails(IEnumerable<string> lines)
    {
        var map = BuildMap(lines);
        return GetTrailHeads(map).ToDictionary(trailHead => trailHead, trailHead => GetTrailsFrom(map, trailHead));
    }

    private static IEnumerable<Complex> GetTrailHeads(Map map) => map.Keys.Where(pos => map[pos] == '0');

    /// <summary>
    /// Gets trails From.
    /// </summary>
    /// <param name="map">The map parameter.</param>
    /// <param name="trailHead">The trailHead parameter.</param>
    /// <returns>Returns the computed value as <c>List<Complex></c>.</returns>
    private static List<Complex> GetTrailsFrom(Map map, Complex trailHead)
    {
        // standard floodfill algorithm using a queue
        var positions = new Queue<Complex>();
        positions.Enqueue(trailHead);
        var trails = new List<Complex>();
        while (positions.Any())
        {
            var point = positions.Dequeue();
            if (map[point] == '9')
            {
                trails.Add(point);
            }
            else
            {
                foreach (var dir in new[] { _up, _down, _left, _right })
                {
                    if (map.GetValueOrDefault(point + dir) == map[point] + 1)
                    {
                        positions.Enqueue(point + dir);
                    }
                }
            }
        }

        return trails;
    }

    /// <summary>
    /// Builds map.
    /// </summary>
    /// <param name="lines">The lines parameter.</param>
    /// <returns>Returns the computed value as <c>Map</c>.</returns>
    private static Map BuildMap(IEnumerable<string> lines)
    {
        var rowArray = lines.ToArray();
        return (
            from y in Enumerable.Range(0, rowArray.Length)
            from x in Enumerable.Range(0, rowArray[0].Length)
            select new KeyValuePair<Complex, char>(x + y * _down, rowArray[y][x])
        ).ToImmutableDictionary();
    }
}



