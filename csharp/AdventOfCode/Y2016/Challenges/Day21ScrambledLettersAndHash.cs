using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2016.Challenges;

/// <summary>
/// Day 21 scenario: Scrambled Letters And Hash.
/// This class implements Advent of Code 2016 Day 21 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 21: Scrambled Letters And Hash")]
public class Day21ScrambledLettersAndHash
{
    private static string PartOneExpectedResult => "gfdhebac";

    private static string PartTwoExpectedResult => "dhaegfbc";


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2016", "Inputs", "Day21ScrambledLettersAndHash-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>string</c>.</returns>
    private static string ExecutePartOne()
    {
        var output = string.Join("", Parse(Input)("abcdefgh"));
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>string</c>.</returns>
    private static string ExecutePartTwo()
    {
        var scramble = Parse(Input);

        var output = string.Join("", Permutations("abcdefgh".ToArray()).First(permutation => scramble(permutation).SequenceEqual("fbgdceah")));
        return output;
    }

    private static IEnumerable<T[]> Permutations<T>(T[] items)
    {
        IEnumerable<T[]> PermutationsRec(int index)
        {
            if (index == items.Length)
            {
                yield return items.ToArray();
            }

            for (var swapIndex = index; swapIndex < items.Length; swapIndex++)
            {
                (items[index], items[swapIndex]) = (items[swapIndex], items[index]);
                foreach (var permutation in PermutationsRec(index + 1))
                {
                    yield return permutation;
                }

                (items[index], items[swapIndex]) = (items[swapIndex], items[index]);
            }
        }

        return PermutationsRec(0);
    }

    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>Func<IEnumerable<char>, IEnumerable<char>></c>.</returns>
    private static Func<IEnumerable<char>, IEnumerable<char>> Parse(string input)
    {
        var steps = (
            from line in input.Split('\n')
            select
                Match(line, @"swap position (\d+) with position (\d+)", args =>
                {
                    var firstIndex = int.Parse(args[0]);
                    var secondIndex = int.Parse(args[1]);
                    return chars => SwapPosition(chars, firstIndex, secondIndex);
                }) ??
                Match(line, @"swap letter (\w) with letter (\w)", args =>
                {
                    var chX = args[0][0];
                    var chY = args[1][0];
                    return (chars) => SwapLetter(chars, chX, chY);
                }) ??
                Match(line, @"rotate left (\d+) step", args =>
                {
                    var steps = int.Parse(args[0]);
                    return chars => RotateLeft(chars, steps);
                }) ??
                Match(line, @"rotate right (\d+) step", args =>
                {
                    var steps = int.Parse(args[0]);
                    return chars => RotateRight(chars, steps);
                }) ??
                Match(line, @"rotate based on position of letter (\w)", args =>
                {
                    var chX = args[0][0];
                    return chars => RotateBasedOnPosition(chars, chX);
                }) ??
                Match(line, @"reverse positions (\d+) through (\d+)", args =>
                {
                    var startIndex = int.Parse(args[0]);
                    var endIndex = int.Parse(args[1]);
                    return chars => Reverse(chars, startIndex, endIndex);
                }) ??
                Match(line, @"move position (\d+) to position (\d+)", args =>
                {
                    var fromIndex = int.Parse(args[0]);
                    var toIndex = int.Parse(args[1]);
                    return chars => MovePosition(chars, fromIndex, toIndex);
                }) ??
                throw new Exception("Cannot parse " + line)
        ).ToArray();

        return chars =>
        {
            var charsArray = chars.ToArray();
            foreach (var step in steps)
            {
                step(charsArray);
            }

            return charsArray;
        };
    }

    /// <summary>
    /// Executes helper logic for Match.
    /// </summary>
    /// <param name="instructionLine">The instructionLine parameter.</param>
    /// <param name="pattern">The pattern parameter.</param>
    /// <param name="buildAction">The buildAction parameter.</param>
    /// <returns>Returns the computed value as <c>Action<char[]></c>.</returns>
    private static Action<char[]> Match(string instructionLine, string pattern, Func<string[], Action<char[]>> buildAction)
    {
        var match = Regex.Match(instructionLine, pattern);
        if (match.Success)
        {
            return buildAction(match.Groups.Cast<Group>().Skip(1).Select(group => group.Value).ToArray());
        }
        else
        {
            return null;
        }
    }

    /// <summary>
    /// Executes helper logic for Swap Position.
    /// </summary>
    /// <param name="chars">The chars parameter.</param>
    /// <param name="x">The x parameter.</param>
    /// <param name="y">The y parameter.</param>
    private static void SwapPosition(char[] chars, int x, int y)
    {
        (chars[x], chars[y]) = (chars[y], chars[x]);
    }

    /// <summary>
    /// Executes helper logic for Swap Letter.
    /// </summary>
    /// <param name="chars">The chars parameter.</param>
    /// <param name="chX">The chX parameter.</param>
    /// <param name="chY">The chY parameter.</param>
    private static void SwapLetter(char[] chars, char chX, char chY)
    {
        for (var i = 0; i < chars.Length; i++)
        {
            chars[i] = chars[i] == chX ? chY : chars[i] == chY ? chX : chars[i];
        }
    }

    /// <summary>
    /// Executes helper logic for Rotate Based On Position.
    /// </summary>
    /// <param name="chars">The chars parameter.</param>
    /// <param name="chX">The chX parameter.</param>
    private static void RotateBasedOnPosition(char[] chars, char chX)
    {
        var index = Array.IndexOf(chars, chX);
        RotateRight(chars, index >= 4 ? index + 2 : index + 1);
    }

    /// <summary>
    /// Executes helper logic for Rotate Left.
    /// </summary>
    /// <param name="chars">The chars parameter.</param>
    /// <param name="steps">The steps parameter.</param>
    private static void RotateLeft(char[] chars, int steps)
    {
        steps %= chars.Length;
        Reverse(chars, 0, steps - 1);
        Reverse(chars, steps, chars.Length - 1);
        Reverse(chars, 0, chars.Length - 1);
    }

    /// <summary>
    /// Executes helper logic for Rotate Right.
    /// </summary>
    /// <param name="chars">The chars parameter.</param>
    /// <param name="steps">The steps parameter.</param>
    private static void RotateRight(char[] chars, int steps)
    {
        steps %= chars.Length;
        Reverse(chars, 0, chars.Length - 1);
        Reverse(chars, 0, steps - 1);
        Reverse(chars, steps, chars.Length - 1);
    }

    /// <summary>
    /// Executes helper logic for Reverse.
    /// </summary>
    /// <param name="chars">The chars parameter.</param>
    /// <param name="x">The x parameter.</param>
    /// <param name="y">The y parameter.</param>
    private static void Reverse(char[] chars, int x, int y)
    {
        while (x < y)
        {
            (chars[x], chars[y]) = (chars[y], chars[x]);
            x++;
            y--;
        }
    }

    /// <summary>
    /// Moves position.
    /// </summary>
    /// <param name="chars">The chars parameter.</param>
    /// <param name="x">The x parameter.</param>
    /// <param name="y">The y parameter.</param>
    private static void MovePosition(char[] chars, int x, int y)
    {
        var direction = x < y ? 1 : -1;

        var movedChar = chars[x];
        for (var i = x + direction; i != y + direction; i += direction)
        {
            chars[i - direction] = chars[i];
        }

        chars[y] = movedChar;
    }
}




