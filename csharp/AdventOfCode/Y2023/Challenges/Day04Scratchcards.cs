using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2023.Challenges;

/// <summary>
/// Day 4 scenario: Scratchcards.
/// This class implements Advent of Code 2023 Day 4 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 4: Scratchcards")]
public class Day04Scratchcards
{
    private static double PartOneExpectedResult => 20107;
    private static int PartTwoExpectedResult => 8172507;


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

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2023", "Inputs", "Day04Scratchcards-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>double</c>.</returns>
    private static double ExecutePartOne()
    {
        var output = (
            from line in Lines
            let card = ParseCard(line)
            where card.Matches > 0
            select Math.Pow(2, card.Matches - 1)
        ).Sum();
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var cards = Lines.Select(ParseCard).ToArray();
        var counts = cards.Select(_ => 1).ToArray();

        for (var i = 0; i < cards.Length; i++)
        {
            var (card, count) = (cards[i], counts[i]);
            for (var j = 0; j < card.Matches; j++)
            {
                counts[i + j + 1] += count;
            }
        }

        var output = counts.Sum();
        return output;
    }

    /// <summary>
    /// Parses card.
    /// </summary>
    /// <param name="line">The line parameter.</param>
    /// <returns>Returns the computed value as <c>Card</c>.</returns>
    private static Card ParseCard(string line)
    {
        var parts = line.Split(':', '|');
        var winningNumbers = from match in Regex.Matches(parts[1], @"\d+") select match.Value;
        var scratchedNumbers = from match in Regex.Matches(parts[2], @"\d+") select match.Value;
        return new Card(winningNumbers.Intersect(scratchedNumbers).Count());
    }
}

internal record Card(int Matches);



