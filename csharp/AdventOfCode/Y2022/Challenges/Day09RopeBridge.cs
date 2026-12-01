using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2022.Challenges;

/// <summary>
/// Day 9 scenario: Rope Bridge.
/// This class implements Advent of Code 2022 Day 9 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 9: Rope Bridge")]
public class Day09RopeBridge
{
    private static int PartOneExpectedResult => 6243;
    private static int PartTwoExpectedResult => 2630;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2022", "Inputs", "Day09RopeBridge-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Tails(Input, 2).ToHashSet().Count;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Tails(Input, 10).ToHashSet().Count;
        return output;
    }


    // simulates a rope with the given length as its head moves
    // according to the input and returns the position of its 
    // tail knot in each step.
    /// <summary>
    /// Executes helper logic for Tails.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="ropeLength">The ropeLength parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<Knot></c>.</returns>
    private static IEnumerable<Knot> Tails(string input, int ropeLength)
    {
        var rope = Enumerable.Repeat(new Knot(0, 0), ropeLength).ToArray();
        yield return rope.Last();

        foreach (var line in input.Split("\n"))
        {
            var parts = line.Split(' ');
            var dir = parts[0];
            var dist = int.Parse(parts[1]);

            for (var i = 0; i < dist; i++)
            {
                MoveHead(rope, dir);
                yield return rope.Last();
            }
        }
    }

    private record struct Knot(int Irow, int Icol);

    // moves the head in the given direction, inplace update 
    // of the rope
    /// <summary>
    /// Moves head.
    /// </summary>
    /// <param name="rope">The rope parameter.</param>
    /// <param name="dir">The dir parameter.</param>
    private static void MoveHead(Knot[] rope, string dir)
    {
        rope[0] = dir switch
        {
            "U" => rope[0] with { Irow = rope[0].Irow - 1 },
            "D" => rope[0] with { Irow = rope[0].Irow + 1 },
            "L" => rope[0] with { Icol = rope[0].Icol - 1 },
            "R" => rope[0] with { Icol = rope[0].Icol + 1 },
            _ => throw new ArgumentException(dir)
        };

        // knots move when become disconnected from the previous 
        // sibling in the rope:
        for (var i = 1; i < rope.Length; i++)
        {
            var drow = rope[i - 1].Irow - rope[i].Irow;
            var dcol = rope[i - 1].Icol - rope[i].Icol;

            if (Math.Abs(drow) > 1 || Math.Abs(dcol) > 1)
            {
                rope[i] = new Knot(
                    rope[i].Irow + Math.Sign(drow),
                    rope[i].Icol + Math.Sign(dcol)
                );
            }
        }
    }
}




