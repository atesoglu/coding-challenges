using System.ComponentModel;
using System.Security.Cryptography;
using System.Text;

namespace AdventOfCode.Y2016.Challenges;

/// <summary>
/// Day 17 scenario: Two Steps Forward.
/// This class implements Advent of Code 2016 Day 17 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 17: Two Steps Forward")]
public class Day17TwoStepsForward
{
    private static string PartOneExpectedResult => "DDRUDLRRRD";
    private static int PartTwoExpectedResult => 398;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2016", "Inputs", "Day17TwoStepsForward-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>string</c>.</returns>
    private static string ExecutePartOne()
    {
        var output = Routes(Input).First();
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Routes(Input).Last().Length;
        return output;
    }


    /// <summary>
    /// Executes helper logic for Routes.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<string></c>.</returns>
    private static IEnumerable<string> Routes(string input)
    {
        var queue = new Queue<(string path, int irow, int icol)>();
        queue.Enqueue(("", 0, 0));

        while (queue.Any())
        {
            var state = queue.Dequeue();

            if (state.icol == 3 && state.irow == 3)
            {
                yield return state.path;
            }
            else
            {
                var doors = DoorState(input + state.path);

                if (doors.down && state.irow < 3)
                {
                    queue.Enqueue((state.path + "D", state.irow + 1, state.icol));
                }

                if (doors.up && state.irow > 0)
                {
                    queue.Enqueue((state.path + "U", state.irow - 1, state.icol));
                }

                if (doors.left && state.icol > 0)
                {
                    queue.Enqueue((state.path + "L", state.irow, state.icol - 1));
                }

                if (doors.right && state.icol < 3)
                {
                    queue.Enqueue((state.path + "R", state.irow, state.icol + 1));
                }
            }
        }
    }

    /// <summary>
    /// Executes helper logic for Door State.
    /// </summary>
    /// <param name="path">The path parameter.</param>
    /// <returns>Returns the computed value as <c>(bool up, bool down, bool left, bool right)</c>.</returns>
    private static (bool up, bool down, bool left, bool right) DoorState(string path)
    {
        var md5 = MD5.Create();
        var hash = md5.ComputeHash(Encoding.ASCII.GetBytes(path));
        var hashText = string.Join("", hash.Select(byteValue => byteValue.ToString("x2")));
        return (hashText[0] > 'a', hashText[1] > 'a', hashText[2] > 'a', hashText[3] > 'a');
    }
}




