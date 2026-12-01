using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2015.Challenges;

/// <summary>
/// Day 20 scenario: elves deliver presents to houses based on divisor-like visitation rules.
/// Part 1 uses unlimited deliveries; Part 2 limits each elf to 50 houses with a different present multiplier.
/// </summary>
[DisplayName("Day 20: Infinite Elves and Infinite Houses")]
public class Day20InfiniteElvesAndInfiniteHouses
{
    private static int PartOneExpectedResult => 665280;
    private static int PartTwoExpectedResult => 705600;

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

    private static readonly string Input;

    static Day20InfiniteElvesAndInfiniteHouses()
    {
        Input = File.ReadAllText(Path.Combine("Y2015", "Inputs", "Day20InfiniteElvesAndInfiniteHouses-input.txt"), Encoding.UTF8);
    }

    /// <summary>
    /// Computes the house number that receives at least the target number of presents based on the default rules:
    /// each elf delivers presents equivalent to 10 times their number to all their visited houses.
    /// </summary>
    /// <returns>The house number that meets or exceeds the target number of presents.</returns>
    private static int ExecutePartOne()
    {
        var targetPresents = int.Parse(Input);
        var output = PresentsByHouse(1000000, 10, targetPresents);

        return output;
    }

    /// <summary>
    /// Computes the house number that receives at least the target number of presents based on the modified rules:
    /// each elf visits only 50 houses, and the amount of presents delivered is multiplied by 11.
    /// </summary>
    /// <returns>The house number that meets or exceeds the target number of presents.</returns>
    private static int ExecutePartTwo()
    {
        var targetPresents = int.Parse(Input);
        var output = PresentsByHouse(50, 11, targetPresents);

        return output;
    }

    /// <summary>
    /// Determines the first house that receives at least the target number of presents,
    /// based on the visitation rules. Each elf visits houses that are multiples of its number
    /// and delivers presents determined by the multiplier. The number of houses each elf visits
    /// is limited by the specified steps.
    /// </summary>
    /// <param name="steps">The maximum number of houses each elf can visit.</param>
    /// <param name="multiplier">The number of presents an elf delivers to each house, multiplied by the elf's number.</param>
    /// <param name="targetPresents">The minimum number of presents required for a house to be selected.</param>
    /// <returns>The index of the first house that meets or exceeds the target number of presents.</returns>
    private static int PresentsByHouse(int steps, int multiplier, int targetPresents)
    {
        var presents = new int[1000000];
        for (var elf = 1; elf < presents.Length; elf++)
        {
            var house = elf;
            var step = 0;
            while (house < presents.Length && step < steps)
            {
                presents[house] += multiplier * elf;
                house += elf;
                step++;
            }
        }

        for (var house = 0; house < presents.Length; house++)
        {
            if (presents[house] >= targetPresents)
            {
                return house;
            }
        }

        return -1;
    }
}