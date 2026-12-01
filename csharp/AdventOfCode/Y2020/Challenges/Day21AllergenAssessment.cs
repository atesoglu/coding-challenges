using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2020.Challenges;

/// <summary>
/// Day 21 scenario: Allergen Assessment.
/// This class implements Advent of Code 2020 Day 21 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 21: Allergen Assessment")]
public class Day21AllergenAssessment
{
    private static int PartOneExpectedResult => 2542;

    private static string PartTwoExpectedResult => "hkflr,ctmcqjf,bfrq,srxphcm,snmxl,zvx,bd,mqvk";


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2020", "Inputs", "Day21AllergenAssessment-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var problem = Parse(Input);
        var suspiciousIngredients = GetIngredientsByAllergen(problem).SelectMany(kvp => kvp.Value).ToHashSet();

        var output = problem.Mapping
            .Select(entry => entry.ingredients.Count(ingredient => !suspiciousIngredients.Contains(ingredient)))
            .Sum();
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>string</c>.</returns>
    private static string ExecutePartTwo()
    {
        var problem = Parse(Input);
        var ingredientsByAllergen = GetIngredientsByAllergen(problem);

        // The problem is set up in a way that we can identify the allergen - ingredient pairs one by one.
        while (ingredientsByAllergen.Values.Any(ingredients => ingredients.Count > 1))
        {
            foreach (var allergen in problem.Allergens)
            {
                var candidates = ingredientsByAllergen[allergen];
                if (candidates.Count == 1)
                {
                    foreach (var allergenT in problem.Allergens.Where(allergenT => allergen != allergenT))
                    {
                        ingredientsByAllergen[allergenT].Remove(candidates.Single());
                    }
                }
            }
        }

        var output = string.Join(",", problem.Allergens.OrderBy(a => a).Select(a => ingredientsByAllergen[a].Single()));
        return output;
    }

    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>Problem</c>.</returns>
    private static Problem Parse(string input)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        var list = new List<(HashSet<string> ingredients, HashSet<string> allergens)>();
        foreach (var line in input.Split("\n"))
        {
            var parts = line.Trim(')').Split(" (contains ");
            var ingredients = parts[0].Split(" ").ToHashSet();
            var allergens = parts[1].Split(", ").ToHashSet();
            list.Add((ingredients, allergens));
        }

        var mapping = list.ToArray();

        return new Problem(
            mapping.SelectMany(entry => entry.allergens).ToHashSet(),
            mapping.SelectMany(entry => entry.ingredients).ToHashSet(),
            mapping
        );
    }

    /// <summary>
    /// Gets ingredients By Allergen.
    /// </summary>
    /// <param name="problem">The problem parameter.</param>
    /// <returns>Returns the computed value as <c>Dictionary<string, HashSet<string>></c>.</returns>
    private static Dictionary<string, HashSet<string>> GetIngredientsByAllergen(Problem problem) =>
        problem.Allergens.ToDictionary(
            allergen => allergen,
            allergen => problem.Mapping
                .Where(entry => entry.allergens.Contains(allergen))
                .Aggregate(
                    problem.Ingredients as IEnumerable<string>,
                    (res, entry) => res.Intersect(entry.ingredients))
                .ToHashSet());

    internal record Problem(HashSet<string> Allergens, HashSet<string> Ingredients, (HashSet<string> ingredients, HashSet<string> allergens)[] Mapping);
}




