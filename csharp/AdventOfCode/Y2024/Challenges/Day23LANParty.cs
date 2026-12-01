using System.ComponentModel;
using System.Text;
using Graph = System.Collections.Generic.Dictionary<string, System.Collections.Generic.HashSet<string>>;
using Component = string;

namespace AdventOfCode.Y2024.Challenges;

/// <summary>
/// Day 23 scenario: LAN Party.
/// This class implements Advent of Code 2024 Day 23 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 23: LAN Party")]
public class Day23LanParty
{
    private static int PartOneExpectedResult => 1302;

    private static string PartTwoExpectedResult => "cb,df,fo,ho,kk,nw,ox,pq,rt,sf,tq,wi,xz";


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

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2024", "Inputs", "Day23LanParty-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var graph = BuildGraph(Lines);
        var components = graph.Keys.ToHashSet();
        components = Grow(graph, components);
        components = Grow(graph, components);

        var output = components.Count(component => Members(component).Any(member => member.StartsWith("t")));
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>string</c>.</returns>
    private static string ExecutePartTwo()
    {
        var graph = BuildGraph(Lines);
        var components = graph.Keys.ToHashSet();
        while (components.Count > 1)
        {
            components = Grow(graph, components);
        }


        var output = components.Single();
        return output;
    }

    private static HashSet<Component> Grow(Graph graph, HashSet<Component> components) => (
        from c in components.AsParallel()
        let members = Members(c)
        from neighbour in members.SelectMany(member => graph[member]).Distinct()
        where !members.Contains(neighbour)
        where members.All(member => graph[neighbour].Contains(member))
        select Extend(c, neighbour)
    ).ToHashSet();

    /// <summary>
    /// Executes helper logic for Members.
    /// </summary>
    /// <param name="c">The c parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<string></c>.</returns>
    private static IEnumerable<string> Members(Component c) =>
        c.Split(",");

    private static Component Extend(Component c, string item) => string.Join(",", Members(c).Append(item).OrderBy(x => x));

    /// <summary>
    /// Builds graph.
    /// </summary>
    /// <param name="lines">The lines parameter.</param>
    /// <returns>Returns the computed value as <c>Graph</c>.</returns>
    private static Graph BuildGraph(IEnumerable<string> lines)
    {
        var edges =
            from line in lines
            let nodes = line.Split("-")
            from edge in new[] { (nodes[0], nodes[1]), (nodes[1], nodes[0]) }
            select (From: edge.Item1, To: edge.Item2);

        return (
            from e in edges
            group e by e.From
            into groupBySource
            select (groupBySource.Key, groupBySource.Select(e => e.To).ToHashSet())
        ).ToDictionary();
    }
}




