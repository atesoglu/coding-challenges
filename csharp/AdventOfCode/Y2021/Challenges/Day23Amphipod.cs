using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2021.Challenges;

/// <summary>
/// Day 23 scenario: Amphipod.
/// This class implements Advent of Code 2021 Day 23 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 23: Amphipod")]
public class Day23Amphipod
{
    private static int PartOneExpectedResult => 19046;
    private static int PartTwoExpectedResult => 47484;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2021", "Inputs", "Day23Amphipod-input.txt"), Encoding.UTF8);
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
        var output = Solve(Upscale(Input));
        return output;
    }

    /// <summary>
    /// Executes helper logic for Upscale.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>string</c>.</returns>
    private static string Upscale(string input)
    {
        var lines = input.Replace("\r\n", "\n").Split('\n', StringSplitOptions.RemoveEmptyEntries).ToList();
        lines.Insert(3, "  #D#C#B#A#");
        lines.Insert(4, "  #D#B#A#C#");
        return string.Join("\n", lines);
    }

    /// <summary>
    /// Executes helper logic for Solve.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int Solve(string input)
    {
        var start = Parse(input);
        var depth = start.Rooms[0].Length;

        var priorityQueue = new PriorityQueue<State, int>();
        var bestCostByState = new Dictionary<State, int>();

        priorityQueue.Enqueue(start, 0);
        bestCostByState[start] = 0;

        while (priorityQueue.TryDequeue(out var state, out var cost))
        {
            if (cost != bestCostByState.GetValueOrDefault(state, int.MaxValue))
            {
                continue;
            }

            if (IsGoal(state))
            {
                return cost;
            }

            foreach (var (next, extra) in Neighbors(state, depth))
            {
                var nextCost = cost + extra;
                if (nextCost < bestCostByState.GetValueOrDefault(next, int.MaxValue))
                {
                    bestCostByState[next] = nextCost;
                    priorityQueue.Enqueue(next, nextCost);
                }
            }
        }

        throw new Exception();
    }

    /// <summary>
    /// Executes helper logic for Neighbors.
    /// </summary>
    /// <param name="state">The state parameter.</param>
    /// <param name="depth">The depth parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<(State next, int cost)></c>.</returns>
    private static IEnumerable<(State next, int cost)> Neighbors(State state, int depth)
    {
        var hall = state.Hall;

        // Move hallway amphipods directly into their destination rooms when possible.
        for (var i = 0; i < hall.Length; i++)
        {
            var amphipod = hall[i];
            if (amphipod == '.')
            {
                continue;
            }

            var room = amphipod - 'A';
            var door = Door(room);
            var roomChars = state.Rooms[room];

            if (!roomChars.All(c => c == '.' || c == amphipod))
            {
                continue;
            }

            if (!HallwayClear(hall, i, door))
            {
                continue;
            }

            var depthIdx = roomChars.LastIndexOf('.');
            if (depthIdx < 0)
            {
                continue;
            }

            var nextHall = ReplaceAt(hall, i, '.');
            var nextRoom = ReplaceAt(roomChars, depthIdx, amphipod);
            var next = state.WithRoom(room, nextRoom) with { Hall = nextHall };

            var steps = Math.Abs(i - door) + depthIdx + 1;
            yield return (next, steps * Energy(amphipod));
        }

        // Move amphipods from rooms into hallway.
        for (var room = 0; room < 4; room++)
        {
            var roomChars = state.Rooms[room];
            var expected = (char)('A' + room);

            if (roomChars.All(c => c == '.' || c == expected))
            {
                continue;
            }

            var depthIdx = -1;
            for (var roomDepth = 0; roomDepth < depth; roomDepth++)
            {
                if (roomChars[roomDepth] != '.')
                {
                    depthIdx = roomDepth;
                    break;
                }
            }

            if (depthIdx < 0)
            {
                continue;
            }

            var mover = roomChars[depthIdx];
            var door = Door(room);

            foreach (var pos in ReachableHallStops(hall, door))
            {
                var nextHall = ReplaceAt(hall, pos, mover);
                var nextRoom = ReplaceAt(roomChars, depthIdx, '.');
                var next = state.WithRoom(room, nextRoom) with { Hall = nextHall };

                var steps = depthIdx + 1 + Math.Abs(pos - door);
                yield return (next, steps * Energy(mover));
            }
        }
    }

    /// <summary>
    /// Executes helper logic for Reachable Hall Stops.
    /// </summary>
    /// <param name="hall">The hall parameter.</param>
    /// <param name="door">The door parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<int></c>.</returns>
    private static IEnumerable<int> ReachableHallStops(string hall, int door)
    {
        // left
        for (var i = door - 1; i >= 0; i--)
        {
            if (hall[i] != '.')
            {
                break;
            }

            if (i is 2 or 4 or 6 or 8)
            {
                continue;
            }

            yield return i;
        }

        // right
        for (var i = door + 1; i < hall.Length; i++)
        {
            if (hall[i] != '.')
            {
                break;
            }

            if (i is 2 or 4 or 6 or 8)
            {
                continue;
            }

            yield return i;
        }
    }

    /// <summary>
    /// Executes helper logic for Hallway Clear.
    /// </summary>
    /// <param name="hall">The hall parameter.</param>
    /// <param name="from">The from parameter.</param>
    /// <param name="target">The target parameter.</param>
    /// <returns>Returns the computed value as <c>bool</c>.</returns>
    private static bool HallwayClear(string hall, int from, int target)
    {
        var step = from < target ? 1 : -1;
        for (var i = from + step; i != target + step; i += step)
        {
            if (hall[i] != '.')
            {
                return false;
            }
        }

        return true;
    }

    private static int Door(int room) => room switch
    {
        0 => 2,
        1 => 4,
        2 => 6,
        3 => 8,
        _ => throw new ArgumentOutOfRangeException(nameof(room))
    };

    private static int Energy(char amphipod) => amphipod switch
    {
        'A' => 1,
        'B' => 10,
        'C' => 100,
        'D' => 1000,
        _ => throw new ArgumentOutOfRangeException(nameof(amphipod))
    };

    /// <summary>
    /// Determines whether Goal.
    /// </summary>
    /// <param name="state">The state parameter.</param>
    /// <returns>Returns the computed value as <c>bool</c>.</returns>
    private static bool IsGoal(State state) =>
        state.Hall.All(c => c == '.') &&
        state.Rooms[0].All(c => c == 'A') &&
        state.Rooms[1].All(c => c == 'B') &&
        state.Rooms[2].All(c => c == 'C') &&
        state.Rooms[3].All(c => c == 'D');

    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>State</c>.</returns>
    private static State Parse(string input)
    {
        var lines = input.Replace("\r\n", "\n").Split('\n', StringSplitOptions.RemoveEmptyEntries);

        var hall = new string(lines[1].Skip(1).Take(11).ToArray());

        var roomLines = lines
            .Skip(2)
            .Take(lines.Length - 3)
            .Select(line => new[] { line[3], line[5], line[7], line[9] })
            .ToArray();

        var rooms = new string[4];
        for (var i = 0; i < 4; i++)
        {
            rooms[i] = new string(roomLines.Select(r => r[i]).ToArray());
        }

        return new State(hall, rooms[0], rooms[1], rooms[2], rooms[3]);
    }

    /// <summary>
    /// Executes helper logic for Replace At.
    /// </summary>
    /// <param name="text">The text parameter.</param>
    /// <param name="index">The index parameter.</param>
    /// <param name="value">The value parameter.</param>
    /// <returns>Returns the computed value as <c>string</c>.</returns>
    private static string ReplaceAt(string text, int index, char value)
    {
        var chars = text.ToCharArray();
        chars[index] = value;
        return new string(chars);
    }

    private readonly record struct State(string Hall, string R0, string R1, string R2, string R3)
    {
        public string[] Rooms => new[] { R0, R1, R2, R3 };

        public State WithRoom(int room, string value) => room switch
        {
            0 => this with { R0 = value },
            1 => this with { R1 = value },
            2 => this with { R2 = value },
            3 => this with { R3 = value },
            _ => throw new ArgumentOutOfRangeException(nameof(room))
        };
    }
}




