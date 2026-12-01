using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2018.Challenges;

/// <summary>
/// Day 7 scenario: The Sum Of Its Parts.
/// This class implements Advent of Code 2018 Day 7 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 7: The Sum Of Its Parts")]
public class Day07TheSumOfItsParts
{
    private static string PartOneExpectedResult => "GJFMDHNBCIVTUWEQYALSPXZORK";
    private static int PartTwoExpectedResult => 1050;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2018", "Inputs", "Day07TheSumOfItsParts-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>string</c>.</returns>
    private static string ExecutePartOne()
    {
        var builder = new StringBuilder();
        var graph = Parse(Input);
        while (graph.Any())
        {
            var minKey = char.MaxValue;
            foreach (var key in graph.Keys)
            {
                if (graph[key].Count == 0)
                {
                    if (key < minKey)
                    {
                        minKey = key;
                    }
                }
            }

            builder.Append(minKey);
            graph.Remove(minKey);
            foreach (var key in graph.Keys)
            {
                graph[key].Remove(minKey);
            }
        }

        var output = builder.ToString();
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var time = 0;
        var graph = Parse(Input);

        var works = new int[5];
        var items = new char[works.Length];

        while (graph.Any() || works.Any(work => work > 0))
        {
            for (var i = 0; i < works.Length && graph.Any(); i++)
            {
                // start working
                if (works[i] == 0)
                {
                    var minKey = char.MaxValue;
                    foreach (var key in graph.Keys)
                    {
                        if (graph[key].Count == 0)
                        {
                            if (key < minKey)
                            {
                                minKey = key;
                            }
                        }
                    }

                    if (minKey != char.MaxValue)
                    {
                        works[i] = 60 + minKey - 'A' + 1;
                        items[i] = minKey;
                        graph.Remove(items[i]);
                    }
                }
            }

            time++;

            for (var i = 0; i < works.Length; i++)
            {
                if (works[i] == 0)
                {
                    // wait
                    continue;
                }
                else if (works[i] == 1)
                {
                    // finish
                    works[i]--;
                    foreach (var key in graph.Keys)
                    {
                        graph[key].Remove(items[i]);
                    }
                }
                else if (works[i] > 0)
                {
                    // step
                    works[i]--;
                }
            }
        }

        var output = time;
        return output;
    }

    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>Dictionary<char, List<char>></c>.</returns>
    private static Dictionary<char, List<char>> Parse(string input)
    {
        var dict = (
            from line in input.Split("\n")
            let parts = line.Split(" ")
            let part = parts[7][0]
            let partDependsOn = parts[1][0]
            group partDependsOn by part
            into groupedDependencies
            select groupedDependencies
        ).ToDictionary(groupedDependencies => groupedDependencies.Key, groupedDependencies => groupedDependencies.ToList());

        foreach (var key in new List<char>(dict.Keys))
        {
            foreach (var d in dict[key])
            {
                if (!dict.ContainsKey(d))
                {
                    dict.Add(d, new List<char>());
                }
            }
        }

        return dict;
    }
}




