using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2023.Challenges;

/// <summary>
/// Day 25 scenario: Snowverload.
/// This class implements Advent of Code 2023 Day 25 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 25: Snowverload")]
public class Day25Snowverload
{
    private static int PartOneExpectedResult => 568214;


    [Fact]
    public void VerifyPartOneResult()
    {
        var actual = ExecutePartOne();
        Assert.Equal(PartOneExpectedResult, actual);
    }

    //------------------------------------- Solution -------------------------------------//

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2023", "Inputs", "Day25Snowverload-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var r = new Random(25);

        var (cutSize, c1, c2) = FindCut(Input, r);
        while (cutSize != 3)
        {
            (cutSize, c1, c2) = FindCut(Input, r);
        }


        var output = c1 * c2;
        return output;
    }

    /// <summary>
    /// Finds cut.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="r">The r parameter.</param>
    /// <returns>Returns the computed value as <c>(int size, int c1, int c2)</c>.</returns>
    private static (int size, int c1, int c2) FindCut(string input, Random r)
    {
        var graph = Parse(input);
        var componentSize = graph.Keys.ToDictionary(nodeKey => nodeKey, _ => 1);

        for (var id = 0; graph.Count > 2; id++)
        {
            var nodeU = graph.Keys.ElementAt(r.Next(graph.Count));
            var nodeV = graph[nodeU][r.Next(graph[nodeU].Count)];

            var merged = "merge-" + id;
            graph[merged] =
            [
                ..graph[nodeU].Where(n => n != nodeV),
                ..graph[nodeV].Where(n => n != nodeU)
            ];
            Rebind(nodeU, merged, graph);
            Rebind(nodeV, merged, graph);

            componentSize[merged] = componentSize[nodeU] + componentSize[nodeV];

            graph.Remove(nodeU);
            graph.Remove(nodeV);
        }

        var nodeA = graph.Keys.First();
        var nodeB = graph.Keys.Last();

        return (graph[nodeA].Count, componentSize[nodeA], componentSize[nodeB]);
    }

    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>Dictionary<string, List<string>></c>.</returns>
    private static Dictionary<string, List<string>> Parse(string input)
    {
        input = input.Replace("\r\n", "\n").TrimEnd();

        var graph = new Dictionary<string, List<string>>();

        foreach (var line in input.Split('\n'))
        {
            var parts = line.Split(": ");
            var sourceNode = parts[0];
            var nodes = parts[1].Split(' ');
            foreach (var adjacentNode in nodes)
            {
                RegisterEdge(sourceNode, adjacentNode, graph);
                RegisterEdge(adjacentNode, sourceNode, graph);
            }
        }

        return graph;
    }

    /// <summary>
    /// Registers edge.
    /// </summary>
    /// <param name="sourceNode">The sourceNode parameter.</param>
    /// <param name="adjacentNode">The adjacentNode parameter.</param>
    /// <param name="string">The string parameter.</param>
    /// <param name="graph">The graph parameter.</param>
    private static void RegisterEdge(string sourceNode, string adjacentNode, Dictionary<string, List<string>>? graph)
    {
        if (!graph.ContainsKey(sourceNode))
        {
            graph[sourceNode] = [];
        }

        graph[sourceNode].Add(adjacentNode);
    }

    /// <summary>
    /// Rebinds this helper operation.
    /// </summary>
    /// <param name="oldNode">The oldNode parameter.</param>
    /// <param name="newNode">The newNode parameter.</param>
    /// <param name="string">The string parameter.</param>
    /// <param name="graph">The graph parameter.</param>
    private static void Rebind(string oldNode, string newNode, Dictionary<string, List<string>>? graph)
    {
        foreach (var adjacentNode in graph[oldNode])
        {
            while (graph[adjacentNode].Remove(oldNode))
            {
                graph[adjacentNode].Add(newNode);
            }
        }
    }
}




