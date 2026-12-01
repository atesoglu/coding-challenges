using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2016.Challenges;

/// <summary>
/// Day 19 scenario: An Elephant Named Joseph.
/// This class implements Advent of Code 2016 Day 19 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 19: An Elephant Named Joseph")]
public class Day19AnElephantNamedJoseph
{
    private static int PartOneExpectedResult => 1830117;
    private static int PartTwoExpectedResult => 1417887;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2016", "Inputs", "Day19AnElephantNamedJoseph-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var elves = Elves(int.Parse(Input));
        var output = Solve(elves[0], elves[1], elves.Length, (elfVictim, count) => elfVictim.Next.Next);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var elves = Elves(int.Parse(Input));
        var output = Solve(elves[0], elves[elves.Length / 2], elves.Length, (elfVictim, count) => count % 2 == 1 ? elfVictim.Next : elfVictim.Next.Next);
        return output;
    }

    /// <summary>
    /// Executes helper logic for Solve.
    /// </summary>
    /// <param name="elf">The elf parameter.</param>
    /// <param name="elfVictim">The elfVictim parameter.</param>
    /// <param name="elfCount">The elfCount parameter.</param>
    /// <param name="Elf">The Elf parameter.</param>
    /// <param name="int">The int parameter.</param>
    /// <param name="nextVictim">The nextVictim parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int Solve(Elf elf, Elf elfVictim, int elfCount, Func<Elf, int, Elf> nextVictim)
    {
        while (elfCount > 1)
        {
            elfVictim.Prev.Next = elfVictim.Next;
            elfVictim.Next.Prev = elfVictim.Prev;
            elf = elf.Next;
            elfCount--;
            elfVictim = nextVictim(elfVictim, elfCount);
        }

        return elf.Id;
    }

    /// <summary>
    /// Executes helper logic for Elves.
    /// </summary>
    /// <param name="count">The count parameter.</param>
    /// <returns>Returns the computed value as <c>Elf[]</c>.</returns>
    private static Elf[] Elves(int count)
    {
        var elves = Enumerable.Range(0, count).Select(x => new Elf { Id = x + 1 }).ToArray();
        for (var i = 0; i < count; i++)
        {
            elves[i].Prev = elves[(i - 1 + count) % count];
            elves[i].Next = elves[(i + 1) % count];
        }

        return elves;
    }

    private class Elf
    {
        public int Id;
        public Elf Prev;
        public Elf Next;
    }
}




