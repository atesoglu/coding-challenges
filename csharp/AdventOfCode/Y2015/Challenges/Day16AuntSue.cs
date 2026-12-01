using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2015.Challenges;

/// <summary>
/// Day 16 scenario: identify which Aunt Sue matches target gift analysis data.
/// Part 1 uses exact matches; Part 2 applies greater-than/less-than rules for selected properties.
/// </summary>
[DisplayName("Day 16: Aunt Sue")]
public partial class Day16AuntSue
{
    private static int PartOneExpectedResult => 213;
    private static int PartTwoExpectedResult => 323;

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

    private static readonly List<Dictionary<string, int>> Sues;

    [GeneratedRegex(@"(\w+): (\d+)")]
    private static partial Regex PropertyValueRegex();

    private static readonly Dictionary<string, int> Target = new()
    {
        ["children"] = 3,
        ["cats"] = 7,
        ["samoyeds"] = 2,
        ["pomeranians"] = 3,
        ["akitas"] = 0,
        ["vizslas"] = 0,
        ["goldfish"] = 5,
        ["trees"] = 3,
        ["cars"] = 2,
        ["perfumes"] = 1,
    };

    static Day16AuntSue()
    {
        var lines = File.ReadAllLines(Path.Combine("Y2015", "Inputs", "Day16AuntSue-input.txt"), Encoding.UTF8);
        Sues = lines.Select(l => PropertyValueRegex().Matches(l).ToDictionary(m => m.Groups[1].Value, m => int.Parse(m.Groups[2].Value))).ToList();
    }

    /// <summary>
    /// Determines the Aunt Sue from the list that matches the target gift analysis data exactly,
    /// based on the values of key properties such as "children", "cats", "samoyeds", and others.
    /// All properties must match exactly.
    /// </summary>
    /// <returns>The one-based index of the Aunt Sue that matches the target analysis data.
    /// Returns 0 if no matching Aunt Sue is found.
    /// </returns>
    private static int ExecutePartOne()
    {
        var output = Sues.FindIndex(sue => sue.All(pair => pair.Value == Target[pair.Key])) + 1;

        return output;
    }

    /// <summary>
    /// Identifies the Aunt Sue from the list that matches the target gift analysis data,
    /// using greater-than/less-than comparison rules for specific properties such as "cats", "trees", "pomeranians", and "goldfish".
    /// Other properties are matched exactly.
    /// </summary>
    /// <returns>The one-based index of the Aunt Sue that matches the target analysis data.
    /// Returns 0 if no matching Aunt Sue is found.
    /// </returns>
    private static int ExecutePartTwo()
    {
        var output = Sues.FindIndex(sue => sue.All(MatchesRule)) + 1;

        return output;
    }

    /// <summary>
    /// Evaluates a property comparison rule to determine if the given property matches the target data.
    /// For the properties "cats" and "trees", the values must be greater than the target values.
    /// For the properties "pomeranians" and "goldfish", the values must be less than the target values.
    /// For all other properties, the values must match exactly.
    /// </summary>
    /// <param name="property">A key-value pair representing the property name and its value to evaluate against the target data.</param>
    /// <returns>True if the property satisfies the matching rule; otherwise, false.</returns>
    private static bool MatchesRule(KeyValuePair<string, int> property) => property.Key switch
    {
        "cats" or "trees" => property.Value > Target[property.Key],
        "pomeranians" or "goldfish" => property.Value < Target[property.Key],
        _ => property.Value == Target[property.Key]
    };
}