using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2022.Challenges;

/// <summary>
/// Day 2 scenario: Rock Paper Scissors.
/// This class implements Advent of Code 2022 Day 2 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 2: Rock Paper Scissors")]
public class Day02RockPaperScissors
{
    private static int PartOneExpectedResult => 15632;
    private static int PartTwoExpectedResult => 14416;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2022", "Inputs", "Day02RockPaperScissors-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Total(Input, Elf, Human1);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Total(Input, Elf, Human2);
        return output;
    }


    // There are many obscure ways of solving this challenge. You can use 
    // mod 3 arithmetic or play with ASCII encoding. This approach is more 
    // explicit. I think it is as simple as it gets.

    // We parse the input lines into a pair of Rock/Paper/Scissors signs 
    // represented by 1,2,3 (the values from the problem description), 
    // calculate the score for each pair and sum it up.

    // Part one and two differs only in the decoding of the X, Y and Z signs.

    private enum Sign
    {
        Rock = 1,
        Paper = 2,
        Scissors = 3,
    }

    /// <summary>
    /// Executes helper logic for Elf.
    /// </summary>
    /// <param name="line">The line parameter.</param>
    /// <returns>Returns the computed value as <c>Sign</c>.</returns>
    private static Sign Elf(string line) =>
        line[0] == 'A' ? Sign.Rock :
        line[0] == 'B' ? Sign.Paper :
        line[0] == 'C' ? Sign.Scissors :
        throw new ArgumentException(line);

    /// <summary>
    /// Executes helper logic for Human1.
    /// </summary>
    /// <param name="line">The line parameter.</param>
    /// <returns>Returns the computed value as <c>Sign</c>.</returns>
    private static Sign Human1(string line) =>
        line[2] == 'X' ? Sign.Rock :
        line[2] == 'Y' ? Sign.Paper :
        line[2] == 'Z' ? Sign.Scissors :
        throw new ArgumentException(line);

    /// <summary>
    /// Executes helper logic for Human2.
    /// </summary>
    /// <param name="line">The line parameter.</param>
    /// <returns>Returns the computed value as <c>Sign</c>.</returns>
    private static Sign Human2(string line) =>
        line[2] == 'X' ? Next(Next(Elf(line))) : // elf wins
        line[2] == 'Y' ? Elf(line) : // draw
        line[2] == 'Z' ? Next(Elf(line)) : // you win
        throw new ArgumentException(line);

    /// <summary>
    /// Executes helper logic for Total.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="string">The string parameter.</param>
    /// <param name="elf">The elf parameter.</param>
    /// <param name="string">The string parameter.</param>
    /// <param name="human">The human parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int Total(string input, Func<string, Sign> elf, Func<string, Sign> human) =>
        input
            .Split("\n")
            .Select(line => Score(elf(line), human(line)))
            .Sum();

    /// <summary>
    /// Executes helper logic for Score.
    /// </summary>
    /// <param name="elfSign">The elfSign parameter.</param>
    /// <param name="humanSign">The humanSign parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int Score(Sign elfSign, Sign humanSign) =>
        humanSign == Next(elfSign) ? 6 + (int)humanSign : // human wins
        humanSign == elfSign ? 3 + (int)humanSign : // draw
        humanSign == Next(Next(elfSign)) ? 0 + (int)humanSign : // elf wins
        throw new ArgumentException();

    /// <summary>
    /// Executes helper logic for Next.
    /// </summary>
    /// <param name="sign">The sign parameter.</param>
    /// <returns>Returns the computed value as <c>Sign</c>.</returns>
    private static Sign Next(Sign sign) =>
        sign == Sign.Rock ? Sign.Paper :
        sign == Sign.Paper ? Sign.Scissors :
        sign == Sign.Scissors ? Sign.Rock :
        throw new ArgumentException();
}




