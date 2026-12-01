using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2022.Challenges;

/// <summary>
/// Day 21 scenario: Monkey Math.
/// This class implements Advent of Code 2022 Day 21 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 21: Monkey Math")]
public class Day21MonkeyMath
{
    private static string PartOneExpectedResult => "41857219607906";

    private static string PartTwoExpectedResult => "3916936880448";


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2022", "Inputs", "Day21MonkeyMath-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>string</c>.</returns>
    private static string ExecutePartOne()
    {
        var output = Parse(Input, "root", false).Simplify().ToString();
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>string</c>.</returns>
    private static string ExecutePartTwo()
    {
        var equation = Parse(Input, "root", true) as Equation;

        while (equation.Left is not Var)
        {
            equation = Solve(equation);
        }


        var output = equation.Right.ToString();
        return output;
    }

    // One step in rearranging the equation to <variable> = <constant> form.
    // It is supposed that there is only one variable occurrence in the whole 
    // expression tree.
    /// <summary>
    /// Executes helper logic for Solve.
    /// </summary>
    /// <param name="equation">The equation parameter.</param>
    /// <returns>Returns the computed value as <c>Equation</c>.</returns>
    private static Equation Solve(Equation equation) =>
        equation.Left switch
        {
            Operation(Constant leftConstant, "+", IExpression rightExpression) => new Equation(rightExpression, new Operation(equation.Right, "-", leftConstant).Simplify()),
            Operation(Constant leftConstant, "*", IExpression rightExpression) => new Equation(rightExpression, new Operation(equation.Right, "/", leftConstant).Simplify()),
            Operation(IExpression leftExpression, "+", IExpression rightExpression) => new Equation(leftExpression, new Operation(equation.Right, "-", rightExpression).Simplify()),
            Operation(IExpression leftExpression, "-", IExpression rightExpression) => new Equation(leftExpression, new Operation(equation.Right, "+", rightExpression).Simplify()),
            Operation(IExpression leftExpression, "*", IExpression rightExpression) => new Equation(leftExpression, new Operation(equation.Right, "/", rightExpression).Simplify()),
            Operation(IExpression leftExpression, "/", IExpression rightExpression) => new Equation(leftExpression, new Operation(equation.Right, "*", rightExpression).Simplify()),
            Constant => new Equation(equation.Right, equation.Left),
            _ => equation
        };

    // parses the input including the special rules for part2 
    // and returns the expression with the specified name
    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="name">The name parameter.</param>
    /// <param name="part2">The part2 parameter.</param>
    /// <returns>Returns the computed value as <c>IExpression</c>.</returns>
    private static IExpression Parse(string input, string name, bool part2)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        var context = new Dictionary<string, string[]>();
        foreach (var line in input.Split("\n"))
        {
            var parts = line.Split(" ");
            context[parts[0].TrimEnd(':')] = parts.Skip(1).ToArray();
        }

        IExpression BuildExpr(string name)
        {
            var parts = context[name];
            if (part2)
            {
                if (name == "humn")
                {
                    return new Var("humn");
                }

                if (name == "root")
                {
                    return new Equation(BuildExpr(parts[0]), BuildExpr(parts[2]));
                }
            }

            return parts.Length == 1 ? new Constant(long.Parse(parts[0])) : new Operation(BuildExpr(parts[0]), parts[1], BuildExpr(parts[2]));
        }

        return BuildExpr(name);
    }

    private interface IExpression
    {
        IExpression Simplify();
    }

    private record Constant(long Value) : IExpression
    {
        public override string ToString() => Value.ToString();
        public IExpression Simplify() => this;
    }

    private record Var(string Name) : IExpression
    {
        public override string ToString() => Name;
        public IExpression Simplify() => this;
    }

    private record Equation(IExpression Left, IExpression Right) : IExpression
    {
        public override string ToString() => $"{Left} == {Right}";
        public IExpression Simplify() => new Equation(Left.Simplify(), Right.Simplify());
    }

    private record Operation(IExpression Left, string OperationSymbol, IExpression Right) : IExpression
    {
        public override string ToString() => $"({Left}) {OperationSymbol} ({Right})";

        public IExpression Simplify()
        {
            return (Left.Simplify(), op: OperationSymbol, Right.Simplify()) switch
            {
                (Constant leftConstant, "+", Constant rightConstant) => new Constant(leftConstant.Value + rightConstant.Value),
                (Constant leftConstant, "-", Constant rightConstant) => new Constant(leftConstant.Value - rightConstant.Value),
                (Constant leftConstant, "*", Constant rightConstant) => new Constant(leftConstant.Value * rightConstant.Value),
                (Constant leftConstant, "/", Constant rightConstant) => new Constant(leftConstant.Value / rightConstant.Value),
                (IExpression leftExpression, _, IExpression rightExpression) => new Operation(leftExpression, OperationSymbol, rightExpression),
            };
        }
    }
}




