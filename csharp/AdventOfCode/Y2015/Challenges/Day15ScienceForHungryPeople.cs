using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2015.Challenges;

/// <summary>
/// Day 15 scenario: distribute 100 teaspoons among ingredients to maximize cookie score.
/// Score multiplies capped property totals; Part 2 adds a 500-calorie constraint.
/// </summary>
[DisplayName("Day 15: Science for Hungry People")]
public partial class Day15ScienceForHungryPeople
{
    private static long PartOneExpectedResult => 222870;
    private static long PartTwoExpectedResult => 117936;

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

    [GeneratedRegex(@"\w+: capacity (-?\d+), durability (-?\d+), flavor (-?\d+), texture (-?\d+), calories (-?\d+)")]
    private static partial Regex IngredientRegex();

    private static readonly List<Ingredient> Ingredients;

    private record Ingredient(int Capacity, int Durability, int Flavor, int Texture, int Calories);

    static Day15ScienceForHungryPeople()
    {
        var lines = File.ReadAllLines(Path.Combine("Y2015", "Inputs", "Day15ScienceForHungryPeople-input.txt"), Encoding.UTF8);
        Ingredients = lines
            .Select(line => IngredientRegex().Match(line))
            .Where(m => m.Success)
            .Select(m => new Ingredient(
                int.Parse(m.Groups[1].Value),
                int.Parse(m.Groups[2].Value),
                int.Parse(m.Groups[3].Value),
                int.Parse(m.Groups[4].Value),
                int.Parse(m.Groups[5].Value)))
            .ToList();
    }

    /// <summary>
    /// Calculates the maximum possible cookie score by distributing 100 units among the ingredients,
    /// considering only the positive capped properties (capacity, durability, flavor, and texture)
    /// without applying any calorie constraints.
    /// </summary>
    /// <returns>
    /// The highest achievable cookie score based solely on the ingredient properties.
    /// </returns>
    private static long ExecutePartOne()
    {
        var output = FindOptimalCookieScore(null);

        return output;
    }

    /// <summary>
    /// Calculates the highest possible cookie score using a 500-calorie constraint. Distributes 100 units
    /// among ingredients to maximize the score by multiplying the totals of positive capped properties
    /// (capacity, durability, flavor, and texture).
    /// </summary>
    /// <returns>
    /// The maximum cookie score achievable under the calorie constraint.
    /// </returns>
    private static long ExecutePartTwo()
    {
        var output = FindOptimalCookieScore(500);

        return output;
    }

    /// <summary>
    /// Calculates the maximum cookie score by distributing 100 units among ingredients, while optionally
    /// enforcing a calorie constraint. The score is determined by multiplying the totals of positive
    /// capped properties (capacity, durability, flavor, and texture).
    /// </summary>
    /// <param name="targetCalories">The calorie value to constrain the score calculation, or null if no constraint is required.</param>
    /// <returns>
    /// The highest possible cookie score that meets the given conditions.
    /// </returns>
    private static long FindOptimalCookieScore(int? targetCalories)
    {
        long maxScore = 0;

        foreach (var amounts in GetPartitions(100, Ingredients.Count))
        {
            int capacity = 0, durability = 0, flavor = 0, texture = 0, calories = 0;

            for (var i = 0; i < Ingredients.Count; i++)
            {
                var ingredient = Ingredients[i];
                var amount = amounts[i];

                capacity += ingredient.Capacity * amount;
                durability += ingredient.Durability * amount;
                flavor += ingredient.Flavor * amount;
                texture += ingredient.Texture * amount;
                calories += ingredient.Calories * amount;
            }

            if (targetCalories.HasValue && calories != targetCalories.Value)
            {
                continue;
            }

            if (capacity <= 0 || durability <= 0 || flavor <= 0 || texture <= 0)
            {
                continue;
            }

            var currentScore = (long)capacity * durability * flavor * texture;
            maxScore = Math.Max(maxScore, currentScore);
        }

        return maxScore;
    }

    /// <summary>
    /// Generates all possible partitions of a given total into a specified number of non-negative integers.
    /// Each partition is represented as an array where the sum of its elements equals the total.
    /// </summary>
    /// <param name="total">The total sum to be partitioned.</param>
    /// <param name="count">The number of parts to divide the total into.</param>
    /// <returns>
    /// A collection of integer arrays where each array represents one possible partition of the total.
    /// </returns>
    private static IEnumerable<int[]> GetPartitions(int total, int count)
    {
        if (count == 1)
        {
            yield return [total];
            yield break;
        }

        for (var i = 0; i <= total; i++)
        {
            foreach (var rest in GetPartitions(total - i, count - 1))
            {
                var combination = new int[count];
                combination[0] = i;
                Array.Copy(rest, 0, combination, 1, rest.Length);

                yield return combination;
            }
        }
    }
}