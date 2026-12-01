using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2015.Challenges;

/// <summary>
/// Day 21 scenario: choose equipment loadouts for turn-based combat against a boss.
/// Part 1 finds the minimum gold needed to win; Part 2 finds the maximum gold that still loses.
/// </summary>
[DisplayName("Day 21: RPG Simulator 20XX")]
public class Day21RpgSimulator20Xx
{
    private static int PartOneExpectedResult => 111;
    private static int PartTwoExpectedResult => 188;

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

    private static readonly string[] Lines;

    private record Character(int Damage, int Armor, int Hp);
    private record Item(int Cost, int Damage, int Armor);

    private static readonly Item[] Weapons = [new(8, 4, 0), new(10, 5, 0), new(25, 6, 0), new(40, 7, 0), new(74, 8, 0)];
    private static readonly Item[] Armors = [new(0, 0, 0), new(13, 0, 1), new(31, 0, 2), new(53, 0, 3), new(75, 0, 4), new(102, 0, 5)];
    private static readonly Item[] Rings = [new(0, 0, 0), new(25, 1, 0), new(50, 2, 0), new(100, 3, 0), new(20, 0, 1), new(40, 0, 2), new(80, 0, 3)];

    static Day21RpgSimulator20Xx()
    {
        Lines = File.ReadAllLines(Path.Combine("Y2015", "Inputs", "Day21RPGSimulator20XX-input.txt"), Encoding.UTF8);
    }

    /// <summary>
    /// Executes logic for Part One of the Day 21 challenge, which determines the minimum amount
    /// of gold required to equip a player such that they can defeat the boss in turn-based combat.
    /// </summary>
    /// <returns>The minimum gold cost of the loadout that allows the player to defeat the boss.</returns>
    private static int ExecutePartOne()
    {
        var boss = ParseBoss();
        var minGold = int.MaxValue;

        foreach (var loadout in GetAllLoadouts())
        {
            var player = new Character(loadout.Damage, loadout.Armor, Hp: 100);
            if (DefeatsBoss(player, boss))
            {
                minGold = Math.Min(loadout.Cost, minGold);
            }
        }

        var output = minGold;

        return output;
    }

    /// <summary>
    /// Executes logic for Part Two of the Day 21 challenge, which determines the maximum amount
    /// of gold that can be spent on a loadout while still ensuring the player loses to the boss
    /// in turn-based combat.
    /// </summary>
    /// <returns>The maximum gold cost of the loadout that results in the player losing to the boss.</returns>
    private static int ExecutePartTwo()
    {
        var boss = ParseBoss();
        var maxGold = 0;

        foreach (var loadout in GetAllLoadouts())
        {
            var player = new Character(loadout.Damage, loadout.Armor, Hp: 100);
            if (!DefeatsBoss(player, boss))
            {
                maxGold = Math.Max(loadout.Cost, maxGold);
            }
        }

        var output = maxGold;

        return output;
    }

    /// <summary>
    /// Parses the boss's attributes (health, damage, and armor) from the input data
    /// and creates a Character instance representing the boss.
    /// </summary>
    /// <returns>A Character instance containing the boss's stats including health, damage, and armor.</returns>
    private static Character ParseBoss()
    {
        var hp = int.Parse(Lines[0].Split(": ")[1]);
        var damage = int.Parse(Lines[1].Split(": ")[1]);
        var armor = int.Parse(Lines[2].Split(": ")[1]);
        return new Character(damage, armor, hp);
    }

    /// <summary>
    /// Determines whether the given player can defeat the boss in turn-based combat under the set rules.
    /// A player is victorious if they can reduce the boss's health to zero or below in equal or fewer turns
    /// than the boss can reduce the player's health to zero or below.
    /// </summary>
    /// <param name="player">The player character, including stats such as damage, armor, and HP.</param>
    /// <param name="boss">The boss character, including stats such as damage, armor, and HP.</param>
    /// <returns>True if the player can defeat the boss; otherwise, false.</returns>
    private static bool DefeatsBoss(Character player, Character boss)
    {
        // Simple turns-to-kill calculation completely replaces simulated while-loops
        var playerDamagePerTurn = Math.Max(player.Damage - boss.Armor, 1);
        var bossDamagePerTurn = Math.Max(boss.Damage - player.Armor, 1);

        var turnsToKillBoss = (int)Math.Ceiling((double)boss.Hp / playerDamagePerTurn);
        var turnsToKillPlayer = (int)Math.Ceiling((double)player.Hp / bossDamagePerTurn);

        // Since player strikes first, player wins if they kill the boss in fewer or equal turns
        return turnsToKillBoss <= turnsToKillPlayer;
    }

    /// <summary>
    /// Generates all possible equipment loadouts for a character by combining available weapons, armors, and rings.
    /// Each loadout includes the total cost, damage, and armor values derived from the items in the loadout.
    /// </summary>
    /// <returns>A collection of loadouts, where each loadout is represented as an Item containing aggregated attributes.</returns>
    private static IEnumerable<Item> GetAllLoadouts()
    {
        foreach (var weapon in Weapons)
        {
            foreach (var armor in Armors)
            {
                for (var i = 0; i < Rings.Length; i++)
                {
                    for (var j = i + 1; j < Rings.Length; j++)
                    {
                        var firstRing = Rings[i];
                        var secondRing = Rings[j];

                        yield return new Item(
                            weapon.Cost + armor.Cost + firstRing.Cost + secondRing.Cost,
                            weapon.Damage + armor.Damage + firstRing.Damage + secondRing.Damage,
                            weapon.Armor + armor.Armor + firstRing.Armor + secondRing.Armor
                        );
                    }
                }
            }
        }
    }
}