using System.Collections.Immutable;
using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2021.Challenges;

/// <summary>
/// Day 12 scenario: Passage Pathing.
/// This class implements Advent of Code 2021 Day 12 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 12: Passage Pathing")]
public class Day12PassagePathing
{
    private static int PartOneExpectedResult => 3856;
    private static int PartTwoExpectedResult => 116692;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2021", "Inputs", "Day12PassagePathing-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Explore(Input, false);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Explore(Input, true);
        return output;
    }


    /// <summary>
    /// Executes helper logic for Explore.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="part2">The part2 parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int Explore(string input, bool part2)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        var map = GetMap(input);

        // Recursive approach this time.
        int PathCount(string currentCave, ImmutableHashSet<string> visitedCaves, bool anySmallCaveWasVisitedTwice)
        {
            if (currentCave == "end")
            {
                return 1;
            }

            var res = 0;
            foreach (var cave in map[currentCave])
            {
                var isBigCave = cave.ToUpper() == cave;
                var seen = visitedCaves.Contains(cave);

                if (!seen || isBigCave)
                {
                    // we can visit big caves any number of times, small caves only once
                    res += PathCount(cave, visitedCaves.Add(cave), anySmallCaveWasVisitedTwice);
                }
                else if (part2 && !isBigCave && cave != "start" && !anySmallCaveWasVisitedTwice)
                {
                    // part 2 also lets us to visit a single small cave twice (except for start and end)
                    res += PathCount(cave, visitedCaves, true);
                }
            }

            return res;
        }

        return PathCount("start", ImmutableHashSet.Create<string>("start"), false);
    }

    /// <summary>
    /// Gets map.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>Dictionary<string, string[]></c>.</returns>
    private static Dictionary<string, string[]> GetMap(string input)
    {
        // taking all connections 'there and back':
        var connections =
            from line in input.Split("\n")
            let parts = line.Split("-")
            let caveA = parts[0]
            let caveB = parts[1]
            from connection in new[] { (From: caveA, To: caveB), (From: caveB, To: caveA) }
            select connection;

        // grouped by "from":
        return (
            from connection in connections
            group connection by connection.From
            into groupedConnections
            select groupedConnections
        ).ToDictionary(groupedConnections => groupedConnections.Key, groupedConnections => groupedConnections.Select(connnection => connnection.To).ToArray());
    }
}




