# Ironclad A10 development screen and controlled comparison

The screen evaluated five recipes with two training seeds and 500,000 new environment decisions per run. It scored greedy policy-only EMA checkpoints at 250,000 and 500,000 decisions on the shared 256-game development panel. The released S49 EMA A0 won 221 games, or 86.33%. The game and observation contract remain v0.114.0, Ironclad A10 and RESET flags 15131.

| Recipe | Seed 41001, selected wins | Seed 41002, selected wins | Mean | Paired diagnostic change versus matched control |
|---|---:|---:|---:|---:|
| A1-hard10 | 223 at 500k | 224 at 250k | 87.30% | 0.00 pp [−3.91, +3.91] vs A1-ref |
| A1-ref | 223 at 250k | 224 at 500k | 87.30% | Reference |
| A1-LR25 | 222 at 250k | 223 at 250k | 86.91% | −0.39 pp [−4.30, +3.52] vs A1-ref |
| C-ref | 226 at 500k | 217 at 250k | 86.52% | −0.78 pp [−5.86, +4.30] vs A1-ref |
| C-combat-LR50 | 215 at 250k | 218 at 500k | 84.57% | −1.95 pp [−7.42, +3.91] vs C-ref |

The first two recipes tied on both mean and worst-seed win rate. The registered final tie-break used recipe ID. Both had a +0.98 pp point estimate over A0, with paired diagnostic intervals spanning roughly −3 to +5 pp. A1-LR25 led C-ref by two wins per 512 scored games. The uncertainty in that ordering carries into the larger controlled comparison.

All ten runs reconciled 5,000,000 environment decisions, 3,589,461 learner inputs and 863 instrumented learner updates. The two replay runs drew 48,860 and 52,307 decisions from failed training seeds. Applied combat-to-macro group-LR ratios were 0.5 in all 700 matched C-combat-LR50 groups and 1.0 in all 716 C-ref groups. P2 used fresh environment, actor and filtering randomness for each replicate with a common archived PPO-shuffle seed. Training used 1.799 GPU-hours and evaluation used 2.936 GPU-hours, for 4.735 total.

## Controlled comparison

P3 advances A1-hard10, A1-ref and A1-LR25, filling the three available slots. C-ref and C-combat-LR50 stop at the screen under the registered capacity rule. Their estimates remain exploratory. P3 pairs the recipes on fresh seeds 42001, 42002 and 42003. Each seed controls environment, actor and PPO-shuffle randomness. Each run saves EMA at 500,000, 1 million and 2 million decisions.

The shared 256-game panel shortlists two checkpoints per run. The separate 1,024-game ranking panel scores those checkpoints and A0. The initial GPU wall ceiling is 23.5 hours within the 25-hour P3 allocation. The first job arrays are 918989, 918990 and 918991, with ranking selection scheduled as 919001.

All nine P3 training runs finished at exactly 2 million environment decisions each. The audit reconciled 27 checkpoints, 18 same-version resumes, 13,014,349 learner inputs, and 3,105 learner updates. The learner inputs comprised 9,573,149 combat rows and 3,441,200 macro rows. The rollout ring recorded 4,654,441 stale row drops. The training arrays used 5.177 allocated GPU-hours. The 27 shared-panel evaluations scored 6,912 games. The 18 shortlisted checkpoints and A0 scored a further 19,456 games on the independent ranking panel.

The released S49 EMA A0 won 882 of 1,024 ranking games (86.13%). Each recipe's mean uses the highest-ranked checkpoint from each of its three training seeds.

| Recipe | Mean selected win rate | Worst seed | Paired change versus A1-ref | Paired change versus A0 |
|---|---:|---:|---:|---:|
| A1-LR25 | 88.54% | 88.28% | +1.56 pp [−0.49, +3.68] | +2.41 pp [+0.29, +4.59] |
| A1-hard10 | 87.24% | 85.84% | +0.26 pp [−2.25, +2.77] | +1.11 pp [−1.37, +3.61] |
| A1-ref | 86.98% | 86.23% | Reference | +0.85 pp [−1.46, +3.16] |

The preregistered rule nominated A1-LR25 and its highest-ranked checkpoint, seed 42001 at 1 million decisions (910/1,024 wins). A1-hard10 supplied the strongest distinct trainable reference, seed 42003 at 500,000 decisions (905/1,024). A1-ref stops at this stage under the two-recipe P4 allocation. The reported intervals are diagnostics on development data. P4 adds training seeds 42004 and 42005 for each advancing recipe, with the same 2-million-decision budget and checkpoint opportunities. It is queued within its 15 GPU-hour ceiling.

P3 used 19.573 allocated GPU-hours. Screening used 3.796 hours and ranking used 10.599 hours, including retries. The recovery preserved every finalized outcome and reran only missing games. One ranking game required a documented third attempt with a longer evaluator wall limit. It reached the original 30,000-decision cap and was counted as a failure. Both possible binary outcomes had yielded the same recipe ordering and checkpoint identities in the sensitivity check. The sealed confirmation reserve remains unopened.

## Evidence

Paths are relative to `runs/phase2-winrate/ironclad-a10-20261204/` in the project data directory. The [initial diagnosis](winrate-diagnostics.md) documents the archived reproduction and opened-panel work.

The P2 learning curves preserve all 20 checkpoint scores and show each seed against environment decisions, applied policy row exposures, and allocated training GPU-hours. The figure, editable vector files, complete point table and provenance record are in `p2/figures/`. The corresponding P3 artifacts in `p3/figures/` cover all 27 checkpoints. The complete P3 report includes per-seed selections, intervals and resource accounting.

| Artifact | SHA-256 |
|---|---|
| `p2/selection.json` | `97c53c4bc0e4fb8c2977bce130c724376f189a2417224b052ae072ec79266031` |
| `p2/resource-audit/training-summary.json` | `874f7971b1091d13a0e4167638eca12dbfd16848cacb4796f2625874c2488035` |
| `p2/resource-audit/slurm-accounting-final.psv` | `37f4e7fcf340263d7181b7894d718373807a78ad87b47a248292534da4de59b3` |
| `p3/protocol.json` | `cf1c659800dbf27b70ead63bfac1c3b517689ead758791d801ff87454b6c` |
| `diagnostics/p3-2m-and-resume-audit.json` | `97969a640dc8a5dede7ec9ddb1624d291821cdc0874b40125e071e7c2fb3f517` |
| `p3/selection.json` | `428dd212964e413d4c4a200982d3cb35aa3203cd3a771943dcb4dd0af6d7fb9c` |
| `p3/REPORT.md` | `949d634c9f7619ac634e086c3b18830aa0c9c83f4a30cdd326d9722e91356703` |
| `p3/figures/learning-curves-evidence.json` | `aa57c89b75a0d78daaa3544f485c04b33b11e6f7e807d05b5dace6988119262f` |
| `p3/resource-audit/ranking-duration-recovery/registered.json` | `e6ff783770e403861dd35ef19cd9f5d95a44c32fb4fd03d101a4e9e71277beb4` |
| `p4/protocol.json` | `2b333c41ddc1d603ac4483f6b684559edfba0fac451dd8204434c4fa520f1491` |

The pinned [SpireNet source](https://github.com/Roushelfy/spirenet/commit/c3a0e9a93c84a07e723515015c72aa586005cf70) freezes both stages of checkpoint selection and verifies matching shards. The fresh 20,000-seed confirmation reserve is still unopened.
