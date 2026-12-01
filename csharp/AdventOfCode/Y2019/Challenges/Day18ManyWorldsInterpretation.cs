using System.Collections.Immutable;
using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2019.Challenges;

/// <summary>
/// Day 18 scenario: Many Worlds Interpretation.
/// This class implements Advent of Code 2019 Day 18 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 18: Many Worlds Interpretation")]
public class Day18ManyWorldsInterpretation
{
    private static int PartOneExpectedResult => 4350;
    private static int PartTwoExpectedResult => 2348;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2019", "Inputs", "Day18ManyWorldsInterpretation-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var maze = new Maze(Input);

        var dependencies = GenerateDependencies(maze);
        var output = Solve(maze);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var totalDistance = 0;
        foreach (var subMaze in GenerateSubMazes(Input))
        {
            var maze = new Maze(subMaze);

            var dependencies = GenerateDependencies(maze);
            totalDistance += Solve(maze);
        }

        var output = totalDistance;
        return output;
    }

    /// <summary>
    /// Generates sub Mazes.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<string></c>.</returns>
    private static IEnumerable<string> GenerateSubMazes(string input)
    {
        var grid = input.Replace("\r\n", "\n").Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(line => line.ToCharArray()).ToArray();
        var rowCount = grid.Length;
        var colCount = grid[0].Length;
        var halfRow = rowCount / 2;
        var halfCol = colCount / 2;
        var pattern = "@#@\n###\n@#@".Split();
        foreach (var deltaRow in new[] { -1, 0, 1 })
        {
            foreach (var deltaCol in new[] { -1, 0, 1 })
            {
                grid[halfRow + deltaRow][halfCol + deltaCol] = pattern[1 + deltaRow][1 + deltaCol];
            }
        }

        foreach (var (startRow, startCol) in new[] { (0, 0), (0, halfCol + 1), (halfRow + 1, 0), (halfRow + 1, halfCol + 1) })
        {
            var subMazeText = "";
            for (var row = 0; row < halfRow; row++)
            {
                subMazeText += string.Join("", grid[row + startRow].Skip(startCol).Take(halfCol)) + "\n";
            }

            for (var door = 'A'; door <= 'Z'; door++)
            {
                if (!subMazeText.Contains(char.ToLower(door)))
                {
                    subMazeText = subMazeText.Replace(door, '.');
                }
            }

            subMazeText = subMazeText.Substring(0, subMazeText.Length - 1);
            yield return subMazeText;
        }
    }

    /// <summary>
    /// Executes helper logic for Solve.
    /// </summary>
    /// <param name="maze">The maze parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int Solve(Maze maze)
    {
        var dependencies = GenerateDependencies(maze);
        var cache = new Dictionary<string, int>();

        return SolveRecursive('@', dependencies.Keys.ToImmutableHashSet(), cache, dependencies, maze);
    }

    /// <summary>
    /// Executes helper logic for Solve Recursive.
    /// </summary>
    /// <param name="currentItem">The currentItem parameter.</param>
    /// <param name="keys">The keys parameter.</param>
    /// <param name="string">The string parameter.</param>
    /// <param name="cache">The cache parameter.</param>
    /// <param name="char">The char parameter.</param>
    /// <param name="dependencies">The dependencies parameter.</param>
    /// <param name="maze">The maze parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int SolveRecursive(char currentItem, ImmutableHashSet<char> keys, Dictionary<string, int>? cache, Dictionary<char, ImmutableHashSet<char>>? dependencies, Maze maze)
    {
        if (keys.Count == 0)
        {
            return 0;
        }

        var cacheKey = currentItem + string.Join("", keys);

        if (!cache.ContainsKey(cacheKey))
        {
            var result = int.MaxValue;
            foreach (var key in keys)
            {
                if (dependencies[key].Intersect(keys).Count == 0)
                {
                    var distance = maze.Distance(currentItem, key) + SolveRecursive(key, keys.Remove(key), cache, dependencies, maze);
                    result = Math.Min(distance, result);
                }
            }

            cache[cacheKey] = result;
        }

        return cache[cacheKey];
    }

    /// <summary>
    /// Generates dependencies.
    /// </summary>
    /// <param name="maze">The maze parameter.</param>
    /// <returns>Returns the computed value as <c>Dictionary<char, ImmutableHashSet<char>></c>.</returns>
    private static Dictionary<char, ImmutableHashSet<char>> GenerateDependencies(Maze maze)
    {
        var queue = new Queue<((int irow, int icol) pos, string dependsOn)>();
        var startPos = maze.Find('@');
        var initialDependencies = "";
        queue.Enqueue((startPos, initialDependencies));

        var dependenciesByKey = new Dictionary<char, ImmutableHashSet<char>>();
        var seen = new HashSet<(int irow, int icol)> { startPos };
        while (queue.Any())
        {
            var (pos, dependsOn) = queue.Dequeue();

            foreach (var (drow, dcol) in new[] { (-1, 0), (1, 0), (0, -1), (0, 1) })
            {
                var nextPos = (pos.irow + drow, pos.icol + dcol);
                var tileChar = maze.Look(nextPos);

                if (seen.Contains(nextPos) || tileChar == '#')
                {
                    continue;
                }

                seen.Add(nextPos);
                var nextDependencies = dependsOn;

                if (char.IsLower(tileChar))
                {
                    dependenciesByKey[tileChar] = ImmutableHashSet.CreateRange(dependsOn);
                }

                if (char.IsLetter(tileChar))
                {
                    nextDependencies += char.ToLower(tileChar);
                }

                queue.Enqueue((nextPos, nextDependencies));
            }
        }

        return dependenciesByKey;
    }
}

internal class Maze
{
    private readonly string[] _maze;

    public Maze(string mapText)
    {
        this._maze = mapText.Replace("\r\n", "\n").Split("\n", StringSplitOptions.RemoveEmptyEntries);
    }

    private int Ccol => _maze[0].Length;
    private int Crow => _maze.Length;
    private readonly Dictionary<char, (int, int)> _positionCache = new Dictionary<char, (int, int)>();
    private readonly Dictionary<(char, char), int> _distanceCache = new Dictionary<(char, char), int>();

    public char Look((int irow, int icol) pos)
    {
        var (irow, icol) = pos;
        if (irow < 0 || irow >= Crow || icol < 0 || icol >= Ccol)
        {
            return '#';
        }

        return _maze[irow][icol];
    }

    public (int irow, int icol) Find(char marker)
    {
        if (!_positionCache.ContainsKey(marker))
        {
            for (var irow = 0; irow < Crow; irow++)
            {
                for (var icol = 0; icol < Ccol; icol++)
                {
                    if (_maze[irow][icol] == marker)
                    {
                        _positionCache[marker] = (irow, icol);
                        return _positionCache[marker];
                    }
                }
            }

            throw new Exception();
        }
        else
        {
            return _positionCache[marker];
        }
    }


    public int Distance(char chA, char chB)
    {
        var key = (chA, chB);
        if (!_distanceCache.ContainsKey(key))
        {
            _distanceCache[key] = ComputeDistance(chA, chB);
        }

        return _distanceCache[key];
    }

    private int ComputeDistance(char chA, char chB)
    {
        var pos = Find(chA);
        if (chA == chB)
        {
            return 0;
        }

        var queue = new Queue<((int irow, int icol) pos, int dist)>();
        var dist = 0;
        queue.Enqueue((pos, dist));

        var seen = new HashSet<(int irow, int icol)> { pos };
        while (queue.Any())
        {
            (pos, dist) = queue.Dequeue();

            foreach (var (drow, dcol) in new[] { (-1, 0), (1, 0), (0, -1), (0, 1) })
            {
                var nextPos = (pos.irow + drow, pos.icol + dcol);
                var tileChar = Look(nextPos);

                if (seen.Contains(nextPos) || tileChar == '#')
                {
                    continue;
                }

                seen.Add(nextPos);
                var nextDist = dist + 1;

                if (tileChar == chB)
                {
                    return nextDist;
                }
                else
                {
                    queue.Enqueue((nextPos, nextDist));
                }
            }
        }

        throw new Exception();
    }
}




