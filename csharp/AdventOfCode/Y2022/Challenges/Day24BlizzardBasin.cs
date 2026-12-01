using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2022.Challenges;

/// <summary>
/// Day 24 scenario: Blizzard Basin.
/// This class implements Advent of Code 2022 Day 24 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 24: Blizzard Basin")]
public class Day24BlizzardBasin
{
    private static int PartOneExpectedResult => 274;
    private static int PartTwoExpectedResult => 839;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2022", "Inputs", "Day24BlizzardBasin-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var (entry, exit, maps) = Parse(Input);
        var output = WalkTo(entry, exit, maps).Time;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var (entry, exit, maps) = Parse(Input);
        var pos = WalkTo(entry, exit, maps);
        pos = WalkTo(pos, entry, maps);
        pos = WalkTo(pos, exit, maps);

        var output = pos.Time;
        return output;
    }


    // We do a standard A* algorithm, the only trick is that
    // the 'map' always changes as blizzards move, so our position
    // is now a space time coordinate. 
    // I used an efficent Maps class that can be queried with these.

    private record Pos(int Time, int Irow, int Icol);

    // Standard A* algorithm
    /// <summary>
    /// Executes helper logic for Walk To.
    /// </summary>
    /// <param name="start">The start parameter.</param>
    /// <param name="goal">The goal parameter.</param>
    /// <param name="maps">The maps parameter.</param>
    /// <returns>Returns the computed value as <c>Pos</c>.</returns>
    private static Pos WalkTo(Pos start, Pos goal, Maps maps)
    {
        var queue = new PriorityQueue<Pos, int>();

        int F(Pos pos)
        {
            // estimate the remaining step count with Manhattan distance
            var dist =
                Math.Abs(goal.Irow - pos.Irow) +
                Math.Abs(goal.Icol - pos.Icol);
            return pos.Time + dist;
        }

        queue.Enqueue(start, F(start));
        var seen = new HashSet<Pos>();

        while (queue.Count > 0)
        {
            var pos = queue.Dequeue();
            if (pos.Irow == goal.Irow && pos.Icol == goal.Icol)
            {
                return pos;
            }

            foreach (var nextPos in NextPositions(pos, maps))
            {
                if (!seen.Contains(nextPos))
                {
                    seen.Add(nextPos);
                    queue.Enqueue(nextPos, F(nextPos));
                }
            }
        }

        throw new Exception();
    }

    // Increase time, look for free neighbours
    /// <summary>
    /// Executes helper logic for Next Positions.
    /// </summary>
    /// <param name="pos">The pos parameter.</param>
    /// <param name="maps">The maps parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<Pos></c>.</returns>
    private static IEnumerable<Pos> NextPositions(Pos pos, Maps maps)
    {
        pos = pos with { Time = pos.Time + 1 };
        foreach (var nextPos in new Pos[]
                 {
                     pos,
                     pos with { Irow = pos.Irow - 1 },
                     pos with { Irow = pos.Irow + 1 },
                     pos with { Icol = pos.Icol - 1 },
                     pos with { Icol = pos.Icol + 1 },
                 })
        {
            if (maps.Get(nextPos) == '.')
            {
                yield return nextPos;
            }
        }
    }

    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>(Pos entry, Pos exit, Maps maps)</c>.</returns>
    private static (Pos entry, Pos exit, Maps maps) Parse(string input)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        var maps = new Maps(input);
        var entry = new Pos(0, 0, 1);
        var exit = new Pos(int.MaxValue, maps.Crow - 1, maps.Ccol - 2);
        return (entry, exit, maps);
    }

    // Space-time indexable map
    private class Maps
    {
        private string[] _map;
        public readonly int Crow;
        public readonly int Ccol;

        public Maps(string input)
        {
            _map = input.Split("\n");
            Crow = _map.Length;
            Ccol = _map[0].Length;
        }

        public char Get(Pos pos)
        {
            if (pos.Irow == 0 && pos.Icol == 1)
            {
                return '.';
            }

            if (pos.Irow == Crow - 1 && pos.Icol == Ccol - 2)
            {
                return '.';
            }

            if (pos.Irow <= 0 || pos.Irow >= Crow - 1 ||
                pos.Icol <= 0 || pos.Icol >= Ccol - 1
               )
            {
                return '#';
            }

            // blizzards have a horizontal and a vertical loop
            // it's easy to check the original postions with going back in time
            // using modular arithmetic
            var hmod = Ccol - 2;
            var vmod = Crow - 2;

            var icolW = (pos.Icol - 1 + hmod - pos.Time % hmod) % hmod + 1;
            var icolE = (pos.Icol - 1 + hmod + pos.Time % hmod) % hmod + 1;
            var icolN = (pos.Irow - 1 + vmod - pos.Time % vmod) % vmod + 1;
            var icolS = (pos.Irow - 1 + vmod + pos.Time % vmod) % vmod + 1;

            return
                _map[pos.Irow][icolW] == '>' ? '>' :
                _map[pos.Irow][icolE] == '<' ? '<' :
                _map[icolN][pos.Icol] == 'v' ? 'v' :
                _map[icolS][pos.Icol] == '^' ? '^' :
                '.';
        }
    }
}




