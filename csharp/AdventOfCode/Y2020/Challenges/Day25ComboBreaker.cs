using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2020.Challenges;

/// <summary>
/// Day 25 scenario: Combo Breaker.
/// This class implements Advent of Code 2020 Day 25 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 25: Combo Breaker")]
public class Day25ComboBreaker
{
    private static int PartOneExpectedResult => 1478097;


    [Fact]
    public void VerifyPartOneResult()
    {
        var actual = ExecutePartOne();
        Assert.Equal(PartOneExpectedResult, actual);
    }

    //------------------------------------- Solution -------------------------------------//

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2020", "Inputs", "Day25ComboBreaker-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
// https://en.wikipedia.org/wiki/Diffie%E2%80%93Hellman_key_exchange
        var numbers = Input.Split("\n").Select(int.Parse).ToArray();
        var mod = 20201227;
        var pow = 0;
        var subj = 7L;
        var num = subj;
        while (num != numbers[0] && num != numbers[1])
        {
            num = num * subj % mod;
            pow++;
        }

        subj = num == numbers[0] ? numbers[1] : numbers[0];
        num = subj;
        while (pow > 0)
        {
            num = num * subj % mod;
            pow--;
        }

        var output = num;
        return output;
    }
}


