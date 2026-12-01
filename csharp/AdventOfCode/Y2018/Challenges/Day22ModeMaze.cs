using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2018.Challenges;

/// <summary>
/// Day 22 scenario: Mode Maze.
/// This class implements Advent of Code 2018 Day 22 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 22: Mode Maze")]
public class Day22ModeMaze
{
    private static int PartOneExpectedResult => 7743;
    private static int PartTwoExpectedResult => 1029;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2018", "Inputs", "Day22ModeMaze-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var (targetX, targetY, regionType) = Parse(Input);
        var riskLevel = 0;
        for (var y = 0; y <= targetY; y++)
        {
            for (var x = 0; x <= targetX; x++)
            {
                riskLevel += (int)regionType(x, y);
            }
        }

        var output = riskLevel;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = 0;


        var (targetX, targetY, regionType) = Parse(Input);
        var openStates = new PQueue<((int x, int y) pos, Tool tool, int elapsedMinutes)>();
        var visitedStates = new HashSet<((int x, int y), Tool tool)>();

        IEnumerable<((int x, int y) pos, Tool tool, int transitionCost)> Neighbours((int x, int y) pos, Tool tool)
        {
            yield return regionType(pos.x, pos.y) switch
            {
                RegionType.Rocky => (pos, tool == Tool.ClimbingGear ? Tool.Torch : Tool.ClimbingGear, 7),
                RegionType.Narrow => (pos, tool == Tool.Torch ? Tool.Nothing : Tool.Torch, 7),
                RegionType.Wet => (pos, tool == Tool.ClimbingGear ? Tool.Nothing : Tool.ClimbingGear, 7),
                _ => throw new ArgumentException()
            };

            foreach (var dx in new[] { -1, 0, 1 })
            {
                foreach (var dy in new[] { -1, 0, 1 })
                {
                    if (Math.Abs(dx) + Math.Abs(dy) != 1)
                    {
                        continue;
                    }

                    var posNew = (x: pos.x + dx, y: pos.y + dy);
                    if (posNew.x < 0 || posNew.y < 0)
                    {
                        continue;
                    }

                    switch (regionType(posNew.x, posNew.y))
                    {
                        case RegionType.Rocky when tool == Tool.ClimbingGear || tool == Tool.Torch:
                        case RegionType.Narrow when tool == Tool.Torch || tool == Tool.Nothing:
                        case RegionType.Wet when tool == Tool.ClimbingGear || tool == Tool.Nothing:
                            yield return (posNew, tool, 1);
                            break;
                    }
                }
            }
        }

        openStates.Enqueue(0, ((0, 0), Tool.Torch, 0));

        while (openStates.Any())
        {
            var state = openStates.Dequeue();
            var (pos, tool, elapsedMinutes) = state;

            if (pos.x == targetX && pos.y == targetY && tool == Tool.Torch)
            {
                output = elapsedMinutes;
                break;
            }

            var stateKey = (pos, tool);
            if (visitedStates.Contains(stateKey))
            {
                continue;
            }

            visitedStates.Add(stateKey);

            foreach (var (newPos, newTool, transitionCost) in Neighbours(pos, tool))
            {
                openStates.Enqueue(
                    elapsedMinutes + transitionCost + Math.Abs(newPos.x - targetX) + Math.Abs(newPos.y - targetY),
                    (newPos, newTool, elapsedMinutes + transitionCost)
                );
            }
        }

        return output;
    }

    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>(int targetX, int targetY, Func<int, int, RegionType> regionType)</c>.</returns>
    private static (int targetX, int targetY, Func<int, int, RegionType> regionType) Parse(string input)
    {
        var lines = input.Split("\n");
        var depth = Regex.Matches(lines[0], @"\d+").Select(match => int.Parse(match.Value)).Single();
        var target = Regex.Matches(lines[1], @"\d+").Select(match => int.Parse(match.Value)).ToArray();
        var (targetX, targetY) = (target[0], target[1]);

        var erosionModulo = 20183;

        var erosionLevelCache = new Dictionary<(int, int), int>();

        int ErosionLevel(int x, int y)
        {
            var key = (x, y);
            if (!erosionLevelCache.ContainsKey(key))
            {
                if (x == targetX && y == targetY)
                {
                    erosionLevelCache[key] = depth;
                }
                else if (x == 0 && y == 0)
                {
                    erosionLevelCache[key] = depth;
                }
                else if (x == 0)
                {
                    erosionLevelCache[key] = (y * 48271 + depth) % erosionModulo;
                }
                else if (y == 0)
                {
                    erosionLevelCache[key] = (x * 16807 + depth) % erosionModulo;
                }
                else
                {
                    erosionLevelCache[key] = (ErosionLevel(x, y - 1) * ErosionLevel(x - 1, y) + depth) % erosionModulo;
                }
            }

            return erosionLevelCache[key];
        }

        RegionType RegionType(int x, int y)
        {
            return (RegionType)(ErosionLevel(x, y) % 3);
        }

        return (targetX, targetY, RegionType);
    }
}

internal enum RegionType
{
    Rocky = 0,
    Wet = 1,
    Narrow = 2
}

internal enum Tool
{
    Nothing,
    Torch,
    ClimbingGear
}

internal class PQueue<T>
{
    private readonly SortedDictionary<int, Queue<T>> _queuesByPriority = new SortedDictionary<int, Queue<T>>();

    public bool Any()
    {
        return _queuesByPriority.Any();
    }

    public void Enqueue(int priority, T item)
    {
        if (!_queuesByPriority.ContainsKey(priority))
        {
            _queuesByPriority[priority] = new Queue<T>();
        }

        _queuesByPriority[priority].Enqueue(item);
    }

    public T Dequeue()
    {
        var priority = _queuesByPriority.Keys.First();
        var itemsAtPriority = _queuesByPriority[priority];
        var item = itemsAtPriority.Dequeue();
        if (!itemsAtPriority.Any())
        {
            _queuesByPriority.Remove(priority);
        }

        return item;
    }
}




