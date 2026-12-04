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

The preregistered rule nominated A1-LR25 and its highest-ranked checkpoint, seed 42001 at 1 million decisions (910/1,024 wins). A1-hard10 supplied the strongest distinct trainable reference, seed 42003 at 500,000 decisions (905/1,024). A1-ref stops at this stage under the two-recipe P4 allocation. The reported intervals are diagnostics on development data. P4 adds training seeds 42004 and 42005 for each advancing recipe, with the same 2-million-decision budget and checkpoint opportunities. The P4 allocation ceiling is 15 GPU-hours.

P3 used 19.573 allocated GPU-hours. Screening used 3.796 hours and ranking used 10.599 hours, including retries. The recovery preserved every finalized outcome and reran only missing games. One ranking game required a documented third attempt with a longer evaluator wall limit. It reached the original 30,000-decision cap and was counted as a failure. Both possible binary outcomes had yielded the same recipe ordering and checkpoint identities in the sensitivity check.

## Replication and confirmation registration

P4 added training seeds 42004 and 42005 to A1-LR25 and A1-hard10. Each of the four runs reached 2 million environment decisions. The audit reconciled 5,780,483 learner inputs, 1,379 updates, 12 checkpoints and eight same-version resumes. The common screen scored 3,072 games, and the separate ranking scored 8,192 games. Recovery preserved completed outcomes and reran only the 71 missing screening games and 261 missing ranking games. P4 used 8.759 allocated GPU-hours, including 2.278 for training, 1.778 for screening and 4.703 for ranking.

| Recipe | Mean over five seeds | Worst seed | Paired change versus A1-ref | Paired change versus A0 |
|---|---:|---:|---:|---:|
| A1-LR25 | 88.18% | 87.60% | +1.56 pp [−0.46, +3.68] | +2.05 pp [−0.06, +4.14] |
| A1-hard10 | 86.84% | 85.74% | +0.26 pp [−2.28, +2.74] | +0.70 pp [−1.56, +3.03] |

On the development ranking panel, the selected checkpoints averaged +1.35 pp for A1-LR25 versus A1-hard10 across matched training and game seeds (95% diagnostic interval [−0.27, +3.01] pp). A1-ref comparisons use the three P3 training seeds. The five-seed screening changes from 1 to 2 million decisions were +0.00 pp for A1-LR25 and +0.55 pp for A1-hard10, with both intervals spanning zero. The study kept the 2-million-decision budget given these trends and the three-seed coverage of the direct matched control.

| Training seed | A1-LR25 wins and budget | A1-hard10 wins and budget |
|---|---:|---:|
| 42001 | 910/1,024 at 1,000,000 | 896/1,024 at 1,000,000 |
| 42002 | 904/1,024 at 2,000,000 | 879/1,024 at 1,000,000 |
| 42003 | 906/1,024 at 2,000,000 | 905/1,024 at 500,000 |
| 42004 | 897/1,024 at 2,000,000 | 888/1,024 at 500,000 |
| 42005 | 898/1,024 at 1,000,000 | 878/1,024 at 1,000,000 |

The preregistered selection froze A1-LR25 seed 42001 at 1,000,000 decisions as challenger, A1-hard10 seed 42003 at 500,000 decisions as R-star, and the released S49 EMA as A0. The confirmation protocol fixed 13,312 fresh paired seeds and 39,936 games before submitting the arrays. The estimated joint power for a one-percentage-point gain was 89.37%. The registered allocation is 26.867 GPU-hours for the initial arrays and 12.917 GPU-hours reserved for missing-game retries. Adoption depends on the registered paired lower bounds on the fresh panel.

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
| `diagnostics/p4-2m-and-resume-audit.json` | `a963ff5713bc05c832c1c8ac6fdc8a1db7f1b44cd773b9b9cf571ea882879fb6` |
| `p4/selection.json` | `fdfdb401dd1b37ccbb27c7e0e7325441969d66c186a37648771dae5633e52e31` |
| `p4/REPORT.md` | `4b01178a69c73db25fea5a7a884f6c7e414310ee353a3ae18be77f2e988ed077` |
| `p4/figures/learning-curves-evidence.json` | `77d5b37984f0685fcaad3b88debaacfce9b2762e47bffcb283e01992a8c2fcd5` |
| `p4/replicated-ranking-diagnostics.json` | `8255dcc72928b35c0460932c4ac00bbf10817df16bb1de91c473f57dffb92727` |
| `diagnostics/p5-preregistration-audit.json` | `443bab03b8bb6576a21f2661291ddf8b4c3245d5f2aacbe84f9caa284ce1f0bf` |
| `p5/protocol.json` | `fd6e4ec4191225eaf94feb89299d1bf26c9f71ba6caa45d5264475e53de553eb` |

The pinned SpireNet selection code verifies matching shards. The confirmation code binds the audited replication before releasing the fresh panel. [Selection source](https://github.com/Roushelfy/spirenet/commit/c3a0e9a93c84a07e723515015c72aa586005cf70) [Confirmation source](https://github.com/Roushelfy/spirenet/commit/aa669da)

The sealed confirmation is complete. Its paired results retain the released S49 EMA A0. [Final confirmation report](winrate-confirmation.md)
