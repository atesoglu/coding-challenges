using System.ComponentModel;
using System.Diagnostics;
using System.Text;

namespace AdventOfCode.Y2021.Challenges;

/// <summary>
/// Day 20 scenario: Trench Map.
/// This class implements Advent of Code 2021 Day 20 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 20: Trench Map")]
public class Day20TrenchMap
{
    private static int PartOneExpectedResult => 5391;
    private static int PartTwoExpectedResult => 16383;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2021", "Inputs", "Day20TrenchMap-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = EnhanceN(Input, 2).Count(x => x.Value == 1);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = EnhanceN(Input, 50).Count(x => x.Value == 1);
        return output;
    }


    // return the N times enhanced image
    /// <summary>
    /// Executes helper logic for Enhance N.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="rounds">The rounds parameter.</param>
    /// <returns>Returns the computed value as <c>Dictionary<Point, int></c>.</returns>
    private static Dictionary<Point, int> EnhanceN(string input, int rounds)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        var blocks = input.Split("\n\n");
        var (algo, image) = (blocks[0], GetImage(blocks[1]));

        Debug.Assert(algo[0] == '#'); // the image changes parity in each rounds

        var (minX, minY, maxX, maxY) = (0, 0, x: image.Keys.MaxBy(p => p.X).X, y: image.Keys.MaxBy(p => p.Y).Y);

        for (var i = 0; i < rounds; i++)
        {
            var tmp = new Dictionary<Point, int>();

            for (var y = minY - 1; y <= maxY + 1; y++)
            {
                for (var x = minX - 1; x <= maxX + 1; x++)
                {
                    var point = new Point(x, y);

                    var index = 0;

                    // it's supposed that neighbours are enumarated in the right order
                    foreach (var neighbour in Neighbours(point))
                    {
                        // the trick is in the i % 2 part,
                        // for even values of i, the infinite part of the image is all zero
                        // for odd ones, it contains 1-s due to the way the 'algo' is set up.
                        index = index * 2 + image.GetValueOrDefault(neighbour, i % 2);
                    }

                    tmp[point] = algo[index] == '#' ? 1 : 0;
                }
            }

            // update bounds & image
            (minX, minY, maxX, maxY) = (minX - 1, minY - 1, maxX + 1, maxY + 1);
            image = tmp;
        }

        return image;
    }

    // store the points in a dictionary so that we can iterate over them and 
    // to easily deal with points outside the area
    /// <summary>
    /// Gets image.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>Dictionary<Point, int></c>.</returns>
    private static Dictionary<Point, int> GetImage(string input)
    {
        var map = input.Split("\n");
        return new Dictionary<Point, int>(
            from y in Enumerable.Range(0, map.Length)
            from x in Enumerable.Range(0, map[0].Length)
            select new KeyValuePair<Point, int>(new Point(x, y), map[y][x] == '#' ? 1 : 0)
        );
    }

    /// <summary>
    /// Executes helper logic for Neighbours.
    /// </summary>
    /// <param name="pos">The pos parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<Point></c>.</returns>
    private static IEnumerable<Point> Neighbours(Point pos) =>
        from y in Enumerable.Range(-1, 3)
        from x in Enumerable.Range(-1, 3)
        select new Point(pos.X + x, pos.Y + y);

    private record Point(int X, int Y);
}




