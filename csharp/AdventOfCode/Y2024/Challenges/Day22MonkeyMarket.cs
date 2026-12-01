using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2024.Challenges;

/// <summary>
/// Day 22 scenario: Monkey Market.
/// This class implements Advent of Code 2024 Day 22 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 22: Monkey Market")]
public class Day22MonkeyMarket
{
    private static long PartOneExpectedResult => 20215960478;
    private static int PartTwoExpectedResult => 2221;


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

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2024", "Inputs", "Day22MonkeyMarket-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var output = ParseSeeds(Lines).Select(x => (long)GenerateSecretNumbers(x).Last()).Sum();
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var buyingOptions = new Dictionary<(int, int, int, int), int>();

        foreach (var seed in ParseSeeds(Lines))
        {
            var optionsBySeller = BuildBuyingOptions(seed);
            foreach (var sequence in optionsBySeller.Keys)
            {
                buyingOptions[sequence] = buyingOptions.GetValueOrDefault(sequence) + optionsBySeller[sequence];
            }
        }

        var output = buyingOptions.Values.Max();
        return output;
    }

    /// <summary>
    /// Builds buying Options.
    /// </summary>
    /// <param name="seed">The seed parameter.</param>
    /// <returns>Returns the computed value as <c>Dictionary<(int, int, int, int), int></c>.</returns>
    private static Dictionary<(int, int, int, int), int> BuildBuyingOptions(int seed)
    {
        var bananasSold = GetBananasPerStep(seed).ToArray();
        var buyingOptions = new Dictionary<(int, int, int, int), int>();

        var differences = Diff(bananasSold);
        for (var i = 0; i < bananasSold.Length - 4; i++)
        {
            var sequence = (differences[i], differences[i + 1], differences[i + 2], differences[i + 3]);
            if (!buyingOptions.ContainsKey(sequence))
            {
                buyingOptions[sequence] = bananasSold[i + 4];
            }
        }

        return buyingOptions;
    }

    private static int[] GetBananasPerStep(int seed) => GenerateSecretNumbers(seed).Select(n => n % 10).ToArray();

    private static int[] Diff(IEnumerable<int> values) => values.Zip(values.Skip(1)).Select(pair => pair.Second - pair.First).ToArray();

    /// <summary>
    /// Generates secret Numbers.
    /// </summary>
    /// <param name="seed">The seed parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<int></c>.</returns>
    private static IEnumerable<int> GenerateSecretNumbers(int seed)
    {
        var mixAndPrune = (int left, int right) => (left ^ right) & 0xffffff;

        yield return seed;
        for (var i = 0; i < 2000; i++)
        {
            seed = mixAndPrune(seed, seed << 6);
            seed = mixAndPrune(seed, seed >> 5);
            seed = mixAndPrune(seed, seed << 11);
            yield return seed;
        }
    }

    private static IEnumerable<int> ParseSeeds(IEnumerable<string> lines) => lines.Select(int.Parse);
}



