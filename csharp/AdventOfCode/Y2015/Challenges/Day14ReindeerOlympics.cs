using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2015.Challenges;

/// <summary>
/// Day 14 scenario: simulate reindeer races with repeated fly/rest cycles.
/// Part 1 asks for maximum distance after fixed time; Part 2 awards per-second lead points and asks for max score.
/// </summary>
[DisplayName("Day 14: Reindeer Olympics")]
public partial class Day14ReindeerOlympics
{
    private static int PartOneExpectedResult => 2660;
    private static int PartTwoExpectedResult => 1256;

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

    private static readonly IEnumerable<string> Lines;

    private const int raceDurationSeconds = 2503;

    [GeneratedRegex(@"(?<name>\w+) can fly (?<speed>\d+) km/s for (?<flyTime>\d+) seconds, but then must rest for (?<restTime>\d+) seconds\.")]
    private static partial Regex DistanceRegex();

    private class Reindeer(string name, int speed, int flyTime, int restTime)
    {
        public string Name { get; } = name;
        public int Speed { get; } = speed;
        public int FlyTime { get; } = flyTime;
        public int RestTime { get; } = restTime;

        public int CurrentDistance { get; set; }
        public int CurrentPoints { get; set; }

        public bool IsFlyingAtSpecificSecondInTime(int second)
        {
            var cycleTime = FlyTime + RestTime;
            var timeIntoCycle = second % cycleTime;

            return timeIntoCycle < FlyTime;
        }
    }
    
    private static readonly Lazy<List<Reindeer>> RunRaceSimulationLazy = new(RunRaceSimulation);

    static Day14ReindeerOlympics()
    {
        Lines = File.ReadAllLines(Path.Combine("Y2015", "Inputs", "Day14ReindeerOlympics-input.txt"), Encoding.UTF8);
    }

    /// <summary>
    /// Calculates the maximum distance traveled by any reindeer after a fixed race duration
    /// by simulating their flying and resting cycles.
    /// </summary>
    /// <returns>The maximum distance traveled by a single reindeer after the race.</returns>
    private static int ExecutePartOne()
    {
        var output = RunRaceSimulationLazy.Value.Max(r => r.CurrentDistance);

        return output;
    }

    /// <summary>
    /// Determines the maximum score achieved by any reindeer after a fixed race duration.
    /// The score is calculated based on per-second lead points awarded throughout the race.
    /// </summary>
    /// <returns>The highest score obtained by a single reindeer after the race.</returns>
    private static int ExecutePartTwo()
    {
        var output = RunRaceSimulationLazy.Value.Max(r => r.CurrentPoints);

        return output;
    }

    /// <summary>
    /// Simulates a reindeer race over a fixed duration, calculating the distance traveled
    /// and points awarded for each reindeer based on their respective flying and resting cycles.
    /// Updates each reindeer's distance and points for every second of the race.
    /// </summary>
    /// <returns>A list of reindeer with updated distances and points after the race.</returns>
    private static List<Reindeer> RunRaceSimulation()
    {
        var reindeerList = ParseReindeer();

        // Simulate the race second by second
        for (var second = 0; second < raceDurationSeconds; second++)
        {
            // 1. Move all the reindeer who are currently in their flying cycle
            foreach (var reindeer in reindeerList)
            {
                if (reindeer.IsFlyingAtSpecificSecondInTime(second))
                {
                    reindeer.CurrentDistance += reindeer.Speed;
                }
            }

            // 2. Part 2 scoring rule: Award 1 point to whoever is leading at this second
            var leadDistance = reindeerList.Max(r => r.CurrentDistance);
            foreach (var reindeer in reindeerList)
            {
                if (reindeer.CurrentDistance == leadDistance)
                {
                    reindeer.CurrentPoints++;
                }
            }
        }

        return reindeerList;
    }

    private static List<Reindeer> ParseReindeer()
    {
        var list = new List<Reindeer>();
        foreach (var line in Lines)
        {
            var match = DistanceRegex().Match(line);
            if (!match.Success)
            {
                continue;
            }

            list.Add(new Reindeer(
                name: match.Groups["name"].Value,
                speed: int.Parse(match.Groups["speed"].Value),
                flyTime: int.Parse(match.Groups["flyTime"].Value),
                restTime: int.Parse(match.Groups["restTime"].Value)
            ));
        }

        return list;
    }
}