# C specialist improvement phase report

The C route passed C0 on 2026-12-04. The first four-recipe screen uses two training seeds and exactly 1,000,000 environment decisions per run. The C1 protocol was frozen before submission. A0 remains the deployment incumbent. C-legacy remains the research incumbent until a new C policy wins the same-panel development comparison. [C specialist plan](c-specialist-improvement-plan.md)

## Fixed references and update verification

| Reference | Frozen identity |
| --- | --- |
| A0 | S49 Ironclad EMA, version 41954, SHA-256 `7834cb9f99c75aaee9eb7b919f4fcf1b2ed443b529907e9d014df23ee33fc686` |
| A1-fixed | A1-LR25, training seed 42001, at one million decisions, SHA-256 `bec4928456936f76dd154125a7797ad92f3017cb0d8140d699f7aee38470c8d0` |
| C-legacy | Original C, training seed 20261307, final checkpoint, SHA-256 `3aca0478ed7cc3d7dbf48ebc1a3aaa1f81b0e46028d79ac23e28e5a6e8c9c452`. The original development tiebreak selected it with 115/128 wins. |

The recovered C-ref used a constant LR of `3e-5`, soft KL threshold `0.004`, hard stop `0.03`, gradient norm cap `1.0`, one PPO epoch, and EMA decay `0.9985`. The three innovations separately change the soft KL brake, clip allocation, or base LR for both experts. [SpireNet update contract at the registered trainer commit](https://github.com/Roushelfy/spirenet/blob/0a14630b14fd21437eed343a93892128ade38b58/docs/experiments/c-update-contract.md)

Fixed RTX replay compared the complete online, Adam and EMA checkpoint tensors with diagnostics on and off. All 2,210 tensors matched. The default update control also matched the prior checkpoint. Each new control reproduced the same 2,210 checkpoint tensors after resume. A targeted CPU suite passed 79 tests and skipped three CUDA-only tests. Four unrelated fast-path KL fixture failures were reproduced on the preceding implementation. The successful C runs use the eager learner and the BF16 CUDA Graph actor.

The online ledger at the registered trainer commit closed for every generated decision. It distinguished the common pair version from each expert's EMA clock. Both experts took 11 optimizer/EMA steps in this preflight.

| C-ref preflight | Combat | Macro | Total |
| --- | ---: | ---: | ---: |
| Generated environment decisions | 47,459 | 18,077 | 65,536 |
| Actor drops at budget shutdown | 9,286 | 4,077 | 13,363 |
| Ring staleness drops | 6,421 | 2,650 | 9,071 |
| Confidence-filtered after ring take | 11,036 | 3,879 | 14,915 |
| Applied value exposures | 20,716 | 7,471 | 28,187 |

## Throughput, caps and submissions

Five unscored training probes produced 327,680 decisions. The slowest observed rate was 468.1 decisions per allocated GPU second. The frozen references each completed 64 diagnostic games on the opened panel. The slowest reference spent 187.2 allocated seconds on 64 games. C0 spent 0.384 GPU-hours and 2.991 CPU-hours, including failed startup attempts. The formal ceilings use the slowest observed rate and 25% contingency.

| Phase | Per-run train wall limit | Per-shard eval wall limit | GPU-hour ceiling | CPU-hour ceiling |
| --- | ---: | ---: | ---: | ---: |
| C1 | 45 min | 16 min | 8.93 | 71.47 |
| C2 | 134 min | 16 min | 26.20 | 209.60 |
| C3 | 134 min | 16 min | 15.33 | 122.67 |

C1 training array `919773` covers C-ref, C-KL-LR, C-CLIP and C-LR25-both at seeds 51001 and 51002. Reference screening array `919774` evaluates A0, A1-fixed and C-legacy on the same 256-seed panel. The trainer uses one `rtx-mid` GPU and eight allocated CPUs per task. Submission checks the user's 32 GPU ceiling. Candidate screening `919776` and selection `919777` depend on exact checkpoint and allocation verification. The original launcher exited before taking any environment decisions because it used the checkout root as the Python working directory. The resubmission uses the same frozen protocol and includes those startup allocations in its budget audit.

The durable evidence is under `runs/c-specialist/ironclad-a10-20261204/` in the project data directory. The main records are `references.json`, `diagnostics/c0-ledger-audit.json`, `diagnostics/c0-throughput.json`, `source/environment.json`, and `c1/protocol.json`. The C1 protocol SHA-256 at submission was `de1323c26851a9ac2fff8d7fc48fd2894e0588e7de459b0a2d0b97320d5c8af3`.

## C1 training verified

All eight runs stopped at exactly one million environment decisions. The training audit reconciled eight million decisions with actor drops, ring admissions and evictions, exactly which rows reached PPO, and expert optimizer and EMA clocks. Every run produced one eligible checkpoint. No rollout action was illegal and no minibatch skipped a non-finite optimizer step.

Training used 2.884 allocated GPU-hours across the eight successful tasks. Individual runs generated 743–780 decisions and applied 365–383 value exposures per allocated GPU second. Across the runs, median inference batches held 24.24–25.36 decisions and median GPU utilization ranged from 68% to 74%. Slurm recorded 2.39–2.47 CPU cores used on average out of eight allocated per task. C-KL-LR used different effective learning rates for the two experts in 116 of 179 and 80 of 180 minibatches, respectively. Each C-CLIP run kept its active experts within the registered clipping budget.

The new evidence is in `c1/training-ledger-audit.json`, `c1/diagnostics/training-throughput-final.json`, `c1/diagnostics/update-control-audit.json`, and `c1/reference-screen-audit.json`.

## C1 selection and C2 replication

The C1 audit verified 2,816 scored episodes, including 2,048 candidate episodes and 768 reference episodes. C1 used 4.690 allocated GPU-hours and 37.528 allocated CPU-hours across training, scoring, audits and the initial failed launches. Each candidate checkpoint was scored on the same 256 episode seeds.

| Recipe | Wins at training seed 51001 | Wins at training seed 51002 | Mean win rate |
| --- | ---: | ---: | ---: |
| C-LR25-both | 216 | 216 | 84.38% |
| C-CLIP | 214 | 217 | 84.18% |
| C-KL-LR | 219 | 211 | 83.98% |
| C-ref | 216 | 208 | 82.81% |

C-LR25-both advanced under the registered rule of highest mean wins. It uses the same base learning rate of `7.5e-6` for both experts. Its screen estimate was 1.56 percentage points above C-ref, with a descriptive paired 95% interval of [−3.52, +6.25] points. The fixed A0 reference won 219/256 games, and both A1-fixed and C-legacy won 221/256. Our deployment incumbent remains A0 and our research incumbent remains C-legacy. The C1 records are `c1/selection.json`, `c1/c1-evidence.json`, and `c1/diagnostics/screen-paired.json`.

After the completed C1 audit, Slurm job `919829` registered C2 and submitted training array `919857` and reference ranking array `919858`. C-ref and C-LR25-both each use the three new training seeds 52001, 52002 and 52003. Each training run has exact one-million and three-million decision checkpoints. The three fixed references have 1,024 ranking episodes each on a panel disjoint from the screen. The initial C2 submissions request six training GPUs and twelve evaluation GPUs, within the user-wide ceiling of 32 `rtx-mid` GPUs. Candidate screening follows the training and ledger audits, and the independent ranking comparison follows checkpoint selection.

The registered C2 protocol is `c2/protocol.json` with SHA-256 `8782365d2f2a1453f402d14f671c30a20d7626133a7333afd48b6ab8b2e1ebcd`.

## C2 fixed ranking references

All 12 fixed reference shards under `919858` completed. The audit matched the frozen checkpoints and all 3,072 scored results on the same ranking seed panel. All games resolved to a win or loss. The reference scoring used 1.661 allocated GPU-hours and 13.289 allocated CPU-hours.

| Fixed policy | Wins / games | Win rate |
| --- | ---: | ---: |
| A0 | 887 / 1,024 | 86.62% |
| A1-fixed | 921 / 1,024 | 89.94% |
| C-legacy | 883 / 1,024 | 86.23% |

On this panel the five-seed G2 rule requires at least 4,461 total wins across five seed-selected C policies, at least three with more than 887 wins, and a selected fixed checkpoint with at least 921 wins. Candidate rankings are still pending. The audited fixed ranking receipt is `c2/reference-ranking-audit.json` with SHA-256 `52d421bac6f41fc0d7c0c11ea73abac22d291da9745549865d6799b4ddc14586`.

All six C2 runs passed the exact one-million decision audit. Their first lifetimes applied 2,148,100 combat and 788,841 macro value exposures. The first optimizer update after each resume continued the checkpoint's pair version, sample count and both expert clocks. The audit is `c2/first-milestones-audit.json` with SHA-256 `7c03140f7b004f6813095647a82afa88d8cd56cd34ac3b08c9ee2a29a50d2170`.

## C2 training complete and candidate screen submitted

All six C2 runs reached the exact three-million decision cap, for 18 million decisions in total. The audit reconciled both lifetimes and their immutable checkpoints for each run. It counted 6,409,886 applied combat value exposures and 2,382,191 applied macro value exposures. Both expert learning-rate ledgers stayed within their registered caps.

The six training tasks used 6.348 allocated GPU-hours and 50.784 allocated CPU-hours. Per task they generated 781–793 decisions and applied 381–389 value exposures per allocated GPU-second. Mean CPU usage was 2.38–2.41 cores from eight allocated. The training and resource receipts are `c2/training-ledger-audit.json` and `c2/training-compute-audit.json`. The resumed utilization window is recorded in `c2/live-continuation-telemetry.json`.

Slurm array `919985` covers the 12 registered checkpoints with 256 episodes each, totaling 3,072 candidate screen games. This uses the shared screening panel previously used in C1. The selected checkpoint for each run then advances to its 1,024-episode ranking comparison. All submissions adhere to the 32-GPU `rtx-mid` account ceiling.

## C2 shortlist and independent ranking

All 3,072 candidate screen games completed. The audit confirmed the one-checkpoint-per-run shortlist against raw results and verified that the ranking panel is disjoint from the screen.

| Recipe | Training seed | Wins at 1M / 256 | Wins at 3M / 256 | Ranked milestone |
| --- | ---: | ---: | ---: | ---: |
| C-ref | 52001 | 189 | 213 | 3M |
| C-ref | 52002 | 218 | 215 | 1M |
| C-ref | 52003 | 214 | 215 | 3M |
| C-LR25-both | 52001 | 224 | 210 | 1M |
| C-LR25-both | 52002 | 224 | 225 | 3M |
| C-LR25-both | 52003 | 217 | 216 | 1M |

The shortlisted policies won 666/768 games for C-LR25-both and 646/768 for C-ref on the selection panel. Array `920015` evaluates each shortlisted policy on 1,024 ranking seeds. It has 24 shards and a scheduled total of 6,144 games. The shortlist audit is `c2/screening-shortlist-audit.json` with SHA-256 `c167f3b5df0d3ea3230f47ac23c52fd0d910533305387428643726a62a79fb58`.

## C2 ranking outcome and C3 continuation

The independent ranking completed all 6,144 candidate games. The full C2 audit closed 18 million training decisions and 12,288 evaluation games, including screening and fixed references. It reconciled 13.736 allocated GPU-hours and 109.912 allocated CPU-hours, including the CPU audit that registered C2.

| Recipe | Wins at seed 52001 | Wins at seed 52002 | Wins at seed 52003 | Mean win rate |
| --- | ---: | ---: | ---: | ---: |
| C-LR25-both | 886 | 903 | 885 | 87.04% |
| C-ref | 878 | 878 | 875 | 85.64% |

Each checkpoint played 1,024 ranking episodes. The paired differences below are in percentage points. The descriptive intervals resample matched training seeds and common game seeds in 20,000 replicates.

| Comparison | 52001 | 52002 | 52003 | Mean | Paired 95% interval |
| --- | ---: | ---: | ---: | ---: | ---: |
| C-LR25-both minus C-ref | +0.78 | +2.44 | +0.98 | +1.40 | [−0.68, +3.48] |
| C-LR25-both minus A0 | −0.10 | +1.56 | −0.20 | +0.42 | [−2.02, +2.83] |
| C-LR25-both minus C-legacy | +0.29 | +1.95 | +0.20 | +0.81 | [−1.56, +3.16] |
| C-LR25-both minus A1-fixed | −3.42 | −1.76 | −3.52 | −2.90 | [−5.11, −0.68] |
| C-ref minus A0 | −0.88 | −0.88 | −1.17 | −0.98 | [−3.19, +1.27] |
| C-ref minus C-legacy | −0.49 | −0.49 | −0.78 | −0.59 | [−2.80, +1.63] |
| C-ref minus A1-fixed | −4.20 | −4.20 | −4.49 | −4.30 | [−6.41, −2.18] |

At the same decision budget, C-LR25-both applied 0.24% more value exposures in total. Ring staleness was 23.09% for combat and 27.49% for macro, compared with 22.87% and 27.23% for C-ref. Exposure-weighted combat KL ranged from 0.00107 to 0.00118 across the C-LR25-both seeds and from 0.00467 to 0.00513 across C-ref seeds. Macro KL ranged from 0.00061 to 0.00068 and from 0.00308 to 0.00329, respectively.

The C2 retirement rule keeps both recipes. C3 array `920090` was submitted with four jobs, one per recipe and new training seed 52004 or 52005. The four runs use up to 12 million decisions and the same fixed 1M and 3M opportunities. A0 remains the deployment incumbent while the five-seed selection and confirmation-eligibility gates are pending.

If C-LR25-both ranks first at C3, its two new seed-selected policies each need at least 888 wins and at least one needs 921 wins to satisfy G2. Those conditions also meet the five-seed mean requirement. C-ref remains the matched control, with all three C2 seed-selected policies below A0 on this panel.

The evidence is in `c2/selection.json`, `c2/learning-curves.json`, and `c2/phase-evidence.json`. The C2 phase evidence SHA-256 is `35c8cc4f049ba978e509cb14c2f9897a58d8b32de13a715a45627a2c6f7eb1e2`. The C3 protocol SHA-256 is `98fb89c8013a6dd607bffd60839aa85778050e75c5a61535cc4d04e21cfaff1d`.

## C3 first milestones and resume

All four C3 jobs started between 17:47:46 and 17:48:54 UTC and ran on one `rtx-mid` GPU each. Their actual configuration and first PPO update matched the registered seed, independent S49 initialization and recipe learning rate. The launch receipt is `c3/launch-audit.json` with SHA-256 `98b2663597f24cfe7200316453602b8633bf0098816b639a143a58481d21dea1`.

All four runs reached the exact 1M milestone for four million decisions in aggregate. They applied 1,445,828 combat and 516,989 macro value exposures. The first resumed PPO update continued the saved pair version, sample counters and both expert clocks in all four runs. The first-milestone receipt is `c3/first-milestones-audit.json` with SHA-256 `38e2ef71e7ccf470f81cd20ae5f68cd260d1929e895864ce6ac456a66a69b539`.

## C3 training complete and screening active

All four C3 runs reached exactly three million decisions, bringing C1–C3 to the registered total of 38 million training decisions. The C3 audit reconciled both training lifetimes and all eight frozen checkpoints. Across 12 million C3 decisions it counted 4,307,410 combat and 1,552,219 macro applied value exposures. Both recipes stayed within their registered expert learning-rate caps.

C3 training used 4.264 allocated GPU-hours and 34.113 allocated CPU-hours. The four tasks generated 760–792 decisions and applied 369–387 value exposures per allocated GPU-second. Mean CPU usage ranged from 2.39 to 2.43 cores from eight allocated. The training ledger is `c3/training-ledger-audit.json` with SHA-256 `273b05232666564f094d0a58545749413891c81c49b2d4eef411a13cf876cd9e`. The compute and mode receipt is `c3/training-compute-audit.json`.

The audited 1M and 3M checkpoints entered screening array `920186`. Its eight one-GPU shards run 256 games each on the registered screening panel. The independent ranking follows the shortlist audit.

## Five-seed ranking, research incumbent and confirmation decision

C3 completed all 2,048 screen and 4,096 ranking games. The full audit reconciled 8.247 allocated GPU-hours and 65.973 allocated CPU-hours. The C1–C3 core evaluation budget closed at 21,248 games. `c3/screening-shortlist-audit.json` links the verified screen rows to the ranked checkpoints, and `c3/learning-curves.json` contains both milestones and each seed's selected ranking results across C2/C3.

| Training seed | C-LR25-both wins / 1,024 | C-ref wins / 1,024 | Paired win difference |
| --- | ---: | ---: | ---: |
| 52001 | 886 | 878 | +8 |
| 52002 | 903 | 878 | +25 |
| 52003 | 885 | 875 | +10 |
| 52004 | 913 | 882 | +31 |
| 52005 | 904 | 877 | +27 |
| Mean win rate | 87.71% | 85.74% | +1.97 pp |

The paired descriptive 95% interval against C-ref was [+0.25, +3.69] points. The mean differences against A0, C-legacy and A1-fixed were +1.09, +1.48 and −2.23 points respectively. The five-seed mean and three seed-selected policies cleared the A0 conditions. The selected policy won 913 games and A1-fixed won 921 on the same panel, leaving the G2 checkpoint condition unmet.

The new research incumbent is C-LR25-both seed `52004`, the 1M checkpoint evaluated with greedy EMA inference. Its SHA-256 is `462b11ef53b633ec302d3d2b2f123c8566e360246a1d26ebbb53dd4f5517b3fd`. A0 remains the deployment incumbent. The preregistered decision in `confirmation/gate-decision.json` deferred confirmation and opened zero fresh games. The C3 phase audit is `c3/phase-evidence.json` with SHA-256 `c58e80893fd236425bface0fc0f3929ffdf723646a4154bb0a6f52f42397459d`.

## Frozen A0 teacher continuation preflight

The W4 matched control uses policy coefficients `0.00` and `0.05` with the same frozen A0 teacher, an EMA actor, and the parent recipe's confidence thinning. A CPU audit restored both arms from C-legacy and separately from the C1 C-LR25-both checkpoint. Each restore matched 440 online, 440 EMA and 1,320 Adam state tensors and preserved both expert clocks, learner counters, CPU RNG state and PPO shuffle RNG state. Against a strict restore of the original recipe, both arms kept the same optimizer-group learning rates and effective `micro_tokens=24576`.

The preflight consumed zero new environment decisions. The two CPU receipts are `diagnostics/w4-legacy-resume-audit.json` and `diagnostics/w4-c1-winner-resume-audit.json`. [SpireNet teacher implementation and update contract](https://github.com/Roushelfy/spirenet/blob/b366d07f7e2f62af61a2b4bbcd7c53e1648dc166/docs/experiments/c-update-contract.md)

The teacher milestone verifier now binds the parent's optimizer update count and checks every new update before allowing a checkpoint to be scored. Six existing C2 milestones still verify with their original protocol. Teacher admission was exercised with the real C-legacy checkpoint and simulated C3 budget outcomes covering unused core games and a separately allocated screen. The readiness checks launched zero Slurm tasks. [SpireNet continuation milestone contract](https://github.com/Roushelfy/spirenet/blob/6cddb03a038797210513ceb3b89489d5d7f576c3/docs/experiments/c-update-contract.md)

The highest-ranked C2 checkpoint, C-LR25-both seed 52002 at 3M decisions, also passed both teacher restore checks. The audit preserved the parent pair version and update count of 534, both expert clocks of 537, and all online, EMA and Adam tensors. This CPU preflight executed zero environment decisions. Its receipt is `diagnostics/w4-c2-best-resume-audit.json` with SHA-256 `8636b266bc98a36babbd2bad61e2a09e051c324aa278252dcd7bd45150ae0edc`.

## W4 teacher protocol and probe launch

The selected C-base from C3 passed the separate restore audit in `diagnostics/w4-c3-parent-resume-audit.json`. The registered comparison gives C-T0 and C-T05 the same parent checkpoint, frozen A0 teacher, optimizer state and continuation schedule. Probe array `920239` uses 32,768 environment decisions per arm. The registered follow-on has two paired training seeds and a 375,000-decision checkpoint per arm and seed, after the probes pass the timing and update-ledger gates.

The entire W4 allocation allows 1,565,536 new decisions, 2.667 GPU-hours and 21.333 CPU-hours. It separately registers 1,024 scored games on the opened screen panel. This preserves the completed 21,248-game core evaluation ledger. The W4 protocol SHA-256 is `8ebd68bd0faa7a358b029bc103280b4cac294ff896026cdf20a91b3d7257c266`.

## W4 teacher comparison results

Both probes completed 32,768 decisions and all four scored training runs completed 375,000 new decisions each. The audits verified continued Adam and EMA counters from the same C-base. The positive teacher coefficient produced 255,533 applied combat teacher exposures and 93,032 applied macro teacher exposures across its two scored runs. Both matched control runs recorded zero applied teacher exposures. Slurm arrays `920239`, `920242` and `920252` closed all W4 probes, training and screening. Actual W4 usage was 1.299 allocated GPU-hours and 10.391 allocated CPU-hours.

| Recipe | Wins at seed 53001 / 256 | Wins at seed 53002 / 256 | Mean win rate |
| --- | ---: | ---: | ---: |
| C-T0 | 223 | 224 | 87.30% |
| C-T05 | 226 | 218 | 86.72% |

The teacher arm's paired differences were +1.17 and −2.34 percentage points, with a mean of −0.59 and a descriptive 95% interval of [−5.47, +4.30]. The screen leaves the teacher effect uncertain. C-LR25-both seed `52004` remains the research incumbent on the independent ranking panel. The W4 training and score receipts are `w4/training-evidence.json` and `w4/result.json`. The W4 result SHA-256 is `0eb552c3665976f6e340a037eeffbf88bbe0542df9a985d50f39fe93e0bba4fe`.

## Confirmation power preflight

The power pipeline used the previously opened C2 ranking outcomes for the highest-ranked C2 candidate and the two frozen references. Under the registered one-percentage-point planning alternative, the C2 diagnostic evaluated 14,080 games per policy in 20,000 simulations. Its joint power lower Wilson bound was 91.16%. Across these simulated panels, the numerical validation bounded the average conditional probability of a decision disagreement between the planning proxy and the final 100,000-draw bootstrap at 0.115 percentage points. The C3 disposition controls confirmation eligibility and its actual sample size. The diagnostic used zero fresh games. The receipts are `diagnostics/w5-c2-power-pipeline-check.json` and `diagnostics/w5-finite-bootstrap-preflight.json`.

## Bounded phase closeout

The phase generated 39,893,216 training decisions including C0 and W4. The reserve retains 106,784 decisions. Evaluation closed 21,248 core development games, 192 preflight diagnostic games and the separately allocated 1,024 teacher screen games. A0 remains the deployment incumbent under the registered G2 disposition, which opened zero fresh confirmation games.

`study-closeout-evidence.json` maps W0 through W5 to their audited receipts and source commits. Its SHA-256 is `65695320dc4e3bcc3db336f032934649cb0491f742cf63e75c68ba0359f182c7`. The next hypothesis in the ordered plan is `C-UNFREEZE10`, with a separate matched allocation needed for a scored wave. [Registered C specialist plan](https://github.com/Roushelfy/spire-advisor/blob/c94691e27893faef3cc8a004540dcd6696b3917d/docs/experiments/c-specialist-improvement-plan.md)

## Next phase: planned confirmation and continuation

The [new execution plan](c-validation-and-continuation-plan.md) prospectively registers two tasks: validate the fixed C-LR25-both 52004/1M policy against A0, and compare ordinary continuation with C-UNFREEZE10 under a new 6M-decision allocation. The old G2 deferral, zero fresh confirmation games, and all completed results above remain unchanged. The new primary question does not require matching A1 before evaluating C against A0. This paragraph records a plan, not launched jobs or new results.

## A1 continuation amendment: planned, not launched

The [amended execution plan](c-validation-and-continuation-plan.md) preserves the two C arms and their 6M decisions, and adds **A1-CONT: three new continuation seeds x 1M decisions = 3M**, for **9M scored decisions** across nine runs. A1-fixed remains the immutable A1-LR25 42001/1M reference; each A1-CONT run restores its full single-model training checkpoint in a separate directory. These are stochastic continuations from one selected parent per route, not independent retrainings of each architecture.

The three arms share new seed assignments, the additional-1M endpoint, evaluation panels, and a matched unscored 100k restart. A1 remains fully trainable throughout. Development evaluation now allows 6,912 screening games, 9,216 endpoint ranking games, and up to 2,560 games for both frozen references: **18,688 without cache, 16,128 with both valid reference caches, or 17,408 with one**. The existing optional C probe allowance remains 65,536 decisions; no extra A1 rollout probe is included. The default fixed-C/A0 confirmation protocol and its budget remain unchanged. This amendment records design, training, and validation plans only; it reports no new jobs or outcomes.

## V/U completion and next continuous C cycle

The subsequent [fixed-policy validation](c-validation-result.md) and [nine-run continuation study](c-continuation-result.md) are now complete. C-fixed won 11,399/13,056 fresh games and A0 won 11,390; the +0.069 pp difference had paired 95% interval [-0.590, +0.728], so A0 remains the validated deployment baseline. U completed 9M new decisions and 18,688 development games. C-CONT, C-UNFREEZE10 and A1-CONT averaged 87.012%, 88.477% and 87.370% on the ranking panel; every new endpoint fell below its own re-evaluated parent. C-anchor and A1-fixed remain the research references. These reports supersede the earlier prospective status paragraphs without altering their historical contents.

The [new continuous C plan](c-continuous-improvement-plan.md) first explains fixed-parent re-evaluation differences and scores the six existing C 500k policies. It then allows up to three C research rounds, at most 27M new training decisions, a 100 allocated GPU-hour / 800 allocated CPU-hour cycle cap, and at most one new two-policy confirmation. The first matrix compares UNFREEZE10, suffix-only training for the full budget, and UNFREEZE10 with half the base LR. Later rounds follow recorded evidence and bounded choices. The new screen-selected checkpoint statistic is prospective; U's original fixed-1M outcome remains unchanged. This paragraph records a plan, not newly launched jobs or new scores.
