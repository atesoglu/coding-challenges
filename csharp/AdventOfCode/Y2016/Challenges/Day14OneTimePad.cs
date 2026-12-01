using System.Collections.Concurrent;
using System.ComponentModel;
using System.Security.Cryptography;
using System.Text;

namespace AdventOfCode.Y2016.Challenges;

/// <summary>
/// Day 14 scenario: One Time Pad.
/// This class implements Advent of Code 2016 Day 14 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 14: One Time Pad")]
public class Day14OneTimePad
{
    private static int PartOneExpectedResult => 35186;
    private static int PartTwoExpectedResult => 22429;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2016", "Inputs", "Day14OneTimePad-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Solve(Hashes(Input, 0));
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Solve(Hashes(Input, 2016));
        return output;
    }


    /// <summary>
    /// Executes helper logic for Solve.
    /// </summary>
    /// <param name="hashes">The hashes parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int Solve(IEnumerable<string> hashes)
    {
        var found = 0;
        var queuedQuintuplesByHexDigit = Enumerable.Range(0, 16).Select(_ => new Queue<int>()).ToArray();
        var result = 0;
        var hashQueue = new Queue<string>();
        var currentIndex = 0;
        var scannedIndex = 0;
        foreach (var scannedHash in hashes)
        {
            hashQueue.Enqueue(scannedHash);

            for (var i = 0; i < scannedHash.Length - 5; i++)
            {
                if (scannedHash[i] == scannedHash[i + 1] &&
                    scannedHash[i + 1] == scannedHash[i + 2] &&
                    scannedHash[i + 2] == scannedHash[i + 3] &&
                    scannedHash[i + 3] == scannedHash[i + 4]
                   )
                {
                    var hexDigitIndex = scannedHash[i] <= '9' ? scannedHash[i] - '0' : scannedHash[i] - 'a' + 10;
                    queuedQuintuplesByHexDigit[hexDigitIndex].Enqueue(scannedIndex);
                }
            }

            scannedIndex++;

            if (hashQueue.Count == 1001)
            {
                var hash = hashQueue.Dequeue();
                for (var i = 0; i < hash.Length - 2; i++)
                {
                    if (hash[i] == hash[i + 1] && hash[i + 2] == hash[i + 1])
                    {
                        var tripletHexDigitIndex = hash[i] <= '9' ? hash[i] - '0' : hash[i] - 'a' + 10;
                        var quintupleQueue = queuedQuintuplesByHexDigit[tripletHexDigitIndex];
                        while (quintupleQueue.Any() && quintupleQueue.First() <= currentIndex)
                        {
                            quintupleQueue.Dequeue();
                        }

                        if (quintupleQueue.Any() && quintupleQueue.First() - currentIndex <= 1000)
                        {
                            found++;
                            result = currentIndex;
                            if (found == 64)
                            {
                                return result;
                            }
                        }

                        break;
                    }
                }

                currentIndex++;
            }
        }

        throw new Exception();
    }

    /// <summary>
    /// Executes helper logic for Hashes.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="rehash">The rehash parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<string></c>.</returns>
    private static IEnumerable<string> Hashes(string input, int rehash)
    {
        for (var batchStartIndex = 0; batchStartIndex < int.MaxValue; batchStartIndex++)
        {
            var hashedBatch = new ConcurrentQueue<(int index, string hash)>();

            Parallel.ForEach(
                Enumerable.Range(batchStartIndex, 1000),
                () => MD5.Create(),
                (index, state, md5) =>
                {
                    var hexEncodedBytes = new byte[32];
                    var byteToHex = new[] { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9', 'a', 'b', 'c', 'd', 'e', 'f' };

                    var hash = md5.ComputeHash(Encoding.ASCII.GetBytes(input + index));

                    for (var rehashRound = 0; rehashRound < rehash; rehashRound++)
                    {
                        for (var byteIndex = 0; byteIndex < 16; byteIndex++)
                        {
                            hexEncodedBytes[2 * byteIndex] = (byte)byteToHex[(hash[byteIndex] >> 4) & 15];
                            hexEncodedBytes[2 * byteIndex + 1] = (byte)byteToHex[hash[byteIndex] & 15];
                        }

                        hash = md5.ComputeHash(hexEncodedBytes);
                    }

                    hashedBatch.Enqueue((index, string.Join("", hash.Select(value => value.ToString("x2")))));
                    return md5;
                },
                (_) => { }
            );
            foreach (var item in hashedBatch.OrderBy(entry => entry.index))
            {
                batchStartIndex = item.index;
                yield return item.hash;
            }
        }
    }
}




