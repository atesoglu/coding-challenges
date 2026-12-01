using System.ComponentModel;
using System.Numerics;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2024.Challenges;

/// <summary>
/// Day 18 scenario: RAM Run.
/// This class implements Advent of Code 2024 Day 18 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 18: RAM Run")]
public class Day18RamRun
{
    private static int PartOneExpectedResult => 438;

    private static string PartTwoExpectedResult => "26,22";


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

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2024", "Inputs", "Day18RamRun-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int?</c>.</returns>
    private static int? ExecutePartOne()
    {
        var output = CalculateShortestDistance(ParseBlockPositions(Lines).Take(1024));
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>string</c>.</returns>
    private static string ExecutePartTwo()
    {
        var blockPositions = ParseBlockPositions(Lines);
        var (lowIndex, highIndex) = (0, blockPositions.Length);
        while (highIndex - lowIndex > 1)
        {
            var middleIndex = (lowIndex + highIndex) / 2;
            if (CalculateShortestDistance(blockPositions.Take(middleIndex)) == null)
            {
                highIndex = middleIndex;
            }
            else
            {
                lowIndex = middleIndex;
            }
        }

        var output = $"{blockPositions[lowIndex].Real},{blockPositions[lowIndex].Imaginary}";
        return output;
    }

    /// <summary>
    /// Calculates shortest Distance.
    /// </summary>
    /// <param name="blocks">The blocks parameter.</param>
    /// <returns>Returns the computed value as <c>int?</c>.</returns>
    private static int? CalculateShortestDistance(IEnumerable<Complex> blocks)
    {
        var gridSize = 70;
        var startPosition = Complex.Zero;
        var goalPosition = gridSize + gridSize * Complex.ImaginaryOne;
        var blockedPositions = blocks.Concat([startPosition]).ToHashSet();

        var queue = new PriorityQueue<Complex, int>();
        queue.Enqueue(startPosition, 0);
        while (queue.TryDequeue(out var currentPosition, out var distance))
        {
            if (currentPosition == goalPosition)
            {
                return distance;
            }

            foreach (var direction in new[] { 1, -1, Complex.ImaginaryOne, -Complex.ImaginaryOne })
            {
                var nextPosition = currentPosition + direction;
                if (!blockedPositions.Contains(nextPosition) &&
                    0 <= nextPosition.Imaginary && nextPosition.Imaginary <= gridSize &&
                    0 <= nextPosition.Real && nextPosition.Real <= gridSize)
                {
                    queue.Enqueue(nextPosition, distance + 1);
                    blockedPositions.Add(nextPosition);
                }
            }
        }

        return null;
    }

    private static Complex[] ParseBlockPositions(IEnumerable<string> lines) => (
        from line in lines
        let numbers = Regex.Matches(line, @"\d+").Select(match => int.Parse(match.Value)).ToArray()
        select numbers[0] + numbers[1] * Complex.ImaginaryOne
    ).ToArray();
}



