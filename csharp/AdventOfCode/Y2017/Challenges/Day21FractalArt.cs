using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2017.Challenges;

/// <summary>
/// Day 21 scenario: Fractal Art.
/// This class implements Advent of Code 2017 Day 21 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 21: Fractal Art")]
public partial class Day21FractalArt
{
    private static int PartOneExpectedResult => 179;
    private static int PartTwoExpectedResult => 2766750;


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

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2017", "Inputs", "Day21FractalArt-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Iterate(5);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Iterate(18);
        return output;
    }


    /// <summary>
    /// Executes helper logic for Iterate.
    /// </summary>
    /// <param name="iterations">The iterations parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int Iterate(int iterations)
    {
        var matrix = Mtx.FromString(".#./..#/###");
        var ruleset = new RuleSet(Lines);
        for (var iteration = 0; iteration < iterations; iteration++)
        {
            matrix = ruleset.Apply(matrix);
        }

        return matrix.Count();
    }

    private partial class RuleSet
    {
        private readonly Dictionary<int, Mtx> _rules2;
        private readonly Dictionary<int, Mtx> _rules3;

        public RuleSet(string[] lines)
        {
            _rules2 = new Dictionary<int, Mtx>();
            _rules3 = new Dictionary<int, Mtx>();

            foreach (var line in lines)
            {
                var parts = PartsRegex().Split(line);
                var left = parts[0];
                var right = parts[1];
                var rules =
                    left.Length == 5 ? _rules2 :
                    left.Length == 11 ? _rules3 :
                    throw new Exception();
                foreach (var mtx in Variations(Mtx.FromString(left)))
                {
                    rules[mtx.CodeNumber] = Mtx.FromString(right);
                }
            }
        }

        public Mtx Apply(Mtx mtx)
        {
            return Mtx.Join((
                from child in mtx.Split()
                select
                    child.Size == 2 ? _rules2[child.CodeNumber] :
                    child.Size == 3 ? _rules3[child.CodeNumber] :
                    null
            ).ToArray());
        }

        /// <summary>
        /// Executes helper logic for Variations.
        /// </summary>
        /// <param name="mtx">The mtx parameter.</param>
        /// <returns>Returns the computed value as <c>IEnumerable<Mtx></c>.</returns>
        private static IEnumerable<Mtx> Variations(Mtx mtx)
        {
            for (var flipCount = 0; flipCount < 2; flipCount++)
            {
                for (var rotation = 0; rotation < 4; rotation++)
                {
                    yield return mtx;
                    mtx = mtx.Rotate();
                }

                mtx = mtx.Flip();
            }
        }

        [GeneratedRegex(" => ")]
        private static partial Regex PartsRegex();
    }

    private class Mtx
    {
        private readonly bool[] _flags;

        public int Size { get; private set; }

        public int CodeNumber
        {
            get
            {
                if (Size != 2 && Size != 3)
                {
                    throw new ArgumentException();
                }

                var i = 0;
                for (var irow = 0; irow < Size; irow++)
                {
                    for (var icol = 0; icol < Size; icol++)
                    {
                        if (this[irow, icol])
                        {
                            i |= 1 << (irow * Size + icol);
                        }
                    }
                }

                return i;
            }
        }

        private Mtx(int size)
        {
            _flags = new bool[size * size];
            Size = size;
        }

        public static Mtx FromString(string text)
        {
            text = text.Replace("/", "");
            var size = (int)Math.Sqrt(text.Length);
            var res = new Mtx(size);
            for (var index = 0; index < text.Length; index++)
            {
                res[index / size, index % size] = text[index] == '#';
            }

            return res;
        }

        public static Mtx Join(Mtx[] subMatrices)
        {
            var matrixCountPerRow = (int)Math.Sqrt(subMatrices.Length);
            var res = new Mtx(matrixCountPerRow * subMatrices[0].Size);
            for (var matrixIndex = 0; matrixIndex < subMatrices.Length; matrixIndex++)
            {
                var matrix = subMatrices[matrixIndex];
                for (var irow = 0; irow < matrix.Size; irow++)
                {
                    for (var icol = 0; icol < matrix.Size; icol++)
                    {
                        var outputRow = matrixIndex / matrixCountPerRow * matrix.Size + irow;
                        var outputCol = matrixIndex % matrixCountPerRow * matrix.Size + icol;
                        res[outputRow, outputCol] = matrix[irow, icol];
                    }
                }
            }

            return res;
        }

        public IEnumerable<Mtx> Split()
        {
            var blockSize =
                Size % 2 == 0 ? 2 :
                Size % 3 == 0 ? 3 :
                throw new Exception();

            for (var irow = 0; irow < Size; irow += blockSize)
            {
                for (var icol = 0; icol < Size; icol += blockSize)
                {
                    var childMatrix = new Mtx(blockSize);
                    for (var drow = 0; drow < blockSize; drow++)
                    {
                        for (var dcol = 0; dcol < blockSize; dcol++)
                        {
                            childMatrix[drow, dcol] = this[irow + drow, icol + dcol];
                        }
                    }

                    yield return childMatrix;
                }
            }
        }

        public Mtx Flip()
        {
            var res = new Mtx(Size);
            for (var irow = 0; irow < Size; irow++)
            {
                for (var icol = 0; icol < Size; icol++)
                {
                    res[irow, Size - icol - 1] = this[irow, icol];
                }
            }

            return res;
        }

        public Mtx Rotate()
        {
            var res = new Mtx(Size);
            for (var row = 0; row < Size; row++)
            {
                for (var col = 0; col < Size; col++)
                {
                    res[row, col] = this[col, Size - row - 1];
                }
            }

            return res;
        }

        public int Count()
        {
            var count = 0;
            for (var irow = 0; irow < Size; irow++)
            {
                for (var icol = 0; icol < Size; icol++)
                {
                    if (this[irow, icol])
                    {
                        count++;
                    }
                }
            }

            return count;
        }

        public override string ToString()
        {
            var builder = new StringBuilder();
            for (var irow = 0; irow < Size; irow++)
            {
                for (var icol = 0; icol < Size; icol++)
                {
                    builder.Append(this[irow, icol] ? "#" : ".");
                }

                builder.AppendLine();
            }

            return builder.ToString();
        }

        private bool this[int irow, int icol]
        {
            get => _flags[Size * irow + icol];
            set => _flags[Size * irow + icol] = value;
        }
    }
}




