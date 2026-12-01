using System.Collections.Immutable;
using System.ComponentModel;
using System.Text;
using Cache = System.Collections.Generic.Dictionary<(string, System.Collections.Immutable.ImmutableStack<int>), long>;

namespace AdventOfCode.Y2023.Challenges;

/// <summary>
/// Day 12 scenario: Hot Springs.
/// This class implements Advent of Code 2023 Day 12 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 12: Hot Springs")]
public class Day12HotSprings
{
    private static int PartOneExpectedResult => 7307;
    private static long PartTwoExpectedResult => 3415570893842;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2023", "Inputs", "Day12HotSprings-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var output = Solve(Input, 1);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var output = Solve(Input, 5);
        return output;
    }


    // After unfolding the input we process it line by line computing the possible
    // combinations for each. We use memoized recursion to speed up PartTwo.
    // 
    // The computation is recursive by nature, and goes over the pattern and numbers
    // in tandem branching on '?' symbols and consuming as much of dead springs
    // as dictated by the next number when a '#' is found. The symbol that follows 
    // a dead range needs special treatment: it cannot be a '#', and if it was a '?'
    // we should consider it as a '.' according to the problem statement.
    // 
    // I like to use immutable datastructures when dealing with problems that
    // involves backtracking, it's not immediately obvious from the solution below
    // but using a mutable stack or list would cause a lot of headache.

    private static long Solve(string input, int repeat) => (
        from line in input.Split("\n")
        let parts = line.Split(" ")
        let pattern = Unfold(parts[0], '?', repeat)
        let numString = Unfold(parts[1], ',', repeat)
        let nums = numString.Split(',').Select(int.Parse)
        select
            Compute(pattern, ImmutableStack.CreateRange(nums.Reverse()), new Cache())
    ).Sum();

    /// <summary>
    /// Executes helper logic for Unfold.
    /// </summary>
    /// <param name="text">The text parameter.</param>
    /// <param name="join">The join parameter.</param>
    /// <param name="unfold">The unfold parameter.</param>
    /// <returns>Returns the computed value as <c>string</c>.</returns>
    private static string Unfold(string text, char join, int unfold) =>
        string.Join(join, Enumerable.Repeat(text, unfold));

    /// <summary>
    /// Computes this helper operation.
    /// </summary>
    /// <param name="pattern">The pattern parameter.</param>
    /// <param name="nums">The nums parameter.</param>
    /// <param name="cache">The cache parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long Compute(string pattern, ImmutableStack<int> nums, Cache cache)
    {
        if (!cache.ContainsKey((pattern, nums)))
        {
            cache[(pattern, nums)] = Dispatch(pattern, nums, cache);
        }

        return cache[(pattern, nums)];
    }

    /// <summary>
    /// Executes helper logic for Dispatch.
    /// </summary>
    /// <param name="pattern">The pattern parameter.</param>
    /// <param name="nums">The nums parameter.</param>
    /// <param name="cache">The cache parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long Dispatch(string pattern, ImmutableStack<int> nums, Cache cache)
    {
        return pattern.FirstOrDefault() switch
        {
            '.' => ProcessDot(pattern, nums, cache),
            '?' => ProcessQuestion(pattern, nums, cache),
            '#' => ProcessHash(pattern, nums, cache),
            _ => ProcessEnd(pattern, nums, cache),
        };
    }

    /// <summary>
    /// Executes helper logic for Process End.
    /// </summary>
    /// <param name="_">The _ parameter.</param>
    /// <param name="nums">The nums parameter.</param>
    /// <param name="__">The __ parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long ProcessEnd(string _, ImmutableStack<int> nums, Cache __)
    {
        // no numbers left at the end of pattern -> good
        return nums.Any() ? 0 : 1;
    }

    /// <summary>
    /// Executes helper logic for Process Dot.
    /// </summary>
    /// <param name="pattern">The pattern parameter.</param>
    /// <param name="nums">The nums parameter.</param>
    /// <param name="cache">The cache parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long ProcessDot(string pattern, ImmutableStack<int> nums, Cache cache)
    {
        // consume one spring and recurse
        return Compute(pattern[1..], nums, cache);
    }

    /// <summary>
    /// Executes helper logic for Process Question.
    /// </summary>
    /// <param name="pattern">The pattern parameter.</param>
    /// <param name="nums">The nums parameter.</param>
    /// <param name="cache">The cache parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long ProcessQuestion(string pattern, ImmutableStack<int> nums, Cache cache)
    {
        // recurse both ways
        return Compute("." + pattern[1..], nums, cache) +
               Compute("#" + pattern[1..], nums, cache);
    }

    /// <summary>
    /// Executes helper logic for Process Hash.
    /// </summary>
    /// <param name="pattern">The pattern parameter.</param>
    /// <param name="nums">The nums parameter.</param>
    /// <param name="cache">The cache parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long ProcessHash(string pattern, ImmutableStack<int> nums, Cache cache)
    {
        // take the first number and consume that many dead springs, recurse

        if (!nums.Any())
        {
            return 0; // no more numbers left, this is no good
        }

        var runLength = nums.Peek();
        nums = nums.Pop();

        var potentiallyDead = pattern.TakeWhile(s => s == '#' || s == '?').Count();

        if (potentiallyDead < runLength)
        {
            return 0; // not enough dead springs 
        }
        else if (pattern.Length == runLength)
        {
            return Compute("", nums, cache);
        }
        else if (pattern[runLength] == '#')
        {
            return 0; // dead spring follows the range -> not good
        }
        else
        {
            return Compute(pattern[(runLength + 1)..], nums, cache);
        }
    }
}




