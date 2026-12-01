using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2015.Challenges;

/// <summary>
/// Day 24 scenario: split package weights into equal-weight groups for sleigh balance.
/// Select the first group with minimal package count, then minimal quantum entanglement product.
/// </summary>
[DisplayName("Day 24: It Hangs in the Balance")]
public class Day24ItHangsInTheBalance
{
    private static long PartOneExpectedResult => 10439961859;
    private static long PartTwoExpectedResult => 72050269;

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

    private static readonly int[] Weights;

    static Day24ItHangsInTheBalance()
    {
        Weights = File.ReadAllLines(Path.Combine("Y2015", "Inputs", "Day24ItHangsInTheBalance-input.txt"), Encoding.UTF8)
            .Select(int.Parse)
            .ToArray();
    }

    /// <summary>
    /// Calculates the minimal quantum entanglement for the first valid group of weights
    /// that evenly splits the total weight into three equal groups, considering sled balancing criteria.
    /// </summary>
    /// <returns>
    /// The minimal quantum entanglement of the first valid group for a three-group weight distribution.
    /// </returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when no solution is found that satisfies the three-group weight distribution criteria.
    /// </exception>
    private static long ExecutePartOne()
    {
        var output = Solve(Weights, 3);

        return output;
    }

    /// <summary>
    /// Calculates the minimal quantum entanglement for the first valid group of weights that evenly splits
    /// the total weight into four equal groups, considering sled balancing criteria.
    /// </summary>
    /// <returns>
    /// The minimal quantum entanglement of the first valid group for a four-group weight distribution.
    /// </returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when no solution is found that satisfies the four-group weight distribution criteria.
    /// </exception>
    private static long ExecutePartTwo()
    {
        var output = Solve(Weights, 4);

        return output;
    }

    /// <summary>
    /// Determines the minimal quantum entanglement from a valid group of weights
    /// that evenly splits the total weight into the specified number of groups.
    /// </summary>
    /// <param name="weights">An array of integers representing package weights.</param>
    /// <param name="groups">The number of groups to split the package weights into.</param>
    /// <returns>
    /// The minimal quantum entanglement of the first valid group that satisfies the weight distribution criteria.
    /// </returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when no solution is found that satisfies the group weight distribution criteria.
    /// </exception>
    private static long Solve(int[] weights, int groups)
    {
        var target = weights.Sum() / groups;

        // Try subsets in increasing size until we find valid ones
        for (var size = 1; size <= weights.Length; size++)
        {
            var validGroups = Subsets(weights, size, target).ToList();
            if (validGroups.Any())
            {
                return validGroups.Min(group => group.Aggregate(1L, (a, b) => a * b));
            }
        }

        throw new InvalidOperationException("No solution found.");
    }

    /// <summary>
    /// Generates all subsets of a given array with a specific size and target sum, starting from a specified index.
    /// </summary>
    /// <param name="nums">The array of integers to find subsets from.</param>
    /// <param name="count">The number of elements each subset should contain.</param>
    /// <param name="target">The desired sum of the elements in each subset.</param>
    /// <param name="start">The starting index in the array to consider for subsets.</param>
    /// <returns>
    /// An enumerable collection of subsets that match the specified size and target sum.
    /// </returns>
    private static IEnumerable<List<int>> Subsets(int[] nums, int count, int target, int start = 0)
    {
        if (target == 0 && count == 0)
        {
            yield return [];
            yield break;
        }

        if (count == 0 || target < 0) yield break;

        for (var i = start; i < nums.Length; i++)
        {
            foreach (var subset in Subsets(nums, count - 1, target - nums[i], i + 1))
            {
                subset.Add(nums[i]);
                yield return subset;
            }
        }
    }
}