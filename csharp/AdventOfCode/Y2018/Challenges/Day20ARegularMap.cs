using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2018.Challenges;

/// <summary>
/// Day 20 scenario: A Regular Map.
/// This class implements Advent of Code 2018 Day 20 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 20: A Regular Map")]
public class Day20ARegularMap
{
    private static int PartOneExpectedResult => 3568;
    private static int PartTwoExpectedResult => 8475;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2018", "Inputs", "Day20ARegularMap-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Solver(Input).maxDistance;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Solver(Input).distantRooms;
        return output;
    }


    /// <summary>
    /// Executes helper logic for Solver.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>(int maxDistance, int distantRooms)</c>.</returns>
    private static (int maxDistance, int distantRooms) Solver(string input)
    {
        var grid = Doors(input)
            .ToList()
            .GroupBy(door => door.posFrom)
            .ToDictionary(group => group.Key, group => group.Select(door => door.posTo).ToList());

        var queue = new Queue<((int x, int y) pos, int distance)>();
        queue.Enqueue(((0, 0), 0));

        var seen = new HashSet<(int x, int y)>();
        var (maxDistance, distantRooms) = (int.MinValue, 0);

        while (queue.Any())
        {
            var (pos, distance) = queue.Dequeue();
            if (seen.Contains(pos))
            {
                continue;
            }

            maxDistance = Math.Max(maxDistance, distance);
            if (distance >= 1000)
            {
                distantRooms++;
            }

            seen.Add(pos);
            foreach (var nextPos in grid[pos])
            {
                queue.Enqueue((nextPos, distance + 1));
            }
        }

        return (maxDistance, distantRooms);
    }

    /// <summary>
    /// Executes helper logic for Doors.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<((int x, int y) posFrom, (int x, int y) posTo)></c>.</returns>
    private static IEnumerable<((int x, int y) posFrom, (int x, int y) posTo)> Doors(string input)
    {
        var branchStack = new Stack<(int x, int y)>();
        (int x, int y) pos = (0, 0);
        foreach (var ch in input)
        {
            var previousPos = pos;
            switch (ch)
            {
                case 'N': pos = (pos.x, pos.y - 1); break;
                case 'S': pos = (pos.x, pos.y + 1); break;
                case 'E': pos = (pos.x + 1, pos.y); break;
                case 'W': pos = (pos.x - 1, pos.y); break;
                case '(': branchStack.Push(pos); break;
                case '|': pos = branchStack.Peek(); break;
                case ')': pos = branchStack.Pop(); break;
            }

            if ("NSEW".IndexOf(ch) >= 0)
            {
                yield return (previousPos, pos);
                yield return (pos, previousPos);
            }
        }
    }
}




