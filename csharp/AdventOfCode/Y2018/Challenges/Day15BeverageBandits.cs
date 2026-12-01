using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2018.Challenges;

/// <summary>
/// Day 15 scenario: Beverage Bandits.
/// This class implements Advent of Code 2018 Day 15 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 15: Beverage Bandits")]
public class Day15BeverageBandits
{
    private static int PartOneExpectedResult => 208960;
    private static int PartTwoExpectedResult => 49863;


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

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2018", "Inputs", "Day15BeverageBandits-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Outcome(3, 3, false).score;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = 0;

        var elfAp = 4;
        while (true)
        {
            var outcome = Outcome(3, elfAp, false);
            if (outcome.noElfDied)
            {
                output = outcome.score;
                break;
            }

            elfAp++;
        }

        return output;
    }

    /// <summary>
    /// Executes helper logic for Outcome.
    /// </summary>
    /// <param name="goblinAp">The goblinAp parameter.</param>
    /// <param name="elfAp">The elfAp parameter.</param>
    /// <param name="traceToStdOut">The traceToStdOut parameter.</param>
    /// <returns>Returns the computed value as <c>(bool noElfDied, int score)</c>.</returns>
    private static (bool noElfDied, int score) Outcome(int goblinAp, int elfAp, bool traceToStdOut)
    {
        var game = Parse(goblinAp, elfAp);
        var elfCount = game.Players.Count(player => player.Elf);

        if (traceToStdOut)
        {
            Console.WriteLine(game.ToDebugText());
        }

        while (!game.Finished())
        {
            game.Step();
            if (traceToStdOut)
            {
                Console.WriteLine(game.ToDebugText());
            }
        }

        return (game.Players.Count(player => player.Elf) == elfCount, game.Rounds * game.Players.Select(player => player.Hp).Sum());
    }


    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="goblinAp">The goblinAp parameter.</param>
    /// <param name="elfAp">The elfAp parameter.</param>
    /// <returns>Returns the computed value as <c>Game</c>.</returns>
    private static Game Parse(int goblinAp, int elfAp)
    {
        var players = new List<Player>();
        var mtx = new Block[Lines.Length, Lines[0].Length];

        var game = new Game { Mtx = mtx, Players = players };

        for (var irow = 0; irow < Lines.Length; irow++)
        {
            for (var icol = 0; icol < Lines[0].Length; icol++)
            {
                switch (Lines[irow][icol])
                {
                    case '#':
                        mtx[irow, icol] = Wall.Block;
                        break;
                    case '.':
                        mtx[irow, icol] = Empty.Block;
                        break;
                    case var tileChar when tileChar == 'G' || tileChar == 'E':
                        var player = new Player
                        {
                            Elf = tileChar == 'E',
                            Ap = tileChar == 'E' ? elfAp : goblinAp,
                            Pos = (irow, icol),
                            Game = game
                        };
                        players.Add(player);
                        mtx[irow, icol] = player;
                        break;
                }
            }
        }

        return game;
    }
}

internal class Game
{
    public Block[,] Mtx;
    public List<Player> Players;
    public int Rounds;

    private bool ValidPos((int irow, int icol) pos) => pos.irow >= 0 && pos.irow < Mtx.GetLength(0) && pos.icol >= 0 && pos.icol < Mtx.GetLength(1);

    public Block GetBlock((int irow, int icol) pos) => ValidPos(pos) ? Mtx[pos.irow, pos.icol] : Wall.Block;

    public void Step()
    {
        var finishedBeforeEndOfRound = false;
        foreach (var player in Players.OrderBy(player => player.Pos).ToArray())
        {
            if (player.Hp > 0)
            {
                finishedBeforeEndOfRound |= Finished();
                player.Step();
            }
        }

        if (!finishedBeforeEndOfRound)
        {
            Rounds++;
        }
    }

    public bool Finished() =>
        Players.Where(player => player.Elf).All(player => player.Hp == 0) ||
        Players.Where(player => !player.Elf).All(player => player.Hp == 0);

    public string ToDebugText()
    {
        var res = "";
        res += Rounds == 0 ? "Initial:\n" : $"After round {Rounds}:\n";
        for (var irow = 0; irow < Mtx.GetLength(0); irow++)
        {
            for (var icol = 0; icol < Mtx.GetLength(1); icol++)
            {
                res += GetBlock((irow, icol)) switch
                {
                    Player player when player.Elf => "E",
                    Player player when !player.Elf => "G",
                    Empty _ => ".",
                    Wall _ => "#",
                    _ => throw new ArgumentException()
                };
            }

            foreach (var player in Players.Where(player => player.Pos.irow == irow).OrderBy(player => player.Pos))
            {
                var unitSymbol = player.Elf ? 'E' : 'G';
                res += $" {unitSymbol}{{{player.Pos.irow}, {player.Pos.icol}}}({player.Hp})";
            }

            res += "\n";
        }

        res += "\n";
        return res;
    }
}

internal abstract class Block
{
}

internal class Empty : Block
{
    public static readonly Empty Block = new Empty();

    private Empty()
    {
    }
}

internal class Wall : Block
{
    public static readonly Wall Block = new Wall();

    private Wall()
    {
    }
}

internal class Player : Block
{
    public (int irow, int icol) Pos;
    public bool Elf;
    public int Ap = 3;
    public int Hp = 200;
    public Game Game;

    public bool Step()
    {
        if (Hp <= 0)
        {
            return false;
        }
        else if (Attack())
        {
            return true;
        }
        else if (Move())
        {
            Attack();
            return true;
        }
        else
        {
            return false;
        }
    }

    private bool Move()
    {
        var targets = FindTargets();
        if (!targets.Any())
        {
            return false;
        }

        var opponent = targets.OrderBy(candidate => candidate.target).First();
        var nextPos = targets.Where(candidate => candidate.player == opponent.player).Select(candidate => candidate.firstStep).OrderBy(pos => pos).First();
        (Game.Mtx[nextPos.irow, nextPos.icol], Game.Mtx[Pos.irow, Pos.icol]) =
            (Game.Mtx[Pos.irow, Pos.icol], Game.Mtx[nextPos.irow, nextPos.icol]);
        Pos = nextPos;
        return true;
    }

    private IEnumerable<(Player player, (int irow, int icol) firstStep, (int irow, int icol) target)> FindTargets()
    {
        var minDist = int.MaxValue;
        foreach (var (otherPlayer, firstStep, target, dist) in BlocksNextToOpponentsByDistance())
        {
            if (dist > minDist)
            {
                break;
            }
            else
            {
                minDist = dist;
                yield return (otherPlayer, firstStep, target);
            }
        }
    }

    private IEnumerable<(Player player, (int irow, int icol) firstStep, (int irow, int icol) target, int dist)> BlocksNextToOpponentsByDistance()
    {
        var seen = new HashSet<(int irow, int icol)> { Pos };
        var queue = new Queue<((int irow, int icol) pos, (int drow, int dcol) origDir, int dist)>();

        foreach (var (drow, dcol) in new[] { (-1, 0), (0, -1), (0, 1), (1, 0) })
        {
            var posT = (Pos.irow + drow, Pos.icol + dcol);
            queue.Enqueue((posT, posT, 1));
        }

        while (queue.Any())
        {
            var (pos, firstStep, dist) = queue.Dequeue();

            if (Game.GetBlock(pos) is Empty)
            {
                foreach (var (drow, dcol) in new[] { (-1, 0), (0, -1), (0, 1), (1, 0) })
                {
                    var posT = (pos.irow + drow, pos.icol + dcol);
                    if (!seen.Contains(posT))
                    {
                        seen.Add(posT);
                        queue.Enqueue((posT, firstStep, dist + 1));

                        var nextBlock = Game.GetBlock(posT);
                        if (nextBlock is Player)
                        {
                            var player = nextBlock as Player;
                            if (player.Elf != Elf)
                            {
                                yield return (player, firstStep, pos, dist);
                            }
                        }
                    }
                }
            }
        }
    }

    private bool Attack()
    {
        var opponents = new List<Player>();

        foreach (var (drow, dcol) in new[] { (-1, 0), (0, -1), (0, 1), (1, 0) })
        {
            var posT = (Pos.irow + drow, Pos.icol + dcol);
            var block = Game.GetBlock(posT);
            switch (block)
            {
                case Player otherPlayer when otherPlayer.Elf != Elf:
                    opponents.Add(otherPlayer);
                    break;
            }
        }

        if (!opponents.Any())
        {
            return false;
        }

        var minHp = opponents.Select(opponent => opponent.Hp).Min();
        var opponent = opponents.First(candidate => candidate.Hp == minHp);
        opponent.Hp -= Ap;
        if (opponent.Hp <= 0)
        {
            Game.Players.Remove(opponent);
            Game.Mtx[opponent.Pos.irow, opponent.Pos.icol] = Empty.Block;
        }

        return true;
    }
}




