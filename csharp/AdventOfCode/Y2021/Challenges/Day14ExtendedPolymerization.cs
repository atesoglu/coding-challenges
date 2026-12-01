using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2021.Challenges;

/// <summary>
/// Day 14 scenario: Extended Polymerization.
/// This class implements Advent of Code 2021 Day 14 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 14: Extended Polymerization")]
public class Day14ExtendedPolymerization
{
    private static int PartOneExpectedResult => 3697;
    private static long PartTwoExpectedResult => 4371307836157;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2021", "Inputs", "Day14ExtendedPolymerization-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var output = Solve(Input, 10);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var output = Solve(Input, 40);
        return output;
    }


    /// <summary>
    /// Executes helper logic for Solve.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="steps">The steps parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long Solve(string input, int steps)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        var blocks = input.Split("\n\n");

        // We will start with this polymer:
        var polymer = blocks[0];

        // These are the 'molecule -> new element' rules
        var generatedElement = (
            from line in blocks[1].Split("\n")
            let parts = line.Split(" -> ")
            select (molecule: parts[0], element: parts[1])
        ).ToDictionary(p => p.molecule, p => p.element);


        //                        H H H H H           H
        //                      H-C-C-C-C-C- ....... -C-H
        //                        H H H H H           H

        // It's enough to maintain the molecule counts, no need to deal with them individually.

        // Cut the polymer into molecules first:
        var moleculeCount = new Dictionary<string, long>();
        foreach (var i in Enumerable.Range(0, polymer.Length - 1))
        {
            var pair = polymer.Substring(i, 2);
            moleculeCount[pair] = moleculeCount.GetValueOrDefault(pair) + 1;
        }

        // Update the map in a loop:
        for (var i = 0; i < steps; i++)
        {
            var updated = new Dictionary<string, long>();
            foreach (var (molecule, count) in moleculeCount)
            {
                var (firstElement, insertedElement, secondElement) = (molecule[0], generatedElement[molecule], molecule[1]);
                updated[$"{firstElement}{insertedElement}"] = updated.GetValueOrDefault($"{firstElement}{insertedElement}") + count;
                updated[$"{insertedElement}{secondElement}"] = updated.GetValueOrDefault($"{insertedElement}{secondElement}") + count;
            }

            moleculeCount = updated;
        }

        //                        H H H H H           H
        //                      H-C-C-C-C-C- ....... -C-H
        //                        H H H H H           H

        // To count the elements consider just one end of each molecule:
        var elementCounts = new Dictionary<char, long>();
        foreach (var (molecule, count) in moleculeCount)
        {
            var firstElement = molecule[0];
            elementCounts[firstElement] = elementCounts.GetValueOrDefault(firstElement) + count;
        }

        // The # of the closing element is off by one:
        elementCounts[polymer.Last()]++;

        return elementCounts.Values.Max() - elementCounts.Values.Min();
    }
}




