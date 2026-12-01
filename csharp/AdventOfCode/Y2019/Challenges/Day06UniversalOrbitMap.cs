using System.ComponentModel;
using System.Text;
using ChildToParent = System.Collections.Generic.Dictionary<string, string>;

namespace AdventOfCode.Y2019.Challenges;

/// <summary>
/// Day 6 scenario: Universal Orbit Map.
/// This class implements Advent of Code 2019 Day 6 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 6: Universal Orbit Map")]
public class Day06UniversalOrbitMap
{
    private static int PartOneExpectedResult => 117672;
    private static int PartTwoExpectedResult => 277;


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

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2019", "Inputs", "Day06UniversalOrbitMap-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var childToParent = ParseTree();
        var output = (
            from node in childToParent.Keys
            select GetAncestors(childToParent, node).Count()
        ).Sum();
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var childToParent = ParseTree();
        var ancestors1 = new Stack<string>(GetAncestors(childToParent, "YOU"));
        var ancestors2 = new Stack<string>(GetAncestors(childToParent, "SAN"));
        while (ancestors1.Peek() == ancestors2.Peek())
        {
            ancestors1.Pop();
            ancestors2.Pop();
        }

        var output = ancestors1.Count + ancestors2.Count;
        return output;
    }

    private static ChildToParent ParseTree() => Lines
        .Select(line => line.Split(")"))
        .ToDictionary(
            parentChild => parentChild[1],
            parentChild => parentChild[0]
        );

    /// <summary>
    /// Gets ancestors.
    /// </summary>
    /// <param name="childToParent">The childToParent parameter.</param>
    /// <param name="node">The node parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<string></c>.</returns>
    private static IEnumerable<string> GetAncestors(ChildToParent childToParent, string node)
    {
        for (
            var parent = childToParent[node];
            parent != null;
            parent = childToParent.GetValueOrDefault(parent, null)
        )
        {
            yield return parent;
        }
    }
}



