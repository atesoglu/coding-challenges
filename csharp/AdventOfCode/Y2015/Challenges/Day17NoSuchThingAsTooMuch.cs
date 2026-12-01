using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2015.Challenges;

/// <summary>
/// Day 17 scenario: count container combinations that exactly reach a target volume.
/// Part 1 counts all valid combinations; Part 2 counts only those using the minimum number of containers.
/// </summary>
[DisplayName("Day 17: No Such Thing as Too Much")]
public class Day17NoSuchThingAsTooMuch
{
    private static int PartOneExpectedResult => 1304;
    private static int PartTwoExpectedResult => 18;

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

    private static readonly Lazy<List<List<int>>> GetCombinationsLazy;

    static Day17NoSuchThingAsTooMuch()
    {
        var containers = File.ReadAllLines(Path.Combine("Y2015", "Inputs", "Day17NoSuchThingAsTooMuch-input.txt"), Encoding.UTF8)
            .Select(int.Parse)
            .ToArray();
        GetCombinationsLazy = new Lazy<List<List<int>>>(() => GetCombinations(containers, 150).ToList());
    }

    /// <summary>
    /// Counts the number of valid container combinations that exactly reach the target volume (150).
    /// This method corresponds to solving part one of the Day 17 challenge.
    /// </summary>
    /// <returns>The total number of combinations of containers that sum up to the target volume of 150.</returns>
    private static int ExecutePartOne()
    {
        var combinations = GetCombinationsLazy.Value;

        return combinations.Count;
    }

    /// <summary>
    /// Counts the number of valid container combinations that exactly reach the target volume (150)
    /// using the minimum number of containers. This method corresponds to solving part two of the
    /// Day 17 challenge.
    /// </summary>
    /// <returns>The total number of combinations of containers that use the minimum number of containers to sum up to the target volume of 150.</returns>
    private static int ExecutePartTwo()
    {
        var combinations = GetCombinationsLazy.Value;
        var minCount = combinations.Min(c => c.Count);
        var output = combinations.Count(c => c.Count == minCount);

        return output;
    }

    /// <summary>
    /// Generates all possible combinations of containers that exactly reach the specified target volume.
    /// </summary>
    /// <param name="containers">An array of integers representing the volumes of the available containers.</param>
    /// <param name="target">The target volume that the combinations must sum up to.</param>
    /// <returns>An enumerable collection of lists, where each list represents a valid combination of container volumes that total to the specified target.</returns>
    private static IEnumerable<List<int>> GetCombinations(int[] containers, int target) => GetCombinationsRecursive(containers, 0, target, new List<int>());

    /// <summary>
    /// Recursively generates all possible combinations of containers that exactly reach the specified target volume.
    /// </summary>
    /// <param name="containers">An array of integers representing the volumes of the available containers.</param>
    /// <param name="index">The current index in the array of containers being considered.</param>
    /// <param name="remaining">The volume that still needs to be filled to reach the target.</param>
    /// <param name="current">A list representing the current combination of container volumes being constructed.</param>
    /// <returns>An enumerable collection of lists, where each list represents a valid combination of container volumes that total to the specified target.</returns>
    private static IEnumerable<List<int>> GetCombinationsRecursive(int[] containers, int index, int remaining, List<int> current)
    {
        if (remaining == 0)
        {
            yield return [..current];
            yield break;
        }

        if (index >= containers.Length || remaining < 0)
        {
            yield break;
        }

        // Include current container
        current.Add(containers[index]);
        foreach (var combination in GetCombinationsRecursive(containers, index + 1, remaining - containers[index], current))
        {
            yield return combination;
        }

        current.RemoveAt(current.Count - 1);

        // Exclude current container
        foreach (var combination in GetCombinationsRecursive(containers, index + 1, remaining, current))
        {
            yield return combination;
        }
    }
}