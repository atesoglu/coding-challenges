using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2022.Challenges;

/// <summary>
/// Day 17 scenario: Pyroclastic Flow.
/// This class implements Advent of Code 2022 Day 17 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 17: Pyroclastic Flow")]
public class Day17PyroclasticFlow
{
    private static int PartOneExpectedResult => 3069;
    private static long PartTwoExpectedResult => 1523167155404;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2022", "Inputs", "Day17PyroclasticFlow-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var output = new Tunnel(Input, 100).AddRocks(2022).Height;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var output = new Tunnel(Input, 100).AddRocks(1000000000000).Height;
        return output;
    }

    private class Tunnel
    {
        private int _linesToStore;

        private List<char[]> _lines = new List<char[]>();
        private long _linesNotStored;

        public long Height => _lines.Count + _linesNotStored;

        private string[][] _rocks;
        private string _jets;
        private ModCounter _irock;
        private ModCounter _ijet;

        // Simulation runs so that only the top N lines are kept in the tunnel.
        // This is a practical constant, there is NO THEORY BEHIND it.
        public Tunnel(string jets, int linesToStore)
        {
            this._linesToStore = linesToStore;
            _rocks = new string[][]
            {
                new[] { "####" },
                new[] { " # ", "###", " # " },
                new[] { "  #", "  #", "###" },
                new[] { "#", "#", "#", "#" },
                new[] { "##", "##" }
            };
            _irock = new ModCounter(0, _rocks.Length);

            this._jets = jets;
            _ijet = new ModCounter(0, jets.Length);
        }

        public Tunnel AddRocks(long rocksToAdd)
        {
            // We are adding rocks one by one until we find a recurring pattern.

            // Then we can jump forward full periods with just increasing the height
            // of the cave: the top of the cave should look the same after a full period
            // so no need to simulate he rocks anymore.

            // Then we just add the remaining rocks.

            var seen = new Dictionary<string, (long rocksToAdd, long height)>();
            while (rocksToAdd > 0)
            {
                var hash = string.Join("", _lines.SelectMany(line => line));
                if (seen.TryGetValue(hash, out var cache))
                {
                    // we have seen this pattern, advance forwad as much as possible
                    var heightOfPeriod = Height - cache.height;
                    var periodLength = cache.rocksToAdd - rocksToAdd;
                    _linesNotStored += rocksToAdd / periodLength * heightOfPeriod;
                    rocksToAdd = rocksToAdd % periodLength;
                    break;
                }
                else
                {
                    seen[hash] = (rocksToAdd, Height);
                    AddRock();
                    rocksToAdd--;
                }
            }

            while (rocksToAdd > 0)
            {
                AddRock();
                rocksToAdd--;
            }

            return this;
        }

        // Adds one rock to the cave
        public Tunnel AddRock()
        {
            var rock = _rocks[(int)_irock++];

            // make room of 3 lines + the height of the rock
            for (var i = 0; i < rock.Length + 3; i++)
            {
                _lines.Insert(0, "|       |".ToArray());
            }

            // simulate falling
            var pos = new Pos(0, 3);
            while (true)
            {
                var jet = _jets[(int)_ijet++];
                if (jet == '>' && !Hit(rock, pos.Right))
                {
                    pos = pos.Right;
                }
                else if (jet == '<' && !Hit(rock, pos.Left))
                {
                    pos = pos.Left;
                }

                if (Hit(rock, pos.Below))
                {
                    break;
                }

                pos = pos.Below;
            }

            Draw(rock, pos);
            return this;
        }

        // tells if a rock can be placed in the given location or hits something
        private bool Hit(string[] rock, Pos pos) =>
            Area(rock).Any(point =>
                Get(rock, point) == '#' &&
                Get(_lines, point + pos) != ' '
            );

        private void Draw(string[] rock, Pos pos)
        {
            // draws a rock pattern into the cave at the given x,y coordinates,
            foreach (var point in Area(rock))
            {
                if (Get(rock, point) == '#')
                {
                    Set(_lines, point + pos, '#');
                }
            }

            // remove empty lines from the top
            while (!_lines[0].Contains('#'))
            {
                _lines.RemoveAt(0);
            }

            // keep the tail
            while (_lines.Count > _linesToStore)
            {
                _lines.RemoveAt(_lines.Count - 1);
                _linesNotStored++;
            }
        }
    }

    /// <summary>
    /// Executes helper logic for Area.
    /// </summary>
    /// <param name="mat">The mat parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<Pos></c>.</returns>
    private static IEnumerable<Pos> Area(string[] mat) =>
        from irow in Enumerable.Range(0, mat.Length)
        from icol in Enumerable.Range(0, mat[0].Length)
        select new Pos(irow, icol);

    /// <summary>
    /// Gets this helper operation.
    /// </summary>
    /// <param name="mat">The mat parameter.</param>
    /// <param name="pos">The pos parameter.</param>
    /// <returns>Returns the computed value as <c>char</c>.</returns>
    private static char Get(IEnumerable<IEnumerable<char>> mat, Pos pos)
    {
        return (mat.ElementAtOrDefault(pos.Irow) ?? "#########").ElementAt(pos.Icol);
    }

    /// <summary>
    /// Executes helper logic for Set.
    /// </summary>
    /// <param name="mat">The mat parameter.</param>
    /// <param name="pos">The pos parameter.</param>
    /// <param name="value">The value parameter.</param>
    /// <returns>Returns the computed value as <c>char</c>.</returns>
    private static char Set(IList<char[]> mat, Pos pos, char value)
    {
        return mat[pos.Irow][pos.Icol] = value;
    }

    private record struct Pos(int Irow, int Icol)
    {
        public Pos Left => new Pos(Irow, Icol - 1);
        public Pos Right => new Pos(Irow, Icol + 1);
        public Pos Below => new Pos(Irow + 1, Icol);

        public static Pos operator +(Pos posA, Pos posB) =>
            new Pos(posA.Irow + posB.Irow, posA.Icol + posB.Icol);
    }

    private record struct ModCounter(int Index, int Mod)
    {
        public static explicit operator int(ModCounter c) => c.Index;

        public static ModCounter operator ++(ModCounter c) =>
            c with { Index = c.Index == c.Mod - 1 ? 0 : c.Index + 1 };
    }
}




