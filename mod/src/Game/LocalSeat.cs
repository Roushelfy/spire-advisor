using System.Collections.Generic;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Runs;

namespace SpireAdvisor.Game;

/// <summary>
/// Multiplayer "self view". The released SpireNet weights were trained on single-player runs only, so in a co-op run
/// the advisor encodes the run as if the local player were alone: the local player is seat 0 and the only seat, and the
/// combat ally rows keep only the local player's creature and its pets. Teammates and their creatures are left out of
/// the observation. A single-player run is unchanged: every member returns the game's own list.
/// </summary>
public static class LocalSeat
{
    public static bool IsMultiplayer(RunState? run) => run != null && run.Players.Count > 1;

    /// <summary>The local player: the only player of a solo run, else the player whose NetId is LocalContext.NetId.</summary>
    public static Player? Me(RunState run)
    {
        IReadOnlyList<Player> players = run.Players;
        if (players.Count == 1)
        {
            return players[0];
        }
        ulong? id = LocalContext.NetId;
        if (id == null)
        {
            return null;
        }
        for (int i = 0; i < players.Count; i++)
        {
            if (players[i].NetId == id.Value)
            {
                return players[i];
            }
        }
        return null;
    }

    /// <summary>
    /// The ally creatures the observation lists, in the game's order: CombatState._allies itself in a solo combat; in a
    /// co-op combat the local player's creature and the allies it owns (pets), plus allies owned by nobody.
    /// </summary>
    public static List<Creature> Allies(CombatState cs, Player? me)
    {
        List<Creature> all = cs._allies;
        if (me == null || cs.Players.Count <= 1)
        {
            return all;
        }
        var mine = new List<Creature>(all.Count);
        for (int i = 0; i < all.Count; i++)
        {
            if (IsMine(all[i], me))
            {
                mine.Add(all[i]);
            }
        }
        return mine;
    }

    /// <summary>= Allies(cs, me).Count without building the list.</summary>
    public static int AllyCount(CombatState cs, Player? me)
    {
        List<Creature> all = cs._allies;
        if (me == null || cs.Players.Count <= 1)
        {
            return all.Count;
        }
        int n = 0;
        for (int i = 0; i < all.Count; i++)
        {
            if (IsMine(all[i], me))
            {
                n++;
            }
        }
        return n;
    }

    private static bool IsMine(Creature c, Player me)
    {
        if (c.IsPlayer)
        {
            return ReferenceEquals(c.Player, me);
        }
        return c.PetOwner == null || ReferenceEquals(c.PetOwner, me);
    }
}
