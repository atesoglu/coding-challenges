using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2018.Challenges;

/// <summary>
/// Day 13 scenario: Mine Cart Madness.
/// This class implements Advent of Code 2018 Day 13 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 13: Mine Cart Madness")]
public class Day13MineCartMadness
{
    private static string PartOneExpectedResult => "41,22";

    private static string PartTwoExpectedResult => "84,90";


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2018", "Inputs", "Day13MineCartMadness-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>string</c>.</returns>
    private static string ExecutePartOne()
    {
        var (mat, carts) = Parse(Input);
        string output;

        while (true)
        {
            (var crashedCarts, carts) = Step(mat, carts);
            if (crashedCarts.Any())
            {
                var first = crashedCarts.OrderBy(c => c.Pos.irow).ThenBy(c => c.Pos.icol).First();
                output = Tsto(first);

                break;
            }
        }

        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>string</c>.</returns>
    private static string ExecutePartTwo()
    {
        var (mat, carts) = Parse(Input);

        while (carts.Count > 1)
        {
            var (_, remainingCarts) = Step(mat, carts);
            carts = remainingCarts;
        }

        var output = Tsto(carts[0]);
        return output;
    }

    private static string Tsto(Cart cart) => $"{cart.Pos.icol},{cart.Pos.irow}";

    /// <summary>
    /// Executes helper logic for Step.
    /// </summary>
    /// <param name="mat">The mat parameter.</param>
    /// <param name="carts">The carts parameter.</param>
    /// <returns>Returns the computed value as <c>(List<Cart> crashed, List<Cart> remainingCarts)</c>.</returns>
    private static (List<Cart> crashed, List<Cart> remainingCarts) Step(string[] mat, List<Cart> carts)
    {
        var crashed = new HashSet<Cart>();
        var remaining = carts.ToList();

        foreach (var cart in carts.OrderBy(c => c.Pos.irow).ThenBy(c => c.Pos.icol))
        {
            if (crashed.Contains(cart)) continue;

            // Move the cart
            cart.Pos = (cart.Pos.irow + cart.Drow, cart.Pos.icol + cart.Dcol);

            // Check bounds
            if (cart.Pos.irow < 0 || cart.Pos.irow >= mat.Length ||
                cart.Pos.icol < 0 || cart.Pos.icol >= mat[cart.Pos.irow].Length)
                throw new Exception($"Cart went out of bounds at {cart.Pos.irow},{cart.Pos.icol}");

            // Check for collisions
            var collided = remaining.FirstOrDefault(c => c != cart && c.Pos == cart.Pos);
            if (collided != null)
            {
                crashed.Add(cart);
                crashed.Add(collided);
                remaining.Remove(cart);
                remaining.Remove(collided);
                continue;
            }

            // Update cart direction based on track
            var track = mat[cart.Pos.irow][cart.Pos.icol];
            switch (track)
            {
                case '\\':
                    if (cart.Dcol != 0)
                        cart.Rotate(Dir.Right);
                    else
                        cart.Rotate(Dir.Left);
                    break;
                case '/':
                    if (cart.Dcol != 0)
                        cart.Rotate(Dir.Left);
                    else
                        cart.Rotate(Dir.Right);
                    break;
                case '+':
                    cart.Turn();
                    break;
            }
        }

        return (crashed.ToList(), remaining);
    }

    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>(string[] mat, List<Cart> carts)</c>.</returns>
    private static (string[] mat, List<Cart> carts) Parse(string input)
    {
        var mat = input.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
        var carts = new List<Cart>();

        for (var irow = 0; irow < mat.Length; irow++)
        {
            for (var icol = 0; icol < mat[irow].Length; icol++)
            {
                var trackChar = mat[irow][icol];
                switch (trackChar)
                {
                    case '^': carts.Add(new Cart { Pos = (irow, icol), Drow = -1, Dcol = 0 }); break;
                    case 'v': carts.Add(new Cart { Pos = (irow, icol), Drow = 1, Dcol = 0 }); break;
                    case '<': carts.Add(new Cart { Pos = (irow, icol), Drow = 0, Dcol = -1 }); break;
                    case '>': carts.Add(new Cart { Pos = (irow, icol), Drow = 0, Dcol = 1 }); break;
                }
            }
        }

        return (mat, carts);
    }
}

internal enum Dir
{
    Left,
    Forward,
    Right
}

internal class Cart
{
    public (int irow, int icol) Pos;
    public int Drow;
    public int Dcol;
    private Dir _nextTurn = Dir.Left;

    public void Rotate(Dir dir)
    {
        (Drow, Dcol) = dir switch
        {
            Dir.Left => (-Dcol, drow: Drow),
            Dir.Right => (dcol: Dcol, -Drow),
            Dir.Forward => (drow: Drow, dcol: Dcol),
            _ => throw new ArgumentException()
        };
    }

    public void Turn()
    {
        Rotate(_nextTurn);
        _nextTurn = (Dir)(((int)_nextTurn + 1) % 3);
    }
}




