using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2018.Challenges;

/// <summary>
/// Day 25 scenario: Four Dimensional Adventure.
/// This class implements Advent of Code 2018 Day 25 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 25: Four Dimensional Adventure")]
public class Day25FourDimensionalAdventure
{
    private static int PartOneExpectedResult => 352;


    [Fact]
    public void VerifyPartOneResult()
    {
        var actual = ExecutePartOne();
        Assert.Equal(PartOneExpectedResult, actual);
    }

    //------------------------------------- Solution -------------------------------------//

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2018", "Inputs", "Day25FourDimensionalAdventure-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var sets = new List<HashSet<int[]>>();

        foreach (var line in Input.Split("\n"))
        {
            var set = new HashSet<int[]> { line.Split(",").Select(int.Parse).ToArray() };
            sets.Add(set);
        }

        foreach (var set in sets.ToList())
        {
            var point = set.Single();
            var closeSets = new List<HashSet<int[]>>();
            foreach (var setB in sets)
            {
                foreach (var pointB in setB)
                {
                    if (Dist(point, pointB) <= 3)
                    {
                        closeSets.Add(setB);
                    }
                }
            }

            var mergedSet = new HashSet<int[]>();
            foreach (var setB in closeSets)
            {
                foreach (var pointB in setB)
                {
                    mergedSet.Add(pointB);
                }

                sets.Remove(setB);
            }

            sets.Add(mergedSet);
        }

        var output = sets.Count;
        return output;
    }

    private static int Dist(int[] a, int[] b) => Enumerable.Range(0, a.Length).Select(i => Math.Abs(a[i] - b[i])).Sum();
}


