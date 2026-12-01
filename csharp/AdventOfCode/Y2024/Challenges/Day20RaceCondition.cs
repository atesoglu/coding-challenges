using System.ComponentModel;
using System.Numerics;
using System.Text;

namespace AdventOfCode.Y2024.Challenges;

/// <summary>
/// Day 20 scenario: Race Condition.
/// This class implements Advent of Code 2024 Day 20 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 20: Race Condition")]
public class Day20RaceCondition
{
    private static int PartOneExpectedResult => 1293;
    private static int PartTwoExpectedResult => 977747;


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

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2024", "Inputs", "Day20RaceCondition-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = CalculateCheatScore(Lines, 2);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = CalculateCheatScore(Lines, 20);
        return output;
    }

    /// <summary>
    /// Calculates cheat Score.
    /// </summary>
    /// <param name="lines">The lines parameter.</param>
    /// <param name="maxDistance">The maxDistance parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int CalculateCheatScore(IEnumerable<string> lines, int maxDistance)
    {
        var path = BuildPathFromGoalToStart(lines);
        var indices = Enumerable.Range(0, path.Length).ToArray();

        var calculateCheatsFromIndex = (int index) => (
            from previousIndex in indices[0..index]
            let distance = CalculateManhattanDistance(path[index], path[previousIndex])
            let timeSaving = index - (previousIndex + distance)
            where distance <= maxDistance && timeSaving >= 100
            select 1
        ).Sum();

        return indices.AsParallel().Select(calculateCheatsFromIndex).Sum();
    }

    /// <summary>
    /// Calculates manhattan Distance.
    /// </summary>
    /// <param name="positionA">The positionA parameter.</param>
    /// <param name="positionB">The positionB parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int CalculateManhattanDistance(Complex positionA, Complex positionB) =>
        (int)(Math.Abs(positionA.Imaginary - positionB.Imaginary) + Math.Abs(positionA.Real - positionB.Real));

    /// <summary>
    /// Builds path From Goal To Start.
    /// </summary>
    /// <param name="lines">The lines parameter.</param>
    /// <returns>Returns the computed value as <c>Complex[]</c>.</returns>
    private static Complex[] BuildPathFromGoalToStart(IEnumerable<string> lines)
    {
        var rowArray = lines.ToArray();
        var map = (
            from y in Enumerable.Range(0, rowArray.Length)
            from x in Enumerable.Range(0, rowArray[0].Length)
            select new KeyValuePair<Complex, char>(x + y * Complex.ImaginaryOne, rowArray[y][x])
        ).ToDictionary();

        Complex[] directions = [-1, 1, Complex.ImaginaryOne, -Complex.ImaginaryOne];

        var startPosition = map.Keys.Single(key => map[key] == 'S');
        var goalPosition = map.Keys.Single(key => map[key] == 'E');

        var (previousPosition, currentPosition) = ((Complex?)null, goalPosition);
        var path = new List<Complex> { currentPosition };

        while (currentPosition != startPosition)
        {
            var direction = directions.Single(dir => map[currentPosition + dir] != '#' && currentPosition + dir != previousPosition);
            (previousPosition, currentPosition) = (currentPosition, currentPosition + direction);
            path.Add(currentPosition);
        }

        return path.ToArray();
    }
}



