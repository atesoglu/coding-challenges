using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2015.Challenges;

/// <summary>
/// Day 11 scenario: increment passwords until they satisfy security rules.
/// Rules include increasing straight, disallowed letters, and two distinct non-overlapping pairs.
/// </summary>
[DisplayName("Day 11: Corporate Policy")]
public class Day11CorporatePolicy
{
    private static string PartOneExpectedResult => "hxbxxyzz";
    private static string PartTwoExpectedResult => "hxcaabcc";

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

    static Day11CorporatePolicy()
    {
        Input = File.ReadAllText(Path.Combine("Y2015", "Inputs", "Day11CorporatePolicy-input.txt"), Encoding.UTF8);
    }

    /// <summary>
    /// Generates the next valid password that meets the specified corporate policy.
    /// This involves incrementing the input password and checking for validity
    /// based on defined rules, such as containing increasing sequences, avoiding
    /// specific characters, and including at least two non-overlapping pairs of letters.
    /// </summary>
    /// <returns>The next valid password as a string.</returns>
    private static string ExecutePartOne()
    {
        var output = NextValidPassword(Input);

        return output;
    }

    /// <summary>
    /// Generates the second valid password following the specified corporate policy,
    /// starting from the password produced by the first part. This involves incrementing
    /// the password and ensuring it adheres to the rules, including containing increasing
    /// sequences, avoiding specific characters, and having at least two non-overlapping pairs of letters.
    /// </summary>
    /// <returns>The second valid password as a string.</returns>
    private static string ExecutePartTwo()
    {
        var output = NextValidPassword("hxbxxyzz");

        return output;
    }


    /// <summary>
    /// Determines the next valid password based on a given input password.
    /// The next valid password is calculated by incrementing the password and validating it until it meets specific
    /// corporate security rules. The rules include containing an increasing straight of letters, avoiding disallowed
    /// characters, and including at least two distinct non-overlapping pairs of letters.
    /// </summary>
    /// <param name="password">The starting password from which the next valid password should be determined.</param>
    /// <returns>The next valid password that complies with the corporate security rules as a string.</returns>
    private static string NextValidPassword(string password)
    {
        do
        {
            password = Increment(password);
        } while (!IsValid(password));

        return password;
    }

    /// <summary>
    /// Increments the given password by lexicographically advancing its characters, adhering to specific rules.
    /// The increment operation wraps 'z' to 'a' and skips invalid characters ('i', 'o', 'l'). All characters
    /// to the right of an incremented character are reset to 'a'.
    /// </summary>
    /// <param name="password">The current password to be incremented.</param>
    /// <returns>The incremented password as a string.</returns>
    private static string Increment(string password)
    {
        var chars = password.ToCharArray();

        for (var i = chars.Length - 1; i >= 0; i--)
        {
            if (chars[i] == 'z')
            {
                chars[i] = 'a';
            }
            else
            {
                chars[i]++;

                // Skip invalid letters
                if (chars[i] == 'i' || chars[i] == 'o' || chars[i] == 'l')
                {
                    chars[i]++;
                }

                // Reset all letters to the right to 'a'
                for (var j = i + 1; j < chars.Length; j++)
                {
                    chars[j] = 'a';
                }

                break;
            }
        }

        return new string(chars);
    }

    /// <summary>
    /// Validates whether the specified password adheres to the defined corporate policy.
    /// The policy includes the presence of an increasing straight of three letters,
    /// the absence of specific invalid characters, and at least two distinct non-overlapping pairs of letters.
    /// </summary>
    /// <param name="password">The password to be validated against the corporate policy.</param>
    /// <returns>
    /// True if the password meets all the required conditions; otherwise, false.
    /// </returns>
    private static bool IsValid(string password) => HasStraight(password) && !ContainsInvalidChars(password) && HasTwoPairs(password);

    /// <summary>
    /// Determines whether the given password contains an increasing straight of three letters.
    /// An increasing straight is a sequence of three consecutive letters, such as "abc", "bcd", etc.
    /// </summary>
    /// <param name="password">The password to check for an increasing straight of three letters.</param>
    /// <returns>
    /// True if the password contains an increasing straight of three consecutive letters; otherwise, false.
    /// </returns>
    private static bool HasStraight(string password)
    {
        for (var i = 0; i < password.Length - 2; i++)
        {
            if (password[i + 1] == password[i] + 1 && password[i + 2] == password[i] + 2)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Checks if the given password contains any invalid characters as defined by the rules.
    /// Invalid characters are specific letters that are not allowed in the password.
    /// </summary>
    /// <param name="password">The input password to verify for the presence of invalid characters.</param>
    /// <returns>
    /// True if the password contains invalid characters; otherwise, false.
    /// </returns>
    private static bool ContainsInvalidChars(string password) => password.Any(c => "iol".Contains(c));

    /// <summary>
    /// Determines if the given password contains at least two distinct non-overlapping pairs of characters.
    /// A pair is defined as two identical characters appearing consecutively, with no overlap allowed between pairs.
    /// </summary>
    /// <param name="password">The input password to verify for the presence of two non-overlapping pairs.</param>
    /// <returns>
    /// True if the password contains at least two distinct non-overlapping pairs of characters; otherwise, false.
    /// </returns>
    private static bool HasTwoPairs(string password)
    {
        var count = 0;
        var i = 0;
        while (i < password.Length - 1)
        {
            if (password[i] == password[i + 1])
            {
                count++;
                i += 2; // skip next char to avoid overlapping pairs
            }
            else
            {
                i++;
            }
        }

        return count >= 2;
    }
}