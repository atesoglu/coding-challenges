using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2021.Challenges;

/// <summary>
/// Day 18 scenario: Snailfish.
/// This class implements Advent of Code 2021 Day 18 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 18: Snailfish")]
public class Day18Snailfish
{
    private static int PartOneExpectedResult => 3763;
    private static int PartTwoExpectedResult => 4664;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2021", "Inputs", "Day18Snailfish-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var output = Input.Split("\n").Select(ParseNumber).Aggregate(
            new Number(),
            (acc, number) => !acc.Any() ? number : Sum(acc, number),
            Magnitude
        );
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var numbers = Input.Split("\n").Select(ParseNumber).ToArray();
        var output = (
            from i in Enumerable.Range(0, numbers.Length)
            from j in Enumerable.Range(0, numbers.Length)
            where i != j
            select Magnitude(Sum(numbers[i], numbers[j]))
        ).Max();
        return output;
    }

    /// <summary>
    /// Executes helper logic for Magnitude.
    /// </summary>
    /// <param name="number">The number parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long Magnitude(Number number)
    {
        var tokenIndex = 0; // we will process the number tokenwise

        long ComputeRecursive()
        {
            var token = number[tokenIndex++];
            if (token.Kind == TokenKind.Digit)
            {
                // just the number
                return token.Value;
            }
            else
            {
                // take left and right side of the pair
                var left = ComputeRecursive();
                var right = ComputeRecursive();
                tokenIndex++; // don't forget to eat the closing parenthesis
                return 3 * left + 2 * right;
            }
        }

        return ComputeRecursive();
    }


    // just wrap A and B in a new 'number' and reduce:
    private static Number Sum(Number numberA, Number numberB) => Reduce(Number.Pair(numberA, numberB));

    /// <summary>
    /// Executes helper logic for Reduce.
    /// </summary>
    /// <param name="number">The number parameter.</param>
    /// <returns>Returns the computed value as <c>Number</c>.</returns>
    private static Number Reduce(Number number)
    {
        while (Explode(number) || Split(number))
        {
            ; // repeat until we cannot explod or split anymore
        }

        return number;
    }

    /// <summary>
    /// Executes helper logic for Explode.
    /// </summary>
    /// <param name="number">The number parameter.</param>
    /// <returns>Returns the computed value as <c>bool</c>.</returns>
    private static bool Explode(Number number)
    {
        // exploding means we need to find the first pair in the number 
        // that is embedded in 4 other pairs and get rid of it:
        var depth = 0;
        for (var i = 0; i < number.Count; i++)
        {
            if (number[i].Kind == TokenKind.Open)
            {
                depth++;
                if (depth == 5)
                {
                    // we are deep enough, let's to the reduce part

                    // find the digit to the left (if any) and increase:
                    for (var j = i - 1; j >= 0; j--)
                    {
                        if (number[j].Kind == TokenKind.Digit)
                        {
                            number[j] = number[j] with { Value = number[j].Value + number[i + 1].Value };
                            break;
                        }
                    }

                    // find the digit to the right (if any) and increase:
                    for (var j = i + 3; j < number.Count; j++)
                    {
                        if (number[j].Kind == TokenKind.Digit)
                        {
                            number[j] = number[j] with { Value = number[j].Value + number[i + 2].Value };
                            break;
                        }
                    }

                    // replace [a b] with 0:
                    number.RemoveRange(i, 4);
                    number.Insert(i, new Token(TokenKind.Digit, 0));

                    // successful reduce:
                    return true;
                }
            }
            else if (number[i].Kind == TokenKind.Close)
            {
                depth--;
            }
        }

        // couldn't reduce:
        return false;
    }

    /// <summary>
    /// Executes helper logic for Split.
    /// </summary>
    /// <param name="number">The number parameter.</param>
    /// <returns>Returns the computed value as <c>bool</c>.</returns>
    private static bool Split(Number number)
    {
        // spliting means we neeed to find a token with a high value and make a pair out of it:
        for (var i = 0; i < number.Count; i++)
        {
            if (number[i].Value >= 10)
            {
                var value = number[i].Value;
                number.RemoveRange(i, 1);
                number.InsertRange(i, Number.Pair(Number.Digit(value / 2), Number.Digit((value + 1) / 2)));

                // successful split:
                return true;
            }
        }

        // couldn't split:
        return false;
    }

    // tokenize the input to a list of '[' ']' and digit tokens
    /// <summary>
    /// Parses number.
    /// </summary>
    /// <param name="text">The text parameter.</param>
    /// <returns>Returns the computed value as <c>Number</c>.</returns>
    private static Number ParseNumber(string text)
    {
        var tokens = new Number();
        var pendingDigits = "";
        foreach (var ch in text)
        {
            if (ch >= '0' && ch <= '9')
            {
                pendingDigits += ch;
            }
            else
            {
                if (pendingDigits != "")
                {
                    tokens.Add(new Token(TokenKind.Digit, int.Parse(pendingDigits)));
                    pendingDigits = "";
                }

                if (ch == '[')
                {
                    tokens.Add(new Token(TokenKind.Open));
                }
                else if (ch == ']')
                {
                    tokens.Add(new Token(TokenKind.Close));
                }
            }
        }

        if (pendingDigits != "")
        {
            tokens.Add(new Token(TokenKind.Digit, int.Parse(pendingDigits)));
            pendingDigits = "";
        }

        return tokens;
    }
}

// we will work with a list of tokens directly
internal enum TokenKind
{
    Open,
    Close,
    Digit
}

internal record Token(TokenKind Kind, int Value = 0);

internal class Number : List<Token>
{
    public static Number Digit(int value) =>
        new Number()
        {
            new Token(TokenKind.Digit, value)
        };

    public static Number Pair(Number left, Number right)
    {
        var number = new Number { new Token(TokenKind.Open) };
        number.AddRange(left);
        number.AddRange(right);
        number.Add(new Token(TokenKind.Close));
        return number;
    }
};




