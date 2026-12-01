using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2019.Challenges;

/// <summary>
/// Day 14 scenario: Space Stoichiometry.
/// This class implements Advent of Code 2019 Day 14 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 14: Space Stoichiometry")]
public class Day14SpaceStoichiometry
{
    private static int PartOneExpectedResult => 261960;
    private static int PartTwoExpectedResult => 4366186;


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

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2019", "Inputs", "Day14SpaceStoichiometry-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var output = Parse()(1);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = 0;
        var oreForFuel = Parse();

        var ore = 1000000000000L;

        var fuel = 1L;
        while (true)
        {
            // newFuel <= the amount we can produce with the given ore
            // since (double)ore / oreForFuel(fuel) >= 1, fuel becomes
            // a better estimation in each iteration until it reaches
            // the maximum

            var newFuel = (int)((double)ore / oreForFuel(fuel) * fuel);

            if (newFuel == fuel)
            {
                output = newFuel;
                break;
            }

            fuel = newFuel;
        }

        return output;
    }

    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <returns>Returns the computed value as <c>Func<long, long></c>.</returns>
    private static Func<long, long> Parse()
    {
        (string chemical, long amount) ParseReagent(string reagentText)
        {
            var parts = reagentText.Split(" ");
            return (parts[1], long.Parse(parts[0]));
        }

        var reactions = (
            from rule in Lines
            let inout = rule.Split(" => ")
            let input = inout[0].Split(", ").Select(ParseReagent).ToArray()
            let output = ParseReagent(inout[1])
            select (output, input)
        ).ToDictionary(inout => inout.output.chemical, inout => inout);

        return (fuel) =>
        {
            var ore = 0L;
            var inventory = reactions.Keys.ToDictionary(chemical => chemical, _ => 0L);
            var productionList = new Queue<(string chemical, long amount)>();
            productionList.Enqueue(("FUEL", fuel));

            while (productionList.Any())
            {
                var (chemical, amount) = productionList.Dequeue();
                if (chemical == "ORE")
                {
                    ore += amount;
                }
                else
                {
                    var reaction = reactions[chemical];

                    var useFromInventory = Math.Min(amount, inventory[chemical]);
                    amount -= useFromInventory;
                    inventory[chemical] -= useFromInventory;

                    if (amount > 0)
                    {
                        var multiplier = (long)Math.Ceiling((decimal)amount / reaction.output.amount);
                        inventory[chemical] = Math.Max(0, multiplier * reaction.output.amount - amount);

                        foreach (var reagent in reaction.input)
                        {
                            productionList.Enqueue((reagent.chemical, reagent.amount * multiplier));
                        }
                    }
                }
            }

            return ore;
        };
    }
}




