using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2022.Challenges;

/// <summary>
/// Day 5 scenario: Supply Stacks.
/// This class implements Advent of Code 2022 Day 5 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 5: Supply Stacks")]
public class Day05SupplyStacks
{
    private static string PartOneExpectedResult => "VQZNJMWTR";

    private static string PartTwoExpectedResult => "NLCDCLVMQ";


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2022", "Inputs", "Day05SupplyStacks-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>string</c>.</returns>
    private static string ExecutePartOne()
    {
        var output = MoveCrates(Input, CrateMover9000);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>string</c>.</returns>
    private static string ExecutePartTwo()
    {
        var output = MoveCrates(Input, CrateMover9001);
        return output;
    }


    // The input is parsed into some stacks of 'crates', and move operations 
    // that is to be applied on them. There is a crane which takes some number 
    // of crates from one stack and puts them on the top of an other stack. 
    // Part one and two differs in how this crane works, which is implemented 
    // by the two 'crateMover' functions.
    private record struct Move(int Count, Stack<char> Source, Stack<char> Target);

    /// <summary>
    /// Executes helper logic for Crate Mover9000.
    /// </summary>
    /// <param name="move">The move parameter.</param>
    private static void CrateMover9000(Move move)
    {
        for (var i = 0; i < move.Count; i++)
        {
            move.Target.Push(move.Source.Pop());
        }
    }

    /// <summary>
    /// Executes helper logic for Crate Mover9001.
    /// </summary>
    /// <param name="move">The move parameter.</param>
    private static void CrateMover9001(Move move)
    {
        // same as CrateMover9000 but keeps element order
        var helper = new Stack<char>();
        CrateMover9000(move with { Target = helper });
        CrateMover9000(move with { Source = helper });
    }

    /// <summary>
    /// Moves crates.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="crateMover">The crateMover parameter.</param>
    /// <returns>Returns the computed value as <c>string</c>.</returns>
    private static string MoveCrates(string input, Action<Move> crateMover)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        var parts = input.Split("\n\n");

        var stackDefs = parts[0].Split("\n");
        // [D]
        // [N] [C]
        // [Z] [M] [P]
        //  1   2   3 

        // last line defines the number of stacks:
        var stacks = stackDefs
            .Last()
            .Chunk(4)
            .Select(_ => new Stack<char>())
            .ToArray();

        // Each input line is processed in 4 character long chunks in bottom up
        // order. Push the next element into the next stack (note how the chunk 
        // and the stack is paired up using the zip function). ' ' means no more 
        // elements to add, just go to the next chunk.
        foreach (var line in stackDefs.Reverse().Skip(1))
        {
            foreach (var (stack, item) in stacks.Zip(line.Chunk(4)))
            {
                if (item[1] != ' ')
                {
                    stack.Push(item[1]);
                }
            }
        }

        // now parse the move operations and crateMover on them:
        foreach (var line in parts[1].Split("\n"))
        {
            // e.g. "move 6 from 4 to 3"
            var match = Regex.Match(line, @"move (.*) from (.*) to (.*)");
            var count = int.Parse(match.Groups[1].Value);
            var from = int.Parse(match.Groups[2].Value) - 1;
            var targetIndex = int.Parse(match.Groups[3].Value) - 1;
            crateMover(
                new Move(
                    Count: count,
                    Source: stacks[from], Target: stacks[targetIndex]
                ));
        }

        // collect the top of each stack:
        return string.Join("", stacks.Select(stack => stack.Pop()));
    }
}




