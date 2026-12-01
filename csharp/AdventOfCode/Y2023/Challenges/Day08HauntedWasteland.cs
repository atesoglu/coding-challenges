using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;
using Map = System.Collections.Generic.Dictionary<string, (string Left, string Right)>;

namespace AdventOfCode.Y2023.Challenges;

/// <summary>
/// Day 8 scenario: Haunted Wasteland.
/// This class implements Advent of Code 2023 Day 8 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 8: Haunted Wasteland")]
public class Day08HauntedWasteland
{
    private static int PartOneExpectedResult => 12599;
    private static long PartTwoExpectedResult => 8245452805243;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2023", "Inputs", "Day08HauntedWasteland-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var output = Solve(Input, "AAA", "ZZZ");
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var output = Solve(Input, "A", "Z");
        return output;
    }

    /// <summary>
    /// Executes helper logic for Solve.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="startMarker">The startMarker parameter.</param>
    /// <param name="endMarker">The endMarker parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long Solve(string input, string startMarker, string endMarker)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        var blocks = input.Split("\n\n");
        var dirs = blocks[0];
        var map = ParseMap(blocks[1]);

        // From each start node calculate the steps to the first Z node, then 
        // suppose that if we continue wandering around in the desert the 
        /// distance between the Z nodes is always the same.
        // The input was set up this way, which justifies the use of LCM in 
        // computing the final result.
        return map.Keys
            .Where(node => node.EndsWith(startMarker))
            .Select(node => StepsToZ(node, endMarker, dirs, map))
            .Aggregate(1L, Lcm);
    }

    private static long Lcm(long left, long right) => left * right / Gcd(left, right);

    private static long Gcd(long left, long right) => right == 0 ? left : Gcd(right, left % right);

    /// <summary>
    /// Executes helper logic for Steps To Z.
    /// </summary>
    /// <param name="current">The current parameter.</param>
    /// <param name="zMarker">The zMarker parameter.</param>
    /// <param name="dirs">The dirs parameter.</param>
    /// <param name="map">The map parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long StepsToZ(string current, string zMarker, string dirs, Map map)
    {
        var stepCount = 0;
        while (!current.EndsWith(zMarker))
        {
            var dir = dirs[stepCount % dirs.Length];
            current = dir == 'L' ? map[current].Left : map[current].Right;
            stepCount++;
        }

        return stepCount;
    }

    /// <summary>
    /// Parses map.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>Map</c>.</returns>
    private static Map ParseMap(string input) =>
        input.Split("\n")
            .Select(line => Regex.Matches(line, "[A-Z]+"))
            .ToDictionary(m => m[0].Value, m => (m[1].Value, m[2].Value));
}




