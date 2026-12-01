using System.ComponentModel;
using System.Text;
using Map = char[][];

namespace AdventOfCode.Y2023.Challenges;

/// <summary>
/// Day 14 scenario: Parabolic Reflector Dish.
/// This class implements Advent of Code 2023 Day 14 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 14: Parabolic Reflector Dish")]
public class Day14ParabolicReflectorDish
{
    private static int PartOneExpectedResult => 106186;
    private static int PartTwoExpectedResult => 106390;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2023", "Inputs", "Day14ParabolicReflectorDish-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Measure(Tilt(Parse(Input)));
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Measure(Iterate(Parse(Input), Cycle, 1_000_000_000));
        return output;
    }


    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>Map</c>.</returns>
    private static Map Parse(string input)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        return (from row in input.Split('\n') select row.ToCharArray()).ToArray();
    }

    private static int Crow(char[][] map) => map.Length;

    private static int Ccol(char[][] map) => map[0].Length;

    /// <summary>
    /// Executes helper logic for Iterate.
    /// </summary>
    /// <param name="map">The map parameter.</param>
    /// <param name="Map">The Map parameter.</param>
    /// <param name="cycle">The cycle parameter.</param>
    /// <param name="count">The count parameter.</param>
    /// <returns>Returns the computed value as <c>Map</c>.</returns>
    private static Map Iterate(Map map, Func<Map, Map> cycle, int count)
    {
        // The usual trick: keep iterating until we find a loop, make a shortcut
        // and read the result from the accumulated history.
        var history = new List<string>();
        while (count > 0)
        {
            map = cycle(map);
            count--;

            var mapString = string.Join("\n", map.Select(row => new string(row)));
            var idx = history.IndexOf(mapString);
            if (idx < 0)
            {
                history.Add(mapString);
            }
            else
            {
                var loopLength = history.Count - idx;
                var remainder = count % loopLength;
                return Parse(history[idx + remainder]);
            }
        }

        return map;
    }

    /// <summary>
    /// Executes helper logic for Cycle.
    /// </summary>
    /// <param name="map">The map parameter.</param>
    /// <returns>Returns the computed value as <c>Map</c>.</returns>
    private static Map Cycle(Map map)
    {
        for (var i = 0; i < 4; i++)
        {
            map = Rotate(Tilt(map));
        }

        return map;
    }

    // Tilt the map to the North, so that the 'O' tiles roll to the top.
    /// <summary>
    /// Executes helper logic for Tilt.
    /// </summary>
    /// <param name="map">The map parameter.</param>
    /// <returns>Returns the computed value as <c>Map</c>.</returns>
    private static Map Tilt(Map map)
    {
        for (var icol = 0; icol < Ccol(map); icol++)
        {
            var irowT = 0; // tells where to roll up the next 'O' tile
            for (var irowS = 0; irowS < Crow(map); irowS++)
            {
                if (map[irowS][icol] == '#')
                {
                    irowT = irowS + 1;
                }
                else if (map[irowS][icol] == 'O')
                {
                    map[irowS][icol] = '.';
                    map[irowT][icol] = 'O';
                    irowT++;
                }
            }
        }

        return map;
    }

    // Ugly coordinate magic, turns the map 90Âº clockwise
    /// <summary>
    /// Executes helper logic for Rotate.
    /// </summary>
    /// <param name="src">The src parameter.</param>
    /// <returns>Returns the computed value as <c>Map</c>.</returns>
    private static Map Rotate(Map src)
    {
        var dst = new char[Crow(src)][];
        for (var irow = 0; irow < Ccol(src); irow++)
        {
            dst[irow] = new char[Ccol(src)];
            for (var icol = 0; icol < Crow(src); icol++)
            {
                dst[irow][icol] = src[Crow(src) - icol - 1][irow];
            }
        }

        return dst;
    }

    // returns the cummulated distances of 'O' tiles from the bottom of the map
    /// <summary>
    /// Executes helper logic for Measure.
    /// </summary>
    /// <param name="map">The map parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int Measure(Map map) =>
        map.Select((row, irow) =>
            (Crow(map) - irow) * row.Count(cell => cell == 'O')
        ).Sum();
}




