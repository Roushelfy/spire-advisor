using System;
using System.Collections.Generic;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;
using SpireAdvisor.Game;

namespace SpireHost.Driver;

// The members of the host's RunContext / EpisodeCounters that the encoder (HostSrc) reads, implemented for the real
// client. The encoder always sees a single seat: in a co-op run that seat is the local player (LocalSeat, "self view"),
// so the multi-seat members SeatScreen / SeatStatusBits are never reached.
//
// Local HostSrc change for the self view: the encoder reads its seats from RunContext.Seats instead of
// RunState.Players, and its combat ally rows from RunContext.Allies / AllyCount instead of CombatState._allies.
// Re-apply it whenever HostSrc is synced from SpireNet (see the commit that added this note).

/// <summary>Public win history (obs O3, GLOBAL 44-48): the host counts CombatManager.CombatWon; see SpireAdvisor.Game.WinHistory.</summary>
public sealed class EpisodeCounters
{
    public long CombatsWon;
    public int ElitesWon;
    public int BossesWon;
    public int LastWonRoomType = -1;
    public int LastWonTotalFloor = -1;
}

public sealed class RunContext
{
    private Player[]? _self;

    public RunContext(RunState run, EpisodeCounters counters)
    {
        Run = run;
        Counters = counters;
    }

    public RunState Run { get; }

    public RunManager RunManager => RunManager.Instance;

    public EpisodeCounters Counters { get; }

    /// <summary>Public draw-pile position knowledge maintained by read-only Harmony hooks (DrawKnowledgeTracker).</summary>
    public DrawPileKnowledge DrawKnowledge { get; } = new DrawPileKnowledge();

    /// <summary>
    /// The seats the encoder sees: RunState.Players of a solo run; in a co-op run only the local player (seat 0).
    /// Falls back to every player if the local player cannot be found (the scanner does not build a decision then).
    /// </summary>
    public IReadOnlyList<Player> Seats
    {
        get
        {
            IReadOnlyList<Player> all = Run.Players;
            if (all.Count <= 1)
            {
                return all;
            }
            if (_self == null)
            {
                Player? me = LocalSeat.Me(Run);
                if (me == null)
                {
                    return all;
                }
                _self = new[] { me };
            }
            return _self;
        }
    }

    /// <summary>The ally creatures the encoder lists (CombatState._allies in a solo run); see LocalSeat.Allies.</summary>
    public List<Creature> Allies(CombatState cs) => LocalSeat.Allies(cs, Me);

    /// <summary>= Allies(cs).Count.</summary>
    public int AllyCount(CombatState cs) => LocalSeat.AllyCount(cs, Me);

    private Player? Me => Run.Players.Count <= 1 ? null : (_self?[0] ?? LocalSeat.Me(Run));

    public bool IntentPerformed(Creature enemy) => SpireAdvisor.Game.IntentTracker.IntentPerformed(enemy);

    /// <summary>The local potion popup's view (RunContext.IsPotionQueued without a multi-seat run).</summary>
    public bool IsPotionQueued(PotionModel potion) => potion.IsQueued;

    public DecisionKind SeatScreen(int seat) => throw new NotSupportedException("SpireAdvisor encodes a single seat (self view)");

    public int SeatStatusBits(int seat) => throw new NotSupportedException("SpireAdvisor encodes a single seat (self view)");
}
