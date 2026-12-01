using System.Collections.Immutable;
using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2019.Challenges;

/// <summary>
/// Day 15 scenario: Oxygen System.
/// This class implements Advent of Code 2019 Day 15 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 15: Oxygen System")]
public class Day15OxygenSystem
{
    private static int PartOneExpectedResult => 246;
    private static int PartTwoExpectedResult => 376;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2019", "Inputs", "Day15OxygenSystem-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var machine = new ImmutableIntCodeMachine(Input);
        var output = Bfs(machine).First(state => state.tile == Tile.O2).path.Count;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var oxygenMachine = Bfs(new ImmutableIntCodeMachine(Input)).First(state => state.tile == Tile.O2).machine;
        var output = Bfs(oxygenMachine).Last().path.Count;
        return output;
    }


    private enum Tile
    {
        Wall = 0,
        Empty = 1,
        O2 = 2,
    }

    /// <summary>
    /// Executes helper logic for Bfs.
    /// </summary>
    /// <param name="startMachine">The startMachine parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<(ImmutableIntCodeMachine machine, ImmutableList<int> path, Tile tile)></c>.</returns>
    private static IEnumerable<(ImmutableIntCodeMachine machine, ImmutableList<int> path, Tile tile)> Bfs(ImmutableIntCodeMachine startMachine)
    {
        (int deltaX, int deltaY)[] directions = new[] { (0, -1), (0, 1), (-1, 0), (1, 0) };

        var seen = new HashSet<(int x, int y)> { (0, 0) };
        var queue = new Queue<(ImmutableIntCodeMachine machine, ImmutableList<int> path, int x, int y)>();
        queue.Enqueue((startMachine, ImmutableList<int>.Empty, 0, 0));
        while (queue.Any())
        {
            var current = queue.Dequeue();

            for (var directionIndex = 0; directionIndex < directions.Length; directionIndex++)
            {
                var (nextX, nextY) = (current.x + directions[directionIndex].deltaX, current.y + directions[directionIndex].deltaY);

                if (!seen.Contains((nextX, nextY)))
                {
                    seen.Add((nextX, nextY));
                    var nextPath = current.path.Add(directionIndex + 1);
                    var (nextMachine, output) = current.machine.Run(directionIndex + 1);

                    var tile = (Tile)output.Single();
                    if (tile != Tile.Wall)
                    {
                        yield return (nextMachine, nextPath, tile);
                        queue.Enqueue((nextMachine, nextPath, nextX, nextY));
                    }
                }
            }
        }
    }
}




