using System.ComponentModel;

namespace AdventOfCode.Y2015.Challenges;

/// <summary>
/// Day 22 scenario: search spell-casting sequences in a mana-constrained wizard duel.
/// Part 1 minimizes mana to win on normal mode; Part 2 applies hard-mode penalties while still minimizing mana.
/// </summary>
[DisplayName("Day 22: Wizard Simulator 20XX")]
public class Day22WizardSimulator20Xx
{
    private static int PartOneExpectedResult => 1269;
    private static int PartTwoExpectedResult => 1309;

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
    private static readonly int InitialBossHp;
    private static readonly int InitialBossDamage;

    private record GameState(int PlayerHp, int PlayerMana, int BossHp, int ShieldTurns, int PoisonTurns, int RechargeTurns, int ManaSpent);

    static Day22WizardSimulator20Xx()
    {
        var lines = File.ReadAllLines(Path.Combine("Y2015", "Inputs", "Day22WizardSimulator20XX-input.txt"));
        InitialBossHp = int.Parse(lines[0].Split(": ")[1]);
        InitialBossDamage = int.Parse(lines[1].Split(": ")[1]);
    }

    /// <summary>
    /// Executes Part One of the wizard duel challenge, simulating the scenario to determine
    /// the minimum amount of mana required for the player to defeat the boss under normal mode conditions.
    /// </summary>
    /// <returns>The minimum amount of mana required for the player to win in normal mode.
    /// Returns -1 if no winning sequence is found.</returns>
    private static int ExecutePartOne()
    {
        var output = FindMinimumManaToWin(hardMode: false);

        return output;
    }

    /// <summary>
    /// Executes Part Two of the wizard duel challenge, simulating the scenario to determine
    /// the minimum amount of mana required for the player to defeat the boss under hard mode conditions.
    /// Hard mode applies a health penalty to the player at the start of their turn.
    /// </summary>
    /// <returns>The minimum amount of mana required for the player to win in hard mode.
    /// Returns -1 if no winning sequence is found.</returns>
    private static int ExecutePartTwo()
    {
        var output = FindMinimumManaToWin(hardMode: true);

        return output;
    }

    /// <summary>
    /// Finds the minimum amount of mana required for the player to defeat the boss in a wizard duel,
    /// simulating all possible spell-casting sequences. The simulation accounts for player mana,
    /// spell effects, and health, as well as optional hard-mode penalties where the player loses health
    /// at the start of their turn.
    /// </summary>
    /// <param name="hardMode">A boolean indicating whether the simulation is running in hard mode,
    /// where the player takes additional damage at the start of each of their turns.</param>
    /// <returns>The minimum amount of mana required for the player to win. If no valid sequence is found, returns -1.</returns>
    private static int FindMinimumManaToWin(bool hardMode)
    {
        var startState = new GameState(50, 500, InitialBossHp, 0, 0, 0, 0);

        // Priority Queue ensures we always explore the path that has spent the LEAST mana next
        var queue = new PriorityQueue<GameState, int>();
        queue.Enqueue(startState, 0);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();

            // --- 1. PLAYER'S TURN START ---
            if (hardMode)
            {
                current = current with { PlayerHp = current.PlayerHp - 1 };
                if (current.PlayerHp <= 0) continue;
            }

            // Apply turn-start status effect calculations
            current = ApplyEffects(current);
            if (current.BossHp <= 0)
            {
                return current.ManaSpent;
            }

            // Branch into all possible cast options
            foreach (var nextState in GetValidSpellCasts(current))
            {
                // --- 2. BOSS'S TURN START ---
                var stateAfterEffects = ApplyEffects(nextState);
                if (stateAfterEffects.BossHp <= 0)
                {
                    return stateAfterEffects.ManaSpent;
                }

                // Boss attacks player
                var playerArmor = stateAfterEffects.ShieldTurns > 0 ? 7 : 0;
                var damageDealt = Math.Max(1, InitialBossDamage - playerArmor);
                var stateAfterBossStrike = stateAfterEffects with { PlayerHp = stateAfterEffects.PlayerHp - damageDealt };

                // If player survived, enqueue this state to continue the duel simulation
                if (stateAfterBossStrike.PlayerHp > 0)
                {
                    queue.Enqueue(stateAfterBossStrike, stateAfterBossStrike.ManaSpent);
                }
            }
        }

        return -1; // No winning path found
    }

    /// <summary>
    /// Applies active status effects to the current game state by reducing effect durations
    /// and updating the respective attributes (e.g., reducing boss health for poison,
    /// increasing player mana for recharge).
    /// </summary>
    /// <param name="state">The current game state before applying effects.</param>
    /// <returns>The updated game state after applying active status effects.</returns>
    private static GameState ApplyEffects(GameState state)
    {
        var bossHp = state.BossHp;
        var playerMana = state.PlayerMana;

        if (state.PoisonTurns > 0)
        {
            bossHp -= 3;
        }

        if (state.RechargeTurns > 0)
        {
            playerMana += 101;
        }

        return state with
        {
            BossHp = bossHp,
            PlayerMana = playerMana,
            ShieldTurns = Math.Max(0, state.ShieldTurns - 1),
            PoisonTurns = Math.Max(0, state.PoisonTurns - 1),
            RechargeTurns = Math.Max(0, state.RechargeTurns - 1)
        };
    }

    /// <summary>
    /// Generates a collection of valid game states representing all possible spell-casting actions
    /// available to the player during their turn, based on the current game state. Each resulting state
    /// reflects the updated player's mana, mana spent, and applied effects of the chosen cast spell.
    /// </summary>
    /// <param name="state">The current game state, including player and boss stats, active effects, and mana availability.</param>
    /// <returns>A collection of game states, each representing the outcome of a valid spell cast.</returns>
    private static IEnumerable<GameState> GetValidSpellCasts(GameState state)
    {
        // Magic Missile (53 Mana)
        if (state.PlayerMana >= 53)
        {
            yield return state with { PlayerMana = state.PlayerMana - 53, ManaSpent = state.ManaSpent + 53, BossHp = state.BossHp - 4 };
        }

        // Drain (73 Mana)
        if (state.PlayerMana >= 73)
        {
            yield return state with { PlayerMana = state.PlayerMana - 73, ManaSpent = state.ManaSpent + 73, BossHp = state.BossHp - 2, PlayerHp = state.PlayerHp + 2 };
        }

        // Shield (113 Mana) - Can only cast if expiring this turn or already gone
        if (state.PlayerMana >= 113 && state.ShieldTurns <= 0)
        {
            yield return state with { PlayerMana = state.PlayerMana - 113, ManaSpent = state.ManaSpent + 113, ShieldTurns = 6 };
        }

        // Poison (173 Mana) - Can only cast if expiring this turn or already gone
        if (state.PlayerMana >= 173 && state.PoisonTurns <= 0)
        {
            yield return state with { PlayerMana = state.PlayerMana - 173, ManaSpent = state.ManaSpent + 173, PoisonTurns = 6 };
        }

        // Recharge (229 Mana) - Can only cast if expiring this turn or already gone
        if (state.PlayerMana >= 229 && state.RechargeTurns <= 0)
        {
            yield return state with { PlayerMana = state.PlayerMana - 229, ManaSpent = state.ManaSpent + 229, RechargeTurns = 5 };
        }
    }
}