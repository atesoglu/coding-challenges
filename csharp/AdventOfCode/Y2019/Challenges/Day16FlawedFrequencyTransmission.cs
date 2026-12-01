using System.ComponentModel;
using System.Numerics;
using System.Text;

namespace AdventOfCode.Y2019.Challenges;

/// <summary>
/// Day 16 scenario: Flawed Frequency Transmission.
/// This class implements Advent of Code 2019 Day 16 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 16: Flawed Frequency Transmission")]
public class Day16FlawedFrequencyTransmission
{
    private static string PartOneExpectedResult => "96136976";

    private static string PartTwoExpectedResult => "85600369";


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2019", "Inputs", "Day16FlawedFrequencyTransmission-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>string</c>.</returns>
    private static string ExecutePartOne()
    {
        int[] Fft(int[] digits)
        {
            IEnumerable<int> Pattern(int digitIndex)
            {
                var repeatCount = digitIndex + 1;
                while (true)
                {
                    foreach (var item in new[] { 0, 1, 0, -1 })
                    {
                        for (var repeat = 0; repeat < repeatCount; repeat++)
                        {
                            yield return item;
                        }
                    }
                }
            }

            return (
                from i in Enumerable.Range(0, digits.Length)
                let pattern = Pattern(i).Skip(1)
                let dotProduct = (from pair in digits.Zip(pattern) select pair.First * pair.Second).Sum()
                select Math.Abs(dotProduct) % 10
            ).ToArray();
        }

        var digits = Input.Select(digitChar => int.Parse(digitChar.ToString())).ToArray();

        for (var i = 0; i < 100; i++)
        {
            digits = Fft(digits);
        }

        var output = string.Join("", digits.Take(8));
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>string</c>.</returns>
    private static string ExecutePartTwo()
    {
/*
        Let's introduce the following matrix:
        FFT = [
        1,  0, -1,  0,  1,  0, -1,  0, ...
        0,  1,  1,  0,  0, -1, -1,  0, ...
        0,  0,  1,  1,  1,  0,  0,  0, ...
        0,  0,  0,  1,  1,  1,  1,  0, ...
        0,  0,  0,  0,  1,  1,  1,  1, ...
        0,  0,  0,  0,  0,  1,  1,  1, ...
        0,  0,  0,  0,  0,  0,  1,  1, ...
        0,  0,  0,  0,  0,  0,  0,  1, ...
        ...
        ]

        A single FFT step of the data stored in vector x is just a matrix multiplication FFT . x
        We get repeated FFT steps with multiplying with the proper power of FFT: FFT^2, FFT^3, ... FFT^100.

        Looking at the FFT matrix, we notice that the bottom right corner is always an upper triangular filled with 1s:
        A = [
        1, 1, 1, 1, ...
        0, 1, 1, 1, ...
        0, 0, 1, 1, ...
        0, 0, 0, 1, ...
        ....
        ]
        The problem asks for output components that correspond to multiplication with rows in this area.

        Examining A's powers reveal that the the first row can be:
        the numbers from 1-n,
        A^2 = [
        1, 2, 3, 4, ...
        0, 1, 2, 3, ...
        0, 0, 1, 3, ...
        0, 0, 0, 1, ...
        ....
        ]
        the sum of numbers from 1-n
        A^3 = [
        1, 3, 6, 10, ...
        0, 1, 3, 6, ...
        0, 0, 1, 3, ...
        0, 0, 0, 1, ...
        ....
        ]
        the sum of the sum of numbers from 1-n
        A^4 = [
        1, 4, 10, 20, ...
        0, 1,  4, 10, ...
        0, 0,  1,  4, ...
        0, 0,  0,  1, ...
        ....
        ]
        etc.
        And we get the second, third... rows with shifting the previous one.

        Using the properties of binomial coefficients we get that the items of the first row of A^k are
        (A^k)_1_j = choose(j - 1 + k - 1, k - 1)

        see https://math.stackexchange.com/questions/234304/sum-of-the-sum-of-the-sum-of-the-first-n-natural-numbers

        and we can compute the items from left to right with
        choose(m + 1, n) = choose(m, n) * (m + 1) / (m + 1 - n)

        specifically
        (A^k)_1_(j + 1) =
        choose(j + k - 1, k - 1) =
        choose(j - 1 + k - 1, k - 1) * (j + k - 1) / j =
        (A^k)_1_j * (j + k - 1) / j

        let B = A^100 and so k - 1 = 99.
        B_1_(j + 1) = B_1_j * (j + 99) / j
        and
        B_i_j = B_1_(j - i + 1)

        we need to compute [B]_{1..7} * xs % 10, where xs is the digits of input repeated 10000 times shifted with t
        */

        var inputDigits = Input.Select(digitChar => int.Parse(digitChar.ToString())).ToArray();
        var result = "";

        var messageOffset = int.Parse(Input.Substring(0, 7));
        var outputLength = 8;
        var suffixLength = Input.Length * 10000 - messageOffset;

        var coefficientMod10 = new int[suffixLength + 1];
        var coefficient = new BigInteger(1);
        for (var column = 1; column <= suffixLength; column++)
        {
            coefficientMod10[column] = (int)(coefficient % 10);
            coefficient = coefficient * (column + 99) / column;
        }

        for (var row = 1; row <= outputLength; row++)
        {
            var digitSum = 0;
            for (var column = row; column <= suffixLength; column++)
            {
                var signalDigit = inputDigits[(messageOffset + column - 1) % Input.Length];
                digitSum += signalDigit * coefficientMod10[column - row + 1];
            }

            result += (digitSum % 10).ToString();
        }

        var output = result;
        return output;
    }
}


