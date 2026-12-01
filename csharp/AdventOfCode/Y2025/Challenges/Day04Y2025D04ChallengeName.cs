using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2025.Challenges;

/// <summary>
/// Day 4 scenario: Y 2025 D 04 Challenge Name.
/// This class implements Advent of Code 2025 Day 4 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 4: Y 2025 D 04 Challenge Name")]
public class Day04Y2025D04ChallengeName
{
    private static int PartOneExpectedResult => 1464;
    private static int PartTwoExpectedResult => 8409;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2025", "Inputs", "Day04Y2025D04ChallengeName-input.txt"), Encoding.UTF8);

    private static HashSet<(int Row, int Col)> _rolls;

    public Day04Y2025D04ChallengeName()
    {
        _rolls = Parse(Input);
    }
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Cleanup1(_rolls);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Cleanup2(_rolls);
        return output;
    }

    // --------------------------------------------------------------------
    // Parse the grid and collect all '@' cells as (row, col) tuples
    // --------------------------------------------------------------------
    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>HashSet<(int Row, int Col)></c>.</returns>
    private static HashSet<(int Row, int Col)> Parse(string input)
    {
        var result = new HashSet<(int, int)>();
        var lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries);

        for (var r = 0; r < lines.Length; r++)
        {
            for (var c = 0; c < lines[r].Length; c++)
            {
                if (lines[r][c] == '@')
                    result.Add((r, c));
            }
        }

        return result;
    }

    // --------------------------------------------------------------------
    // Cleanup rule #1: remove all rolls that have fewer than 4 neighbours
    // in the surrounding 8 cells. Returns # removed.
    // --------------------------------------------------------------------
    /// <summary>
    /// Executes helper logic for Cleanup1.
    /// </summary>
    /// <param name="Row">The Row parameter.</param>
    /// <param name="rolls">The rolls parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int Cleanup1(HashSet<(int Row, int Col)> rolls)
    {
        var toRemove = new List<(int, int)>();

        foreach (var roll in rolls)
        {
            if (IsWeak(rolls, roll))
                toRemove.Add(roll);
        }

        foreach (var r in toRemove)
            rolls.Remove(r);

        return toRemove.Count;
    }

    // --------------------------------------------------------------------
    // Cleanup rule #2: repeat Cleanup1 until stable.
    // Returns total # removed.
    // --------------------------------------------------------------------
    /// <summary>
    /// Executes helper logic for Cleanup2.
    /// </summary>
    /// <param name="Row">The Row parameter.</param>
    /// <param name="rolls">The rolls parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int Cleanup2(HashSet<(int Row, int Col)> rolls)
    {
        var initial = rolls.Count;

        while (true)
        {
            var removed = Cleanup1(rolls);
            if (removed == 0)
                break;
        }

        return initial - rolls.Count;
    }

    // --------------------------------------------------------------------
    // A roll is "weak" (i.e. eligible for removal) if it has < 4 neighbours.
    // --------------------------------------------------------------------
    /// <summary>
    /// Determines whether Weak.
    /// </summary>
    /// <param name="Row">The Row parameter.</param>
    /// <param name="rolls">The rolls parameter.</param>
    /// <param name="Row">The Row parameter.</param>
    /// <param name="roll">The roll parameter.</param>
    /// <returns>Returns the computed value as <c>bool</c>.</returns>
    private static bool IsWeak(HashSet<(int Row, int Col)> rolls, (int Row, int Col) roll)
    {
        var neighbours = 0;

        for (var deltaRow = -1; deltaRow <= 1; deltaRow++)
        {
            for (var deltaCol = -1; deltaCol <= 1; deltaCol++)
            {
                if (deltaRow == 0 && deltaCol == 0)
                    continue;

                var neighbour = (roll.Row + deltaRow, roll.Col + deltaCol);

                if (rolls.Contains(neighbour))
                    neighbours++;
            }
        }

        return neighbours < 4;
    }
}




