using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2018.Challenges;

/// <summary>
/// Day 10 scenario: The Stars Align.
/// This class implements Advent of Code 2018 Day 10 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 10: The Stars Align")]
public class Day10TheStarsAlign
{
    private static string PartOneExpectedResult => "RRANZLAC";
    private static int PartTwoExpectedResult => 10942;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2018", "Inputs", "Day10TheStarsAlign-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>string</c>.</returns>
    private static string ExecutePartOne()
    {
        var output = Solver(Input).message.ToScreenText().ToString();
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Solver(Input).seconds;
        return output;
    }


    /// <summary>
    /// Executes helper logic for Solver.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>(string message, int seconds)</c>.</returns>
    private static (string message, int seconds) Solver(string input)
    {
        // position=< 21992, -10766> velocity=<-2,  1>
        var lineRegex = new Regex(@"position=\<\s*(?<x>-?\d+),\s*(?<y>-?\d+)\> velocity=\<\s*(?<vx>-?\d+),\s*(?<vy>-?\d+)\>");
        var points = (
            from line in input.Split("\n")
            let match = lineRegex.Match(line)
            select new Point
            {
                X = int.Parse(match.Groups["x"].Value),
                Y = int.Parse(match.Groups["y"].Value),
                Vx = int.Parse(match.Groups["vx"].Value),
                Vy = int.Parse(match.Groups["vy"].Value)
            }
        ).ToArray();

        var seconds = 0;
        Func<bool, (int left, int top, long width, long height)> step = (bool forward) =>
        {
            foreach (var point in points)
            {
                if (forward)
                {
                    point.X += point.Vx;
                    point.Y += point.Vy;
                }
                else
                {
                    point.X -= point.Vx;
                    point.Y -= point.Vy;
                }
            }

            seconds += forward ? 1 : -1;

            var minX = points.Min(point => point.X);
            var maxX = points.Max(point => point.X);
            var minY = points.Min(point => point.Y);
            var maxY = points.Max(point => point.Y);
            return (minX, minY, maxX - minX + 1, maxY - minY + 1);
        };

        var area = long.MaxValue;
        while (true)
        {
            var rect = step(true);
            var areaNew = rect.width * rect.height;

            if (areaNew > area)
            {
                rect = step(false);
                var message = "";
                for (var irow = 0; irow < rect.height; irow++)
                {
                    for (var icol = 0; icol < rect.width; icol++)
                    {
                        message += points.Any(point => point.X - rect.left == icol && point.Y - rect.top == irow) ? '#' : ' ';
                    }

                    message += "\n";
                }

                return (message, seconds);
            }

            area = areaNew;
        }
    }
}

internal class Point
{
    public int X;
    public int Y;
    public int Vx;
    public int Vy;
}




