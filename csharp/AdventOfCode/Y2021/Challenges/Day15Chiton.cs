using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2021.Challenges;

/// <summary>
/// Day 15 scenario: Chiton.
/// This class implements Advent of Code 2021 Day 15 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 15: Chiton")]
public class Day15Chiton
{
    private static int PartOneExpectedResult => 415;
    private static int PartTwoExpectedResult => 2864;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2021", "Inputs", "Day15Chiton-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Solve(GetRiskLevelMap(Input));
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Solve(ScaleUp(GetRiskLevelMap(Input)));
        return output;
    }


    /// <summary>
    /// Executes helper logic for Solve.
    /// </summary>
    /// <param name="Point">The Point parameter.</param>
    /// <param name="riskMap">The riskMap parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int Solve(Dictionary<Point, int> riskMap)
    {
        // Disjktra algorithm

        var topLeft = new Point(0, 0);
        var bottomRight = new Point(riskMap.Keys.MaxBy(point => point.X).X, riskMap.Keys.MaxBy(point => point.Y).Y);

        // Visit points in order of cumulated risk
        // â­ .Net 6 finally has a PriorityQueue collection :)
        var queue = new PriorityQueue<Point, int>();
        var totalRiskMap = new Dictionary<Point, int>();

        totalRiskMap[topLeft] = 0;
        queue.Enqueue(topLeft, 0);

        // Go until we find the bottom right corner
        while (true)
        {
            var point = queue.Dequeue();

            if (point == bottomRight)
            {
                break;
            }

            foreach (var neighbour in Neighbours(point))
            {
                if (riskMap.ContainsKey(neighbour))
                {
                    var totalRiskThroughPoint = totalRiskMap[point] + riskMap[neighbour];
                    if (totalRiskThroughPoint < totalRiskMap.GetValueOrDefault(neighbour, int.MaxValue))
                    {
                        totalRiskMap[neighbour] = totalRiskThroughPoint;
                        queue.Enqueue(neighbour, totalRiskThroughPoint);
                    }
                }
            }
        }

        // return bottom right corner's total risk:
        return totalRiskMap[bottomRight];
    }

    // Create an 5x scaled up map, as described in part 2
    /// <summary>
    /// Executes helper logic for Scale Up.
    /// </summary>
    /// <param name="Point">The Point parameter.</param>
    /// <param name="map">The map parameter.</param>
    /// <returns>Returns the computed value as <c>Dictionary<Point, int></c>.</returns>
    private static Dictionary<Point, int> ScaleUp(Dictionary<Point, int> map)
    {
        var (ccol, crow) = (map.Keys.MaxBy(point => point.X).X + 1, map.Keys.MaxBy(point => point.Y).Y + 1);

        var res = new Dictionary<Point, int>(
            from y in Enumerable.Range(0, crow * 5)
            from x in Enumerable.Range(0, ccol * 5)

            // x, y and risk level in the original map:
            let tileY = y % crow
            let tileX = x % ccol
            let tileRiskLevel = map[new Point(tileX, tileY)]

            // risk level is increased by tile distance from origin:
            let tileDistance = y / crow + x / ccol

            // risk level wraps around from 9 to 1:
            let riskLevel = (tileRiskLevel + tileDistance - 1) % 9 + 1
            select new KeyValuePair<Point, int>(new Point(x, y), riskLevel)
        );

        return res;
    }

    // store the points in a dictionary so that we can iterate over them and 
    // to easily deal with points outside the area
    /// <summary>
    /// Gets risk Level Map.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>Dictionary<Point, int></c>.</returns>
    private static Dictionary<Point, int> GetRiskLevelMap(string input)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        var map = input.Split("\n");
        return new Dictionary<Point, int>(
            from y in Enumerable.Range(0, map.Length)
            from x in Enumerable.Range(0, map[0].Length)
            select new KeyValuePair<Point, int>(new Point(x, y), map[y][x] - '0')
        );
    }

    /// <summary>
    /// Executes helper logic for Neighbours.
    /// </summary>
    /// <param name="point">The point parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<Point></c>.</returns>
    private static IEnumerable<Point> Neighbours(Point point) =>
    [
        point with { Y = point.Y + 1 },
        point with { Y = point.Y - 1 },
        point with { X = point.X + 1 },
        point with { X = point.X - 1 }
    ];

    private record Point(int X, int Y);
}




