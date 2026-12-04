# Ironclad A10 sealed confirmation

The study retains the released S49 EMA A0. A1-LR25 cleared the paired lower bound against A1-hard10. Its lower bound against A0 was −0.82 percentage points, below the registered adoption threshold of zero.

## Evaluation

The experiment used Slay the Spire 2 v0.114.0, Ironclad A10, standard rules without card bans, RESET flags 15131, and policy-only greedy EMA inference. It froze three checkpoints before submitting the confirmation arrays. Each checkpoint played the same 13,312 fresh game seeds, for 39,936 complete outcomes. All 156 shards finished on their first attempt.

The preregistration used development-panel discordance and 20,000 simulations. Joint power for a one-percentage-point gain was 89.37%, with a Monte Carlo 95% interval of [88.93%, 89.78%]. The decision required each distinct paired 97.5% lower bound to exceed zero in 100,000 joint paired bootstrap replicates.

| Fixed policy | Training seed and decisions | Wins / games | Win rate | 95% absolute interval |
|---|---|---:|---:|---:|
| A1-LR25 challenger | 42001 at 1,000,000 | 11,530 / 13,312 | 86.61% | [86.02%, 87.18%] |
| A1-hard10 R-star | 42003 at 500,000 | 11,399 / 13,312 | 85.63% | [85.02%, 86.22%] |
| Released S49 EMA A0 | Released checkpoint | 11,552 / 13,312 | 86.78% | [86.19%, 87.34%] |

| Paired contrast | Difference | 97.5% lower bound | 95% paired interval | Exact paired p |
|---|---:|---:|---:|---:|
| Challenger versus R-star | +0.98 pp | +0.29 pp | [+0.29, +1.68] pp | 0.005555 |
| Challenger versus A0 | −0.17 pp | −0.82 pp | [−0.82, +0.48] pp | 0.6358 |

The A0 interval spans zero. The evidence supports retaining the incumbent under the registered rule, with uncertainty about small gains or losses. The challenger point estimate of 86.61% fell short of the 90% stretch target. The three R-star combat-turn caps count as failures. The detailed report includes failures by act and encounter, all outcomes, and scored-decision counts.

## Development evidence

The archive audit reproduced 33,560 original outcomes. C trailed A1 by 1.23 percentage points in the original experiment. The real-frame parity and deterministic resume checks supported the instrumentation and evaluation paths. Opened-panel composition and handoff diagnostics left the regression mechanism unresolved. [Diagnosis and archive reconstruction](winrate-diagnostics.md)

A1-LR25 led A1-hard10 by +1.35 percentage points across five development training seeds. The paired diagnostic interval spanned zero. Limited late-budget improvement and three-seed coverage of the direct A1-ref control supported keeping the 2-million-decision selection budget. The replication report records all five seeds and all checkpoint opportunities. [Screening and replication](winrate-screening.md)

## Compute

P5 used 21.576 allocated GPU-hours on RTX PRO 6000 Blackwell Server Edition. The preregistration reserved 26.867 GPU-hours for the initial arrays and a further 12.917 for missing-game retries.

| Phase | Allocated GPU-hours | Allocated CPU-hours |
|---|---:|---:|
| P0 | 0.161 | 1.208 |
| P1 | 2.189 | 16.061 |
| P2 | 4.735 | 37.879 |
| P3 | 19.573 | 156.594 |
| P4 | 8.759 | 70.086 |
| P5 | 21.576 | 172.641 |

## Evidence

The paths below are relative to `runs/phase2-winrate/ironclad-a10-20261204/` in the project data store. The independent audit verified the complete shard receipts, paired analysis, incumbent identity and Slurm allocation. The incumbent record names the retained checkpoint for the evaluated game and policy contract.

| Artifact | SHA-256 |
|---|---|
| `p5/protocol.json` | `fd6e4ec4191225eaf94feb89299d1bf26c9f71ba6caa45d5264475e53de553eb` |
| `p5/results.json` | `022cad0d010d731a1fa96757c81726c5ffe49e76205422e05f7c08a09ba20230` |
| `REPORT.md` | `b1bc00993a052406d44f20afcd2d8eadc7e42028bfc90b42513d2aa8e19ca255` |
| `diagnostics/p5-final-integrity-audit.json` | `a399a7648488a04e2bac1613b67dd9dc6a94ff536bf720c670e0720075517ff1` |
| `resource-audit/compute.json` | `e5199ff44db08b724c509366e402133403337a7a01fd9ef97fd12cf06c5e3a0e` |
| `incumbent.json` | `373f3692f70ef8b8a173c40847495a450388f036ff72deab6f1c7737aaa9efe9` |

[Registered research plan](winrate-improvement-plan.md) · [SpireNet experiment source](https://github.com/Roushelfy/spirenet/commit/aa669da36b01fd9918cde0a29960aae321cbe5c6)
