using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2015.Challenges;

/// <summary>
/// Day 18 scenario: evolve a light grid with cellular-automaton style neighbor rules.
/// Part 1 runs normal updates; Part 2 keeps the four corner lights permanently on.
/// </summary>
[DisplayName("Day 18: Like a GIF For Your Yard")]
public class Day18LikeAgifForYourYard
{
    private static int PartOneExpectedResult => 821;
    private static int PartTwoExpectedResult => 886;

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

    private static readonly string[] Lines;
    private const int size = 100;

    static Day18LikeAgifForYourYard()
    {
        Lines = File.ReadAllLines(Path.Combine("Y2015", "Inputs", "Day18LikeAGIFForYourYard-input.txt"), Encoding.UTF8);
    }

    /// <summary>
    /// Executes the first part of the Day 18 challenge by evolving a grid of lights
    /// based on cellular-automaton rules for 100 iterations.
    /// </summary>
    /// <returns>The total number of lights that are turned on after 100 iterations.</returns>
    private static int ExecutePartOne()
    {
        var grid = new bool[size, size];

        for (var row = 0; row < size; row++)
        {
            for (var column = 0; column < size; column++)
            {
                grid[row, column] = Lines[row][column] == '#';
            }
        }

        var output = Simulate(grid: grid, steps: 100, stuckCorners: false);

        return output;
    }

    /// <summary>
    /// Executes the second part of the Day 18 challenge by evolving a grid of lights
    /// based on cellular-automaton rules while ensuring that the four corner lights
    /// remain permanently lit throughout the iterations.
    /// </summary>
    /// <returns>The total number of lights that are turned on after 100 iterations.</returns>
    private static int ExecutePartTwo()
    {
        var grid = new bool[size, size];

        for (var row = 0; row < size; row++)
        {
            for (var column = 0; column < size; column++)
            {
                grid[row, column] = Lines[row][column] == '#';
            }
        }

        var output = Simulate(grid: grid, steps: 100, stuckCorners: true);

        return output;
    }

    private static int Simulate(bool[,] grid, int steps, bool stuckCorners)
    {
        var next = new bool[size, size];

        for (var step = 0; step < steps; step++)
        {
            if (stuckCorners) TurnOnCorners(grid);

            for (var row = 0; row < size; row++)
            {
                for (var column = 0; column < size; column++)
                {
                    var neighbors = CountActiveNeighbors(grid, row, column);

                    if (grid[row, column])
                    {
                        next[row, column] = neighbors is 2 or 3;
                    }
                    else
                    {
                        next[row, column] = neighbors is 3;
                    }
                }
            }

            // Swap our grid references quickly instead of instantiating new arrays
            (grid, next) = (next, grid);
        }

        if (stuckCorners)
        {
            TurnOnCorners(grid);
        }

        // Count all true lights remaining
        var activeCount = 0;
        foreach (var light in grid)
        {
            if (light)
            {
                activeCount++;
            }
        }

        return activeCount;
    }

    private static int CountActiveNeighbors(bool[,] grid, int r, int c)
    {
        var count = 0;
        // Check the 3x3 box surrounding the current point
        for (var deltaRow = -1; deltaRow <= 1; deltaRow++)
        {
            for (var deltaColumn = -1; deltaColumn <= 1; deltaColumn++)
            {
                if (deltaRow == 0 && deltaColumn == 0)
                {
                    continue; // Skip self
                }

                int neighborRow = r + deltaRow, neighborColumn = c + deltaColumn;
                if (neighborRow >= 0 && neighborRow < size && neighborColumn >= 0 && neighborColumn < size && grid[neighborRow, neighborColumn])
                {
                    count++;
                }
            }
        }

        return count;
    }

    private static void TurnOnCorners(bool[,] grid)
    {
        grid[0, 0] = true;
        grid[0, size - 1] = true;
        grid[size - 1, 0] = true;
        grid[size - 1, size - 1] = true;
    }
}