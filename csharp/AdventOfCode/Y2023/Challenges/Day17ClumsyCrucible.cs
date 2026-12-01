using System.ComponentModel;
using System.Numerics;
using System.Text;
using Map = System.Collections.Generic.Dictionary<System.Numerics.Complex, int>;

namespace AdventOfCode.Y2023.Challenges;

/// <summary>
/// Day 17 scenario: Clumsy Crucible.
/// This class implements Advent of Code 2023 Day 17 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 17: Clumsy Crucible")]
public class Day17ClumsyCrucible
{
    private static int PartOneExpectedResult => 859;
    private static int PartTwoExpectedResult => 1027;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2023", "Inputs", "Day17ClumsyCrucible-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Heatloss(Input, 0, 3);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Heatloss(Input, 4, 10);
        return output;
    }


    // Graph search using a priority queue. We can simply store the heatloss in
    // the priority.
    /// <summary>
    /// Executes helper logic for Heatloss.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="minStraight">The minStraight parameter.</param>
    /// <param name="maxStraight">The maxStraight parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int Heatloss(string input, int minStraight, int maxStraight)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        var map = ParseMap(input);
        var goal = map.Keys.MaxBy(pos => pos.Imaginary + pos.Real);
        var queue = new PriorityQueue<Crucible, int>();

        // initial direction: right or down
        queue.Enqueue(new Crucible(Pos: 0, Dir: 1, Straight: 0), 0);
        queue.Enqueue(new Crucible(Pos: 0, Dir: Complex.ImaginaryOne, Straight: 0), 0);

        var seen = new HashSet<Crucible>();
        while (queue.TryDequeue(out var crucible, out var heatloss))
        {
            if (crucible.Pos == goal && crucible.Straight >= minStraight)
            {
                return heatloss;
            }

            foreach (var next in Moves(crucible, minStraight, maxStraight))
            {
                if (map.ContainsKey(next.Pos) && !seen.Contains(next))
                {
                    seen.Add(next);
                    queue.Enqueue(next, heatloss + map[next.Pos]);
                }
            }
        }

        throw new Exception();
    }

    // returns possible next states based on the rules
    /// <summary>
    /// Moves s.
    /// </summary>
    /// <param name="c">The c parameter.</param>
    /// <param name="minStraight">The minStraight parameter.</param>
    /// <param name="maxStraight">The maxStraight parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<Crucible></c>.</returns>
    private static IEnumerable<Crucible> Moves(Crucible c, int minStraight, int maxStraight)
    {
        if (c.Straight < maxStraight)
        {
            yield return c with
            {
                Pos = c.Pos + c.Dir,
                Straight = c.Straight + 1
            };
        }

        if (c.Straight >= minStraight)
        {
            var dir = c.Dir * Complex.ImaginaryOne;
            yield return new Crucible(c.Pos + dir, dir, 1);
            yield return new Crucible(c.Pos - dir, -dir, 1);
        }
    }

    // using a dictionary helps with bounds check (simply containskey):
    /// <summary>
    /// Parses map.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>Map</c>.</returns>
    private static Map ParseMap(string input)
    {
        var lines = input.Split('\n');
        return (
            from irow in Enumerable.Range(0, lines.Length)
            from icol in Enumerable.Range(0, lines[0].Length)
            let cell = int.Parse(lines[irow].Substring(icol, 1))
            let pos = new Complex(icol, irow)
            select new KeyValuePair<Complex, int>(pos, cell)
        ).ToDictionary();
    }
}

internal record Crucible(Complex Pos, Complex Dir, int Straight);




