using System.ComponentModel;
using System.Numerics;
using System.Text;
using Map = System.Collections.Generic.Dictionary<System.Numerics.Complex, char>;
using Node = long;

namespace AdventOfCode.Y2023.Challenges;

/// <summary>
/// Day 23 scenario: A Long Walk.
/// This class implements Advent of Code 2023 Day 23 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 23: A Long Walk")]
public class Day23ALongWalk
{
    private static int PartOneExpectedResult => 2298;
    private static int PartTwoExpectedResult => 6602;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2023", "Inputs", "Day23ALongWalk-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Solve(Input);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Solve(RemoveSlopes(Input));
        return output;
    }


    // Instead of dealing with the 'map' tiles directly, we convert it to a graph.
    // Nodes: the entry tile, the exit and the crossroad tiles.
    // Edges: two nodes are connected if there is a direct path between them that 
    //        doesn't contain crossroads.
    // This reduces a problem to ~30 nodes and 120 edges for the Part 2 case
    // which can be solved using a dynamic programming approach.

    private static readonly Complex Up = -Complex.ImaginaryOne;

    private static readonly Complex Down = Complex.ImaginaryOne;

    private static readonly Complex Left = -1;

    private static readonly Complex Right = 1;

    private static readonly Complex[] Dirs = [Up, Down, Left, Right];

    /// <summary>
    /// Executes helper logic for new.
    /// </summary>
    /// <returns>Returns the computed value as <c>readonly Dictionary<char, Complex[]> Exits =</c>.</returns>
    private static readonly Dictionary<char, Complex[]> Exits = new()
    {
        ['<'] = [Left],
        ['>'] = [Right],
        ['^'] = [Up],
        ['v'] = [Down],
        ['.'] = Dirs,
        ['#'] = []
    };

    private static string RemoveSlopes(string input) => string.Join("", input.Select(tile => ">v<^".Contains(tile) ? '.' : tile));

    /// <summary>
    /// Executes helper logic for Solve.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int Solve(string input)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        var (nodes, edges) = MakeGraph(input);
        var (start, goal) = (nodes.First(), nodes.Last());

        // Dynamic programming using a cache, 'visited' is a bitset of 'nodes'.
        var cache = new Dictionary<(Node, long), int>();

        int LongestPath(Node node, long visited)
        {
            if (node == goal)
            {
                return 0;
            }
            else if ((visited & node) != 0)
            {
                return int.MinValue; // small enough to represent '-infinity'
            }

            var key = (node, visited);
            if (!cache.ContainsKey(key))
            {
                cache[key] = edges
                    .Where(edge => edge.Start == node)
                    .Select(edge => edge.Distance + LongestPath(edge.End, visited | node))
                    .Max();
            }

            return cache[key];
        }

        return LongestPath(start, 0);
    }

    /// <summary>
    /// Executes helper logic for Make Graph.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>(Node[], Edge[])</c>.</returns>
    private static (Node[], Edge[]) MakeGraph(string input)
    {
        var map = ParseMap(input);

        // row-major order: 'entry' node comes first and 'exit' is last
        var nodePos = (
            from pos in map.Keys
            orderby pos.Imaginary, pos.Real
            where IsFree(map, pos) && !IsRoad(map, pos)
            select pos
        ).ToArray();

        var nodes = (
            from i in Enumerable.Range(0, nodePos.Length) select 1L << i
        ).ToArray();

        var edges = (
            from i in Enumerable.Range(0, nodePos.Length)
            from j in Enumerable.Range(0, nodePos.Length)
            where i != j
            let distance = Distance(map, nodePos[i], nodePos[j])
            where distance > 0
            select new Edge(nodes[i], nodes[j], distance)
        ).ToArray();

        return (nodes, edges);
    }

    // Length of the road between two crossroads; -1 if not neighbours
    /// <summary>
    /// Executes helper logic for Distance.
    /// </summary>
    /// <param name="map">The map parameter.</param>
    /// <param name="crossroadA">The crossroadA parameter.</param>
    /// <param name="crossroadB">The crossroadB parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int Distance(Map map, Complex crossroadA, Complex crossroadB)
    {
        var queue = new Queue<(Complex, int)>();
        queue.Enqueue((crossroadA, 0));

        var visited = new HashSet<Complex> { crossroadA };
        while (queue.Any())
        {
            var (pos, dist) = queue.Dequeue();
            foreach (var dir in Exits[map[pos]])
            {
                var nextPos = pos + dir;
                if (nextPos == crossroadB)
                {
                    return dist + 1;
                }
                else if (IsRoad(map, nextPos) && !visited.Contains(nextPos))
                {
                    visited.Add(nextPos);
                    queue.Enqueue((nextPos, dist + 1));
                }
            }
        }

        return -1;
    }

    /// <summary>
    /// Determines whether Free.
    /// </summary>
    /// <param name="map">The map parameter.</param>
    /// <param name="pos">The pos parameter.</param>
    /// <returns>Returns the computed value as <c>bool</c>.</returns>
    private static bool IsFree(Map map, Complex pos) =>
        map.ContainsKey(pos) && map[pos] != '#';

    /// <summary>
    /// Determines whether Road.
    /// </summary>
    /// <param name="map">The map parameter.</param>
    /// <param name="pos">The pos parameter.</param>
    /// <returns>Returns the computed value as <c>bool</c>.</returns>
    private static bool IsRoad(Map map, Complex pos) =>
        IsFree(map, pos) && Dirs.Count(dir => IsFree(map, pos + dir)) == 2;

    /// <summary>
    /// Parses map.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>Map</c>.</returns>
    private static Map ParseMap(string input)
    {
        var lines = input.Split('\n');
        return (
            from irow in Enumerable.Range(0, lines.Length)
            from icol in Enumerable.Range(0, lines[0].Length)
            let pos = new Complex(icol, irow)
            select new KeyValuePair<Complex, char>(pos, lines[irow][icol])
        ).ToDictionary();
    }
}

internal record Edge(Node Start, Node End, int Distance);




