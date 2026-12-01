using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2020.Challenges;

/// <summary>
/// Day 22 scenario: Crab Combat.
/// This class implements Advent of Code 2020 Day 22 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 22: Crab Combat")]
public class Day22CrabCombat
{
    private static int PartOneExpectedResult => 33925;
    private static int PartTwoExpectedResult => 33441;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2020", "Inputs", "Day22CrabCombat-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var (deck1, deck2) = Parse(Input);
        while (deck1.Any() && deck2.Any())
        {
            var (card1, card2) = (deck1.Dequeue(), deck2.Dequeue());

            var player1Wins = card1 > card2;

            if (player1Wins)
            {
                deck1.Enqueue(card1);
                deck1.Enqueue(card2);
            }
            else
            {
                deck2.Enqueue(card2);
                deck2.Enqueue(card1);
            }
        }


        var output = Answer(deck1, deck2);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var (deck1, deck2) = Parse(Input);

        bool Game(Queue<int> deck1, Queue<int> deck2)
        {
            var seen = new HashSet<string>();

            while (deck1.Any() && deck2.Any())
            {
                var hash = string.Join(",", deck1) + ";" + string.Join(",", deck2);
                if (seen.Contains(hash))
                {
                    return true; // player 1 wins;
                }

                seen.Add(hash);

                var (card1, card2) = (deck1.Dequeue(), deck2.Dequeue());

                bool player1Wins;
                if (deck1.Count >= card1 && deck2.Count >= card2)
                {
                    player1Wins = Game(new Queue<int>(deck1.Take(card1)), new Queue<int>(deck2.Take(card2)));
                }
                else
                {
                    player1Wins = card1 > card2;
                }

                if (player1Wins)
                {
                    deck1.Enqueue(card1);
                    deck1.Enqueue(card2);
                }
                else
                {
                    deck2.Enqueue(card2);
                    deck2.Enqueue(card1);
                }
            }

            return deck1.Any(); // player1 wins?
        }

        Game(deck1, deck2);

        var output = Answer(deck1, deck2);
        return output;
    }

    /// <summary>
    /// Executes helper logic for Answer.
    /// </summary>
    /// <param name="deck1">The deck1 parameter.</param>
    /// <param name="deck2">The deck2 parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int Answer(Queue<int> deck1, Queue<int> deck2) =>
        deck1.Concat(deck2).Reverse().Select((c, i) => c * (i + 1)).Sum();

    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>(Queue<int> deck1, Queue<int> deck2)</c>.</returns>
    private static (Queue<int> deck1, Queue<int> deck2) Parse(string input)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        var decks = input.Split("\n\n");
        return (
            new Queue<int>(decks[0].Split("\n").Skip(1).Select(int.Parse)),
            new Queue<int>(decks[1].Split("\n").Skip(1).Select(int.Parse))
        );
    }
}




