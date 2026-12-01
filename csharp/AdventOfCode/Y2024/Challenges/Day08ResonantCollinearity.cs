using System.Collections.Immutable;
using System.ComponentModel;
using System.Numerics;
using System.Text;
using Map = System.Collections.Immutable.ImmutableDictionary<System.Numerics.Complex, char>;

namespace AdventOfCode.Y2024.Challenges;

/// <summary>
/// Day 8 scenario: Resonant Collinearity.
/// This class implements Advent of Code 2024 Day 8 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 8: Resonant Collinearity")]
public class Day08ResonantCollinearity
{
    private static int PartOneExpectedResult => 413;
    private static int PartTwoExpectedResult => 1417;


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

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2024", "Inputs", "Day08ResonantCollinearity-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = GetUniquePositions(Lines, GetAntinodes1).Count;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = GetUniquePositions(Lines, GetAntinodes2).Count;
        return output;
    }


    /// <summary>
    /// Gets unique Positions.
    /// </summary>
    /// <param name="lines">The lines parameter.</param>
    /// <param name="getAntinodes">The getAntinodes parameter.</param>
    /// <returns>Returns the computed value as <c>HashSet<Complex></c>.</returns>
    private static HashSet<Complex> GetUniquePositions(IEnumerable<string> lines, GetAntinodes getAntinodes)
    {
        var map = BuildMap(lines);

        var antennaLocations = (
            from pos in map.Keys
            where char.IsAsciiLetterOrDigit(map[pos])
            select pos
        ).ToArray();

        return (
            from srcAntenna in antennaLocations
            from dstAntenna in antennaLocations
            where srcAntenna != dstAntenna && map[srcAntenna] == map[dstAntenna]
            from antinode in getAntinodes(srcAntenna, dstAntenna, map)
            select antinode
        ).ToHashSet();
    }

    private delegate IEnumerable<Complex> GetAntinodes(Complex srcAntenna, Complex dstAntenna, Map map);

    /// <summary>
    /// Gets antinodes1.
    /// </summary>
    /// <param name="srcAntenna">The srcAntenna parameter.</param>
    /// <param name="dstAntenna">The dstAntenna parameter.</param>
    /// <param name="map">The map parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<Complex></c>.</returns>
    private static IEnumerable<Complex> GetAntinodes1(Complex srcAntenna, Complex dstAntenna, Map map)
    {
        var dir = dstAntenna - srcAntenna;
        var antinote = dstAntenna + dir;
        if (map.Keys.Contains(antinote))
        {
            yield return antinote;
        }
    }

    /// <summary>
    /// Gets antinodes2.
    /// </summary>
    /// <param name="srcAntenna">The srcAntenna parameter.</param>
    /// <param name="dstAntenna">The dstAntenna parameter.</param>
    /// <param name="map">The map parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<Complex></c>.</returns>
    private static IEnumerable<Complex> GetAntinodes2(Complex srcAntenna, Complex dstAntenna, Map map)
    {
        var dir = dstAntenna - srcAntenna;
        var antinote = dstAntenna;
        while (map.Keys.Contains(antinote))
        {
            yield return antinote;
            antinote += dir;
        }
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
            select new KeyValuePair<Complex, char>(x - y * Complex.ImaginaryOne, rowArray[y][x])
        ).ToImmutableDictionary();
    }
}



