using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2018.Challenges;

/// <summary>
/// Day 24 scenario: Immune System Simulator 20 XX.
/// This class implements Advent of Code 2018 Day 24 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 24: Immune System Simulator 20 XX")]
public class Day24ImmuneSystemSimulator20Xx
{
    private static long PartOneExpectedResult => 18346L;
    private static long PartTwoExpectedResult => 8698L;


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

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2018", "Inputs", "Day24ImmuneSystemSimulator20XX-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var output = Fight(0).units;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var lowerBoost = 0;
        var upperBoost = int.MaxValue / 2;
        while (upperBoost - lowerBoost > 1)
        {
            var midBoost = (upperBoost + lowerBoost) / 2;
            if (Fight(midBoost).immuneSystem)
            {
                upperBoost = midBoost;
            }
            else
            {
                lowerBoost = midBoost;
            }
        }

        var output = Fight(upperBoost).units;
        return output;
    }


    /// <summary>
    /// Executes helper logic for Fight.
    /// </summary>
    /// <param name="boost">The boost parameter.</param>
    /// <returns>Returns the computed value as <c>(bool immuneSystem, long units)</c>.</returns>
    private static (bool immuneSystem, long units) Fight(int boost)
    {
        var army = Parse();
        foreach (var group in army)
        {
            if (group.ImmuneSystem)
            {
                group.Damage += boost;
            }
        }

        var attack = true;
        while (attack)
        {
            attack = false;
            var remainingTarget = new HashSet<Group>(army);
            var targets = new Dictionary<Group, Group>();
            foreach (var attacker in army.OrderByDescending(group => (effectivePower: group.EffectivePower, initiative: group.Initiative)))
            {
                var maxDamage = remainingTarget.Select(target => attacker.DamageDealtTo(target)).Max();
                if (maxDamage > 0)
                {
                    var possibleTargets = remainingTarget.Where(target => attacker.DamageDealtTo(target) == maxDamage);
                    targets[attacker] = possibleTargets.OrderByDescending(target => (effectivePower: target.EffectivePower, initiative: target.Initiative)).First();
                    remainingTarget.Remove(targets[attacker]);
                }
            }

            foreach (var attacker in targets.Keys.OrderByDescending(group => group.Initiative))
            {
                if (attacker.Units > 0)
                {
                    var target = targets[attacker];
                    var damage = attacker.DamageDealtTo(target);
                    if (damage > 0 && target.Units > 0)
                    {
                        var killedUnits = damage / target.Hp;
                        target.Units = Math.Max(0, target.Units - killedUnits);
                        if (killedUnits > 0)
                        {
                            attack = true;
                        }
                    }
                }
            }

            army = army.Where(g => g.Units > 0).ToList();
        }

        return (army.All(x => x.ImmuneSystem), army.Select(x => x.Units).Sum());
    }

    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <returns>Returns the computed value as <c>List<Group></c>.</returns>
    private static List<Group> Parse()
    {
        var immuneSystem = false;
        var groups = new List<Group>();
        foreach (var line in Lines)
            if (line == "Immune System:")
            {
                immuneSystem = true;
            }
            else if (line == "Infection:")
            {
                immuneSystem = false;
            }
            else if (line != "")
            {
                //643 units each with 9928 hit points (immune to fire; weak to slashing, bludgeoning) with an attack that does 149 fire damage at initiative 14
                var groupPattern = @"(\d+) units each with (\d+) hit points(.*)with an attack that does (\d+)(.*)damage at initiative (\d+)";
                var match = Regex.Match(line, groupPattern);
                if (match.Success)
                {
                    var group = new Group();
                    group.ImmuneSystem = immuneSystem;
                    group.Units = int.Parse(match.Groups[1].Value);
                    group.Hp = int.Parse(match.Groups[2].Value);
                    group.Damage = int.Parse(match.Groups[4].Value);
                    group.AttackType = match.Groups[5].Value.Trim();
                    group.Initiative = int.Parse(match.Groups[6].Value);
                    var weaknessImmunityText = match.Groups[3].Value.Trim();
                    if (weaknessImmunityText != "")
                    {
                        weaknessImmunityText = weaknessImmunityText.Substring(1, weaknessImmunityText.Length - 2);
                        foreach (var part in weaknessImmunityText.Split(";"))
                        {
                            var classification = part.Split(" to ");
                            var attackTypes = new HashSet<string>(classification[1].Split(", "));
                            var relation = classification[0].Trim();
                            if (relation == "immune")
                            {
                                group.ImmuneTo = attackTypes;
                            }
                            else if (relation == "weak")
                            {
                                group.WeakTo = attackTypes;
                            }
                            else
                            {
                                throw new Exception();
                            }
                        }
                    }

                    groups.Add(group);
                }
                else
                {
                    throw new Exception();
                }
            }

        return groups;
    }
}

internal class Group
{
    //4 units each with 9798 hit points (immune to bludgeoning) with an attack that does 1151 fire damage at initiative 9
    public bool ImmuneSystem;
    public long Units;
    public int Hp;
    public int Damage;
    public int Initiative;
    public string AttackType;
    public HashSet<string> ImmuneTo = new HashSet<string>();
    public HashSet<string> WeakTo = new HashSet<string>();

    public long EffectivePower => Units * Damage;

    public long DamageDealtTo(Group target)
    {
        if (target.ImmuneSystem == ImmuneSystem)
        {
            return 0;
        }
        else if (target.ImmuneTo.Contains(AttackType))
        {
            return 0;
        }
        else if (target.WeakTo.Contains(AttackType))
        {
            return EffectivePower * 2;
        }
        else
        {
            return EffectivePower;
        }
    }
}




