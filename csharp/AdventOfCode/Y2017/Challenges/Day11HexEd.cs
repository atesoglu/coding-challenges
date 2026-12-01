using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2017.Challenges;

/// <summary>
/// Day 11 scenario: Hex Ed.
/// This class implements Advent of Code 2017 Day 11 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 11: Hex Ed")]
public class Day11HexEd
{
    private static int PartOneExpectedResult => 715;
    private static int PartTwoExpectedResult => 1512;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2017", "Inputs", "Day11HexEd-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Distances(Input).Last();
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Distances(Input).Max();
        return output;
    }


    private static IEnumerable<int> Distances(string input) => from w in Wander(input) select (Math.Abs(w.x) + Math.Abs(w.y) + Math.Abs(w.z)) / 2;

    /// <summary>
    /// Executes helper logic for Wander.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<(int x, int y, int z)></c>.</returns>
    private static IEnumerable<(int x, int y, int z)> Wander(string input)
    {
        var (x, y, z) = (0, 0, 0);
        foreach (var dir in input.Split(','))
        {
            switch (dir)
            {
                case "n": (x, y, z) = (x + 0, y + 1, z - 1); break;
                case "ne": (x, y, z) = (x + 1, y + 0, z - 1); break;
                case "se": (x, y, z) = (x + 1, y - 1, z + 0); break;
                case "s": (x, y, z) = (x + 0, y - 1, z + 1); break;
                case "sw": (x, y, z) = (x - 1, y + 0, z + 1); break;
                case "nw": (x, y, z) = (x - 1, y + 1, z + 0); break;
                default: throw new ArgumentException(dir);
            }

            yield return (x, y, z);
        }
    }
}




