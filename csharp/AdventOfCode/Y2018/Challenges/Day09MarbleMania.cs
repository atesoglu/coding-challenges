using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2018.Challenges;

/// <summary>
/// Day 9 scenario: Marble Mania.
/// This class implements Advent of Code 2018 Day 9 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 9: Marble Mania")]
public class Day09MarbleMania
{
    private static int PartOneExpectedResult => 439341;
    private static long PartTwoExpectedResult => 3566801385;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2018", "Inputs", "Day09MarbleMania-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var output = Solve(Input, 1);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var output = Solve(Input, 100);
        return output;
    }


    /// <summary>
    /// Executes helper logic for Solve.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="mul">The mul parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long Solve(string input, int mul)
    {
        var match = Regex.Match(input, @"(?<players>\d+) players; last marble is worth (?<points>\d+) points");
        var players = new long[int.Parse(match.Groups["players"].Value)];
        var targetPoints = int.Parse(match.Groups["points"].Value) * mul;

        var current = new Node { Value = 0 };
        current.Left = current;
        current.Right = current;

        var points = 1;
        var iplayer = 1;
        while (points <= targetPoints)
        {
            if (points % 23 == 0)
            {
                for (var i = 0; i < 7; i++)
                {
                    current = current.Left;
                }

                players[iplayer] += points + current.Value;

                var left = current.Left;
                var right = current.Right;
                right.Left = left;
                left.Right = right;
                current = right;
            }
            else
            {
                var left = current.Right;
                var right = current.Right.Right;
                current = new Node { Value = points, Left = left, Right = right };
                left.Right = current;
                right.Left = current;
            }

            points++;
            iplayer = (iplayer + 1) % players.Length;
        }

        return players.Max();
    }

    internal class Node
    {
        public int Value;
        public Node Left;
        public Node Right;
    }
}




