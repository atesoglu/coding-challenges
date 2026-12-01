using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2023.Challenges;

/// <summary>
/// Day 22 scenario: Sand Slabs.
/// This class implements Advent of Code 2023 Day 22 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 22: Sand Slabs")]
public class Day22SandSlabs
{
    private static int PartOneExpectedResult => 375;
    private static int PartTwoExpectedResult => 72352;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2023", "Inputs", "Day22SandSlabs-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Kaboom(Input).Count(x => x == 0);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Kaboom(Input).Sum();
        return output;
    }


    // desintegrates the blocks one by one and returns how many blocks would
    // start falling because of that.
    /// <summary>
    /// Executes helper logic for Kaboom.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<int></c>.</returns>
    private static IEnumerable<int> Kaboom(string input)
    {
        var blocks = Fall(ParseBlocks(input));
        var supports = GetSupports(blocks);

        foreach (var desintegratedBlock in blocks)
        {
            var queue = new Queue<Block>();
            queue.Enqueue(desintegratedBlock);

            var falling = new HashSet<Block>();
            while (queue.TryDequeue(out var block))
            {
                falling.Add(block);

                var blocksStartFalling =
                    from blockT in supports.BlocksAbove[block]
                    where supports.BlocksBelow[blockT].IsSubsetOf(falling)
                    select blockT;

                foreach (var blockT in blocksStartFalling)
                {
                    queue.Enqueue(blockT);
                }
            }

            yield return falling.Count - 1; // -1: desintegratedBlock doesn't count 
        }
    }

    // applies 'gravity' to the blocks.
    /// <summary>
    /// Executes helper logic for Fall.
    /// </summary>
    /// <param name="blocks">The blocks parameter.</param>
    /// <returns>Returns the computed value as <c>Block[]</c>.</returns>
    private static Block[] Fall(Block[] blocks)
    {
        // sort them in Z first so that we can work in bottom to top order
        blocks = blocks.OrderBy(block => block.Bottom).ToArray();

        for (var i = 0; i < blocks.Length; i++)
        {
            var newBottom = 1;
            for (var j = 0; j < i; j++)
            {
                if (IntersectsXy(blocks[i], blocks[j]))
                {
                    newBottom = Math.Max(newBottom, blocks[j].Top + 1);
                }
            }

            var fall = blocks[i].Bottom - newBottom;
            blocks[i] = blocks[i] with
            {
                Z = new Range(blocks[i].Bottom - fall, blocks[i].Top - fall)
            };
        }

        return blocks;
    }

    // calculate upper and lower neighbours for each block
    /// <summary>
    /// Gets supports.
    /// </summary>
    /// <param name="blocks">The blocks parameter.</param>
    /// <returns>Returns the computed value as <c>Supports</c>.</returns>
    private static Supports GetSupports(Block[] blocks)
    {
        var blocksAbove = blocks.ToDictionary(b => b, _ => new HashSet<Block>());
        var blocksBelow = blocks.ToDictionary(b => b, _ => new HashSet<Block>());
        for (var i = 0; i < blocks.Length; i++)
        {
            for (var j = i + 1; j < blocks.Length; j++)
            {
                var zNeighbours = blocks[j].Bottom == 1 + blocks[i].Top;
                if (zNeighbours && IntersectsXy(blocks[i], blocks[j]))
                {
                    blocksBelow[blocks[j]].Add(blocks[i]);
                    blocksAbove[blocks[i]].Add(blocks[j]);
                }
            }
        }

        return new Supports(blocksAbove, blocksBelow);
    }

    private static bool IntersectsXy(Block blockA, Block blockB) => Intersects(blockA.X, blockB.X) && Intersects(blockA.Y, blockB.Y);

    private static bool Intersects(Range r1, Range r2) => r1.Begin <= r2.End && r2.Begin <= r1.End;

    private static Block[] ParseBlocks(string input) => (input.Split('\n').Select(line => new { line, numbers = line.Split(',', '~').Select(int.Parse).ToArray() }).Select(@t => new Block(X: new Range(@t.numbers[0], @t.numbers[3]), Y: new Range(@t.numbers[1], @t.numbers[4]), Z: new Range(@t.numbers[2], @t.numbers[5])))).ToArray();

    private record Range(int Begin, int End);

    private record Block(Range X, Range Y, Range Z)
    {
        public int Top => Z.End;
        public int Bottom => Z.Begin;
    }

    private record Supports(Dictionary<Block, HashSet<Block>> BlocksAbove, Dictionary<Block, HashSet<Block>> BlocksBelow);
}




