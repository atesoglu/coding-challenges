using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2016.Challenges;

/// <summary>
/// Day 22 scenario: Grid Computing.
/// This class implements Advent of Code 2016 Day 22 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 22: Grid Computing")]
public class Day22GridComputing
{
    private static int PartOneExpectedResult => 1034;
    private static int PartTwoExpectedResult => 261;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2016", "Inputs", "Day22GridComputing-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var nodes = Parse(Input);
        var viablePairs = 0;
        foreach (var nodeA in nodes)
        {
            if (nodeA.Used > 0)
            {
                foreach (var nodeB in nodes)
                {
                    if ((nodeA.Irow != nodeB.Irow || nodeA.Icol != nodeB.Icol) && nodeB.Avail > nodeA.Used)
                    {
                        viablePairs++;
                    }
                }
            }
        }

        var output = viablePairs;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var nodes = Parse(Input);
        var grid = new Grid(nodes);

        while (grid.IrowEmpty != 0)
        {
            if (!grid.Wall(grid.IrowEmpty - 1, grid.IcolEmpty))
            {
                grid.Move(-1, 0);
            }
            else
            {
                grid.Move(0, -1);
            }
        }

        while (grid.IcolEmpty != grid.Ccol - 1)
        {
            grid.Move(0, 1);
        }

        while (!nodes[0, 0].Goal)
        {
            grid.Move(1, 0);
            grid.Move(0, -1);
            grid.Move(0, -1);
            grid.Move(-1, 0);
            grid.Move(0, 1);
        }

        var output = grid.Moves;
        return output;
    }

    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>Node[,]</c>.</returns>
    private static Node[,] Parse(string input)
    {
        var nodes = (
            from line in input.Split('\n').Skip(2)
            let parts = Regex.Matches(line, @"(\d+)").Select(m => int.Parse(m.Groups[1].Value)).ToArray()
            select new Node { Irow = parts[1], Icol = parts[0], Size = parts[2], Used = parts[3] }
        ).ToArray();

        var (crow, ccol) = (nodes.Select(x => x.Irow).Max() + 1, nodes.Select(x => x.Icol).Max() + 1);
        var res = new Node[crow, ccol];
        foreach (var file in nodes)
        {
            res[file.Irow, file.Icol] = file;
        }

        res[0, ccol - 1].Goal = true;
        return res;
    }

    private class Grid
    {
        public int IrowEmpty;
        public int IcolEmpty;
        private Node[,] _nodes;
        public int Moves;

        public Grid(Node[,] nodes)
        {
            this._nodes = nodes;
            foreach (var node in nodes)
            {
                if (node.Used == 0)
                {
                    IrowEmpty = node.Irow;
                    IcolEmpty = node.Icol;
                    break;
                }
            }
        }

        private int Crow => _nodes.GetLength(0);

        public int Ccol => _nodes.GetLength(1);

        private void Tsto()
        {
            var builder = new StringBuilder();
            builder.AppendLine();
            for (var irowT = 0; irowT < Crow; irowT++)
            {
                for (var icolT = 0; icolT < Ccol; icolT++)
                {
                    if (_nodes[irowT, icolT].Goal)
                    {
                        builder.Append("G");
                    }
                    else if (irowT == 0 && icolT == 0)
                    {
                        builder.Append("x");
                    }
                    else if (_nodes[irowT, icolT].Used == 0)
                    {
                        builder.Append("E");
                    }
                    else if (Wall(irowT, icolT))
                    {
                        builder.Append("#");
                    }
                    else
                    {
                        builder.Append(".");
                    }
                }

                builder.AppendLine();
            }

            Console.WriteLine(builder.ToString());
        }

        public bool Wall(int irow, int icol) => _nodes[irow, icol].Used > _nodes[IrowEmpty, IcolEmpty].Size;

        public void Move(int drow, int dcol)
        {
            if (Math.Abs(drow) + Math.Abs(dcol) != 1) throw new Exception();

            var irowT = IrowEmpty + drow;
            var icolT = IcolEmpty + dcol;

            if (irowT < 0 || irowT >= Crow) throw new Exception();
            if (icolT < 0 || icolT >= Ccol) throw new Exception();
            if (_nodes[irowT, icolT].Used > _nodes[IrowEmpty, IcolEmpty].Avail) throw new Exception();

            _nodes[IrowEmpty, IcolEmpty].Used = _nodes[irowT, icolT].Used;
            _nodes[IrowEmpty, IcolEmpty].Goal = _nodes[irowT, icolT].Goal;

            (IrowEmpty, IcolEmpty) = (irowT, icolT);
            _nodes[IrowEmpty, IcolEmpty].Used = 0;
            _nodes[IrowEmpty, IcolEmpty].Goal = false;

            Moves++;
        }
    }

    private class Node
    {
        public bool Goal = false;
        public int Irow;
        public int Icol;
        public int Size;
        public int Used;

        public int Avail => Size - Used;
    }
}




