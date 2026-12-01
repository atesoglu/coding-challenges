using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2019.Challenges;

/// <summary>
/// Day 13 scenario: Care Package.
/// This class implements Advent of Code 2019 Day 13 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 13: Care Package")]
public class Day13CarePackage
{
    private static int PartOneExpectedResult => 318;
    private static int PartTwoExpectedResult => 16309;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2019", "Inputs", "Day13CarePackage-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var icm = new IntCodeMachine(Input);
        var chunks = Chunk(icm.Run(), 3);
        var output = chunks.Count(x => x[2] == 2);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var icm = new IntCodeMachine(Input);
        icm.Memory[0] = 2;
        var score = 0;
        var icolBall = -1;
        var icolPaddle = -1;
        var dir = 0;
        while (true)
        {
            var chunks = Chunk(icm.Run(dir), 3);
            foreach (var chunk in chunks)
            {
                var (icol, irow, block) = (chunk[0], chunk[1], chunk[2]);
                if ((icol, irow) == (-1, 0))
                {
                    score = (int)block;
                }

                if (block == 3)
                {
                    icolPaddle = (int)icol;
                }
                else if (block == 4)
                {
                    icolBall = (int)icol;
                }
            }

            if (icm.Halted())
            {
                break;
            }

            dir =
                icolBall < icolPaddle ? -1 :
                icolBall > icolPaddle ? 1 :
                0;
        }

        var output = score;
        return output;
    }

    private static T[][] Chunk<T>(IEnumerable<T> source, int chunksize)
    {
        var res = new List<T[]>();
        while (source.Any())
        {
            res.Add(source.Take(chunksize).ToArray());
            source = source.Skip(chunksize);
        }

        return res.ToArray();
    }
}


