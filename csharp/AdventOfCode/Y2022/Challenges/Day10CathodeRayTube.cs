using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2022.Challenges;

/// <summary>
/// Day 10 scenario: Cathode Ray Tube.
/// This class implements Advent of Code 2022 Day 10 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 10: Cathode Ray Tube")]
public class Day10CathodeRayTube
{
    private static int PartOneExpectedResult => 14320;

    private static string PartTwoExpectedResult => "PCPBKAPJ";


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2022", "Inputs", "Day10CathodeRayTube-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var sample = new[] { 20, 60, 100, 140, 180, 220 };
        var output = Signal(Input)
            .Where(signal => sample.Contains(signal.cycle))
            .Select(signal => signal.x * signal.cycle)
            .Sum();
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>string</c>.</returns>
    private static string ExecutePartTwo()
    {
        var output = Signal(Input).Select(signal =>
            {
                var spriteMiddle = signal.x;
                var screenColumn = (signal.cycle - 1) % 40;
                return Math.Abs(spriteMiddle - screenColumn) < 2 ? '#' : ' ';
            })
            .Chunk(40)
            .Select(line => new string(line))
            .Aggregate("", (screen, line) => screen + line + "\n")
            .ToScreenText().ToString();
        return output;
    }

    /// <summary>
    /// Executes helper logic for Signal.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<(int cycle, int x)></c>.</returns>
    private static IEnumerable<(int cycle, int x)> Signal(string input)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        var (cycle, x) = (1, 1);
        foreach (var line in input.Split("\n"))
        {
            var parts = line.Split(" ");
            switch (parts[0])
            {
                case "noop":
                    yield return (cycle++, x);
                    break;
                case "addx":
                    yield return (cycle++, x);
                    yield return (cycle++, x);
                    x += int.Parse(parts[1]);
                    break;
                default:
                    throw new ArgumentException(parts[0]);
            }
        }
    }
}




