using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2022.Challenges;

/// <summary>
/// Day 16 scenario: Proboscidea Volcanium.
/// This class implements Advent of Code 2022 Day 16 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 16: Proboscidea Volcanium")]
public class Day16ProboscideaVolcanium
{
    private static int PartOneExpectedResult => 2183;
    private static int PartTwoExpectedResult => 2911;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2022", "Inputs", "Day16ProboscideaVolcanium-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Solve(Input, true, 30);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Solve(Input, false, 26);
        return output;
    }


    private record Map(int[,] Distances, Valve[] Valves);

    private record Valve(int Id, string Name, int FlowRate, string[] Tunnels);

    /// <summary>
    /// Executes helper logic for Solve.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="humanOnly">The humanOnly parameter.</param>
    /// <param name="time">The time parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int Solve(string input, bool humanOnly, int time)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        var map = Parse(input);
        var start = map.Valves.Single(x => x.Name == "AA");
        var valvesToOpen = map.Valves.Where(valve => valve.FlowRate > 0).ToArray();

        var cache = new Dictionary<string, int>();
        if (humanOnly)
        {
            return MaxFlow(cache, map, start, valvesToOpen.ToHashSet(), time);
        }
        else
        {
            return Pairings(valvesToOpen).Select(pairing =>
                MaxFlow(cache, map, start, pairing.human, time) +
                MaxFlow(cache, map, start, pairing.elephant, time)
            ).Max();
        }
    }

    // Divide the valves between human and elephant in all possible ways
    /// <summary>
    /// Executes helper logic for Pairings.
    /// </summary>
    /// <param name="valves">The valves parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<(HashSet<Valve> human, HashSet<Valve> elephant)></c>.</returns>
    private static IEnumerable<(HashSet<Valve> human, HashSet<Valve> elephant)> Pairings(Valve[] valves)
    {
        var maxMask = 1 << (valves.Length - 1);

        for (var mask = 0; mask < maxMask; mask++)
        {
            var elephant = new HashSet<Valve>();
            var human = new HashSet<Valve>();

            elephant.Add(valves[0]);

            for (var ivalve = 1; ivalve < valves.Length; ivalve++)
            {
                if ((mask & (1 << ivalve)) == 0)
                {
                    human.Add(valves[ivalve]);
                }
                else
                {
                    elephant.Add(valves[ivalve]);
                }
            }

            yield return (human, elephant);
        }
    }

    private static int MaxFlow(
        Dictionary<string, int> cache,
        Map map,
        Valve currentValve,
        HashSet<Valve> valves,
        int remainingTime
    )
    {
        var key =
            remainingTime + "-" +
            currentValve.Id + "-" +
            string.Join("-", valves.OrderBy(x => x.Id).Select(x => x.Id));

        if (!cache.ContainsKey(key))
        {
            // current valve gives us this much flow:
            var flowFromValve = currentValve.FlowRate * remainingTime;

            // determine best use of the remaining time:
            var flowFromRest = 0;
            foreach (var valve in valves.ToArray())
            {
                var distance = map.Distances[currentValve.Id, valve.Id];

                if (remainingTime >= distance + 1)
                {
                    valves.Remove(valve);
                    remainingTime -= distance + 1;

                    flowFromRest = Math.Max(
                        flowFromRest, MaxFlow(cache, map, valve, valves, remainingTime));

                    remainingTime += distance + 1;
                    valves.Add(valve);
                }
            }

            cache[key] = flowFromValve + flowFromRest;
        }

        return cache[key];
    }

    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>Map</c>.</returns>
    private static Map Parse(string input)
    {
        // Valve BB has flow rate=0; tunnels lead to valve CC
        // Valve CC has flow rate=10; tunnels lead to valves DD, EE
        var valveList = new List<Valve>();
        foreach (var line in input.Split("\n"))
        {
            var name = Regex.Match(line, "Valve (.*) has").Groups[1].Value;
            var flow = int.Parse(Regex.Match(line, @"\d+").Groups[0].Value);
            var tunnels = Regex.Match(line, "to valves? (.*)").Groups[1].Value.Split(", ");
            valveList.Add(new Valve(0, name, flow, tunnels));
        }

        var valves = valveList
            .OrderByDescending(valve => valve.FlowRate)
            .Select((v, i) => v with { Id = i })
            .ToArray();

        return new Map(ComputeDistances(valves), valves);
    }

    /// <summary>
    /// Computes distances.
    /// </summary>
    /// <param name="valves">The valves parameter.</param>
    /// <returns>Returns the computed value as <c>int[,]</c>.</returns>
    private static int[,] ComputeDistances(Valve[] valves)
    {
        // Floyd-Warshall style distance calculation for every pair of valves.
        // See https://en.wikipedia.org/wiki/Floyd%E2%80%93Warshall_algorithm
        // The only change is that moving from i to i is not enabled.

        // This is an O(n^3) algorithm, but we are dealing with a low n.
        var valveCount = valves.Length;

        // Just "big enough" so that infinity + infinity still fits in an int.
        var infinity = int.MaxValue / 2;

        var dist = new int[valves.Length, valves.Length];
        for (var i = 0; i < valveCount; i++)
        {
            for (var j = 0; j < valveCount; j++)
            {
                var neighbours = valves[i].Tunnels.Contains(valves[j].Name);
                dist[i, j] = neighbours ? 1 : infinity;
            }
        }

        for (var intermediate = 0; intermediate < valveCount; intermediate++)
        {
            for (var i = 0; i < valveCount; i++)
            {
                for (var j = 0; j < valveCount; j++)
                {
                    dist[i, j] = Math.Min(dist[i, j], dist[i, intermediate] + dist[intermediate, j]);
                }
            }
        }

        return dist;
    }
}




