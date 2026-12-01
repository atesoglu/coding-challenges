using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2018.Challenges;

/// <summary>
/// Day 8 scenario: Memory Maneuver.
/// This class implements Advent of Code 2018 Day 8 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 8: Memory Maneuver")]
public class Day08MemoryManeuver
{
    private static int PartOneExpectedResult => 40848;
    private static int PartTwoExpectedResult => 34466;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2018", "Inputs", "Day08MemoryManeuver-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Parse(Input).Fold(0, (cur, node) => cur + node.Metadata.Sum());
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Parse(Input).Value();
        return output;
    }

    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>Node</c>.</returns>
    private static Node Parse(string input)
    {
        var nums = input.Split(" ").Select(int.Parse).GetEnumerator();
        var next = () =>
        {
            nums.MoveNext();
            return nums.Current;
        };

        Func<Node> read = null;
        read = () =>
        {
            var node = new Node()
            {
                Children = new Node[next()],
                Metadata = new int[next()]
            };
            for (var i = 0; i < node.Children.Length; i++)
            {
                node.Children[i] = read();
            }

            for (var i = 0; i < node.Metadata.Length; i++)
            {
                node.Metadata[i] = next();
            }

            return node;
        };
        return read();
    }
}

internal class Node
{
    public Node[] Children;
    public int[] Metadata;

    public T Fold<T>(T seed, Func<T, Node, T> aggregate)
    {
        return Children.Aggregate(aggregate(seed, this), (cur, child) => child.Fold(cur, aggregate));
    }

    public int Value()
    {
        if (Children.Length == 0)
        {
            return Metadata.Sum();
        }

        var res = 0;
        foreach (var i in Metadata)
        {
            if (i >= 1 && i <= Children.Length)
            {
                res += Children[i - 1].Value();
            }
        }

        return res;
    }
}




