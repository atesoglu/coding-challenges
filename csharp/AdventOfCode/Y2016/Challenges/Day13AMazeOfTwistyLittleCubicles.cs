using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2016.Challenges;

/// <summary>
/// Day 13 scenario: A Maze Of Twisty Little Cubicles.
/// This class implements Advent of Code 2016 Day 13 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 13: A Maze Of Twisty Little Cubicles")]
public class Day13AMazeOfTwistyLittleCubicles
{
    private static int PartOneExpectedResult => 86;
    private static int PartTwoExpectedResult => 127;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2016", "Inputs", "Day13AMazeOfTwistyLittleCubicles-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Steps(int.Parse(Input))
            .First(s => s.col == 31 && s.row == 39)
            .steps;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Steps(int.Parse(Input))
            .Where(s => s.steps <= 50)
            .Count();
        return output;
    }

    /// <summary>
    /// Executes helper logic for Steps.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<(int steps, int row, int col)></c>.</returns>
    private static IEnumerable<(int steps, int row, int col)> Steps(int input)
    {
        var queue = new Queue<(int steps, int row, int col)>();
        var seen = new HashSet<(int, int)>();

        queue.Enqueue((0, 1, 1));
        seen.Add((1, 1));

        var directions = new[] { (-1, 0), (1, 0), (0, -1), (0, 1) };

        while (queue.Count > 0)
        {
            var (steps, row, col) = queue.Dequeue();
            yield return (steps, row, col);

            foreach (var (dr, dc) in directions)
            {
                int nextRow = row + dr, nextCol = col + dc;
                if (nextRow < 0 || nextCol < 0) continue;

                var cellValue = (long)nextCol * nextCol + 3L * nextCol + 2L * nextCol * nextRow + nextRow + (long)nextRow * nextRow + input;
                var isOpen = CountBits(cellValue) % 2 == 0;

                if (isOpen && seen.Add((nextRow, nextCol)))
                {
                    queue.Enqueue((steps + 1, nextRow, nextCol));
                }
            }
        }
    }

    /// <summary>
    /// Counts bits.
    /// </summary>
    /// <param name="value">The value parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int CountBits(long value)
    {
        var count = 0;
        while (value != 0)
        {
            count += (int)(value & 1);
            value >>= 1;
        }

        return count;
    }
}




