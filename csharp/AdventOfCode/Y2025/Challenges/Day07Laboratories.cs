using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2025.Challenges;

/// <summary>
/// Day 7 scenario: Laboratories.
/// This class implements Advent of Code 2025 Day 7 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 7: Laboratories")]
public class Day07Laboratories
{
    private static int PartOneExpectedResult => 1555;
    private static long PartTwoExpectedResult => 12895232295789;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2025", "Inputs", "Day07Laboratories-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Run(Input).splits;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var output = Run(Input).timelineCount;
        return output;
    }


    /// <summary>
    /// Runs this helper operation.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>(int splits, long timelineCount)</c>.</returns>
    private static (int splits, long timelineCount) Run(string input)
    {
        var lines = input
            .Replace("\r\n", "\n")
            .Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .ToArray();

        var width = lines.Max(line => line.Length);
        var grid = lines
            .Select(line => line.PadRight(width).ToCharArray())
            .ToArray();

        var rows = grid.Length;
        var cols = grid[0].Length;

        var current = new long[cols];
        var totalSplits = 0;

        for (var r = 0; r < rows; r++)
        {
            var next = new long[cols];

            for (var c = 0; c < cols; c++)
            {
                var cell = grid[r][c];
                var incoming = current[c];

                switch (cell)
                {
                    case 'S':
                        // A start creates a new timeline here.
                        next[c] = 1;
                        break;

                    case '^':
                        // Only count a split if there's something to split.
                        if (incoming > 0)
                            totalSplits++;

                        // Safely send timelines left and right.
                        if (c > 0) next[c - 1] += incoming;
                        if (c + 1 < cols) next[c + 1] += incoming;
                        break;

                    default:
                        // Normal cell: just pass the timeline downward.
                        next[c] += incoming;
                        break;
                }
            }

            current = next;
        }

        return (totalSplits, current.Sum());
    }
}



