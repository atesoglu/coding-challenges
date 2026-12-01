using System.ComponentModel;
using System.Numerics;
using System.Text;
using Map = System.Collections.Generic.Dictionary<System.Numerics.Complex, char>;
using State = (System.Numerics.Complex pos, System.Numerics.Complex dir);

namespace AdventOfCode.Y2024.Challenges;

/// <summary>
/// Day 16 scenario: Reindeer Maze.
/// This class implements Advent of Code 2024 Day 16 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 16: Reindeer Maze")]
public class Day16ReindeerMaze
{
    private static int PartOneExpectedResult => 72400;
    private static int PartTwoExpectedResult => 435;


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

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2024", "Inputs", "Day16ReindeerMaze-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = FindBestScore(BuildMap(Lines));
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = FindBestSpots(BuildMap(Lines));
        return output;
    }

    private static readonly Complex North = -Complex.ImaginaryOne;

    private static readonly Complex South = Complex.ImaginaryOne;

    private static readonly Complex West = -1;

    private static readonly Complex East = 1;

    private static int FindBestScore(Map map) => CalculateShortestPaths(map, FindGoal(map))[FindStart(map)];

    /// <summary>
    /// Finds best Spots.
    /// </summary>
    /// <param name="map">The map parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int FindBestSpots(Map map)
    {
        var distances = CalculateShortestPaths(map, FindGoal(map));
        var startState = FindStart(map);

        var queue = new PriorityQueue<State, int>();
        queue.Enqueue(startState, distances[startState]);

        var bestSpots = new HashSet<State> { startState };
        while (queue.TryDequeue(out var currentState, out var remainingScore))
        {
            foreach (var (nextState, cost) in GetPossibleMoves(map, currentState, forward: true))
            {
                var nextRemainingScore = remainingScore - cost;
                if (!bestSpots.Contains(nextState) && distances[nextState] == nextRemainingScore)
                {
                    bestSpots.Add(nextState);
                    queue.Enqueue(nextState, nextRemainingScore);
                }
            }
        }

        return bestSpots.DistinctBy(state => state.pos).Count();
    }

    /// <summary>
    /// Calculates shortest Paths.
    /// </summary>
    /// <param name="map">The map parameter.</param>
    /// <param name="goal">The goal parameter.</param>
    /// <returns>Returns the computed value as <c>Dictionary<State, int></c>.</returns>
    private static Dictionary<State, int> CalculateShortestPaths(Map map, Complex goal)
    {
        var distances = new Dictionary<State, int>();
        var queue = new PriorityQueue<State, int>();

        foreach (var direction in new[] { North, East, West, South })
        {
            queue.Enqueue((goal, direction), 0);
            distances[(goal, direction)] = 0;
        }

        while (queue.TryDequeue(out var currentState, out var totalDistance))
        {
            foreach (var (nextState, cost) in GetPossibleMoves(map, currentState, forward: false))
            {
                var nextCost = totalDistance + cost;

                if (!distances.TryGetValue(nextState, out var oldCost))
                {
                    oldCost = int.MaxValue;
                }

                if (nextCost < oldCost)
                {
                    distances[nextState] = nextCost;
                    queue.Enqueue(nextState, nextCost);
                }
            }
        }

        return distances;
    }

    /// <summary>
    /// Gets possible Moves.
    /// </summary>
    /// <param name="map">The map parameter.</param>
    /// <param name="state">The state parameter.</param>
    /// <param name="forward">The forward parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<(State, int cost)></c>.</returns>
    private static IEnumerable<(State, int cost)> GetPossibleMoves(Map map, State state, bool forward)
    {
        foreach (var direction in new[] { North, East, West, South })
        {
            if (direction == state.dir)
            {
                var position = forward ? state.pos + direction : state.pos - direction;

                if (!map.TryGetValue(position, out var cell) || cell != '#')
                {
                    yield return ((position, direction), 1);
                }
            }
            else if (direction != -state.dir)
            {
                yield return ((state.pos, direction), 1000);
            }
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
            select new KeyValuePair<Complex, char>(x + y * South, rowArray[y][x])
        ).ToDictionary();
    }

    private static Complex FindGoal(Map map) => map.Keys.Single(key => map[key] == 'E');

    private static State FindStart(Map map) => (map.Keys.Single(key => map[key] == 'S'), East);
}



