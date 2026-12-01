using System.ComponentModel;
using System.Numerics;
using System.Text;
using Region = System.Collections.Generic.HashSet<System.Numerics.Complex>;

namespace AdventOfCode.Y2024.Challenges;

/// <summary>
/// Day 12 scenario: Garden Groups.
/// This class implements Advent of Code 2024 Day 12 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 12: Garden Groups")]
public class Day12GardenGroups
{
    private static int PartOneExpectedResult => 1352976;
    private static int PartTwoExpectedResult => 808796;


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

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2024", "Inputs", "Day12GardenGroups-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = CalculateFencePrice(Lines, CountEdges);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = CalculateFencePrice(Lines, CountCorners);
        return output;
    }


    private static Complex _up = Complex.ImaginaryOne;

    private static Complex _down = -Complex.ImaginaryOne;

    private static Complex _left = -1;

    private static Complex _right = 1;

    /// <summary>
    /// Calculates fence Price.
    /// </summary>
    /// <param name="lines">The lines parameter.</param>
    /// <param name="measure">The measure parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int CalculateFencePrice(IEnumerable<string> lines, MeasurePerimeter measure)
    {
        var regions = BuildRegions(lines);
        var totalCost = 0;
        foreach (var region in regions.Values.Distinct())
        {
            var perimeter = 0;
            foreach (var point in region)
            {
                perimeter += measure(regions, point);
            }

            totalCost += region.Count * perimeter;
        }

        return totalCost;
    }

    private delegate int MeasurePerimeter(Dictionary<Complex, Region> map, Complex point);

    /// <summary>
    /// Counts edges.
    /// </summary>
    /// <param name="Complex">The Complex parameter.</param>
    /// <param name="map">The map parameter.</param>
    /// <param name="point">The point parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int CountEdges(Dictionary<Complex, Region> map, Complex point)
    {
        var edgeCount = 0;
        var region = map[point];
        foreach (var direction in new[] { _right, _down, _left, _up })
        {
            if (map.GetValueOrDefault(point + direction) != region)
            {
                edgeCount++;
            }
        }

        return edgeCount;
    }

    /// <summary>
    /// Counts corners.
    /// </summary>
    /// <param name="Complex">The Complex parameter.</param>
    /// <param name="map">The map parameter.</param>
    /// <param name="point">The point parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int CountCorners(Dictionary<Complex, Region> map, Complex point)
    {
        var cornerCount = 0;
        var region = map[point];

        foreach (var (direction1, direction2) in new[] { (Up: _up, Right: _right), (Right: _right, Down: _down), (Down: _down, Left: _left), (Left: _left, Up: _up) })
        {
            if (map.GetValueOrDefault(point + direction1) != region &&
                map.GetValueOrDefault(point + direction2) != region)
            {
                cornerCount++;
            }

            if (map.GetValueOrDefault(point + direction1) == region &&
                map.GetValueOrDefault(point + direction2) == region &&
                map.GetValueOrDefault(point + direction1 + direction2) != region)
            {
                cornerCount++;
            }
        }

        return cornerCount;
    }

    /// <summary>
    /// Builds regions.
    /// </summary>
    /// <param name="lines">The lines parameter.</param>
    /// <returns>Returns the computed value as <c>Dictionary<Complex, Region></c>.</returns>
    private static Dictionary<Complex, Region> BuildRegions(IEnumerable<string> lines)
    {
        var rowArray = lines.ToArray();
        var garden = (
            from y in Enumerable.Range(0, rowArray.Length)
            from x in Enumerable.Range(0, rowArray[0].Length)
            select new KeyValuePair<Complex, char>(x + y * _down, rowArray[y][x])
        ).ToDictionary();

        var regions = new Dictionary<Complex, Region>();
        var unprocessedPositions = garden.Keys.ToHashSet();
        while (unprocessedPositions.Any())
        {
            var startPoint = unprocessedPositions.First();
            var region = new Region { startPoint };

            var queue = new Queue<Complex>();
            queue.Enqueue(startPoint);

            var plantType = garden[startPoint];

            while (queue.Any())
            {
                var point = queue.Dequeue();
                regions[point] = region;
                unprocessedPositions.Remove(point);
                foreach (var direction in new[] { _up, _down, _left, _right })
                {
                    if (!region.Contains(point + direction) && garden.GetValueOrDefault(point + direction) == plantType)
                    {
                        region.Add(point + direction);
                        queue.Enqueue(point + direction);
                    }
                }
            }
        }

        return regions;
    }
}



