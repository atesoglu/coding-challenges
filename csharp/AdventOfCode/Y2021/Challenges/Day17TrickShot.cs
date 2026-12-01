using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2021.Challenges;

/// <summary>
/// Day 17 scenario: Trick Shot.
/// This class implements Advent of Code 2021 Day 17 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 17: Trick Shot")]
public class Day17TrickShot
{
    private static int PartOneExpectedResult => 2775;
    private static int PartTwoExpectedResult => 1566;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2021", "Inputs", "Day17TrickShot-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Solve(Input).Max();
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Solve(Input).Count();
        return output;
    }


    // For each vx0, vy0 combination that reaches the target, yield the highest y value of the trajectory:
    /// <summary>
    /// Executes helper logic for Solve.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<int></c>.</returns>
    private static IEnumerable<int> Solve(string input)
    {
        // Parse the (signed) integers
        var values = Regex.Matches(input, "-?[0-9]+").Select(match => int.Parse(match.Value)).ToArray();

        // Get the target rectangle
        var (xMin, xMax) = (values[0], values[1]);
        var (yMin, yMax) = (values[2], values[3]);

        // Bounds for the initial horizontal and vertical speeds:
        var vx0Min = 0; // Because vx is non negative
        var vx0Max = xMax; // For bigger values we jump too much to the right in the first step
        var vy0Min = yMin; // For smaller values we jump too deep in the first step
        var vy0Max = -yMin; // ðŸŽ Newton says that when the falling probe reaches y = 0, it's speed is -vy0.
        // In the next step we go down to -vy0, which should not be deeper than yMin.

        // Run the simulation in the given bounds, maintaining maxY
        for (var vx0 = vx0Min; vx0 <= vx0Max; vx0++)
        {
            for (var vy0 = vy0Min; vy0 <= vy0Max; vy0++)
            {
                var (x, y, vx, vy) = (0, 0, vx0, vy0);
                var maxY = 0;

                // as long as there is any chance to reach the target rectangle:
                while (x <= xMax && y >= yMin)
                {
                    x += vx;
                    y += vy;
                    vy -= 1;
                    vx = Math.Max(0, vx - 1);
                    maxY = Math.Max(y, maxY);

                    // if we are within target, yield maxY:
                    if (x >= xMin && x <= xMax && y >= yMin && y <= yMax)
                    {
                        yield return maxY;
                        break;
                    }
                }
            }
        }
    }
}




