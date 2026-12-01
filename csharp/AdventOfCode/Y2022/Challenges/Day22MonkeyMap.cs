using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2022.Challenges;

/// <summary>
/// Day 22 scenario: Monkey Map.
/// This class implements Advent of Code 2022 Day 22 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 22: Monkey Map")]
public class Day22MonkeyMap
{
    private static int PartOneExpectedResult => 131052;
    private static int PartTwoExpectedResult => 4578;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2022", "Inputs", "Day22MonkeyMap-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Solve(
            Input,
            """"
            A -> B0 C0 B0 E0
            B -> A0 B0 A0 B0
            C -> C0 E0 C0 A0
            D -> E0 F0 E0 F0
            E -> D0 A0 D0 C0
            F -> F0 D0 F0 D0
            """"
        );
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Solve(
            Input,
            """
            A -> B0 C0 D2 F1
            B -> E2 C1 A0 F0
            C -> B3 E0 D3 A0
            D -> E0 F0 A2 C1
            E -> B2 F1 D0 C0
            F -> E3 B0 A3 D0
            """
        );
        return output;
    }


    private const int blockSize = 50;

    private const int right = 0;

    private const int down = 1;

    private const int left = 2;

    private const int up = 3;

    /// <summary>
    /// Executes helper logic for Solve.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="topology">The topology parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int Solve(string input, string topology)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        var (map, cmds) = Parse(input);
        var state = new State("A", new Coord(0, 0), right);

        foreach (var cmd in cmds)
        {
            switch (cmd)
            {
                case Left:
                    state = state with { Dir = (state.Dir + 3) % 4 };
                    break;
                case Right:
                    state = state with { Dir = (state.Dir + 1) % 4 };
                    break;
                case Forward(var stepsToMove):
                    for (var step = 0; step < stepsToMove; step++)
                    {
                        var stateNext = Step(topology, state);
                        var global = ToGlobal(stateNext);
                        if (map[global.Irow][global.Icol] == '.')
                        {
                            state = stateNext;
                        }
                        else
                        {
                            break;
                        }
                    }

                    break;
            }
        }

        return 1000 * (ToGlobal(state).Irow + 1) +
               4 * (ToGlobal(state).Icol + 1) +
               state.Dir;
    }

    /// <summary>
    /// Executes helper logic for To Global.
    /// </summary>
    /// <param name="state">The state parameter.</param>
    /// <returns>Returns the computed value as <c>Coord</c>.</returns>
    private static Coord ToGlobal(State state) =>
        state.Block switch
        {
            "A" => state.Coord + new Coord(0, blockSize),
            "B" => state.Coord + new Coord(0, 2 * blockSize),
            "C" => state.Coord + new Coord(blockSize, blockSize),
            "D" => state.Coord + new Coord(2 * blockSize, 0),
            "E" => state.Coord + new Coord(2 * blockSize, blockSize),
            "F" => state.Coord + new Coord(3 * blockSize, 0),
            _ => throw new Exception()
        };

    /// <summary>
    /// Executes helper logic for Step.
    /// </summary>
    /// <param name="topology">The topology parameter.</param>
    /// <param name="state">The state parameter.</param>
    /// <returns>Returns the computed value as <c>State</c>.</returns>
    private static State Step(string topology, State state)
    {
        bool WrapsAround(Coord coord) =>
            coord.Icol < 0 || coord.Icol >= blockSize ||
            coord.Irow < 0 || coord.Irow >= blockSize;

        var (srcBlock, coord, dir) = state;
        var dstBlock = srcBlock;

        // take one step, if there is no wrap around we are all right
        coord = dir switch
        {
            left => coord with { Icol = coord.Icol - 1 },
            down => coord with { Irow = coord.Irow + 1 },
            right => coord with { Icol = coord.Icol + 1 },
            up => coord with { Irow = coord.Irow - 1 },
            _ => throw new Exception()
        };

        if (WrapsAround(coord))
        {
            // check the topology, select the dstBlock and rotate coord and dir
            // as much as needed this is easier to follow through an example
            // if srcBlock: "C", dir: 2

            var line = topology.Split('\n').Single(x => x.StartsWith(srcBlock));
            // line: C -> B3 E0 D3 A0

            var mapping = line.Split(" -> ")[1].Split(" ");
            // mapping: B3 E0 D3 A0

            var neighbour = mapping[dir];
            // neighbour: D3

            dstBlock = neighbour.Substring(0, 1);
            // dstBlock: D

            var rotationCount = int.Parse(neighbour.Substring(1));
            // rotate: 3

            // go back to the 0..49 range first, then rotate as much as needed
            coord = coord with
            {
                Irow = (coord.Irow + blockSize) % blockSize,
                Icol = (coord.Icol + blockSize) % blockSize,
            };

            for (var rotation = 0; rotation < rotationCount; rotation++)
            {
                coord = coord with
                {
                    Irow = coord.Icol,
                    Icol = blockSize - coord.Irow - 1
                };
                dir = (dir + 1) % 4;
            }
        }

        return new State(dstBlock, coord, dir);
    }

    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>(string[] map, ICmd[] path)</c>.</returns>
    private static (string[] map, ICmd[] path) Parse(string input)
    {
        var blocks = input.Split("\n\n");

        var map = blocks[0].Split("\n");
        var commands = Regex
            .Matches(blocks[1], @"(\d+)|L|R")
            .Select<Match, ICmd>(match =>
                match.Value switch
                {
                    "L" => new Left(),
                    "R" => new Right(),
                    string numberText => new Forward(int.Parse(numberText)),
                })
            .ToArray();

        return (map, commands);
    }

    private record State(string Block, Coord Coord, int Dir);

    private record Coord(int Irow, int Icol)
    {
        public static Coord operator +(Coord left, Coord right) =>
            new Coord(left.Irow + right.Irow, left.Icol + right.Icol);

        public static Coord operator -(Coord left, Coord right) =>
            new Coord(left.Irow - right.Irow, left.Icol - right.Icol);
    }

    private interface ICmd
    {
    }

    private record Forward(int Steps) : ICmd;

    private record Right() : ICmd;

    private record Left() : ICmd;
}




