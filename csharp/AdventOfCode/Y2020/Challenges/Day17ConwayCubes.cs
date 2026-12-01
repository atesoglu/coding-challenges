using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2020.Challenges;

/// <summary>
/// Day 17 scenario: Conway Cubes.
/// This class implements Advent of Code 2020 Day 17 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 17: Conway Cubes")]
public class Day17ConwayCubes
{
    private static int PartOneExpectedResult => 372;
    private static int PartTwoExpectedResult => 1896;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2020", "Inputs", "Day17ConwayCubes-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var deltas = (from deltaX in new[] { -1, 0, 1 }
            from deltaY in new[] { -1, 0, 1 }
            from deltaZ in new[] { -1, 0, 1 }
            where deltaX != 0 || deltaY != 0 || deltaZ != 0
            select (deltaX, deltaY, deltaZ)).ToArray();

        var output = Solve(
            Input,
            (x, y) => (x: x, y: y, z: 0),
            (p) => deltas.Select(delta => (p.x + delta.deltaX, p.y + delta.deltaY, p.z + delta.deltaZ)));
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var deltas = (from deltaX in new[] { -1, 0, 1 }
            from deltaY in new[] { -1, 0, 1 }
            from deltaZ in new[] { -1, 0, 1 }
            from deltaW in new[] { -1, 0, 1 }
            where deltaX != 0 || deltaY != 0 || deltaZ != 0 || deltaW != 0
            select (deltaX, deltaY, deltaZ, deltaW)).ToArray();

        var output = Solve(
            Input,
            (x, y) => (x: x, y: y, z: 0, w: 0),
            (p) => deltas.Select(delta => (p.x + delta.deltaX, p.y + delta.deltaY, p.z + delta.deltaZ, p.w + delta.deltaW)));
        return output;
    }

    private static int Solve<T>(string input, Func<int, int, T> create, Func<T, IEnumerable<T>> neighbours)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        var lines = input.Split("\n");
        var (width, height) = (lines[0].Length, lines.Length);
        var activePoints = new HashSet<T>(
            from x in Enumerable.Range(0, width)
            from y in Enumerable.Range(0, height)
            where lines[y][x] == '#'
            select create(x, y)
        );

        for (var i = 0; i < 6; i++)
        {
            var newActivePoints = new HashSet<T>();
            var inactivePoints = new Dictionary<T, int>();

            foreach (var point in activePoints)
            {
                var activeNeighbours = 0;
                foreach (var neighbour in neighbours(point))
                {
                    if (activePoints.Contains(neighbour))
                    {
                        activeNeighbours++;
                    }
                    else
                    {
                        inactivePoints[neighbour] = inactivePoints.GetValueOrDefault(neighbour) + 1;
                    }
                }

                if (activeNeighbours == 2 || activeNeighbours == 3)
                {
                    newActivePoints.Add(point);
                }
            }

            foreach (var (point, activeNeighbours) in inactivePoints)
            {
                if (activeNeighbours == 3)
                {
                    newActivePoints.Add(point);
                }
            }

            activePoints = newActivePoints;
        }

        return activePoints.Count;
    }
}


