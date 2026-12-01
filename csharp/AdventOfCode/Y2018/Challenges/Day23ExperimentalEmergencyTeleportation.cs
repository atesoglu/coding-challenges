using System.ComponentModel;
using System.Numerics;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2018.Challenges;

/// <summary>
/// Day 23 scenario: Experimental Emergency Teleportation.
/// This class implements Advent of Code 2018 Day 23 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 23: Experimental Emergency Teleportation")]
public class Day23ExperimentalEmergencyTeleportation
{
    private static int PartOneExpectedResult => 609;
    private static int PartTwoExpectedResult => 130370534;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2018", "Inputs", "Day23ExperimentalEmergencyTeleportation-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var drones = Parse(Input);
        var maxRange = drones.Select(drone => drone.Range).Max();
        var maxRangeDrone = drones.Single(drone => drone.Range == maxRange);
        var output = drones.Count(drone => ManhattanDistance(drone.Position, maxRangeDrone.Position) <= maxRange);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var drones = Parse(Input);
        var minX = drones.Select(drone => drone.Position.x).Min();
        var minY = drones.Select(drone => drone.Position.y).Min();
        var minZ = drones.Select(drone => drone.Position.z).Min();

        var maxX = drones.Select(drone => drone.Position.x).Max();
        var maxY = drones.Select(drone => drone.Position.y).Max();
        var maxZ = drones.Select(drone => drone.Position.z).Max();

        var output = Solve(new Box((minX, minY, minZ), (maxX - minX + 1, maxY - minY + 1, maxZ - minZ + 1)), drones).distanceToOrigin;
        return output;
    }


    private static int ManhattanDistance((int x, int y, int z) first, (int x, int y, int z) second) => Math.Abs(first.x - second.x) + Math.Abs(first.y - second.y) + Math.Abs(first.z - second.z);

    private static IEnumerable<(int x, int y, int z)> Corners(Drone[] drones) => (
        from drone in drones
        from deltaX in new[] { -1, 0, 1 }
        from deltaY in new[] { -1, 0, 1 }
        from deltaZ in new[] { -1, 0, 1 }
        where deltaX * deltaX + deltaY * deltaY + deltaZ * deltaZ == 1
        select (drone.Position.x + deltaX * drone.Range, drone.Position.y + deltaY * drone.Range, drone.Position.z + deltaZ * drone.Range)
    ).ToArray();

    private static Drone[] Parse(string input) => (
        from line in input.Split("\n")
        let parts = Regex.Matches(line, @"-?\d+").Select(match => int.Parse(match.Value)).ToArray()
        select new Drone((parts[0], parts[1], parts[2]), parts[3])
    ).ToArray();


    /// <summary>
    /// Executes helper logic for Solve.
    /// </summary>
    /// <param name="box">The box parameter.</param>
    /// <param name="drones">The drones parameter.</param>
    /// <returns>Returns the computed value as <c>(int dronesInRange, int distanceToOrigin)</c>.</returns>
    private static (int dronesInRange, int distanceToOrigin) Solve(Box box, Drone[] drones)
    {
        var priorityQueue = new PQueue<(int, int), (Box box, Drone[] drones)>();
        priorityQueue.Enqueue((0, 0), (box, drones));

        while (priorityQueue.Any())
        {
            (box, drones) = priorityQueue.Dequeue();

            if (box.Size() == 1)
            {
                return (drones.Count(drone => drone.Contains(box)), box.Dist());
            }
            else
            {
                foreach (var subBox in box.Divide())
                {
                    var intersectingDrones = drones.Where(drone => drone.Intersects(subBox)).ToArray();
                    priorityQueue.Enqueue((-intersectingDrones.Length, subBox.Dist()), (subBox, intersectingDrones));
                }
            }
        }

        throw new Exception();
    }
}

internal class Box
{
    public readonly (int x, int y, int z) Min;
    public readonly (int x, int y, int z) Max;
    private readonly (int sizeX, int sizeY, int sizeZ) _size;

    public Box((int x, int y, int z) min, (int sizeX, int sizeY, int sizeZ) size)
    {
        this.Min = min;
        Max = (min.x + size.sizeX - 1, min.y + size.sizeY - 1, min.z + size.sizeZ - 1);
        this._size = size;
    }

    public IEnumerable<(int x, int y, int z)> Corners()
    {
        yield return (Min.x, Min.y, Min.z);
        yield return (Max.x, Min.y, Min.z);
        yield return (Min.x, Max.y, Min.z);
        yield return (Max.x, Max.y, Min.z);

        yield return (Min.x, Min.y, Max.z);
        yield return (Max.x, Min.y, Max.z);
        yield return (Min.x, Max.y, Max.z);
        yield return (Max.x, Max.y, Max.z);
    }

    public IEnumerable<Box> Divide()
    {
        var firstHalfX = _size.sizeX / 2;
        var secondHalfX = _size.sizeX - firstHalfX;
        var firstHalfY = _size.sizeY / 2;
        var secondHalfY = _size.sizeY - firstHalfY;
        var firstHalfZ = _size.sizeZ / 2;
        var secondHalfZ = _size.sizeZ - firstHalfZ;

        return new[]
        {
            new Box((Min.x, Min.y, Min.z), (firstHalfX, firstHalfY, firstHalfZ)),
            new Box((Min.x + firstHalfX, Min.y, Min.z), (secondHalfX, firstHalfY, firstHalfZ)),
            new Box((Min.x, Min.y + firstHalfY, Min.z), (firstHalfX, secondHalfY, firstHalfZ)),
            new Box((Min.x + firstHalfX, Min.y + firstHalfY, Min.z), (secondHalfX, secondHalfY, firstHalfZ)),

            new Box((Min.x, Min.y, Min.z + firstHalfZ), (firstHalfX, firstHalfY, secondHalfZ)),
            new Box((Min.x + firstHalfX, Min.y, Min.z + firstHalfZ), (secondHalfX, firstHalfY, secondHalfZ)),
            new Box((Min.x, Min.y + firstHalfY, Min.z + firstHalfZ), (firstHalfX, secondHalfY, secondHalfZ)),
            new Box((Min.x + firstHalfX, Min.y + firstHalfY, Min.z + firstHalfZ), (secondHalfX, secondHalfY, secondHalfZ)),
        }.Where(box => box._size.sizeX > 0 && box._size.sizeY > 0 && box._size.sizeZ > 0);
    }

    public int Dist()
    {
        return Corners().Select(pt => Math.Abs(pt.x) + Math.Abs(pt.y) + Math.Abs(pt.z)).Min();
    }

    public BigInteger Size()
    {
        return (BigInteger)_size.sizeX * (BigInteger)_size.sizeY * (BigInteger)_size.sizeZ;
    }
}

internal class Drone
{
    public readonly (int x, int y, int z) Position;
    public readonly int Range;
    public readonly Box Box;

    public Drone((int x, int y, int z) position, int range)
    {
        this.Position = position;
        this.Range = range;
        Box = new Box((position.x - range, position.y - range, position.z - range), (2 * range + 1, 2 * range + 1, 2 * range + 1));
    }

    public bool Intersects(Box box)
    {
        var deltaX = Math.Max(0, Math.Max(box.Min.x - Position.x, Position.x - box.Max.x));
        var deltaY = Math.Max(0, Math.Max(box.Min.y - Position.y, Position.y - box.Max.y));
        var deltaZ = Math.Max(0, Math.Max(box.Min.z - Position.z, Position.z - box.Max.z));

        return Math.Abs(deltaX) + Math.Abs(deltaY) + Math.Abs(deltaZ) <= Range;
    }

    public bool Contains(Box box)
    {
        return box
            .Corners()
            .All(corner => Math.Abs(corner.x - Position.x) + Math.Abs(corner.y - Position.y) + Math.Abs(corner.z - Position.z) <= Range);
    }
}

internal class PQueue<TK, T> where TK : IComparable
{
    private readonly SortedDictionary<TK, Queue<T>> _queuesByPriority = new SortedDictionary<TK, Queue<T>>();
    private int _count = 0;

    public bool Any()
    {
        return _queuesByPriority.Any();
    }

    public void Enqueue(TK priority, T item)
    {
        if (!_queuesByPriority.ContainsKey(priority))
        {
            _queuesByPriority[priority] = new Queue<T>();
        }

        _queuesByPriority[priority].Enqueue(item);
        _count++;
    }

    public T Dequeue()
    {
        _count--;
        var priority = _queuesByPriority.Keys.First();
        var itemsAtPriority = _queuesByPriority[priority];
        var item = itemsAtPriority.Dequeue();
        if (!itemsAtPriority.Any())
        {
            _queuesByPriority.Remove(priority);
        }

        return item;
    }

    public int Count()
    {
        return _count;
    }
}




