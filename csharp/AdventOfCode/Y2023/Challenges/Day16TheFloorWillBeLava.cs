using System.ComponentModel;
using System.Numerics;
using System.Text;
using Map = System.Collections.Generic.Dictionary<System.Numerics.Complex, char>;
using Beam = (System.Numerics.Complex pos, System.Numerics.Complex dir);

namespace AdventOfCode.Y2023.Challenges;

/// <summary>
/// Day 16 scenario: The Floor Will Be Lava.
/// This class implements Advent of Code 2023 Day 16 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 16: The Floor Will Be Lava")]
public class Day16TheFloorWillBeLava
{
    private static int PartOneExpectedResult => 7927;
    private static int PartTwoExpectedResult => 8246;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2023", "Inputs", "Day16TheFloorWillBeLava-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = EnergizedCells(ParseMap(Input), (Complex.Zero, Right));
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var map = ParseMap(Input);
        var output = (from beam in StartBeams(map) select EnergizedCells(map, beam)).Max();
        return output;
    }


    private static readonly Complex Up = -Complex.ImaginaryOne;

    private static readonly Complex Down = Complex.ImaginaryOne;

    private static readonly Complex Left = -Complex.One;

    private static readonly Complex Right = Complex.One;

    // follow the beam in the map and return the energized cell count.
    /// <summary>
    /// Executes helper logic for Energized Cells.
    /// </summary>
    /// <param name="map">The map parameter.</param>
    /// <param name="beam">The beam parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int EnergizedCells(Map map, Beam beam)
    {
        // this is essentially just a flood fill algorithm.
        var queue = new Queue<Beam>([beam]);
        var seen = new HashSet<Beam>();

        while (queue.TryDequeue(out beam))
        {
            seen.Add(beam);
            foreach (var dir in Exits(map[beam.pos], beam.dir))
            {
                var pos = beam.pos + dir;
                if (map.ContainsKey(pos) && !seen.Contains((pos, dir)))
                {
                    queue.Enqueue((pos, dir));
                }
            }
        }

        return seen.Select(beam => beam.pos).Distinct().Count();
    }

    // go around the edges (top, right, bottom, left order) of the map
    // and return the inward pointing directions
    /// <summary>
    /// Executes helper logic for Start Beams.
    /// </summary>
    /// <param name="map">The map parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<Beam></c>.</returns>
    private static IEnumerable<Beam> StartBeams(Map map)
    {
        var maxX = map.Keys.Max(p => p.Real);
        var maxY = map.Keys.Max(p => p.Imaginary);

        return
        [
            ..from pos in map.Keys where pos.Real == 0 select (pos, Right),
            ..from pos in map.Keys where pos.Real == maxX select (pos, Left),
            ..from pos in map.Keys where pos.Imaginary == 0 select (pos, Down),
            ..from pos in map.Keys where pos.Imaginary == maxY select (pos, Up),
        ];
    }


    // using a dictionary helps with bounds check (simply containskey):
    /// <summary>
    /// Parses map.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>Map</c>.</returns>
    private static Map ParseMap(string input)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        var lines = input.TrimEnd().Split('\n');
        return (
            from irow in Enumerable.Range(0, lines.Length)
            from icol in Enumerable.Range(0, lines[0].Length)
            let cell = lines[irow][icol]
            let pos = new Complex(icol, irow)
            select new KeyValuePair<Complex, char>(pos, cell)
        ).ToDictionary();
    }

    // the 'exit' direction(s) of the given cell when entered by a beam moving in 'dir'
    // we have some special cases for mirrors and spliters, the rest keeps the direction
    private static Complex[] Exits(char cell, Complex dir) => cell switch
    {
        '-' when dir == Up || dir == Down => [Left, Right],
        '|' when dir == Left || dir == Right => [Up, Down],
        '/' => [-new Complex(dir.Imaginary, dir.Real)],
        '\\' => [new Complex(dir.Imaginary, dir.Real)],
        _ => [dir]
    };
}




