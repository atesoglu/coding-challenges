using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2024.Challenges;

/// <summary>
/// Day 9 scenario: Disk Fragmenter.
/// This class implements Advent of Code 2024 Day 9 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 9: Disk Fragmenter")]
public class Day09DiskFragmenter
{
    private static long PartOneExpectedResult => 6242766523059;
    private static long PartTwoExpectedResult => 6272188244509;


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

    private static LinkedList<Block> Blocks => Parse(File.ReadAllText(Path.Combine("Y2024", "Inputs", "Day09DiskFragmenter-input.txt"), Encoding.UTF8));
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        return Checksum(CompactFs(Blocks, fragmentsEnabled: true));
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        return Checksum(CompactFs(Blocks, fragmentsEnabled: false));
    }


    /// <summary>
    /// Executes helper logic for Compact Fs.
    /// </summary>
    /// <param name="blocks">The blocks parameter.</param>
    /// <param name="fragmentsEnabled">The fragmentsEnabled parameter.</param>
    /// <returns>Returns the computed value as <c>LinkedList<Block></c>.</returns>
    private static LinkedList<Block> CompactFs(LinkedList<Block> blocks, bool fragmentsEnabled)
    {
        var firstBlock = blocks.First;
        var lastBlock = blocks.Last;
        while (firstBlock != lastBlock)
        {
            if (firstBlock.Value.FileId != -1)
            {
                firstBlock = firstBlock.Next;
            }
            else if (lastBlock.Value.FileId == -1)
            {
                lastBlock = lastBlock.Previous;
            }
            else
            {
                RelocateBlock(blocks, firstBlock, lastBlock, fragmentsEnabled);

                lastBlock = lastBlock.Previous;
            }
        }

        return blocks;
    }

    /// <summary>
    /// Executes helper logic for Relocate Block.
    /// </summary>
    /// <param name="blocks">The blocks parameter.</param>
    /// <param name="start">The start parameter.</param>
    /// <param name="end">The end parameter.</param>
    /// <param name="fragmentsEnabled">The fragmentsEnabled parameter.</param>
    private static void RelocateBlock(LinkedList<Block> blocks, LinkedListNode<Block> start, LinkedListNode<Block> end, bool fragmentsEnabled)
    {
        for (var iterator = start; iterator != end; iterator = iterator.Next)
        {
            if (iterator.Value.FileId != -1)
            {
                continue;
            }

            if (iterator.Value.Length == end.Value.Length)
            {
                (iterator.Value, end.Value) = (end.Value, iterator.Value);
                return;
            }

            if (iterator.Value.Length > end.Value.Length)
            {
                var remainingSpace = iterator.Value.Length - end.Value.Length;
                iterator.Value = end.Value;
                end.Value = end.Value with { FileId = -1 };
                blocks.AddAfter(iterator, new Block(-1, remainingSpace));
                return;
            }

            if (iterator.Value.Length < end.Value.Length && fragmentsEnabled)
            {
                var remainingSpace = end.Value.Length - iterator.Value.Length;
                iterator.Value = iterator.Value with { FileId = end.Value.FileId };
                end.Value = end.Value with { Length = remainingSpace };
                blocks.AddAfter(end, new Block(-1, iterator.Value.Length));
            }
        }
    }

    /// <summary>
    /// Executes helper logic for Checksum.
    /// </summary>
    /// <param name="blocks">The blocks parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long Checksum(LinkedList<Block> blocks)
    {
        var checksum = 0L;
        var position = 0;
        for (var iterator = blocks.First; iterator != null; iterator = iterator.Next)
        {
            for (var length = 0; length < iterator.Value.Length; length++)
            {
                if (iterator.Value.FileId != -1)
                {
                    checksum += position * iterator.Value.FileId;
                }

                position++;
            }
        }

        return checksum;
    }

    private static LinkedList<Block> Parse(string input) => new(input.Select((character, index) => new Block(index % 2 == 1 ? -1 : index / 2, character - '0')));

    private record struct Block(int FileId, int Length);
}




