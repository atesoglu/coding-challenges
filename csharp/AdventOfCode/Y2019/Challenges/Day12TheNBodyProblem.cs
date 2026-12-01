using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2019.Challenges;

/// <summary>
/// Day 12 scenario: The N Body Problem.
/// This class implements Advent of Code 2019 Day 12 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 12: The N Body Problem")]
public class Day12TheNBodyProblem
{
    private static int PartOneExpectedResult => 6490;
    private static long PartTwoExpectedResult => 277068010964808;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2019", "Inputs", "Day12TheNBodyProblem-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = (
            from planet in Simulate(Input).ElementAt(999)
            let pot = planet.pos.Select(Math.Abs).Sum()
            let kin = planet.vel.Select(Math.Abs).Sum()
            select pot * kin
        ).Sum();
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var statesByDim = new long[3];
        for (var dim = 0; dim < 3; dim++)
        {
            var states = new HashSet<(int, int, int, int, int, int, int, int)>();
            foreach (var planets in Simulate(Input))
            {
                var state = (planets[0].pos[dim], planets[1].pos[dim], planets[2].pos[dim], planets[3].pos[dim], planets[0].vel[dim], planets[1].vel[dim], planets[2].vel[dim], planets[3].vel[dim]);
                if (states.Contains(state))
                {
                    break;
                }

                states.Add(state);
            }

            statesByDim[dim] = states.Count;
        }

        var output = Lcm(statesByDim[0], Lcm(statesByDim[1], statesByDim[2]));
        return output;
    }

    private static long Lcm(long left, long right) => left * right / Gcd(left, right);

    private static long Gcd(long left, long right) => right == 0 ? left : Gcd(right, left % right);

    /// <summary>
    /// Executes helper logic for Simulate.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<(int[] pos, int[] vel)[]></c>.</returns>
    private static IEnumerable<(int[] pos, int[] vel)[]> Simulate(string input)
    {
        var planets = (
            from line in input.Split("\n")
            let coordinateMatches = Regex.Matches(line, @"-?\d+")
            let pos = (from match in coordinateMatches select int.Parse(match.Value)).ToArray()
            let vel = new int[3]
            select (pos, vel)
        ).ToArray();

        while (true)
        {
            foreach (var planetA in planets)
            {
                foreach (var planetB in planets)
                {
                    for (var dim = 0; dim < 3; dim++)
                    {
                        planetA.vel[dim] += Math.Sign(planetB.pos[dim] - planetA.pos[dim]);
                    }
                }
            }

            foreach (var planet in planets)
            {
                for (var dim = 0; dim < 3; dim++)
                {
                    planet.pos[dim] += planet.vel[dim];
                }
            }

            yield return planets;
        }
    }
}




