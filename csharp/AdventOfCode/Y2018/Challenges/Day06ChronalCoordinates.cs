using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2018.Challenges;

/// <summary>
/// Day 6 scenario: Chronal Coordinates.
/// This class implements Advent of Code 2018 Day 6 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 6: Chronal Coordinates")]
public class Day06ChronalCoordinates
{
    private static int PartOneExpectedResult => 4398;
    private static int PartTwoExpectedResult => 39560;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2018", "Inputs", "Day06ChronalCoordinates-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var coords = Parse(Input);

        var minX = coords.Min(coord => coord.x) - 1;
        var maxX = coords.Max(coord => coord.x) + 1;
        var minY = coords.Min(coord => coord.y) - 1;
        var maxY = coords.Max(coord => coord.y) + 1;

        var area = new int[coords.Length];

        foreach (var x in Enumerable.Range(minX, maxX - minX + 1))
        {
            foreach (var y in Enumerable.Range(minY, maxY - minX + 1))
            {
                var minDistance = coords.Select(coord => Dist((x, y), coord)).Min();
                var closest = Enumerable.Range(0, coords.Length).Where(i => Dist((x, y), coords[i]) == minDistance).ToArray();

                if (closest.Length != 1)
                {
                    continue;
                }

                if (x == minX || x == maxX || y == minY || y == maxY)
                {
                    foreach (var icoord in closest)
                    {
                        if (area[icoord] != -1)
                        {
                            area[icoord] = -1;
                        }
                    }
                }
                else
                {
                    foreach (var icoord in closest)
                    {
                        if (area[icoord] != -1)
                        {
                            area[icoord]++;
                        }
                    }
                }
            }
        }

        var output = area.Max();
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var coords = Parse(Input);

        var minX = coords.Min(coord => coord.x) - 1;
        var maxX = coords.Max(coord => coord.x) + 1;
        var minY = coords.Min(coord => coord.y) - 1;
        var maxY = coords.Max(coord => coord.y) + 1;

        var area = 0;

        foreach (var x in Enumerable.Range(minX, maxX - minX + 1))
        {
            foreach (var y in Enumerable.Range(minY, maxY - minX + 1))
            {
                var totalDistance = coords.Select(coord => Dist((x, y), coord)).Sum();
                if (totalDistance < 10000)
                    area++;
            }
        }

        var output = area;
        return output;
    }

    /// <summary>
    /// Executes helper logic for Dist.
    /// </summary>
    /// <param name="x">The x parameter.</param>
    /// <param name="c1">The c1 parameter.</param>
    /// <param name="x">The x parameter.</param>
    /// <param name="c2">The c2 parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int Dist((int x, int y) c1, (int x, int y) c2)
    {
        return Math.Abs(c1.x - c2.x) + Math.Abs(c1.y - c2.y);
    }

    private static (int x, int y)[] Parse(string input) => (
        from line in input.Split("\n")
        let coords = line.Split(", ").Select(int.Parse).ToArray()
        select (coords[0], coords[1])
    ).ToArray();
}




