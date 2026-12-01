using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2022.Challenges;

/// <summary>
/// Day 19 scenario: Not Enough Minerals.
/// This class implements Advent of Code 2022 Day 19 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 19: Not Enough Minerals")]
public class Day19NotEnoughMinerals
{
    private static int PartOneExpectedResult => 1418;
    private static int PartTwoExpectedResult => 4114;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2022", "Inputs", "Day19NotEnoughMinerals-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var result = 0;
        foreach (var blueprint in Parse(Input).Where(bp => bp.Id < 100))
        {
            var maxGeodesForBlueprint = MaxGeodes(blueprint, 24);
            result += blueprint.Id * maxGeodesForBlueprint;
        }

        var output = result;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var result = 1;
        foreach (var blueprint in Parse(Input).Where(bp => bp.Id <= 3))
        {
            var maxGeodesForBlueprint = MaxGeodes(blueprint, 32);
            result *= maxGeodesForBlueprint;
        }

        var output = result;
        return output;
    }

    // Priority queue based maximum search with LOTS OF PRUNING
    /// <summary>
    /// Executes helper logic for Max Geodes.
    /// </summary>
    /// <param name="blueprint">The blueprint parameter.</param>
    /// <param name="timeLimit">The timeLimit parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int MaxGeodes(Blueprint blueprint, int timeLimit)
    {
        var queue = new PriorityQueue<State, int>();
        var seenStates = new HashSet<State>();

        Enqueue(new State(
            RemainingTime: timeLimit,
            Available: _nothing,
            Producing: _ore,
            DontBuild: 0
        ));

        var maxGeodes = 0;
        while (queue.Count > 0)
        {
            var state = queue.Dequeue();

            // Queue is ordered by potentialGeodeCount, there is
            // no point in investigating the remaining items.
            if (PotentialGeodeCount(state) < maxGeodes)
            {
                break;
            }

            if (!seenStates.Contains(state))
            {
                seenStates.Add(state);

                if (state.RemainingTime == 0)
                {
                    // time is off, just update max
                    maxGeodes = Math.Max(maxGeodes, state.Available.Geode);
                }
                else
                {
                    // What robots can be created from the available materials?
                    var buildableRobots = blueprint.Robots
                        .Where(robot => state.Available >= robot.Cost)
                        .ToArray();

                    // 1) build one of them right away
                    foreach (var robot in buildableRobots)
                    {
                        if (WorthBuilding(state, robot))
                        {
                            Enqueue(state with
                            {
                                RemainingTime = state.RemainingTime - 1,
                                Available = state.Available + state.Producing - robot.Cost,
                                Producing = state.Producing + robot.Producing,
                                DontBuild = 0
                            });
                        }
                    }

                    // 2) or wait until next round for more robot types. Don't postpone
                    //    building of robots which are already available. This is a very
                    //    very important prunning step. It's about 25 times faster if we 
                    //    do it this way.
                    Enqueue(
                        state with
                        {
                            RemainingTime = state.RemainingTime - 1,
                            Available = state.Available + state.Producing,
                            DontBuild = buildableRobots.Select(robot => robot.Id).Sum(),
                        }
                    );
                }
            }
        }

        return maxGeodes;

        // ------- 

        // Upper limit for the maximum geodes we reach when starting from this state. 
        // Let's be optimistic and suppose that in each step we will be able to build 
        // a new geode robot...
        int PotentialGeodeCount(State state)
        {
            // sum of [state.producing.geode .. state.producing.geode + state.remainingTime - 1]
            var future =
                (2 * state.Producing.Geode + state.RemainingTime - 1) * state.RemainingTime / 2;
            return state.Available.Geode + future;
        }

        bool WorthBuilding(State state, Robot robot)
        {
            // We can explicitly ignore building some robots. 
            // Robot ids are powers of 2 used as flags in the dontBuild integer.
            if ((state.DontBuild & robot.Id) != 0)
            {
                return false;
            }

            // Our factory can build just a single robot in a round. This gives as 
            // a prunning condition. Producing more material in a round that we can 
            // spend on building a new robot is worthless.
            return state.Producing + robot.Producing <= blueprint.MaxCost;
        }

        // Just add an item to the search queue, use -potentialGeodeCount as priority 
        void Enqueue(State state)
        {
            queue.Enqueue(state, -PotentialGeodeCount(state));
        }
    }

    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<Blueprint></c>.</returns>
    private static IEnumerable<Blueprint> Parse(string input)
    {
        foreach (var line in input.Split("\n"))
        {
            var numbers = Regex.Matches(line, @"(\d+)").Select(match => int.Parse(match.Value)).ToArray();
            yield return new Blueprint(
                Id: numbers[0],
                new Robot(Id: 1, Producing: _ore, Cost: numbers[1] * _ore),
                new Robot(Id: 2, Producing: _clay, Cost: numbers[2] * _ore),
                new Robot(Id: 4, Producing: _obsidian, Cost: numbers[3] * _ore + numbers[4] * _clay),
                new Robot(Id: 8, Producing: _geode, Cost: numbers[5] * _ore + numbers[6] * _obsidian)
            );
        }
    }

    private static Material _nothing = new Material(0, 0, 0, 0);

    private static Material _ore = new Material(1, 0, 0, 0);

    private static Material _clay = new Material(0, 1, 0, 0);

    private static Material _obsidian = new Material(0, 0, 1, 0);

    private static Material _geode = new Material(0, 0, 0, 1);

    private record Material(int Ore, int Clay, int Obsidian, int Geode)
    {
        public static Material operator *(int multiplier, Material material)
        {
            return new Material(multiplier * material.Ore, multiplier * material.Clay, multiplier * material.Obsidian, multiplier * material.Geode);
        }

        public static Material operator +(Material left, Material right)
        {
            return new Material(
                left.Ore + right.Ore,
                left.Clay + right.Clay,
                left.Obsidian + right.Obsidian,
                left.Geode + right.Geode
            );
        }

        public static Material operator -(Material left, Material right)
        {
            return new Material(
                left.Ore - right.Ore,
                left.Clay - right.Clay,
                left.Obsidian - right.Obsidian,
                left.Geode - right.Geode
            );
        }

        public static bool operator <=(Material left, Material right)
        {
            return
                left.Ore <= right.Ore &&
                left.Clay <= right.Clay &&
                left.Obsidian <= right.Obsidian &&
                left.Geode <= right.Geode;
        }

        public static bool operator >=(Material left, Material right)
        {
            return
                left.Ore >= right.Ore &&
                left.Clay >= right.Clay &&
                left.Obsidian >= right.Obsidian &&
                left.Geode >= right.Geode;
        }
    }

    private record Robot(int Id, Material Cost, Material Producing);

    private record State(int RemainingTime, Material Available, Material Producing, int DontBuild);

    private record Blueprint(int Id, params Robot[] Robots)
    {
        public Material MaxCost = new Material(
            Ore: Robots.Select(robot => robot.Cost.Ore).Max(),
            Clay: Robots.Select(robot => robot.Cost.Clay).Max(),
            Obsidian: Robots.Select(robot => robot.Cost.Obsidian).Max(),
            Geode: int.MaxValue
        );
    }
}




