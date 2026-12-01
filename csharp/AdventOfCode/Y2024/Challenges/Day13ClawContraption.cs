using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2024.Challenges;

/// <summary>
/// Day 13 scenario: Claw Contraption.
/// This class implements Advent of Code 2024 Day 13 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 13: Claw Contraption")]
public class Day13ClawContraption
{
    private static long PartOneExpectedResult => 36758;
    private static long PartTwoExpectedResult => 76358113886726;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2024", "Inputs", "Day13ClawContraption-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var output = ParseMachines(Input).Sum(CalculatePrize);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var output = ParseMachines(Input, shift: 10000000000000).Sum(CalculatePrize);
        return output;
    }

    /// <summary>
    /// Calculates prize.
    /// </summary>
    /// <param name="buttonA">The buttonA parameter.</param>
    /// <param name="buttonB">The buttonB parameter.</param>
    /// <param name="machine">The machine parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long CalculatePrize((Vec2 buttonA, Vec2 buttonB, Vec2 prize) machine)
    {
        var (buttonA, buttonB, prize) = machine;

        var buttonACount = CalculateDeterminant(prize, buttonB) / CalculateDeterminant(buttonA, buttonB);
        var buttonBCount = CalculateDeterminant(buttonA, prize) / CalculateDeterminant(buttonA, buttonB);

        if (buttonACount >= 0 && buttonBCount >= 0 &&
            buttonA.X * buttonACount + buttonB.X * buttonBCount == prize.X &&
            buttonA.Y * buttonACount + buttonB.Y * buttonBCount == prize.Y)
        {
            return 3 * buttonACount + buttonBCount;
        }

        return 0;
    }

    private static long CalculateDeterminant(Vec2 vectorA, Vec2 vectorB) => vectorA.X * vectorB.Y - vectorA.Y * vectorB.X;

    /// <summary>
    /// Parses machines.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<(Vec2 buttonA, Vec2 buttonB, Vec2 prize)></c>.</returns>
    private static IEnumerable<(Vec2 buttonA, Vec2 buttonB, Vec2 prize)> ParseMachines(string input, long shift = 0)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        var blocks = input.Split("\n\n");
        foreach (var block in blocks)
        {
            var numbers = Regex.Matches(block, @"\d+", RegexOptions.Multiline)
                .Select(match => int.Parse(match.Value))
                .Chunk(2).Select(pair => new Vec2(pair[0], pair[1]))
                .ToArray();

            numbers[2] = new Vec2(numbers[2].X + shift, numbers[2].Y + shift);
            yield return (numbers[0], numbers[1], numbers[2]);
        }
    }

    private record struct Vec2(long X, long Y);
}



