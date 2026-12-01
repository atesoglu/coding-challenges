using System.ComponentModel;
using System.Numerics;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2019.Challenges;

/// <summary>
/// Day 22 scenario: Slam Shuffle.
/// This class implements Advent of Code 2019 Day 22 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 22: Slam Shuffle")]
public class Day22SlamShuffle
{
    private static int PartOneExpectedResult => 8191;

    private static BigInteger PartTwoExpectedResult => 1644352419829;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2019", "Inputs", "Day22SlamShuffle-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>BigInteger</c>.</returns>
    private static BigInteger ExecutePartOne()
    {
        var deckSize = 10007;
        var repetitions = 1;
        var (multiplier, offset) = Parse(Input, deckSize, repetitions);

        var output = Mod(multiplier * 2019 + offset, deckSize);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>BigInteger</c>.</returns>
    private static BigInteger ExecutePartTwo()
    {
        var deckSize = 119315717514047;
        var repetitions = 101741582076661;
        var (multiplier, offset) = Parse(Input, deckSize, repetitions);

        var output = Mod(ModInv(multiplier, deckSize) * (2020 - offset), deckSize);
        return output;
    }

    private static BigInteger Mod(BigInteger value, BigInteger modulus) => (value % modulus + modulus) % modulus;

    private static BigInteger ModInv(BigInteger value, BigInteger modulus) => BigInteger.ModPow(value, modulus - 2, modulus);

    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="deckSize">The deckSize parameter.</param>
    /// <param name="repetitions">The repetitions parameter.</param>
    /// <returns>Returns the computed value as <c>(BigInteger multiplier, BigInteger offset)</c>.</returns>
    private static (BigInteger multiplier, BigInteger offset) Parse(string input, long deckSize, long repetitions)
    {
        var multiplier = new BigInteger(1);
        var offset = new BigInteger(0);

        foreach (var line in input.Split('\n'))
        {
            if (line.Contains("into new stack"))
            {
                multiplier = -multiplier;
                offset = deckSize - offset - 1;
            }
            else if (line.Contains("cut"))
            {
                var cutValue = long.Parse(Regex.Match(line, @"-?\d+").Value);
                offset = deckSize + offset - cutValue;
            }
            else if (line.Contains("increment"))
            {
                var increment = long.Parse(Regex.Match(line, @"-?\d+").Value);
                multiplier *= increment;
                offset *= increment;
            }
            else
            {
                throw new Exception();
            }
        }

        var finalMultiplier = BigInteger.One;
        var finalOffset = BigInteger.Zero;

        // finalMultiplier = multiplier^repetitions
        finalMultiplier = BigInteger.ModPow(multiplier, repetitions, deckSize);
        // finalOffset = offset * (1 + multiplier + multiplier^2 + ... multiplier^repetitions)
        finalOffset = offset * (BigInteger.ModPow(multiplier, repetitions, deckSize) - 1) * ModInv(multiplier - 1, deckSize) % deckSize;

        return (finalMultiplier, finalOffset);
    }
}




