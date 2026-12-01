using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2017.Challenges;

/// <summary>
/// Day 7 scenario: Recursive Circus.
/// This class implements Advent of Code 2017 Day 7 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 7: Recursive Circus")]
public partial class Day07RecursiveCircus
{
    private static string PartOneExpectedResult => "cyrupz";
    private static int PartTwoExpectedResult => 193;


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

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2017", "Inputs", "Day07RecursiveCircus-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>string</c>.</returns>
    private static string ExecutePartOne()
    {
        var output = Root(Parse()).Id;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var tree = Parse();
        var root = Root(tree);
        ComputeTreeWeights(root, tree);
        var bogusChild = BogusChild(root, tree);
        var desiredWeight = tree[root.Children.First(childId => childId != bogusChild.Id)].TreeWeight;

        var output = Fix(bogusChild, desiredWeight, tree);
        return output;
    }

    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <returns>Returns the computed value as <c>Tree</c>.</returns>
    private static Tree Parse()
    {
        var tree = new Tree();
        foreach (var line in Lines)
        {
            var parts = NodeParserRegex().Match(line);

            tree.Add(parts.Groups["id"].Value, new Node
            {
                Id = parts.Groups["id"].Value,
                Weight = int.Parse(parts.Groups["weight"].Value),
                Children = string.IsNullOrEmpty(parts.Groups["children"].Value) ? [] : NodeSplitterRegex().Split(parts.Groups["children"].Value),
            });
        }

        return tree;
    }

    private static Node Root(Tree tree) => tree.Values.First(node => !tree.Values.Any(nodeParent => nodeParent.Children.Contains(node.Id)));

    /// <summary>
    /// Computes tree Weights.
    /// </summary>
    /// <param name="node">The node parameter.</param>
    /// <param name="tree">The tree parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int ComputeTreeWeights(Node node, Tree tree)
    {
        node.TreeWeight = node.Weight + node.Children.Select(childId => ComputeTreeWeights(tree[childId], tree)).Sum();
        return node.TreeWeight;
    }

    /// <summary>
    /// Executes helper logic for Bogus Child.
    /// </summary>
    /// <param name="node">The node parameter.</param>
    /// <param name="tree">The tree parameter.</param>
    /// <returns>Returns the computed value as <c>Node</c>.</returns>
    private static Node BogusChild(Node node, Tree tree)
    {
        var groupsByTreeWeight = (from childId in node.Children
            let child = tree[childId]
            group child by child.TreeWeight
            into childrenByTreeWeight
            orderby childrenByTreeWeight.Count()
            select childrenByTreeWeight).ToArray();

        return groupsByTreeWeight.Length == 1 ? null : groupsByTreeWeight[0].Single();
    }

    /// <summary>
    /// Executes helper logic for Fix.
    /// </summary>
    /// <param name="node">The node parameter.</param>
    /// <param name="desiredWeight">The desiredWeight parameter.</param>
    /// <param name="tree">The tree parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int Fix(Node node, int desiredWeight, Tree tree)
    {
        while (true)
        {
            if (node.Children.Length < 2)
            {
                throw new NotImplementedException();
            }

            var bogusChild = BogusChild(node, tree);

            if (bogusChild == null)
            {
                return desiredWeight - node.TreeWeight + node.Weight;
            }
            else
            {
                desiredWeight = desiredWeight - node.TreeWeight + bogusChild.TreeWeight;
                node = bogusChild;
            }
        }
    }

    private class Node
    {
        public string Id;
        public string[] Children;
        public int Weight;
        public int TreeWeight = -1;
    }

    private class Tree : Dictionary<string, Node>
    {
    }

    [GeneratedRegex(@"(?<id>[a-z]+) \((?<weight>[0-9]+)\)( -> (?<children>.*))?")]
    private static partial Regex NodeParserRegex();

    [GeneratedRegex(", ")]
    private static partial Regex NodeSplitterRegex();
}




