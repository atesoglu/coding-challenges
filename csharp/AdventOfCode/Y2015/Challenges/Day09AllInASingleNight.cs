using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2015.Challenges;

/// <summary>
/// Day 9: All in a Single Night.
/// This class provides methods to calculate the shortest and longest possible routes
/// that visit every city exactly once, based on the input distances between cities.
/// </summary>
[DisplayName("Day 9: All in a Single Night")]
public class Day09AllInASingleNight
{
    private static int PartOneExpectedResult => 141;
    private static int PartTwoExpectedResult => 736;
    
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
    
    private static readonly string[] Lines;
    
    private readonly record struct Distance(string From, string To);

    private static readonly Lazy<List<int>> CalculateRoutesLazy = new(CalculateRoutes);

    static Day09AllInASingleNight()
    {
        Lines = File.ReadAllLines(Path.Combine("Y2015", "Inputs", "Day09AllInASingleNight-input.txt"), Encoding.UTF8);
    }

    /// <summary>
    /// Determines the shortest possible route length that visits every city exactly once,
    /// based on the distances between cities provided in the input.
    /// The calculation leverages precomputed route lengths for better performance.
    /// </summary>
    /// <returns>An integer representing the total distance of the shortest route.</returns>
    private static int ExecutePartOne() => CalculateRoutesLazy.Value.Min();

    /// <summary>
    /// Determines the longest possible route length that visits every city exactly once,
    /// based on the distances between cities provided in the input.
    /// The calculation leverages precomputed route lengths for better performance.
    /// </summary>
    /// <returns>An integer representing the total distance of the longest route.</returns>
    private static int ExecutePartTwo() => CalculateRoutesLazy.Value.Max();

    /// <summary>
    /// Calculates all possible route lengths based on the distances between cities provided in the input.
    /// The method parses the input to extract city distances, generates all possible permutations of city routes,
    /// and computes the total distance for each route.
    /// </summary>
    /// <returns>A list of integers representing the total distances of all possible routes.</returns>
    private static List<int> CalculateRoutes()
    {
        var distances = new Dictionary<Distance, int>();
        var uniqueCities = new HashSet<string>();

        foreach (var line in Lines)
        {
            var parts = line.Split(" = ");
            var cities = parts[0].Split(" to ");

            var cityA = cities[0];
            var cityB = cities[1];
            var distance = int.Parse(parts[1]);

            // Using our new record struct instead of a tuple
            distances[new Distance(cityA, cityB)] = distance;
            distances[new Distance(cityB, cityA)] = distance;

            uniqueCities.Add(cityA);
            uniqueCities.Add(cityB);
        }

        var allRouteLengths = new List<int>();
        GenerateRoutes(uniqueCities.ToList(), 0, distances, allRouteLengths);

        return allRouteLengths;
    }

    /// <summary>
    /// Generates all possible permutations of the given list of cities and calculates the total distance
    /// for each permutation. The calculated distances are added to the list of route lengths provided.
    /// </summary>
    /// <param name="cities">The list of cities to generate permutations for and calculate distances.</param>
    /// <param name="start">The starting index for generating permutations.</param>
    /// <param name="distances">A dictionary containing distances between pairs of cities.</param>
    /// <param name="allRouteLengths">The list to store the total distances of all generated routes.</param>
    private static void GenerateRoutes(List<string> cities, int start, Dictionary<Distance, int> distances, List<int> allRouteLengths)
    {
        if (start == cities.Count)
        {
            var totalDistance = 0;
            for (var i = 0; i < cities.Count - 1; i++)
            {
                totalDistance += distances[new Distance(cities[i], cities[i + 1])];
            }

            allRouteLengths.Add(totalDistance);
            return;
        }

        for (var i = start; i < cities.Count; i++)
        {
            Swap(cities, start, i);
            GenerateRoutes(cities, start + 1, distances, allRouteLengths);
            Swap(cities, start, i);
        }
    }

    /// <summary>
    /// Swaps the elements at the specified indices in a list.
    /// </summary>
    /// <param name="list">The list of elements where the swap will occur.</param>
    /// <param name="indexA">The index of the first element to swap.</param>
    /// <param name="indexB">The index of the second element to swap.</param>
    private static void Swap(List<string> list, int indexA, int indexB)
    {
        (list[indexA], list[indexB]) = (list[indexB], list[indexA]);
    }
}