using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2023.Challenges;

/// <summary>
/// Day 24 scenario: Never Tell Me The Odds.
/// This class implements Advent of Code 2023 Day 24 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 24: Never Tell Me The Odds")]
public class Day24NeverTellMeTheOdds
{
    private static int PartOneExpectedResult => 25433;

    private static decimal PartTwoExpectedResult => 885093461440405;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2023", "Inputs", "Day24NeverTellMeTheOdds-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var particles = Project(ParseParticles(Input), vector => (vector.X0, vector.X1));

        var inRange = (decimal coordinate) => 2e14m <= coordinate && coordinate <= 4e14m;

        var inFuture = (Particle2 particle, Vec2 pos) =>
            Math.Sign(pos.X0 - particle.Pos.X0) == Math.Sign(particle.Vel.X0);

        var intersectionCount = 0;
        for (var i = 0; i < particles.Length; i++)
        {
            for (var j = i + 1; j < particles.Length; j++)
            {
                var intersection = Intersection(particles[i], particles[j]);
                if (intersection != null &&
                    inRange(intersection.X0) &&
                    inRange(intersection.X1) &&
                    inFuture(particles[i], intersection) &&
                    inFuture(particles[j], intersection)
                   )
                {
                    intersectionCount++;
                }
            }
        }

        var output = intersectionCount;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>decimal</c>.</returns>
    private static decimal ExecutePartTwo()
    {
        var particles = ParseParticles(Input);
        var stoneXy = Solve2D(Project(particles, vector => (vector.X0, vector.X1)));
        var stoneXz = Solve2D(Project(particles, vector => (vector.X0, vector.X2)));

        var output = Math.Round(stoneXy.X0 + stoneXy.X1 + stoneXz.X1);
        return output;
    }

    /// <summary>
    /// Executes helper logic for Solve2 D.
    /// </summary>
    /// <param name="particles">The particles parameter.</param>
    /// <returns>Returns the computed value as <c>Vec2</c>.</returns>
    private static Vec2 Solve2D(Particle2[] particles)
    {
        // We try to guess the speed of our stone (a for loop), then supposing 
        // that it is the right velocity we create a new reference frame that 
        // moves with that speed. The stone doesn't move in this frame, it has 
        // some fixed unknown coordinates. Now transform each particle into 
        // this reference frame as well. Since the stone is not moving, if we 
        // properly guessed the speed, we find that each particle meets at the 
        // same point. This must be the stone's location.

        var translateVelocity = (Particle2 particle, Vec2 velocity) => new Particle2(particle.Pos, new Vec2(particle.Vel.X0 - velocity.X0, particle.Vel.X1 - velocity.X1));

        var speedLimit = 500; // arbitrary limits for the brute force that worked for me.
        for (var velX = -speedLimit; velX < speedLimit; velX++)
        {
            for (var velY = -speedLimit; velY < speedLimit; velY++)
            {
                var velocity = new Vec2(velX, velY);

                // p0 and p1 are linearly independent (for me) => stone != null
                var stone = Intersection(
                    translateVelocity(particles[0], velocity),
                    translateVelocity(particles[1], velocity)
                );

                if (particles.All(particle => Hits(translateVelocity(particle, velocity), stone)))
                {
                    return stone;
                }
            }
        }

        throw new Exception();
    }

    /// <summary>
    /// Executes helper logic for Hits.
    /// </summary>
    /// <param name="particle">The particle parameter.</param>
    /// <param name="pos">The pos parameter.</param>
    /// <returns>Returns the computed value as <c>bool</c>.</returns>
    private static bool Hits(Particle2 particle, Vec2 pos)
    {
        if (pos == null) return false;
        var determinant = (pos.X0 - particle.Pos.X0) * particle.Vel.X1 - (pos.X1 - particle.Pos.X1) * particle.Vel.X0;
        return Math.Abs(determinant) < (decimal)0.0001;
    }

    /// <summary>
    /// Executes helper logic for Intersection.
    /// </summary>
    /// <param name="p1">The p1 parameter.</param>
    /// <param name="p2">The p2 parameter.</param>
    /// <returns>Returns the computed value as <c>Vec2</c>.</returns>
    private static Vec2 Intersection(Particle2 p1, Particle2 p2)
    {
        // this would look way better if I had a matrix library at my disposal.
        var determinant = p1.Vel.X0 * p2.Vel.X1 - p1.Vel.X1 * p2.Vel.X0;
        if (determinant == 0)
        {
            return null; //particles don't meet
        }

        var b0 = p1.Vel.X0 * p1.Pos.X1 - p1.Vel.X1 * p1.Pos.X0;
        var b1 = p2.Vel.X0 * p2.Pos.X1 - p2.Vel.X1 * p2.Pos.X0;

        return new(
            (p2.Vel.X0 * b0 - p1.Vel.X0 * b1) / determinant,
            (p2.Vel.X1 * b0 - p1.Vel.X1 * b1) / determinant
        );
    }

    /// <summary>
    /// Parses particles.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>Particle3[]</c>.</returns>
    private static Particle3[] ParseParticles(string input) =>
    [
        ..
        from line in input.Split('\n')
        let values = ParseNum(line)
        select new Particle3(new(values[0], values[1], values[2]), new(values[3], values[4], values[5]))
    ];

    /// <summary>
    /// Parses num.
    /// </summary>
    /// <param name="line">The line parameter.</param>
    /// <returns>Returns the computed value as <c>decimal[]</c>.</returns>
    private static decimal[] ParseNum(string line) =>
    [
        ..
        from match in Regex.Matches(line, @"-?\d+") select decimal.Parse(match.Value)
    ];

    // Project particles to a 2D plane:
    /// <summary>
    /// Executes helper logic for Project.
    /// </summary>
    /// <param name="particles">The particles parameter.</param>
    /// <param name="Vec3">The Vec3 parameter.</param>
    /// <param name="decimal">The decimal parameter.</param>
    /// <param name="projection">The projection parameter.</param>
    /// <returns>Returns the computed value as <c>Particle2[]</c>.</returns>
    private static Particle2[] Project(Particle3[] particles, Func<Vec3, (decimal, decimal)> projection) =>
    [
        ..
        from particle in particles
        select new Particle2(
            new Vec2(projection(particle.Pos).Item1, projection(particle.Pos).Item2),
            new Vec2(projection(particle.Vel).Item1, projection(particle.Vel).Item2)
        )
    ];
}

internal record Vec2(decimal X0, decimal X1);

internal record Vec3(decimal X0, decimal X1, decimal X2);

internal record Particle2(Vec2 Pos, Vec2 Vel);

internal record Particle3(Vec3 Pos, Vec3 Vel);




