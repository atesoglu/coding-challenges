using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2018.Challenges;

/// <summary>
/// Day 17 scenario: Reservoir Research.
/// This class implements Advent of Code 2018 Day 17 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 17: Reservoir Research")]
public class Day17ReservoirResearch
{
    private static int PartOneExpectedResult => 31412;
    private static int PartTwoExpectedResult => 25857;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2018", "Inputs", "Day17ReservoirResearch-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Regex.Matches(Fill(Input), "[~|]").Count;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Regex.Matches(Fill(Input), "[~]").Count;
        return output;
    }


    /// <summary>
    /// Executes helper logic for Fill.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>string</c>.</returns>
    private static string Fill(string input)
    {
        var (width, height) = (2000, 2000);
        var grid = new char[width, height];

        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                grid[x, y] = '.';
            }
        }

        foreach (var line in input.Split("\n"))
        {
            var numbers = Regex.Matches(line, @"\d+").Select(match => int.Parse(match.Value)).ToArray();
            for (var axisValue = numbers[1]; axisValue <= numbers[2]; axisValue++)
            {
                if (line.StartsWith("x"))
                {
                    grid[numbers[0], axisValue] = '#';
                }
                else
                {
                    grid[axisValue, numbers[0]] = '#';
                }
            }
        }

        FillRecursive(grid, 500, 0);

        var (minY, maxY) = (int.MaxValue, int.MinValue);
        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                if (grid[x, y] == '#')
                {
                    minY = Math.Min(minY, y);
                    maxY = Math.Max(maxY, y);
                }
            }
        }

        var builder = new StringBuilder();
        for (var y = minY; y <= maxY; y++)
        {
            for (var x = 0; x < width; x++)
            {
                builder.Append(grid[x, y]);
            }

            builder.AppendLine();
        }

        return builder.ToString();
    }

    /// <summary>
    /// Executes helper logic for Fill Recursive.
    /// </summary>
    /// <param name="mtx">The mtx parameter.</param>
    /// <param name="x">The x parameter.</param>
    /// <param name="y">The y parameter.</param>
    private static void FillRecursive(char[,] mtx, int x, int y)
    {
        var width = mtx.GetLength(0);
        var height = mtx.GetLength(1);
        if (mtx[x, y] != '.')
        {
            return;
        }

        mtx[x, y] = '|';
        if (y == height - 1)
        {
            return;
        }

        FillRecursive(mtx, x, y + 1);

        if (mtx[x, y + 1] == '#' || mtx[x, y + 1] == '~')
        {
            if (x > 0)
            {
                FillRecursive(mtx, x - 1, y);
            }

            if (x < width - 1)
            {
                FillRecursive(mtx, x + 1, y);
            }
        }

        if (IsStill(mtx, x, y))
        {
            foreach (var dx in new[] { -1, 1 })
            {
                for (var xT = x; xT >= 0 && xT < width && mtx[xT, y] == '|'; xT += dx)
                {
                    mtx[xT, y] = '~';
                }
            }
        }
    }

    /// <summary>
    /// Determines whether Still.
    /// </summary>
    /// <param name="mtx">The mtx parameter.</param>
    /// <param name="x">The x parameter.</param>
    /// <param name="y">The y parameter.</param>
    /// <returns>Returns the computed value as <c>bool</c>.</returns>
    private static bool IsStill(char[,] mtx, int x, int y)
    {
        var width = mtx.GetLength(0);
        foreach (var dx in new[] { -1, 1 })
        {
            for (var xT = x; xT >= 0 && xT < width && mtx[xT, y] != '#'; xT += dx)
            {
                if (mtx[xT, y] == '.' || mtx[xT, y + 1] == '|')
                {
                    return false;
                }
            }
        }

        return true;
    }
}




