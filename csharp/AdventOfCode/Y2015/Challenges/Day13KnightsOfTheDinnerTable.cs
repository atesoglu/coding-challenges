using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2015.Challenges;

/// <summary>
/// Day 13 scenario: maximize total happiness around a circular seating arrangement.
/// Part 1 uses the given guests; Part 2 includes yourself as an additional neutral guest.
/// </summary>
[DisplayName("Day 13: Knights of the Dinner Table")]
public partial class Day13KnightsOfTheDinnerTable
{
    private static int PartOneExpectedResult => 664;
    private static int PartTwoExpectedResult => 640;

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

    private static readonly IEnumerable<string> Lines;

    private readonly record struct PairKey(string Person, string Neighbor);

    [GeneratedRegex(@"(?<person>\w+) would (?<action>gain|lose) (?<amount>\d+) happiness units by sitting next to (?<neighbor>\w+)\.")]
    private static partial Regex HappinessRegex();

    static Day13KnightsOfTheDinnerTable()
    {
        Lines = File.ReadAllLines(Path.Combine("Y2015", "Inputs", "Day13KnightsOfTheDinnerTable-input.txt"), Encoding.UTF8);
    }

    /// <summary>
    /// Calculates the maximum possible total happiness around a circular seating arrangement
    /// using the given guests and their predefined happiness metrics.
    /// This method evaluates all permutations of seating arrangements to determine the configuration
    /// that results in the highest total happiness without including any additional guests.
    /// </summary>
    /// <returns>The maximum total happiness value achievable with the provided guests and happiness data.</returns>
    private static int ExecutePartOne()
    {
        var output = FindOptimalHappiness(includeSelf: false);

        return output;
    }

    /// <summary>
    /// Calculates the maximum possible total happiness around a circular seating arrangement
    /// by including yourself as a neutral guest.
    /// This method builds upon the happiness metrics defined for the given input dataset and
    /// considers all permutations of seating arrangements to determine the optimal configuration
    /// that maximizes the total happiness.
    /// </summary>
    /// <returns>The maximum total happiness value possible with the additional neutral guest included in the seating arrangement.</returns>
    private static int ExecutePartTwo()
    {
        var output = FindOptimalHappiness(includeSelf: true);

        return output;
    }

    /// <summary>
    /// Determines the maximum total happiness that can be achieved by arranging the guests
    /// in a circular seating configuration. Optionally, the method can include the host
    /// ("Myself") as an additional neutral guest in the arrangement.
    /// </summary>
    /// <param name="includeSelf">
    /// A boolean value indicating whether to include "Myself" as a neutral guest.
    /// If true, the host is added to the seating arrangement with no impact on happiness.
    /// </param>
    /// <returns>The maximum total happiness achievable with the given seating arrangement data.</returns>
    private static int FindOptimalHappiness(bool includeSelf)
    {
        var happinessMap = new Dictionary<PairKey, int>();
        var uniqueGuests = new HashSet<string>();

        foreach (var line in Lines)
        {
            var match = HappinessRegex().Match(line);
            if (!match.Success) continue;

            var person = match.Groups["person"].Value;
            var neighbor = match.Groups["neighbor"].Value;
            var change = int.Parse(match.Groups["amount"].Value);
            if (match.Groups["action"].Value == "lose") change = -change;

            // Combine both directions since they sit next to each other
            var key1 = new PairKey(person, neighbor);
            var key2 = new PairKey(neighbor, person);

            happinessMap[key1] = happinessMap.GetValueOrDefault(key1) + change;
            happinessMap[key2] = happinessMap.GetValueOrDefault(key2) + change;

            uniqueGuests.Add(person);
            uniqueGuests.Add(neighbor);
        }

        var guestList = uniqueGuests.ToList();
        if (includeSelf)
        {
            guestList.Add("Myself"); // Values default to 0 for missing dictionary entries anyway!
        }

        var scores = new List<int>();
        
        EvaluateSeatingArrangements(guestList, 0, happinessMap, scores);

        return scores.Max();
    }

    /// <summary>
    /// Evaluates all possible seating arrangements for the given guests and calculates the happiness score
    /// for each arrangement based on the provided happiness map. The scores are accumulated into the provided list.
    /// </summary>
    /// <param name="guests">The list of guests to be seated, used for generating permutations.</param>
    /// <param name="start">The starting index for generating permutations in the list of guests.</param>
    /// <param name="happinessMap">A dictionary containing the happiness changes between pairs of guests.</param>
    /// <param name="scores">A list to store the total happiness scores for each evaluated seating arrangement.</param>
    private static void EvaluateSeatingArrangements(List<string> guests, int start, Dictionary<PairKey, int> happinessMap, List<int> scores)
    {
        // Base Case: We have a definitive seating arrangement order
        if (start == guests.Count)
        {
            var totalHappiness = 0;
            var totalGuests = guests.Count;

            for (var i = 0; i < totalGuests; i++)
            {
                var current = guests[i];
                var next = guests[(i + 1) % totalGuests];

                totalHappiness += happinessMap.GetValueOrDefault(new PairKey(current, next), 0);
            }

            scores.Add(totalHappiness);
            return;
        }

        // Recursive Case: Backtracking permutation generation
        for (var i = start; i < guests.Count; i++)
        {
            Swap(guests, start, i);
            EvaluateSeatingArrangements(guests, start + 1, happinessMap, scores);
            Swap(guests, start, i);
        }
    }

    /// <summary>
    /// Exchanges the elements at the specified indices within the given list.
    /// This operation modifies the original list by swapping the positions
    /// of the elements located at the provided indices.
    /// </summary>
    /// <param name="list">The list containing the elements to be swapped.</param>
    /// <param name="indexA">The index of the first element to be swapped.</param>
    /// <param name="indexB">The index of the second element to be swapped.</param>
    private static void Swap(List<string> list, int indexA, int indexB)
    {
        (list[indexA], list[indexB]) = (list[indexB], list[indexA]);
    }
}