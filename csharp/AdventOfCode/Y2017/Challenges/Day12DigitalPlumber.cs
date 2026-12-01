using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2017.Challenges;

/// <summary>
/// Day 12 scenario: Digital Plumber.
/// This class implements Advent of Code 2017 Day 12 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 12: Digital Plumber")]
public partial class Day12DigitalPlumber
{
    private static int PartOneExpectedResult => 239;
    private static int PartTwoExpectedResult => 215;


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

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2017", "Inputs", "Day12DigitalPlumber-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = GetPartitions().Single(x => x.Contains("0")).Count;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = GetPartitions().Count();
        return output;
    }


    /// <summary>
    /// Gets partitions.
    /// </summary>
    /// <returns>Returns the computed value as <c>IEnumerable<HashSet<string>></c>.</returns>
    private static IEnumerable<HashSet<string>> GetPartitions()
    {
        var nodes = Parse();
        var parent = new Dictionary<string, string>();

        string GetRoot(string id)
        {
            var root = id;
            while (parent.ContainsKey(root))
            {
                root = parent[root];
            }

            return root;
        }

        foreach (var nodeA in nodes)
        {
            var rootA = GetRoot(nodeA.Id);
            foreach (var nodeB in nodeA.Neighbours)
            {
                var rootB = GetRoot(nodeB);
                if (rootB != rootA)
                {
                    parent[rootB] = rootA;
                }
            }
        }

        return
            from node in nodes
            let root = GetRoot(node.Id)
            group node.Id by root
            into partitions
            select new HashSet<string>(partitions.ToArray());
    }

    private static List<Node> Parse() => (from line in Lines let parts = NodeRegex().Split(line) select new Node(parts[0], new List<string>(NeighboursSplitterRegex().Split(parts[1])))).ToList();

    private record Node(string Id, List<string> Neighbours);

    [GeneratedRegex(", ")]
    private static partial Regex NeighboursSplitterRegex();

    [GeneratedRegex(" <-> ")]
    private static partial Regex NodeRegex();
}



