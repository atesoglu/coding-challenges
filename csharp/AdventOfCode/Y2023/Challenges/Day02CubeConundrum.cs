using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2023.Challenges;

/// <summary>
/// Day 2 scenario: Cube Conundrum.
/// This class implements Advent of Code 2023 Day 2 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 2: Cube Conundrum")]
public class Day02CubeConundrum
{
    private static int PartOneExpectedResult => 2149;
    private static int PartTwoExpectedResult => 71274;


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

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2023", "Inputs", "Day02CubeConundrum-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = (
            from line in Lines
            let game = ParseGame(line)
            where game.Red <= 12 && game.Green <= 13 && game.Blue <= 14
            select game.Id
        ).Sum();
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = (
            from line in Lines
            let game = ParseGame(line)
            select game.Red * game.Green * game.Blue
        ).Sum();
        return output;
    }


    /// <summary>
    /// Parses game.
    /// </summary>
    /// <param name="line">The line parameter.</param>
    /// <returns>Returns the computed value as <c>Game</c>.</returns>
    private static Game ParseGame(string line) =>
        new Game(
            ParseInts(line, @"Game (\d+)").First(),
            ParseInts(line, @"(\d+) red").Max(),
            ParseInts(line, @"(\d+) green").Max(),
            ParseInts(line, @"(\d+) blue").Max()
        );

    /// <summary>
    /// Parses ints.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="pattern">The pattern parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<int></c>.</returns>
    private static IEnumerable<int> ParseInts(string input, string pattern) =>
        from match in Regex.Matches(input, pattern)
        select int.Parse(match.Groups[1].Value);
}

internal record Game(int Id, int Red, int Green, int Blue);



