# Ironclad A10 replication and diagnosis

The next-stage study uses the Slay the Spire 2 v0.114.0 Host, Ironclad A10, policy-only greedy evaluation, S49 EMA initialization, and public RESET flags 15131. Protocol and evidence files are in `runs/phase2-winrate/ironclad-a10-20261204/` under the project data directory.

## Historical reproduction and engineering checks

The reproduction audited 33,560 completed evaluation outcomes across 140 result shards, retained 255 completed outcomes during the archived retry, and recovered the original paired results. B minus A1 was −0.34 percentage points with a 95% interval of [−1.43, +0.75]. C minus A1 was −1.23 points with an interval of [−2.29, −0.19]. The archive records frozen checkpoint hashes and runtime versions. It has no separate checkpoint-at-launch hash for every original shard. The recovered shaping scale was 0.25 throughout, with a primitive discount of 1.0.

Real-frame parity used 1,612 frames drawn from 18,414 recorded public decisions. Same-shape comparisons agreed exactly. Across batch shapes, 19 frames changed greedy row among near-tied choices. The paired-refresh check kept old in-flight outputs and adopted both new experts together. With deterministic CUDA math and the scheduled LR restored, interrupted and uninterrupted fixed learner replays matched exactly in parameters, optimizer, RNG and learner metrics. The ordinary CUDA path showed small numerical differences.

The historical accounting closed all 27 process lifetimes. At the planned pauses, 21,110 rolled-out samples were queued or released after the last snapshot and never taken by the learner. The historical logs lack per-objective backward exposures. New eager-learner instrumentation collects actual backward and applied exposures, KL, clipping, gradient norms, learning rates and parameter displacement by mode or parameter partition as appropriate.

## Opened-panel diagnosis

The initial 256 opened seeds and a single bounded extension used 512 games per training-seed pair. The six historical reference shards from each slice reused the same checkpoint roles, rules and Host contract. The two mixed compositions consumed 3,072 new games in total.

| Challenger versus diagnostic comparator | Change in win rate | Paired diagnostic 95% interval |
|---|---:|---:|
| C combat / A1 macro versus A1 / A1 | −0.33 pp | [−2.93, +2.21] |
| A1 combat / C macro versus A1 / A1 | +0.65 pp | [−2.02, +3.39] |
| C / C versus A1 / A1 | −1.17 pp | [−4.10, +1.76] |
| A1 combat / C macro versus C / C | +1.82 pp | [−1.11, +4.88] |

A1 combat / C macro improved on C / C in all three training-seed pairs. This direction and the larger combat-side KL tail in the instrumented C replay motivate a combat-only LR screen. The intervals leave the practical gain uncertain. Changing one partner changes which states the other partner encounters.

The failure review replayed 24 historical A1-win/C-loss pairs, eight wins in the reverse direction, and eight common losses. At the first divergence both policies had the same recorded public state in all 40 pairs. Thirty-three first divergences occurred in combat, including all eight reverse cases. Two C replay outcomes differed from the historical result. Aggregate comparisons retain the historical reference rows. Public case traces include legal alternatives, state, resources and terminal details. They support tactical, route and resource-timing hypotheses, with some distinct action rows sharing a displayed name.

The independent calibration cohort used 24 fresh game seeds for each of six fixed checkpoints and completed all 144 games. Entry/exit value MAE was 0.270/0.266 for A1 and 0.289/0.286 for C. Entry/exit pwin Brier scores were 0.093/0.091 and 0.113/0.111, respectively. Each critic was scored against completed shaped returns from its own fixed policy. The trace retained both active values, primitive rewards, macro spans, bootstrap status and stratified calibration. The resource audit found a visible permanent deck in 13,144 macro frames and observed 33,257 combat frames with no permanent deck. The pinned catalog and adjacent public states supplied both Feed growth and no-growth cases.

P0 and P1 consumed 2.350 allocated GPU-hours. One failed extension preflight was counted and exited before play. Its retry used the same predetermined panel slice.

## Locked development screen

P2 assigns each recipe seeds 41001 and 41002, with EMA checkpoints at 250,000 and 500,000 environment decisions. Its disjoint 256-game screening panel, 1,024-game ranking panel and 20,000-game confirmation reserve were generated before training. The five recipes share the archived post-profile 32-Host CUDA Graph actor and eager PPO learner with mode diagnostics.

| Recipe | Paired training control | Isolated change |
|---|---|---|
| A1-ref | | Single-model continuation reference |
| A1-LR25 | A1-ref | Nominal LR of 0.0000075 |
| A1-hard10 | A1-ref | 10% recent training-seed replay target |
| C-ref | A1-ref | Independent combat and macro models |
| C-combat-LR50 | C-ref | 0.5× LR for combat AdamW groups |

The screen allocates 5 million decisions. Initial Slurm limits total 12.717 GPU-hours against a 15 GPU-hour cap. The screening runs are in progress. The strongest fixed policy has yet to be nominated or evaluated on the confirmation reserve.

## Evidence locations and identity

| Item | Relative path or revision |
|---|---|
| Reproduction and historical accounting | `diagnostics/reproduction.json`, `diagnostics/accounting.json` |
| Paired composition, trace and calibration | `diagnostics/composition-512/`, `diagnostics/handoffs/`, `diagnostics/handoffs.parquet` |
| Resource visibility and Feed labels | `diagnostics/resource-coverage.json` |
| P1 hypothesis decisions and evidence manifest | `diagnostics/P1-DIAGNOSIS.json`, SHA-256 `30a37487ea06621939ecbb7d472bc14a5379f5504d1cb769955e89121791c408` |
| P2 frozen protocol | `p2/protocol.json`, SHA-256 `9235f4f87cc13767657f995959c7749a7c4af74a6efbc6956f731842b6a27ed0` |
| Trainer source for P2 | `b0671be` on the independent SpireNet fork |
