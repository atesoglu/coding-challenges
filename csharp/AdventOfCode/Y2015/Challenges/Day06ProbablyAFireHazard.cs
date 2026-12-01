using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2015.Challenges;

/// <summary>
/// Day 6 scenario: apply rectangular lighting instructions (turn on, turn off, toggle) over a 1000x1000 grid.
/// Part 1 tracks on/off state; Part 2 tracks brightness with additive rules.
/// </summary>
[DisplayName("Day 6: Probably a Fire Hazard")]
public partial class Day06ProbablyAFireHazard
{
    private static int PartOneExpectedResult => 377891;
    private static int PartTwoExpectedResult => 14110788;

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
    
    [GeneratedRegex(@"(turn on|turn off|toggle) (\d+),(\d+) through (\d+),(\d+)")]
    private static partial Regex ActionRegex();
    
    static Day06ProbablyAFireHazard()
    {
        Lines = File.ReadAllLines(Path.Combine("Y2015", "Inputs", "Day06ProbablyAFireHazard-input.txt"), Encoding.UTF8);
    }

    /// <summary>
    /// Executes the solution for Part One of the Day 6: Probably a Fire Hazard challenge.
    /// This method applies rectangular lighting instructions (turn on, turn off, toggle)
    /// over a 1000x1000 grid while tracking the on/off state of each cell.
    /// </summary>
    /// <returns>The total count of lights that are turned on after processing all the instructions.</returns>
    private static int ExecutePartOne()
    {
        var output = Run(Lines, turnOn: _ => 1, turnOff: _ => 0, toggle: value => 1 - value);

        return output;
    }

    /// <summary>
    /// Executes the solution for Part Two of the Day 6: Probably a Fire Hazard challenge.
    /// This method applies rectangular lighting instructions (turn on, turn off, toggle)
    /// over a 1000x1000 grid, modifying the brightness of each cell using additive rules.
    /// </summary>
    /// <returns>The total brightness of all lights after processing all the instructions.</returns>
    private static int ExecutePartTwo()
    {
        var output = Run(Lines, turnOn: value => value + 1, turnOff: value => Math.Max(0, value - 1), toggle: value => value + 2);

        return output;
    }

    /// <summary>
    /// Executes the specified lighting instructions (turn on, turn off, toggle)
    /// for a 1000x1000 grid. This method processes input lines and applies
    /// the corresponding functions to update the grid based on the instructions.
    /// </summary>
    /// <param name="lines">A collection of strings that represent the lighting instructions to be executed.</param>
    /// <param name="turnOn">A function that determines the behavior when a light is turned on.</param>
    /// <param name="turnOff">A function that determines the behavior when a light is turned off.</param>
    /// <param name="toggle">A function that determines the behavior when a light is toggled.</param>
    /// <returns>The computed total value of the grid after all instructions are applied.</returns>
    /// <exception cref="Exception">Thrown when an instruction line is invalid or does not match the expected format.</exception>
    private static int Run(IEnumerable<string> lines, Func<int, int> turnOn, Func<int, int> turnOff, Func<int, int> toggle)
    {
        var grid = new int[1000 * 1000];

        foreach (var line in lines)
        {
            var match = ActionRegex().Match(line);
            if (!match.Success)
            {
                throw new Exception($"Invalid line: {line}");
            }

            var action = match.Groups[1].Value;
            var x1 = int.Parse(match.Groups[2].Value);
            var y1 = int.Parse(match.Groups[3].Value);
            var x2 = int.Parse(match.Groups[4].Value);
            var y2 = int.Parse(match.Groups[5].Value);

            for (var row = x1; row <= x2; row++)
            {
                for (var col = y1; col <= y2; col++)
                {
                    grid[row * 1000 + col] = action switch
                    {
                        "turn on" => turnOn(grid[row * 1000 + col]),
                        "turn off" => turnOff(grid[row * 1000 + col]),
                        "toggle" => toggle(grid[row * 1000 + col]),
                        _ => throw new Exception($"Unknown action: {action}")
                    };
                }
            }
        }

        return grid.Sum();
    }
}