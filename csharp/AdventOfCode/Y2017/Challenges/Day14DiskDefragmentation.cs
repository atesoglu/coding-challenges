using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2017.Challenges;

/// <summary>
/// Day 14 scenario: Disk Defragmentation.
/// This class implements Advent of Code 2017 Day 14 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 14: Disk Defragmentation")]
public class Day14DiskDefragmentation
{
    private static int PartOneExpectedResult => 8226;
    private static int PartTwoExpectedResult => 1128;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2017", "Inputs", "Day14DiskDefragmentation-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Extract(Input).Select(row => row.Count(ch => ch == '#')).Sum();
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var mtx = Extract(Input).Select(row => row.ToCharArray()).ToArray();
        var regions = 0;
        for (var irow = 0; irow < mtx.Length; irow++)
        {
            for (var icol = 0; icol < mtx[0].Length; icol++)
            {
                if (mtx[irow][icol] == '#')
                {
                    regions++;
                    Fill(mtx, (irow, icol));
                }
            }
        }


        var output = regions;
        return output;
    }


    /// <summary>
    /// Executes helper logic for Fill.
    /// </summary>
    /// <param name="mtx">The mtx parameter.</param>
    /// <param name="int">The int parameter.</param>
    /// <param name="startCell">The startCell parameter.</param>
    private static void Fill(char[][] mtx, (int, int) startCell)
    {
        var queue = new Queue<(int irow, int icol)>();
        var colCount = mtx[0].Length;
        var rowCount = mtx.Length;
        queue.Enqueue(startCell);

        while (queue.Any())
        {
            var (irowCurrent, icolCurrent) = queue.Dequeue();
            mtx[irowCurrent][icolCurrent] = ' ';

            var neighbourCells =
                from drow in new[] { -1, 0, 1 }
                from dcol in new[] { -1, 0, 1 }
                where Math.Abs(drow) + Math.Abs(dcol) == 1
                let icolNeighbour = icolCurrent + dcol
                let irowNeighbour = irowCurrent + drow
                where icolNeighbour >= 0 &&
                      icolNeighbour < colCount &&
                      irowNeighbour >= 0 &&
                      irowNeighbour < rowCount &&
                      mtx[irowNeighbour][icolNeighbour] == '#'
                select (irowNeighbour, icolNeighbour);

            foreach (var neighbourCell in neighbourCells)
            {
                queue.Enqueue(neighbourCell);
            }
        }
    }

    /// <summary>
    /// Executes helper logic for Extract.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<string></c>.</returns>
    private static IEnumerable<string> Extract(string input)
    {
        for (var irow = 0; irow < 128; irow++)
        {
            var row = "";
            foreach (var hashValue in KnotHash(input + "-" + irow))
            {
                var workingValue = hashValue;
                for (var bit = 0; bit < 8; bit++)
                {
                    if ((workingValue & (1 << (7 - bit))) != 0)
                    {
                        row += "#";
                    }
                    else
                    {
                        row += ".";
                    }
                }
            }

            yield return row;
        }
    }

    /// <summary>
    /// Executes helper logic for Knot Hash.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>int[]</c>.</returns>
    private static int[] KnotHash(string input)
    {
        var suffix = new[] { 17, 31, 73, 47, 23 };
        var chars = input.ToCharArray().Select(b => (int)b).Concat(suffix);
        var output = Enumerable.Range(0, 256).ToArray();

        var current = 0;
        var skip = 0;
        for (var round = 0; round < 64; round++)
        {
            foreach (var len in chars)
            {
                for (var i = 0; i < len / 2; i++)
                {
                    var from = (current + i) % output.Length;
                    var targetIndex = (current + len - 1 - i) % output.Length;
                    (output[from], output[targetIndex]) = (output[targetIndex], output[from]);
                }

                current += len + skip;
                skip++;
            }
        }

        var hash = output;
        return (
            from blockIdx in Enumerable.Range(0, 16)
            let block = hash.Skip(16 * blockIdx).Take(16)
            select block.Aggregate(0, (acc, value) => acc ^ value)
        ).ToArray();
    }
}




