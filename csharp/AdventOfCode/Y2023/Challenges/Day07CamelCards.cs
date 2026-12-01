using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2023.Challenges;

/// <summary>
/// Day 7 scenario: Camel Cards.
/// This class implements Advent of Code 2023 Day 7 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 7: Camel Cards")]
public class Day07CamelCards
{
    private static int PartOneExpectedResult => 248179786;
    private static int PartTwoExpectedResult => 247885995;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2023", "Inputs", "Day07CamelCards-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Solve(Input, Part1Points);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Solve(Input, Part2Points);
        return output;
    }


    // Each 'hand' gets points based on the card's individual value and  
    // pattern value.

    private static (long, long) Part1Points(string hand) => (PatternValue(hand), CardValue(hand, "123456789TJQKA"));

    /// <summary>
    /// Executes helper logic for Part2 Points.
    /// </summary>
    /// <param name="hand">The hand parameter.</param>
    /// <returns>Returns the computed value as <c>(long, long)</c>.</returns>
    private static (long, long) Part2Points(string hand)
    {
        var cards = "J123456789TQKA";
        var patternValue = cards.Select(ch => PatternValue(hand.Replace('J', ch))).Max();
        return (patternValue, CardValue(hand, cards));
    }

    // map cards to their indices in cardOrder. E.g. for 123456789TJQKA
    // A8A8A becomes (13)(7)(13)(7)(13), 9A34Q becomes (8)(13)(2)(3)(11)
    /// <summary>
    /// Executes helper logic for Card Value.
    /// </summary>
    /// <param name="hand">The hand parameter.</param>
    /// <param name="cardOrder">The cardOrder parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long CardValue(string hand, string cardOrder) =>
        Pack(hand.Select(card => cardOrder.IndexOf(card)));

    // map cards to the number of their occurrences in the hand then order them 
    // such thatA8A8A becomes 33322, 9A34Q becomes 11111 and K99AA becomes 22221
    /// <summary>
    /// Executes helper logic for Pattern Value.
    /// </summary>
    /// <param name="hand">The hand parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long PatternValue(string hand) =>
        Pack(hand.Select(card => hand.Count(x => x == card)).OrderDescending());

    private static long Pack(IEnumerable<int> numbers) => numbers.Aggregate(1L, (a, v) => a * 256 + v);

    /// <summary>
    /// Executes helper logic for Solve.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="string">The string parameter.</param>
    /// <param name="long">The long parameter.</param>
    /// <param name="getPoints">The getPoints parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int Solve(string input, Func<string, (long, long)> getPoints)
    {
        var bidsByRanking = from line in input.Split("\n")
            let hand = line.Split(" ")[0]
            let bid = int.Parse(line.Split(" ")[1])
            orderby getPoints(hand)
            select bid;

        return bidsByRanking.Select((bid, rank) => (rank + 1) * bid).Sum();
    }
}




