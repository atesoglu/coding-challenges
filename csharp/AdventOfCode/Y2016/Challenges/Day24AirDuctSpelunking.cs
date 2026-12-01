using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2016.Challenges;

/// <summary>
/// Day 24 scenario: Air Duct Spelunking.
/// This class implements Advent of Code 2016 Day 24 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 24: Air Duct Spelunking")]
public class Day24AirDuctSpelunking
{
    private static int PartOneExpectedResult => 430;
    private static int PartTwoExpectedResult => 700;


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

    private static readonly IEnumerable<string> Lines = File.ReadAllLines(Path.Combine("Y2016", "Inputs", "Day24AirDuctSpelunking-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Routes(false).Min();
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Routes(true).Min();
        return output;
    }


    /// <summary>
    /// Executes helper logic for Routes.
    /// </summary>
    /// <param name="loop">The loop parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<int></c>.</returns>
    private static IEnumerable<int> Routes(bool loop)
    {
        var map = new Map(Lines.ToArray());

        foreach (var perm in Permutations(Enumerable.Range(1, map.Poi.Length - 1).ToArray()))
        {
            perm.Insert(0, 0);
            if (loop)
            {
                perm.Add(0);
            }

            var routeLength = 0;
            for (var i = 0; i < perm.Count - 1; i++)
            {
                routeLength += map.ShortestPathLength(map.Poi[perm[i]], map.Poi[perm[i + 1]]);
            }

            yield return routeLength;
        }
    }

    private static IEnumerable<List<T>> Permutations<T>(T[] items)
    {
        IEnumerable<List<T>> PermutationsRec(int index)
        {
            if (index == items.Length)
            {
                yield return items.ToList();
            }

            for (var swapIndex = index; swapIndex < items.Length; swapIndex++)
            {
                (items[index], items[swapIndex]) = (items[swapIndex], items[index]);
                foreach (var perm in PermutationsRec(index + 1))
                {
                    yield return perm;
                }

                (items[index], items[swapIndex]) = (items[swapIndex], items[index]);
            }
        }

        return PermutationsRec(0);
    }

    private class Map
    {
        private readonly string[] _map;
        private readonly int _crow;
        private readonly int _ccol;
        public (int irow, int icol)[] Poi;
        private Dictionary<(int, int, int, int), int> _cache = new Dictionary<(int, int, int, int), int>();

        public Map(string[] lines)
        {
            _map = lines;
            _crow = _map.Length;
            _ccol = _map[0].Length;

            Poi = new (int irow, int icol)[10];
            var poiCount = 0;
            for (var irow = 0; irow < _crow; irow++)
            {
                for (var icol = 0; icol < _ccol; icol++)
                {
                    if (int.TryParse($"{_map[irow][icol]}", out var i))
                    {
                        Poi[i] = (irow, icol);
                        poiCount++;
                    }
                }
            }

            Poi = Poi.Take(poiCount).ToArray();
        }

        public int ShortestPathLength((int irow, int icol) from, (int irow, int icol) to)
        {
            var key = (from.irow, from.icol, to.irow, to.icol);
            if (!_cache.ContainsKey(key))
            {
                var queue = new Queue<(int steps, int irow, int icol)>();
                queue.Enqueue((0, from.irow, from.icol));
                var seen = new HashSet<(int, int)> { from };
                while (queue.Any())
                {
                    var current = queue.Dequeue();
                    if (current.irow == to.irow && current.icol == to.icol)
                    {
                        _cache[key] = current.steps;
                        break;
                    }

                    foreach (var (drow, dcol) in new[] { (-1, 0), (1, 0), (0, 1), (0, -1) })
                    {
                        var (nextRow, nextCol) = (current.irow + drow, current.icol + dcol);
                        if (nextRow >= 0 && nextRow < _crow &&
                            nextCol >= 0 && nextCol < _ccol &&
                            _map[nextRow][nextCol] != '#' &&
                            !seen.Contains((nextRow, nextCol))
                           )
                        {
                            queue.Enqueue((current.steps + 1, nextRow, nextCol));
                            seen.Add((nextRow, nextCol));
                        }
                    }
                }
            }

            return _cache[key];
        }
    }
}




