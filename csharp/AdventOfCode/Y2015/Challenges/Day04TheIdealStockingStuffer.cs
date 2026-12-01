using System.Collections.Concurrent;
using System.ComponentModel;
using System.Security.Cryptography;
using System.Text;

namespace AdventOfCode.Y2015.Challenges;

/// <summary>
/// Day 4 scenario: find the smallest integer that, appended to the secret key, produces an MD5 hash with a required leading-zero prefix.
/// Part 1 uses five leading zeroes; Part 2 uses six leading zeroes.
/// </summary>
[DisplayName("Day 4: The Ideal Stocking Stuffer")]
public class Day04TheIdealStockingStuffer
{
    private static int PartOneExpectedResult => 346386;
    private static int PartTwoExpectedResult => 9958218;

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

    private static readonly string Input;

    static Day04TheIdealStockingStuffer()
    {
        Input = File.ReadAllText(Path.Combine("Y2015", "Inputs", "Day04TheIdealStockingStuffer-input.txt"), Encoding.UTF8);
    }

    /// <summary>
    /// Executes the solution for Part One of Day 4: The Ideal Stocking Stuffer.
    /// Determines the smallest integer that, when appended to the secret key,
    /// produces an MD5 hash with five leading zeroes.
    /// </summary>
    /// <returns>The smallest integer that satisfies the hash condition for five leading zeroes.</returns>
    private static int ExecutePartOne()
    {
        var output = FindFirst(Input, "00000");

        return output;
    }

    /// <summary>
    /// Executes the solution for Part Two of Day 4: The Ideal Stocking Stuffer.
    /// Determines the smallest integer that, when appended to the secret key,
    /// produces an MD5 hash with six leading zeroes.
    /// </summary>
    /// <returns>The smallest integer that satisfies the hash condition.</returns>
    private static int ExecutePartTwo()
    {
        var output = FindFirst(Input, "000000");

        return output;
    }

    /// <summary>
    /// Finds the smallest integer that, when appended to a given input string,
    /// produces an MD5 hash starting with the specified prefix.
    /// </summary>
    /// <param name="input">The base input string to which the integer is appended.</param>
    /// <param name="prefix">The required leading prefix for the MD5 hash.</param>
    /// <returns>The smallest integer that produces the desired MD5 hash.</returns>
    private static int FindFirst(string input, string prefix)
    {
        var queue = new ConcurrentQueue<int>();
        Parallel.ForEach(Numbers(), MD5.Create, (i, state, md5) =>
            {
                var hashBytes = md5.ComputeHash(Encoding.ASCII.GetBytes(input + i));
                var hash = string.Join("", hashBytes.Select(b => b.ToString("x2")));
                if (hash.StartsWith(prefix))
                {
                    queue.Enqueue(i);
                    state.Stop();
                }

                return md5;
            },
            md5 => md5.Dispose());

        return queue.Min();
    }

    /// <summary>
    /// Generates an infinite sequence of integers, starting from zero and incrementing by one with each iteration.
    /// Used to supply numbers for calculating hash values in the solution.
    /// </summary>
    /// <returns>An enumerable sequence of integers starting from zero.</returns>
    private static IEnumerable<int> Numbers()
    {
        for (var i = 0;; i++)
        {
            yield return i;
        }
    }
}