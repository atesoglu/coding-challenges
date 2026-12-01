using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2020.Challenges;

/// <summary>
/// Day 7 scenario: Handy Haversacks.
/// This class implements Advent of Code 2020 Day 7 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 7: Handy Haversacks")]
public class Day07HandyHaversacks
{
    private static int PartOneExpectedResult => 185;
    private static int PartTwoExpectedResult => 89084;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2020", "Inputs", "Day07HandyHaversacks-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var parentsOf = new Dictionary<string, HashSet<string>>();
        foreach (var line in Input.Split("\n"))
        {
            var descr = ParseLine(line);

            foreach (var (_, bag) in descr.children)
            {
                if (!parentsOf.ContainsKey(bag))
                {
                    parentsOf[bag] = new HashSet<string>();
                }

                parentsOf[bag].Add(descr.bag);
            }
        }

        IEnumerable<string> PathsToRoot(string bag)
        {
            yield return bag;

            if (parentsOf.ContainsKey(bag))
            {
                foreach (var container in parentsOf[bag])
                {
                    foreach (var bagT in PathsToRoot(container))
                    {
                        yield return bagT;
                    }
                }
            }
        }

        var output = PathsToRoot("shiny gold bag").ToHashSet().Count - 1;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var childrenOf = new Dictionary<string, List<(int count, string bag)>>();
        foreach (var line in Input.Split("\n"))
        {
            var descr = ParseLine(line);
            childrenOf[descr.bag] = descr.children;
        }

        long CountWithChildren(string bag) =>
            1 + (from child in childrenOf[bag] select child.count * CountWithChildren(child.bag)).Sum();

        var output = CountWithChildren("shiny gold bag") - 1;
        return output;
    }

    /// <summary>
    /// Parses line.
    /// </summary>
    /// <param name="line">The line parameter.</param>
    /// <returns>Returns the computed value as <c>(string bag, List<(int count, string bag)> children)</c>.</returns>
    private static (string bag, List<(int count, string bag)> children) ParseLine(string line)
    {
        var bag = Regex.Match(line, "^[a-z]+ [a-z]+ bag").Value;

        var children =
            Regex
                .Matches(line, "(\\d+) ([a-z]+ [a-z]+ bag)")
                .Select(x => (count: int.Parse(x.Groups[1].Value), bag: x.Groups[2].Value))
                .ToList();

        return (bag, children);
    }
}



