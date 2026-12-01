using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2025.Challenges;

/// <summary>
/// Day 1 scenario: Secret Entrance.
/// This class implements Advent of Code 2025 Day 1 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 1: Secret Entrance")]
public class Day01SecretEntrance
{
    private static int PartOneExpectedResult => 1026;
    private static int PartTwoExpectedResult => 5923;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2025", "Inputs", "Day01SecretEntrance-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Dial(Parse1(Input)).Count(x => x == 0);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Dial(Parse2(Input)).Count(x => x == 0);
        return output;
    }

    // Parse Part 1: each line is a single rotation like "R12" or "L3"
    /// <summary>
    /// Parses 1.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<int></c>.</returns>
    private static IEnumerable<int> Parse1(string input)
    {
        foreach (var line in input.Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            var dir = line[0];
            var amount = int.Parse(line.Substring(1));

            yield return dir == 'R' ? amount : -amount;
        }
    }

    // Parse Part 2: expand each rotation into individual +1 or -1 steps
    /// <summary>
    /// Parses 2.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<int></c>.</returns>
    private static IEnumerable<int> Parse2(string input)
    {
        foreach (var line in input.Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            var dir = line[0];
            var amount = int.Parse(line.Substring(1));

            var step = dir == 'R' ? 1 : -1;

            for (var i = 0; i < amount; i++)
                yield return step;
        }
    }

    // Apply rotations to the dial and return each resulting position
    /// <summary>
    /// Executes helper logic for Dial.
    /// </summary>
    /// <param name="rotations">The rotations parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<int></c>.</returns>
    private static IEnumerable<int> Dial(IEnumerable<int> rotations)
    {
        var pos = 50;

        foreach (var r in rotations)
        {
            pos = (pos + r) % 100;
            if (pos < 0) pos += 100;

            yield return pos;
        }
    }
}




