using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2017.Challenges;

/// <summary>
/// Day 20 scenario: Particle Swarm.
/// This class implements Advent of Code 2017 Day 20 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 20: Particle Swarm")]
public class Day20ParticleSwarm
{
    private static int PartOneExpectedResult => 258;
    private static int PartTwoExpectedResult => 707;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2017", "Inputs", "Day20ParticleSwarm-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var particles = Parse(Input);

        var output = (
            from particle in particles
            orderby particle.Acceleration.Len(), particle.Velocity.Len(), particle.Position.Len()
            select particle
        ).First().Id;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var particles = Parse(Input);
        var collisionTimes = (
            from p1 in particles
            from p2 in particles
            where p1.Id != p2.Id
            from collisionTime in p1.CollisionTime(p2)
            select collisionTime
        ).ToArray();
        var maxCollisionTime = collisionTimes.Max();

        var currentTime = 0;
        while (currentTime <= maxCollisionTime)
        {
            var particlesByPosition = (from particle in particles orderby particle.Position.X, particle.Position.Y, particle.Position.Z select particle).ToArray();

            var previousParticle = particlesByPosition[0];

            for (var i = 1; i < particlesByPosition.Length; i++)
            {
                var particle = particlesByPosition[i];
                if (previousParticle.Position.X == particle.Position.X && previousParticle.Position.Y == particle.Position.Y && previousParticle.Position.Z == particle.Position.Z)
                {
                    previousParticle.Destroyed = true;
                    particle.Destroyed = true;
                }

                previousParticle = particle;
            }

            if (particles.Any(p => p.Destroyed))
            {
                particles = particles.Where(particle => !particle.Destroyed).ToList();
            }

            foreach (var particle in particles)
            {
                particle.Step();
            }

            currentTime++;
        }

        var output = particles.Count;
        return output;
    }


    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>List<Particle></c>.</returns>
    private static List<Particle> Parse(string input)
    {
        var lines = input.Split('\n');
        return (
                from indexedLine in Enumerable.Zip(lines, Enumerable.Range(0, int.MaxValue), (line, index) => (index: index, line: line))
                let numbers = Regex.Matches(indexedLine.line, "-?[0-9]+").Select(match => int.Parse(match.Value)).ToArray()
                let position = new Point(numbers[0], numbers[1], numbers[2])
                let velocity = new Point(numbers[3], numbers[4], numbers[5])
                let acceleration = new Point(numbers[6], numbers[7], numbers[8])
                select new Particle(indexedLine.index, position, velocity, acceleration))
            .ToList();
    }

    private class Point
    {
        public int X;
        public int Y;
        public int Z;

        public int Len() => Math.Abs(X) + Math.Abs(Y) + Math.Abs(Z);

        public Point(int x, int y, int z)
        {
            this.X = x;
            this.Y = y;
            this.Z = z;
        }
    }

    private class Particle
    {
        public int Id;
        public Point Position;
        public Point Velocity;
        public Point Acceleration;

        public bool Destroyed = false;

        public Particle(int id, Point position, Point velocity, Point acceleration)
        {
            this.Id = id;
            this.Position = position;
            this.Velocity = velocity;
            this.Acceleration = acceleration;
        }

        public void Step()
        {
            (Velocity.X, Velocity.Y, Velocity.Z) = (Velocity.X + Acceleration.X, Velocity.Y + Acceleration.Y, Velocity.Z + Acceleration.Z);
            (Position.X, Position.Y, Position.Z) = (Position.X + Velocity.X, Position.Y + Velocity.Y, Position.Z + Velocity.Z);
        }

        public IEnumerable<int> CollisionTime(Particle particle)
        {
            return
                from timeX in CollisionTimeOnAxis(particle.Acceleration.X - Acceleration.X, particle.Velocity.X - Velocity.X, particle.Position.X - Position.X)
                from timeY in CollisionTimeOnAxis(particle.Acceleration.Y - Acceleration.Y, particle.Velocity.Y - Velocity.Y, particle.Position.Y - Position.Y)
                from timeZ in CollisionTimeOnAxis(particle.Acceleration.Z - Acceleration.X, particle.Velocity.Z - Velocity.Z, particle.Position.Z - Position.Z)
                where timeX == timeY && timeY == timeZ
                select timeX;
        }

        private IEnumerable<int> CollisionTimeOnAxis(int deltaAcceleration, int deltaVelocity, int deltaPosition) =>
            SolveIntEq(deltaAcceleration / 2, deltaVelocity, deltaPosition);

        /// <summary>
        /// Executes helper logic for Solve Int Eq.
        /// </summary>
        /// <param name="quadratic">The quadratic parameter.</param>
        /// <param name="linear">The linear parameter.</param>
        /// <param name="constant">The constant parameter.</param>
        /// <returns>Returns the computed value as <c>IEnumerable<int></c>.</returns>
        private static IEnumerable<int> SolveIntEq(int quadratic, int linear, int constant)
        {
            if (quadratic == 0)
            {
                if (linear == 0)
                {
                    if (constant == 0)
                    {
                        yield return 0;
                    }
                }
                else
                {
                    yield return -constant / linear;
                }
            }
            else
            {
                var discriminant = linear * linear - 4 * quadratic * constant;
                if (discriminant == 0)
                {
                    yield return -linear / (2 * quadratic);
                }
                else if (discriminant > 0)
                {
                    var squareRoot = Math.Sqrt(discriminant);
                    if (squareRoot * squareRoot == discriminant)
                    {
                        yield return (int)((-linear + squareRoot) / (2 * quadratic));
                        yield return (int)((-linear - squareRoot) / (2 * quadratic));
                    }
                }
            }
        }
    }
}




