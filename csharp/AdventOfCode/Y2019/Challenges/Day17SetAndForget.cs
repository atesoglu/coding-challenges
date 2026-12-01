using System.Collections.Immutable;
using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2019.Challenges;

/// <summary>
/// Day 17 scenario: Set And Forget.
/// This class implements Advent of Code 2019 Day 17 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 17: Set And Forget")]
public class Day17SetAndForget
{
    private static int PartOneExpectedResult => 8928;
    private static int PartTwoExpectedResult => 880360;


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


    private static readonly string Input = File.ReadAllText(System.IO.Path.Combine("Y2019", "Inputs", "Day17SetAndForget-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var map = Screenshot(Input);

        var rowCount = map.Length;
        var colCount = map[0].Length;
        var crossPattern = ".#.\n###\n.#.".Split("\n");

        bool IsCrossing(int irow, int icol) => (
            from drow in new[] { -1, 0, 1 }
            from dcol in new[] { -1, 0, 1 }
            select crossPattern[1 + drow][1 + dcol] == map[irow + drow][icol + dcol]
        ).All(x => x);

        var output = (
            from irow in Enumerable.Range(1, rowCount - 2)
            from icol in Enumerable.Range(1, colCount - 2)
            where IsCrossing(irow, icol)
            select icol * irow
        ).Sum();
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var program = GeneratePrograms(Path(Input)).First();

        var machine = new IntCodeMachine(Input);
        machine.Memory[0] = 2;
        var output = machine.Run(program).Last();
        return output;
    }

    /// <summary>
    /// Executes helper logic for Screenshot.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>string[]</c>.</returns>
    private static string[] Screenshot(string input)
    {
        var machine = new IntCodeMachine(input);
        var output = machine.Run();
        return output.ToAscii().Split("\n").Where(x => !string.IsNullOrWhiteSpace(x)).ToArray();
    }

    /// <summary>
    /// Generates programs.
    /// </summary>
    /// <param name="path">The path parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<string></c>.</returns>
    private static IEnumerable<string> GeneratePrograms(string path)
    {
        IEnumerable<(ImmutableList<int> indices, ImmutableList<string> functions)> GenerateRec(string path, ImmutableList<string> functions)
        {
            if (path.Length == 0)
            {
                yield return (ImmutableList<int>.Empty, functions);
            }

            for (var i = 0; i < functions.Count; i++)
            {
                var function = functions[i];

                if (path.StartsWith(function))
                {
                    var pathT = path.Substring(function.Length);
                    foreach (var res in GenerateRec(pathT, functions))
                    {
                        yield return (res.indices.Insert(0, i), res.functions);
                    }
                }
            }

            if (functions.Count < 3)
            {
                for (var length = 1; length <= path.Length; length++)
                {
                    var function = path[0..length].ToString();
                    var functionsWithNewOne = functions.Add(function);
                    var idx = functions.Count;
                    var pathT = path.Substring(function.Length);
                    foreach (var res in GenerateRec(pathT, functionsWithNewOne))
                    {
                        yield return (res.indices.Insert(0, idx), res.functions);
                    }
                }
            }
        }

        foreach (var (indices, functions) in GenerateRec(path, ImmutableList<string>.Empty))
        {
            var compressed = functions.Select(Compress).ToArray();
            if (indices.Count <= 20 && compressed.All(c => c.Length <= 20))
            {
                var main = string.Join(",", indices.Select(i => "ABC"[i]));
                yield return $"{main}\n{compressed[0]}\n{compressed[1]}\n{compressed[2]}\nn\n";
            }
        }
    }

    /// <summary>
    /// Executes helper logic for Compress.
    /// </summary>
    /// <param name="path">The path parameter.</param>
    /// <returns>Returns the computed value as <c>string</c>.</returns>
    private static string Compress(string path)
    {
        var steps = new List<string>();
        var forwardCount = 0;
        for (var i = 0; i < path.Length; i++)
        {
            var move = path[i];

            if (forwardCount > 0 && move != 'F')
            {
                steps.Add(forwardCount.ToString());
                forwardCount = 0;
            }

            if (move == 'R' || move == 'L')
            {
                steps.Add(move.ToString());
            }
            else
            {
                forwardCount++;
            }
        }

        if (forwardCount > 0)
        {
            steps.Add(forwardCount.ToString());
        }

        return string.Join(",", steps);
    }

    /// <summary>
    /// Executes helper logic for Path.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>string</c>.</returns>
    private static string Path(string input)
    {
        var map = Screenshot(input);
        var rowCount = map.Length;
        var colCount = map[0].Length;

        var (pos, dir) = FindRobot(map);

        char Look((int irow, int icol) pos)
        {
            var (irow, icol) = pos;
            return irow < 0 || irow >= rowCount || icol < 0 || icol >= colCount ? '.' : map[irow][icol];
        }

        var path = "";
        var finished = false;
        while (!finished)
        {
            finished = true;
            foreach (var (nextDir, step) in new[]
                     {
                         ((drow: dir.drow, dcol: dir.dcol), "F"),
                         ((drow: -dir.dcol, dcol: dir.drow), "LF"),
                         ((drow: dir.dcol, dcol: -dir.drow), "RF")
                     })
            {
                var nextPos = (pos.irow + nextDir.drow, pos.icol + nextDir.dcol);
                if (Look(nextPos) == '#')
                {
                    path += step;
                    pos = nextPos;
                    dir = nextDir;
                    finished = false;
                    break;
                }
            }
        }

        return path;
    }

    private static ((int irow, int icol) pos, (int drow, int dcol) dir) FindRobot(string[] map) => (
        from irow in Enumerable.Range(0, map.Length)
        from icol in Enumerable.Range(0, map[0].Length)
        let ch = map[irow][icol]
        where "^v<>".Contains(ch)
        let dir = map[irow][icol] switch
        {
            '^' => (-1, 0),
            'v' => (1, 0),
            '<' => (0, -1),
            '>' => (0, 1),
            _ => throw new Exception()
        }
        select ((irow, icol), dir)
    ).First();
}




