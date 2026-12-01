using System.Collections.Concurrent;
using System.ComponentModel;
using System.Security.Cryptography;
using System.Text;

namespace AdventOfCode.Y2016.Challenges;

/// <summary>
/// Day 5 scenario: How About A Nice Game Of Chess.
/// This class implements Advent of Code 2016 Day 5 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 5: How About A Nice Game Of Chess")]
public class Day05HowAboutANiceGameOfChess
{
    private static string PartOneExpectedResult => "f97c354d";

    private static string PartTwoExpectedResult => "863dde27";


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2016", "Inputs", "Day05HowAboutANiceGameOfChess-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>string</c>.</returns>
    private static string ExecutePartOne()
    {
        var output = string.Join("", Hashes(Input).Select(hash => hash[5]).Take(8));
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>string</c>.</returns>
    private static string ExecutePartTwo()
    {
        var passwordChars = new char[8];
        var found = 0;
        foreach (var hash in Hashes(Input))
        {
            var idx = hash[5] - '0';
            if (0 <= idx && idx < 8 && passwordChars[idx] == 0)
            {
                passwordChars[idx] = hash[6];
                found++;
                if (found == 8)
                {
                    break;
                }
            }
        }

        var output = string.Join("", passwordChars);
        return output;
    }

    /// <summary>
    /// Executes helper logic for Hashes.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<string></c>.</returns>
    private static IEnumerable<string> Hashes(string input)
    {
        for (var i = 0; i < int.MaxValue; i++)
        {
            var queue = new ConcurrentQueue<(int i, byte[] hash)>();

            Parallel.ForEach(NumbersFrom(i), MD5.Create, (num, state, md5) =>
                {
                    var bytes = Encoding.ASCII.GetBytes(input + num);
                    var hash = md5.ComputeHash(bytes);

                    if (HasPrefix(hash))
                    {
                        queue.Enqueue((num, hash));
                        state.Stop();
                    }

                    return md5;
                },
                md5 => md5.Dispose() // clean up
            );

            if (queue.IsEmpty)
            {
                continue;
            }

            var item = queue.OrderBy(x => x.i).First();
            i = item.i;
            yield return HashToHex(item.hash);
        }
    }

    // Checks if the first 5 hex digits are zeros (20 bits)
    /// <summary>
    /// Executes helper logic for Has Prefix.
    /// </summary>
    /// <param name="hash">The hash parameter.</param>
    /// <returns>Returns the computed value as <c>bool</c>.</returns>
    private static bool HasPrefix(byte[] hash)
    {
        return hash[0] == 0 && hash[1] == 0 && (hash[2] & 0xF0) == 0;
    }

    // Convert a byte array to hex string only when needed
    /// <summary>
    /// Executes helper logic for Hash To Hex.
    /// </summary>
    /// <param name="hash">The hash parameter.</param>
    /// <returns>Returns the computed value as <c>string</c>.</returns>
    private static string HashToHex(byte[] hash)
    {
        var builder = new StringBuilder(hash.Length * 2);
        foreach (var b in hash)
            builder.Append(b.ToString("x2"));
        return builder.ToString();
    }

    // Infinite sequence generator
    /// <summary>
    /// Executes helper logic for Numbers From.
    /// </summary>
    /// <param name="start">The start parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<int></c>.</returns>
    private static IEnumerable<int> NumbersFrom(int start)
    {
        for (var i = start;; i++)
            yield return i;
    }
}




