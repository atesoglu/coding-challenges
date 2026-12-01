using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2021.Challenges;

/// <summary>
/// Day 7 scenario: The Treachery Of Whales.
/// This class implements Advent of Code 2021 Day 7 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 7: The Treachery Of Whales")]
public class Day07TheTreacheryOfWhales
{
    private static int PartOneExpectedResult => 342534;
    private static int PartTwoExpectedResult => 94004208;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2021", "Inputs", "Day07TheTreacheryOfWhales-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = FuelMin(Input, fuelConsumption: distance => distance);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = FuelMin(Input, fuelConsumption: distance => (1 + distance) * distance / 2);
        return output;
    }

    /// <summary>
    /// Executes helper logic for Fuel Min.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="int">The int parameter.</param>
    /// <param name="fuelConsumption">The fuelConsumption parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int FuelMin(string input, Func<int, int> fuelConsumption)
    {
        var positions = input.Split(",").Select(int.Parse).ToArray();

        var totalFuelToReachTarget = (int target) =>
            positions.Select(position => fuelConsumption(Math.Abs(target - position))).Sum();

        // Minimize the total fuel consumption checking each possible target position.
        // We have just about 1000 of these, so an O(n^2) algorithm will suffice.
        var minPosition = positions.Min();
        var maxPosition = positions.Max();
        return Enumerable.Range(minPosition, maxPosition - minPosition + 1).Select(totalFuelToReachTarget).Min();
    }
}




