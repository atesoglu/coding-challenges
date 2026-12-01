using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2020.Challenges;

/// <summary>
/// Day 20 scenario: Jurassic Jigsaw.
/// This class implements Advent of Code 2020 Day 20 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 20: Jurassic Jigsaw")]
public class Day20JurassicJigsaw
{
    private static long PartOneExpectedResult => 15670959891893;
    private static int PartTwoExpectedResult => 1964;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2020", "Inputs", "Day20JurassicJigsaw-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var tiles = AssemblePuzzle(Input);

        var output = tiles.First().First().Id * tiles.First().Last().Id * tiles.Last().First().Id * tiles.Last().Last().Id;

        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var output = SolvePartTwo(Input);
        return output;
    }

    /// <summary>
    /// Executes helper logic for Solve Part Two.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long SolvePartTwo(string input)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        var image = MergeTiles(AssemblePuzzle(input));

        var monster = new string[]
        {
            "                  # ",
            "#    ##    ##    ###",
            " #  #  #  #  #  #   "
        };

        while (true)
        {
            var monsterCount = MatchCount(image, monster);
            if (monsterCount > 0)
            {
                var hashCountInImage = image.ToString().Count(ch => ch == '#');
                var hashCountInMonster = string.Join("\n", monster).Count(ch => ch == '#');
                return hashCountInImage - monsterCount * hashCountInMonster;
            }

            image.ChangeOrientation();
        }
    }

    /// <summary>
    /// Parses tiles.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>Tile[]</c>.</returns>
    private static Tile[] ParseTiles(string input)
    {
        return (
            from block in input.Split("\n\n")
            let lines = block.Split("\n")
            let id = Regex.Match(lines[0], "\\d+").Value
            let image = lines.Skip(1).Where(x => x != "").ToArray()
            select new Tile(int.Parse(id), image)
        ).ToArray();
    }

    /// <summary>
    /// Executes helper logic for Assemble Puzzle.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>Tile[][]</c>.</returns>
    private static Tile[][] AssemblePuzzle(string input)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        var tiles = ParseTiles(input);

        // Collects tiles sharing a common edge. 
        // Due to the way the input is created, the list contains
        // - one item for tiles on the edge or 
        // - two for inner pieces.
        var pairs = new Dictionary<string, List<Tile>>();
        foreach (var tile in tiles)
        {
            for (var i = 0; i < 8; i++)
            {
                var pattern = tile.Top();
                if (!pairs.ContainsKey(pattern))
                {
                    pairs[pattern] = new List<Tile>();
                }

                pairs[pattern].Add(tile);
                tile.ChangeOrientation();
            }
        }

        // once the corner is fixed we can always find a unique tile that matches the one to the left & above
        // just fill up the tileset one by one
        var size = (int)Math.Sqrt(tiles.Length);
        var puzzle = new Tile[size][];
        for (var irow = 0; irow < size; irow++)
        {
            puzzle[irow] = new Tile[size];
            for (var icol = 0; icol < size; icol++)
            {
                var above = irow == 0 ? null : puzzle[irow - 1][icol];
                var left = icol == 0 ? null : puzzle[irow][icol - 1];
                puzzle[irow][icol] = PutTileInPlace(above, left);
            }
        }

        return puzzle;

        Tile PutTileInPlace(Tile above, Tile left)
        {
            if (above == null && left == null)
            {
                // find top-left corner
                foreach (var tile in tiles)
                {
                    for (var i = 0; i < 8; i++)
                    {
                        if (IsEdge(tile.Top(), pairs) && IsEdge(tile.Left(), pairs))
                        {
                            return tile;
                        }

                        tile.ChangeOrientation();
                    }
                }
            }
            else
            {
                // we know the tile from the inversion structure, just need to find its orientation
                var tile = above != null ? GetNeighbour(above, above.Bottom(), pairs) : GetNeighbour(left, left.Right(), pairs);
                while (true)
                {
                    var topMatch = above == null ? IsEdge(tile.Top(), pairs) : tile.Top() == above.Bottom();
                    var leftMatch = left == null ? IsEdge(tile.Left(), pairs) : tile.Left() == left.Right();

                    if (topMatch && leftMatch)
                    {
                        return tile;
                    }

                    tile.ChangeOrientation();
                }
            }

            throw new Exception();
        }
    }

    /// <summary>
    /// Gets neighbour.
    /// </summary>
    /// <param name="tile">The tile parameter.</param>
    /// <param name="pattern">The pattern parameter.</param>
    /// <param name="string">The string parameter.</param>
    /// <param name="pairs">The pairs parameter.</param>
    /// <returns>Returns the computed value as <c>Tile</c>.</returns>
    private static Tile GetNeighbour(Tile tile, string pattern, Dictionary<string, List<Tile>>? pairs)
    {
        return pairs[pattern].SingleOrDefault(other => other != tile);
    }

    private static bool IsEdge(string pattern, Dictionary<string, List<Tile>>? pairs) => pairs[pattern].Count == 1;

    /// <summary>
    /// Executes helper logic for Merge Tiles.
    /// </summary>
    /// <param name="tiles">The tiles parameter.</param>
    /// <returns>Returns the computed value as <c>Tile</c>.</returns>
    private static Tile MergeTiles(Tile[][] tiles)
    {
        // create a big tile leaving out the borders
        var image = new List<string>();
        var tileSize = tiles[0][0].Size;
        var tileCount = tiles.Length;
        for (var irow = 0; irow < tileCount; irow++)
        {
            for (var i = 1; i < tileSize - 1; i++)
            {
                var rowText = "";
                for (var icol = 0; icol < tileCount; icol++)
                {
                    rowText += tiles[irow][icol].Row(i).Substring(1, tileSize - 2);
                }

                image.Add(rowText);
            }
        }

        return new Tile(42, image.ToArray());
    }

    /// <summary>
    /// Executes helper logic for Match Count.
    /// </summary>
    /// <param name="image">The image parameter.</param>
    /// <param name="pattern">The pattern parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int MatchCount(Tile image, params string[] pattern)
    {
        var result = 0;
        var (patternColCount, patternRowCount) = (pattern[0].Length, pattern.Length);
        for (var irow = 0; irow < image.Size - patternRowCount; irow++)
        for (var icol = 0; icol < image.Size - patternColCount; icol++)
        {
            bool Match()
            {
                for (var patternCol = 0; patternCol < patternColCount; patternCol++)
                for (var patternRow = 0; patternRow < patternRowCount; patternRow++)
                {
                    if (pattern[patternRow][patternCol] == '#' && image[irow + patternRow, icol + patternCol] != '#')
                    {
                        return false;
                    }
                }

                return true;
            }

            if (Match())
            {
                result++;
            }
        }

        return result;
    }
}

internal class Tile(long id, string[] image)
{
    public readonly long Id = id;
    public readonly int Size = image.Length;

    private int _orientationCount = 0;

    public void ChangeOrientation()
    {
        _orientationCount++;
    }

    public char this[int row, int column]
    {
        get
        {
            for (var i = 0; i < _orientationCount % 4; i++)
            {
                (row, column) = (column, Size - 1 - row); // rotate
            }

            if (_orientationCount % 8 >= 4)
            {
                column = Size - 1 - column; // flip vertical axis
            }

            return image[row][column];
        }
    }

    public string Row(int row) => GetSlice(row, 0, 0, 1);
    public string Col(int column) => GetSlice(0, column, 1, 0);

    public string Top() => Row(0);
    public string Bottom() => Row(Size - 1);
    public string Left() => Col(0);
    public string Right() => Col(Size - 1);

    public override string ToString() => $"Tile {id}:\n" + string.Join("\n", Enumerable.Range(0, Size).Select(Row));

    private string GetSlice(int row, int column, int drow, int dcol)
    {
        var slice = "";
        for (var i = 0; i < Size; i++)
        {
            slice += this[row, column];
            row += drow;
            column += dcol;
        }

        return slice;
    }
}




