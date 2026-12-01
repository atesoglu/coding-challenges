using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2022.Challenges;

/// <summary>
/// Day 8 scenario: Treetop Tree House.
/// This class implements Advent of Code 2022 Day 8 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 8: Treetop Tree House")]
public class Day08TreetopTreeHouse
{
    private static int PartOneExpectedResult => 1823;
    private static int PartTwoExpectedResult => 211680;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2022", "Inputs", "Day08TreetopTreeHouse-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var forest = Parse(Input);

        var output = forest.Trees().Count(tree =>
            forest.IsTallest(tree, _left) || forest.IsTallest(tree, _right) ||
            forest.IsTallest(tree, _up) || forest.IsTallest(tree, _down)
        );
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var forest = Parse(Input);

        var output = forest.Trees().Select(tree =>
            forest.ViewDistance(tree, _left) * forest.ViewDistance(tree, _right) *
            forest.ViewDistance(tree, _up) * forest.ViewDistance(tree, _down)
        ).Max();
        return output;
    }


    private static Direction _left = new Direction(0, -1);

    private static Direction _right = new Direction(0, 1);

    private static Direction _up = new Direction(-1, 0);

    private static Direction _down = new Direction(1, 0);

    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>Forest</c>.</returns>
    private static Forest Parse(string input)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        var items = input.Split("\n");
        var (ccol, crow) = (items[0].Length, items.Length);
        return new Forest(items, crow, ccol);
    }

    private record Direction(int Drow, int Dcol);

    private record Tree(int Height, int Irow, int Icol);

    private record Forest(string[] Items, int Crow, int Ccol)
    {
        public IEnumerable<Tree> Trees() =>
            from irow in Enumerable.Range(0, Crow)
            from icol in Enumerable.Range(0, Ccol)
            select new Tree(Items[irow][icol], irow, icol);

        public int ViewDistance(Tree tree, Direction dir) =>
            IsTallest(tree, dir)
                ? TreesInDirection(tree, dir).Count()
                : SmallerTrees(tree, dir).Count() + 1;

        public bool IsTallest(Tree tree, Direction dir) =>
            TreesInDirection(tree, dir).All(treeT => treeT.Height < tree.Height);

        private IEnumerable<Tree> SmallerTrees(Tree tree, Direction dir) =>
            TreesInDirection(tree, dir).TakeWhile(treeT => treeT.Height < tree.Height);

        private IEnumerable<Tree> TreesInDirection(Tree tree, Direction dir)
        {
            var (first, irow, icol) = (true, irow: tree.Irow, icol: tree.Icol);
            while (irow >= 0 && irow < Crow && icol >= 0 && icol < Ccol)
            {
                if (!first)
                {
                    yield return new Tree(Height: Items[irow][icol], Irow: irow, Icol: icol);
                }

                (first, irow, icol) = (false, irow + dir.Drow, icol + dir.Dcol);
            }
        }
    }
}




