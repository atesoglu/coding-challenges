using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2024.Challenges;

/// <summary>
/// Day 14 scenario: Restroom Redoubt.
/// This class implements Advent of Code 2024 Day 14 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 14: Restroom Redoubt")]
public class Day14RestroomRedoubt
{
    private static int PartOneExpectedResult => 229421808;
    private static int PartTwoExpectedResult => 6577;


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

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2024", "Inputs", "Day14RestroomRedoubt-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = SimulateRobots(Lines)
            .ElementAt(100)
            .CountBy(GetQuadrant)
            .Where(group => group.Key.X != 0 && group.Key.Y != 0)
            .Aggregate(1, (acc, group) => acc * group.Value);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = SimulateRobots(Lines)
            .TakeWhile(robots => !PlotRobots(robots).Contains("#################"))
            .Count();
        return output;
    }


    private const int width = 101;

    private const int height = 103;


    /// <summary>
    /// Executes helper logic for Simulate Robots.
    /// </summary>
    /// <param name="lines">The lines parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<Robot[]></c>.</returns>
    private static IEnumerable<Robot[]> SimulateRobots(IEnumerable<string> lines)
    {
        var robots = ParseRobots(lines).ToArray();
        while (true)
        {
            yield return robots;
            robots = robots.Select(AdvanceRobot).ToArray();
        }
    }

    private static Robot AdvanceRobot(Robot robot) => robot with { Pos = AddWithWrapAround(robot.Pos, robot.Vel) };

    /// <summary>
    /// Gets quadrant.
    /// </summary>
    /// <param name="robot">The robot parameter.</param>
    /// <returns>Returns the computed value as <c>Vec2</c>.</returns>
    private static Vec2 GetQuadrant(Robot robot) =>
        new Vec2(Math.Sign(robot.Pos.X - width / 2), Math.Sign(robot.Pos.Y - height / 2));

    /// <summary>
    /// Executes helper logic for Add With Wrap Around.
    /// </summary>
    /// <param name="position">The position parameter.</param>
    /// <param name="velocity">The velocity parameter.</param>
    /// <returns>Returns the computed value as <c>Vec2</c>.</returns>
    private static Vec2 AddWithWrapAround(Vec2 position, Vec2 velocity) =>
        new Vec2((position.X + velocity.X + width) % width, (position.Y + velocity.Y + height) % height);

    /// <summary>
    /// Executes helper logic for Plot Robots.
    /// </summary>
    /// <param name="robots">The robots parameter.</param>
    /// <returns>Returns the computed value as <c>string</c>.</returns>
    private static string PlotRobots(IEnumerable<Robot> robots)
    {
        var grid = new char[height, width];
        foreach (var robot in robots)
        {
            grid[robot.Pos.Y, robot.Pos.X] = '#';
        }

        var result = new StringBuilder();
        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                result.Append(grid[y, x] == '#' ? "#" : " ");
            }

            result.AppendLine();
        }

        return result.ToString();
    }

    /// <summary>
    /// Parses robots.
    /// </summary>
    /// <param name="lines">The lines parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<Robot></c>.</returns>
    private static IEnumerable<Robot> ParseRobots(IEnumerable<string> lines) =>
        from line in lines
        let numbers = Regex.Matches(line, @"-?\d+").Select(match => int.Parse(match.Value)).ToArray()
        select new Robot(new Vec2(numbers[0], numbers[1]), new Vec2(numbers[2], numbers[3]));

    private record struct Vec2(int X, int Y);

    private record struct Robot(Vec2 Pos, Vec2 Vel);
}




