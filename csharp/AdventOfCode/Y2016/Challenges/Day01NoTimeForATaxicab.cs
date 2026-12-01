using System.ComponentModel;

namespace AdventOfCode.Y2016.Challenges;

/// <summary>
/// Day 1 scenario: No Time For A Taxicab.
/// This class implements Advent of Code 2016 Day 1 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 1: No Time For A Taxicab")]
public class Day01NoTimeForATaxicab
{
    private static int PartOneExpectedResult => 271;
    private static int PartTwoExpectedResult => 153;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2016", "Inputs", "Day01NoTimeForATaxicab-input.txt"));
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var (x, y) = FollowInstructions(Input).Last();
        var distance = Math.Abs(x) + Math.Abs(y);
        return distance;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var visitedLocations = new HashSet<(int, int)>();
        var distance = 0;

        foreach (var location in FollowInstructions(Input))
        {
            if (!visitedLocations.Add(location))
            {
                distance = Math.Abs(location.Item1) + Math.Abs(location.Item2);
                break;
            }
        }

        return distance;
    }

    /// <summary>
    /// Follows instructions.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<(int x, int y)></c>.</returns>
    private static IEnumerable<(int x, int y)> FollowInstructions(string input)
    {
        var (x, y) = (0, 0);
        var directions = new[] { (0, 1), (1, 0), (0, -1), (-1, 0) }; // N, E, S, W
        var facing = 0; // start facing north
        yield return (x, y);

        foreach (var instruction in input.Split(", "))
        {
            facing = (facing + (instruction[0] == 'R' ? 1 : 3)) % 4;
            var distance = int.Parse(instruction[1..]);

            for (var i = 0; i < distance; i++)
            {
                x += directions[facing].Item1;
                y += directions[facing].Item2;
                yield return (x, y);
            }
        }
    }
}



