using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2016.Challenges;

/// <summary>
/// Day 10 scenario: Balance Bots.
/// This class implements Advent of Code 2016 Day 10 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 10: Balance Bots")]
public class Day10BalanceBots
{
    private static string PartOneExpectedResult => "157";
    private static int PartTwoExpectedResult => 1085;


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

    private static readonly IEnumerable<string> Lines = File.ReadAllLines(Path.Combine("Y2016", "Inputs", "Day10BalanceBots-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>string</c>.</returns>
    private static string ExecutePartOne()
    {
        var output = Execute(Parse()).Single(v => v.min == 17 && v.max == 61).id.Split(' ')[1];
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var machine = Execute(Parse()).Last().machine;
        var output = machine["output 0"].Values.Single() * machine["output 1"].Values.Single() * machine["output 2"].Values.Single();
        return output;
    }

    /// <summary>
    /// Executes helper logic for Execute.
    /// </summary>
    /// <param name="string">The string parameter.</param>
    /// <param name="machine">The machine parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<(Dictionary<string, Node> machine, string id, int min, int max)></c>.</returns>
    private static IEnumerable<(Dictionary<string, Node> machine, string id, int min, int max)> Execute(Dictionary<string, Node> machine)
    {
        var any = true;
        while (any)
        {
            any = false;
            foreach (var node in machine.Values)
            {
                if (node.Values.Count == 2 && node.OutHigh != null)
                {
                    any = true;
                    var (min, max) = (node.Values.Min(), node.Values.Max());
                    machine[node.OutLow].Values.Add(min);
                    machine[node.OutHigh].Values.Add(max);
                    node.Values.Clear();
                    yield return (machine, node.Id, min, max);
                }
            }
        }
    }

    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <returns>Returns the computed value as <c>Dictionary<string, Node></c>.</returns>
    private static Dictionary<string, Node> Parse()
    {
        var res = new Dictionary<string, Node>();

        void EnsureNodes(params string[] ids)
        {
            foreach (var id in ids)
            {
                if (!res.ContainsKey(id))
                {
                    res[id] = new Node { Id = id };
                }
            }
        }

        foreach (var line in Lines)
        {
            if (Match(line, "(.+) gives low to (.+) and high to (.+)", out var matches))
            {
                EnsureNodes(matches);
                res[matches[0]].OutLow = matches[1];
                res[matches[0]].OutHigh = matches[2];
            }
            else if (Match(line, @"value (\d+) goes to (.+)", out matches))
            {
                EnsureNodes(matches[1]);
                res[matches[1]].Values.Add(int.Parse(matches[0]));
            }
            else
            {
                throw new NotImplementedException();
            }
        }

        return res;
    }

    /// <summary>
    /// Executes helper logic for Match.
    /// </summary>
    /// <param name="statement">The statement parameter.</param>
    /// <param name="pattern">The pattern parameter.</param>
    /// <param name="matches">The matches parameter.</param>
    /// <returns>Returns the computed value as <c>bool</c>.</returns>
    private static bool Match(string statement, string pattern, out string[] matches)
    {
        var match = Regex.Match(statement, pattern);
        matches = null;
        if (match.Success)
        {
            matches = match.Groups.Cast<Group>().Skip(1).Select(group => group.Value).ToArray();
            return true;
        }
        else
        {
            return false;
        }
    }
}

internal class Node
{
    public string Id;
    public List<int> Values = new List<int>();
    public string OutLow;
    public string OutHigh;
}




