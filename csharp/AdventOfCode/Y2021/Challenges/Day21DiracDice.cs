using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2021.Challenges;

/// <summary>
/// Day 21 scenario: Dirac Dice.
/// This class implements Advent of Code 2021 Day 21 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 21: Dirac Dice")]
public class Day21DiracDice
{
    private static int PartOneExpectedResult => 888735;
    private static long PartTwoExpectedResult => 647608359455719;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2021", "Inputs", "Day21DiracDice-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var threeRoll = DeterministicThrows().Chunk(3).Select(x => x.Sum());

        // take turns until the active player wins:
        var round = 0;
        var (active, other) = Parse(Input);
        foreach (var steps in threeRoll)
        {
            round++;
            active = active.Move(steps);
            if (active.Score >= 1000)
            {
                break;
            }

            (active, other) = (other, active);
        }

        var output = other.Score * 3 * round;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
// win counts tells us how many times the active and the other player wins
        // if they are starting from the given positions and scores.

        // this function needs to be cached, because we don't have time till eternity.
        var cache = new Dictionary<(Player, Player), (long, long)>();

        (long activeWins, long otherWins) WinCounts((Player active, Player other) players)
        {
            if (players.other.Score >= 21)
            {
                return (0, 1);
            }

            if (!cache.ContainsKey(players))
            {
                var (activeWins, otherWins) = (0L, 0L);
                foreach (var steps in DiracThrows())
                {
                    var wins = WinCounts((players.other, players.active.Move(steps)));
                    // they are switching roles here ^
                    // hence the return value needs to be swapped as well
                    activeWins += wins.otherWins;
                    otherWins += wins.activeWins;
                }

                cache[players] = (activeWins, otherWins);
            }

            return cache[players];
        }

        var wins = WinCounts(Parse(Input));


        var output = Math.Max(wins.activeWins, wins.otherWins);
        return output;
    }

    /// <summary>
    /// Executes helper logic for Deterministic Throws.
    /// </summary>
    /// <returns>Returns the computed value as <c>IEnumerable<int></c>.</returns>
    private static IEnumerable<int> DeterministicThrows() =>
        from i in Enumerable.Range(1, int.MaxValue)
        select (i - 1) % 100 + 1;

    /// <summary>
    /// Executes helper logic for Dirac Throws.
    /// </summary>
    /// <returns>Returns the computed value as <c>IEnumerable<int></c>.</returns>
    private static IEnumerable<int> DiracThrows() =>
        from i in new[] { 1, 2, 3 }
        from j in new[] { 1, 2, 3 }
        from k in new[] { 1, 2, 3 }
        select i + j + k;

    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>(Player active, Player other)</c>.</returns>
    private static (Player active, Player other) Parse(string input)
    {
        var players = (
            from line in input.Split("\n")
            let parts = line.Split(": ")
            select new Player(0, int.Parse(parts[1]))
        ).ToArray();
        return (players[0], players[1]);
    }
}

internal record Player(int Score, int Pos)
{
    public Player Move(int steps)
    {
        var newPos = (Pos - 1 + steps) % 10 + 1;
        return new Player(Score + newPos, newPos);
    }
}




