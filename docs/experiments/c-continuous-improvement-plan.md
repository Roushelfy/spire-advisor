# Continuous C improvement: reproduce, select, and improve the strongest policy

**Status:** prospective design, training, and validation plan. This documentation change launches no jobs and implements no new controller.
**Updated:** 2026-12-04 (America/New_York).
**Branch:** `research/combat-macro-policy` in both forks.
**Reviewed trainer:** `Roushelfy/spirenet@998080cd80bb80ebea9f1351b167b39290423ccb`.
**Starting evidence:** [completed fixed-policy validation](c-validation-result.md) and [completed 9M continuation study](c-continuation-result.md), frozen at advisor `b2061fa335789167b01b2709c51a8b5f02ac7882`.
**Execution handoff:** [SpireNet research plan](https://github.com/Roushelfy/spirenet/blob/research/combat-macro-policy/docs/WINRATE_RESEARCH_PLAN.md).

## 1. Objective and what the completed experiments establish

Increase complete-run Ironclad A10 win probability with the independent combat/macro C policy. Run a bounded sequence of experiments, preserve the strongest research checkpoint, and verify a selected improvement on new game seeds. The goal is the strongest validated policy found under a stated inference and compute contract. A finite search does not identify the architecture's theoretical maximum; the maximum opened-panel score is not its true win rate. A formal 90% win rate remains an aspiration, not a forecast.

| Completed evidence | Result | Consequence for this cycle |
|---|---|---|
| Fixed C versus A0, 13,056 fresh paired seeds | C 11,399/13,056 = 87.309%; A0 11,390/13,056 = 87.240%; difference +0.069 pp, paired 95% interval [-0.590, +0.728] | Improvement is unconfirmed; retain A0 as the validated deployment baseline |
| Ordinary C continuation, three fixed additional-1M endpoints | 884, 894, 895 wins /1,024; mean 87.012%; -2.441 pp versus this wave's C parent | More steps under the unchanged recipe did not improve the opened-panel result |
| C-UNFREEZE10 | 893, 911, 914 wins; mean 88.477%; +1.465 pp versus C-CONT, interval [-0.195, +3.125]; -0.977 pp versus parent | Reduced regression is a useful lead, not a new best C |
| A1-CONT | 896, 893, 895 wins; mean 87.370%; -1.302 pp versus its parent | Retain A1-fixed; no additional A1 training is allocated in this cycle |
| Re-evaluated parents on U's ranking panel | C-fixed 916/1,024; A1-fixed 908/1,024, versus earlier 913 and 921 | Explain repeatability before interpreting small changes |
| C-UNFREEZE10 screen curve | Mean 85.03% at 250k, 88.67% at 500k, 85.42% at 1M | Evaluate the saved intermediate policies before collecting more training data |

The completed U experiment remains a fixed-additional-1M study with no successful advancement. Later intermediate-checkpoint evaluation cannot change its endpoint or decision. Its original three arms, seeds, losses, restart events, and resource ledger remain intact. The earlier C3 G2 deferral and completed V decision also remain intact. [S1-S4]

There is no established root cause of regression. The public reports contain counts and hashes, but the raw per-game matrices, resolved configurations, and curve sources remain in the authorized cluster data directory. Recover them before making new causal claims. A1's extra zero-decision startup at 500k changed its last segment's `run_start` stream; do not describe the completed cross-route comparison as identical randomness throughout. The direct comparison between the two C arms does not have that additional A1 restart difference. [S2, S3]

## 2. Immutable identities and research roles

| Role | Identity |
|---|---|
| **C-anchor** | Original C-fixed, C-LR25-both / 52004 / 1M; SHA-256 `462b11ef53b633ec302d3d2b2f123c8566e360246a1d26ebbb53dd4f5517b3fd` |
| **Validated/deployed incumbent** | Initially A0 S49 EMA / 41954; SHA-256 `7834cb9f99c75aaee9eb7b919f4fcf1b2ed443b529907e9d014df23ee33fc686` |
| **A1 reference** | A1-LR25 / 42001 / 1M; SHA-256 `bec4928456936f76dd154125a7797ad92f3017cb0d8140d699f7aee38470c8d0` |
| **Working C parent** | Starts as C-anchor; may become a documented provisional research replacement after D1 or a completed round |
| **Cycle nominee** | One new C candidate selected only after the common nomination panel; immutable during the sole final confirmation |

Never overwrite the anchor, parent, or validated weights. Hash both the full training checkpoint and any EMA inference export, and verify acting-tensor correspondence. Each round restores its common parent's complete online/EMA/Adam/normalization/counter state. Preserve parent provenance even when the parent was produced by another continuation branch. The latest saved checkpoint is not automatically the strongest parent.

Keep game v0.114.0, standard Ironclad A10, no card bans, RESET flags 15131, public observations, original run objective and reward/GAE, legal actions, full-run histories, and EMA/greedy policy-only inference. Retain two complete independent experts and cross-mode return/GAE semantics. New shaping, shared networks, a different game version, teacher objectives, search, or changed action access are not part of the automatic allocation below.

## 3. D0: resolve the fixed-policy repeatability question

Source-guard mismatch justified re-evaluating the parents; it does not by itself explain C 913→916 or A1 921→908. Do not assume a bug, a different panel, or a training-induced change to frozen weights. [S2, S5]

Recover the old and new per-seed outcomes and compare:

1. Exact panel hashes, ordered seed lists, final-outcome definitions, turn/decision caps, and completed denominators.
2. Full checkpoint hashes and actual EMA acting-tensor hashes, vocabulary/catalog/tokenizer, Host/game files and RESET/rules.
3. Evaluator revision, inference backend, precision, GPU/software identity, batching, action ordering and tie handling.
4. On a small registered mix of changed-outcome and stable seeds, the first divergent observation, action mask, logits/greedy action, or Host transition.

Use existing logs and fixed-frame replay first. D0 may collect at most **128 complete opened-seed diagnostic games in aggregate**, including all policy/config repetitions. A possible design is 16 seeds × 2 policies × 2 old/new evaluator contracts × 2 repetitions; select the diagnostic seed list before collecting these runs. Report intentionally selected diagnostic cases as diagnostics, not an unbiased win-rate sample. Unresolved infrastructure attempts consume compute; completed capped/lost games remain in the diagnostic record. No sealed or reserved final seed may be used.

The exit is a readable comparison manifest and an explained, stable evaluation contract. If numerical/batching variability is the cause, characterize its action-level consequences and freeze the exact supported settings; do not promise bitwise full-game determinism without evidence. If a real semantic defect requires a correction, record a new evaluator identity and re-evaluate affected references under the new contract. Preserve original reports rather than rewriting them. Unresolved identity or semantic mismatches block new scored comparisons; exceeding the 128-game allowance requires a separately recorded amendment, not an automatic rerun loop.

Pin the evaluator/Host snapshot for the entire new cycle separately from changing training implementations. If the present tooling couples their source guards, add a distinct registration path that binds both identities and preserves all applicable checks. Do not bypass a guard or treat a different complete source manifest as a compatible cache merely because a score is convenient. A changed evaluation contract invalidates incompatible caches and must fit the existing reference and compute budgets.

## 4. D1: evaluate the saved 500k policies without new training

Freeze exactly six existing U checkpoints: C-CONT and C-UNFREEZE10 at **500,000 additional decisions**, each for seeds 54001, 54002 and 54003. Recover their checkpoint hashes and original exact-budget receipts; do not substitute another milestone or a mutable `latest.pt`.

Score all six on the original opened 1,024-seed ranking panel under D0's fixed evaluator, plus C-anchor if a fully compatible reference cache cannot be used. Budget **6,144 candidate games + at most 1,024 reference games = 7,168**. This evaluates a preselected intermediate milestone; it is new development evidence, not fresh confirmation, and leaves U's fixed-1M conclusion unchanged.

Publish all six outcomes, each arm's mean/worst continuation seed, paired contrasts with C-anchor and each other, and the original 250k/500k/1M screen curves. Do not compare percentages from different panels as a learning curve. A single 500k screen peak is not sufficient evidence of improvement.

Choose at most one D1 nominee by ranking wins, then smaller training seed, then fixed arm ID. Retain C-anchor on a tie. A strictly higher same-panel score can nominate a provisional research parent, after identity and runtime checks; it does not change deployment or prove a recipe gain. If D1 finds no improvement, continue from C-anchor. Freeze the common parent and its complete configuration before round 1 training. D1 consumes zero new training decisions and no final-confirmation slot.

## 5. Three bounded C research rounds

### 5.1 First-round matrix

All three arms start from exactly the same full working parent. The selected original or D1 parents inherit a base LR of 7.5e-6. Register the actual value and configuration rather than inferring them from a name.

| Arm | Base LR | Prefix training schedule in both experts | Purpose |
|---|---:|---|---|
| **C-UNFREEZE10** | 7.5e-6 | Prefix frozen before 100k local decisions, then all parameters train | Contemporary matched control |
| **C-SUFFIX100** | 7.5e-6 | Prefix frozen for the entire additional 1M budget | Test preservation of earlier representations |
| **C-UNFREEZE10-LR50** | 3.75e-6 | Same 100k schedule as the control | Test a smaller update without changing the freeze schedule |

The suffix allowlist, relative to each `experts.combat.` and `experts.macro.` root, remains `blocks.6.*`, `blocks.7.*`, `out_norm.*`, `act_refs.*`, `act_ctx.*`, `act_score.*`, `val_dist.*`, and `aux_head.*`. Every other parameter and its relevant buffers belong to the frozen prefix. C-SUFFIX100 preserves separate copies of both experts; it introduces no parameter sharing. Policy teacher and kickstart remain off.

Each round uses at most **three arms × three new continuation seeds × exactly 1M new environment decisions = 9M**. Proposed assignments are 55001–55003, 55101–55103 and 55201–55203 for rounds 1–3. Check global manifests and register collision-free replacements before any scored work. Same seed-to-stream rules are paired across arms; different rounds use different seeds. These are conditional continuations of a selected parent, not independent end-to-end retrainings from S49.

Use common exact stop/save/resume nodes at **100k, 250k, 500k and 1M** in every arm. Score 250k, 500k and 1M; 100k is an unscored boundary. The whole 1M collection budget is charged even if an earlier checkpoint is later selected. All optimizer, EMA, RNG, filtering, staleness and process-lifetime records must cover the whole branch.

### 5.2 Choosing rounds 2 and 3 without an uncontrolled search

After a complete round, write a decision receipt and freeze the next round's parent, control, at most two candidate configurations, three seeds, budgets and comparisons before collecting new outcomes. Within this cycle, ordinary evidence-based choices from the menu below do not require a new user decision at every round. The allocation does not authorize extra arms, hidden hyperparameter grids or a fourth round.

| Evidence from the completed round | Allowed next experiment |
|---|---|
| Longer freezing gives the strongest own-parent improvement | Compare its registered continuation control with one intermediate unfreeze point from the common stop nodes, such as 500k; optionally test one lower-LR candidate relative to the same control |
| Lower LR gives the strongest own-parent improvement | Replicate that recipe with new seeds; optionally test one further factor-of-two reduction or one longer-freeze candidate, changing one factor per candidate |
| Neither stabilizing treatment gives useful improvement | Inspect existing per-expert value errors, KL, parameter displacement, unique/applied exposures and filtering; optionally run a control plus combat-only-learning and macro-only-learning comparison, after the required whole-expert-freeze checks |
| A promising recipe appears late in the cycle | Spend the next available round on new continuation-seed replication from the same documented parent rather than adding another mechanism |
| The same mechanism gives no useful signal in two completed rounds | Retire that configuration family for this cycle; use a remaining allowed diagnostic/replication round or close the cycle with unused budget |

Freeze the actual **absolute** LR in every recipe. For the present stabilization menu, do not automatically go below 1.875e-6 or above 7.5e-6. A candidate differs from its matched control in one registered factor; combining two individually promising changes is a separate later comparison with a suitable control. Keep the reward, GAE, observation/action contract, model size, and data distribution unchanged in these stabilization rounds.

Whole-expert isolation changes which expert learns while both continue acting and providing values on complete runs. It must not terminate a trajectory at the combat/macro boundary or omit continuation value. A failed recipe does not end the C research route. Value-target changes, failure-focused training distributions, C-parent teacher constraints, and decision-time search remain later research directions requiring their own design and allocation; they are not silently funded from unused slots in this cycle.

## 6. Implementation and validation required before the new rounds

The prior freeze/EMA/Adam/RNG implementation exists, but the new cycle cannot be executed by renaming the old three arms. Add a separate protocol version, for example the proposed `c_continuation_round_v1`; retain interpretation and replay of completed `fixed_nine_run_continuation_v1` artifacts. Final-confirmation orchestration also needs a new cycle registration bound to its actual nominee, incumbent, selection receipt and reserve; reusing statistical functions does not make the old C-fixed/G2 registration the new experiment. These names are design proposals, not currently available commands. [S6-S11]

### 6.1 Protocol-driven matrix and stages

Replace new-protocol use of hard-coded `ARMS`, `SEEDS`, `SUITES`, reference roles, endpoint labels and contrast names with explicit registered values. In particular, the old `SUITES = {C: ARMS[:2], A1: ARMS[2:]}` would incorrectly classify the new third C arm as A1. Each arm records architecture, control/candidate role, absolute LR, per-expert parameter schedule, and exact stop/score nodes.

Stages currently take effect at process start. Any new unfreeze threshold must be an existing common stop node, or every arm must receive the same additional registered stop and its restart/RNG costs. C-SUFFIX100 remains prefix-frozen after the 100k, 250k and 500k resumes and through its last update. An end-of-budget receipt must not claim an unfreeze occurred during training merely because a later hypothetical update would use another stage.

### 6.2 Narrow, one-time LR migration

Current `parent_info()` checks base LR 7.5e-6, the loader checks PPO configuration, and the continuation supervisor rejects broad `allow_ppo_config_change`. Implement only the registered first-fork LR difference through a narrow migration; all other undeclared configuration differences remain errors. [S6-S8]

Load the original online/EMA/Adam states, parameter groups, moments, steps, normalization and counters completely. Then use the **target absolute base LR**, inherited schedule age and existing group multipliers to compute the branch's group rates. Preserve normal KL-brake behavior. Do not halve a transient parent group LR or repeatedly multiply rates on each restart. Save the branch's effective configuration; ordinary resume must strictly match it and must not repeat migration or reset learning/EMA age.

### 6.3 Cross-round parent and RNG handling

The old `Branch.start()` rejects a fresh parent already carrying continuation metadata, and its checkpoint lineage assumes a 1M parent. A legal new-parent fork must verify that parent's actual SHA, full configuration, original registration/receipt and lineage. Preserve the old branch metadata as provenance and create new local metadata. Parent decisions come from the real receipt: a saved U 500k policy already has 1.5M lineage decisions; a later descendant can be older.

Each new branch starts local generated decisions at zero, keeps its parent's learner `updates/version/samples_seen`, return state, Adam steps and EMA clocks, and uses that parent's same `initial_updates` offset for all milestones. Load the parent and then initialize the registered new actor/environment, Torch/PPO and confidence-filter streams once. Same-branch resume restores the branch's learner RNG and never repeats the fork. Record actual `run_start` episode-stream semantics; preserve the existing restart behavior instead of promising unsaved game-state restoration. Materialize each study's seed-exclusion manifests independently of removable worktrees.

### 6.4 Frozen state and minimal checks

Frozen prefix parameters have `grad=None`; preserve their Adam moments and steps. Keep frozen online and EMA tensors independently unchanged, including their possible initial differences and relevant persistent/nonpersistent buffers. Active suffixes learn and expert EMA clocks continue. Unfreezing does not reset moments, copy online into EMA, or restart clocks. Audit suffix-only behavior at every stop, not just 100k.

If an allowed later round freezes an entire expert, use the accepted/blocked expert-update contract: skip that expert's optimizer, EMA and expert clock; keep its policy/value forward active. Handle batches containing only frozen-expert rows without invalid backward calls. A single prefix-freeze Boolean is insufficient for different expert schedules.

Use a small fixed real replay and targeted boundary checks to verify: old UNFREEZE10 equivalence under the new registration; suffix-only invariance through all resumes; LR50's exact state restore and nonrepeated LR migration; ordinary resume versus cross-round RNG fork; correct parent lineage and full budget accounting; and old-protocol replay compatibility. Before whole-expert isolation, cover combat-only, macro-only and mixed batches. Register at most **one allocated GPU-hour of fixed replay checks for the whole cycle**, counted inside the compute cap. There is **no new rollout-probe allowance** in this cycle.

## 7. Development panels, checkpoint selection and advancement

### 7.1 Freeze panels and exclusions

Before cycle training, generate and hash disjoint 256-game screen and 1,024-game ranking panels for each of the three possible rounds, one separate 1,024-game common nomination panel, and a sealed final reserve of at most 16,384 seeds. Generation must exclude every known prior training/replay seed, opened development/diagnostic seed and prior-sealed seed; all new panels/reserves must also be mutually disjoint. Exclude all of these evaluation seeds from every cycle training/replay stream and retain the earlier evaluation exclusions. D0/D1 alone use already opened development seeds.

Within a round, all policies share the same panels and evaluator. The screen is for checkpoint choice; open the round's ranking outcomes only after the selected checkpoint list is frozen. New round panels are development data when opened and cannot later become confirmation data. Keep the common nomination panel closed until its entire candidate list is fixed, and final outcomes closed until the final nominee and N are fixed.

### 7.2 Equal checkpoint opportunities, with an explicit new estimand

Every completed run has three screening opportunities: additional 250k, 500k and 1M. Select exactly one checkpoint per run by screen wins, then earlier milestone, then checkpoint hash. Freeze all selections before ranking. Rank one selected policy from every preregistered run, including controls and unfavorable screen results: nine in a three-arm round, or fewer only if the smaller matrix was frozen before outcomes. Unused slots do not authorize additional seeds, arms or checkpoint-ranking opportunities. Report every screen point, selected age and total collection cost.

The new round's recipe statistic is the mean performance of **screen-selected checkpoints under equal 1M collection and three-checkpoint selection opportunities**. It is not a fixed-1M endpoint effect. Do not relabel the old U experiment or claim an unranked new 1M checkpoint has the selected checkpoint's score. This deliberate prospective rule addresses the observed intermediate peak while retaining fair selection opportunities.

| Per-round development allocation | Maximum games |
|---|---:|
| 3 arms × 3 seeds × 3 milestones × 256 screen | 6,912 |
| 3 arms × 3 seeds × 1 selected checkpoint × 1,024 ranking | 9,216 |
| Current working parent, once per panel | 1,280 |
| Immutable C-anchor, once per panel if distinct | 1,280 |
| **Per-round ceiling** | **18,688** |

Deduplicate identical reference identities; use fewer games when the parent is the anchor or a fully compatible cache exists. A0 and A1 are not additional per-round scored references under this allocation. Raw cross-round percentages are not directly comparable because panels change; use each round's paired comparisons and the common nomination panel.

### 7.3 Signals and research replacement

Publish all selected checkpoint results; candidate-minus-control, arm-minus-working-parent and arm-minus-anchor contrasts; per-seed differences; descriptive paired continuation/game-seed intervals; and curves versus generated decisions, unique applied rows, applied exposures and allocated GPU-hours. Applied exposures are not automatically unique environment decisions. Three continuation seeds do not replicate the entire parent-selection history.

A useful recipe signal is at least **+0.5 pp mean selected-policy improvement over the working parent**, positive own-parent differences in at least **two of three** continuation seeds, and a positive mean versus its matched control for an innovation. This guides replication and next-round resource allocation, not a formal significance claim. A control can itself improve and remain a candidate. Require all relevant three-run results for a recipe signal and all six for a paired two-recipe claim; missing or invalid runs cannot be replaced by favorable seeds.

After complete ranking, retain at most one new round nominee by ranking wins, then smaller training seed, then fixed arm ID, considering all arms. A checkpoint can become the next provisional working parent only when its same-panel score strictly exceeds both the current parent and C-anchor; otherwise use the stronger of those references, retaining the current parent on an exact tie. Always retain the original C-anchor and record any return to it. An isolated checkpoint gain without a recipe-level signal remains provisional and does not justify claims of stable training improvement. If no candidate improves, preserve the strongest reference and spend the next allowed round on another supported hypothesis rather than extending a losing run.

## 8. One common nomination and at most one final confirmation

### 8.1 Common nomination panel

Freeze a pool containing C-anchor, at most one D1 nominee, and at most one nominee from each of the three rounds. Deduplicate identical policies. Add the currently validated/deployed incumbent, initially A0. The pool has at most **six policies**, each scoring the separate common 1,024-game development panel: **at most 6,144 games**. This shared panel permits cross-round comparison; it is not sealed confirmation.

Nominate only a new C policy whose score strictly exceeds both the C-anchor and validated-incumbent scores on this panel. Order eligible candidates by wins, then less cumulative lineage training, then checkpoint hash. Ties with a reference retain the reference. If no new candidate qualifies, close the cycle without spending the final slot. Do not re-test the unchanged original C solely to fill a slot or because an old development score was high. If an external validated incumbent changes before this stage, freeze its identity and fit its evaluation into the same six-policy slot; do not silently compare against a superseded baseline.

### 8.2 Final protocol

Default to exactly **two policies: the frozen new C nominee and the then-current validated/deployed incumbent**. C-anchor remains a development reference. An additional anchor or A1 policy on the final panel is outside the default game/compute allocation and needs its own prospective analysis and budget. No mutable latest checkpoint is allowed.

Compute N from this exact pair's common-panel joint outcomes, not from old C-fixed/A0 discordance. Reuse the bounded two-policy statistical method: a +1 pp planning alternative preserving the reference marginal, 20,000 simulations at each examined N, fixed RNG, lower 95% Monte Carlo Wilson power bound at least 80%, grid multiples of 256 at or above 4,096 and any larger conservative analytic start, and a hard ceiling of **16,384 paired seeds**. Verify the planning approximation against the registered finite final test. N remains to be calculated after nomination. The planning effect is not a forecast or a required observed gain.

Freeze the nominee, incumbent, N, ordered reserve prefix, source/runtime identities, exact analysis and retries before opening any final outcomes. Use 100,000 paired bootstrap draws and `inverted_cdf` quantiles. Primary success is a strictly positive lower bound of the two-sided 95% paired interval. If the planning target cannot be met within the remaining game/compute budget, report the limitation and defer; do not auto-expand N or weaken the rule after outcomes.

Completed losses, invalid-action failures and decision/turn caps remain in the denominator. Retry only unresolved infrastructure outcomes under the original seed/policy identity. Missing outcomes make the study incomplete. No added seeds, replacement checkpoint, second finalist, or new test is allowed after looking at results.

This cycle permits **at most one final hypothesis test after all adaptive development and selection**. Selection uses only development outcomes, so the new sealed test assesses the one frozen candidate. Keep an explicit confirmation ledger. There is no automatic second cycle or fresh-test retry after failure; any future programme extension must prospectively address cumulative testing error, for example by fixing the total tests and allocating familywise alpha across them, or by an alpha-spending schedule. Starting a new directory cannot reset that accounting.

If successful, report the fixed-policy gain and absolute win-rate uncertainty, then apply the appropriate inference-integration checks before promotion. Otherwise retain the validated incumbent, publish the full result and preserve any research candidate. No outcome establishes the global maximum attainable C win rate.

## 9. Whole-cycle budgets and autonomous execution boundary

| Allocation | Ceiling |
|---|---:|
| D0 opened diagnostic games | 128 |
| D1 six saved 500k policies plus C-anchor | 7,168 |
| Three research rounds | 27,000,000 new training decisions; at most 9M per round |
| Three rounds' development evaluation | 56,064 games = 3 × 18,688 |
| Common nomination | 6,144 games |
| **All diagnostic/development games** | **69,504** |
| Sole final confirmation | `2N`, at most 32,768 games |
| **All new evaluation games** | **102,272** |
| New rollout probes | **0** |
| Fixed replay diagnostics | At most 1 allocated GPU-hour, inside the total compute cap |
| **Whole-cycle compute** | **100 allocated GPU-hours and 800 allocated CPU-hours**, including diagnostics, analysis, failed launches and retries |
| Concurrent capacity | At most 32 account-wide queued plus running `rtx-mid` GPU requests, including other projects |

The compute ceilings are a prospective planning allocation, not a runtime forecast or already consumed resources. The prior study reported 2.501 training GPU-hours for C's 6M decisions and 7.580 C evaluation GPU-hours; actual slow-task measurements and the new implementation determine safe phase bounds. [S2] Before any phase, freeze numeric per-task wall limits, phase GPU/CPU caps, and a 25% contingency within the remaining whole-cycle ceilings. Do not infer GPU cost solely from decision counts or increase a ceiling automatically.

Maintain one reservation ledger: completed actual usage plus active/pending maximum reservations plus the proposed phase and planned retry headroom must fit all ceilings. Reserve capacity for the common nomination and the possible final test before admitting later optional rounds; release it only on a documented decision to skip confirmation. Do not start an unaffordable matched round, reduce a scored run's budget after seeing performance, or silently truncate a paired group. If the remaining reservation cannot support the next complete phase, close the cycle or record a prospective scope amendment before collecting affected outcomes. Unused allocations are not authority for extra recipes or repeated final tests.

At most three rounds may advance under this plan. A technically valid completed round is followed by the prescribed summary, next-hypothesis choice and frozen registration, without requiring a user response for each ordinary choice within scope. Engineering failures pause the affected work; maintain valid completed evidence and repair only under the same identities or a documented prospective amendment. Stop automatic submissions on any identity mismatch, illegal-action defect, non-finite training, broken state/freeze/RNG invariant, unresolved accounting, exhausted budget or completed cycle. Do not change access controls or expand permissions to keep running.

No new training/evaluation job is launched by this documentation commit. The closed V/U studies and the earlier unused 40M-study reserve remain separate from these new planning allocations.

## 10. Execution sequence and required deliverables

Use a new root such as `runs/c-continuous/<cycle-id>/`, with `diagnostics/`, `midpoint/`, `rounds/01` through `03`, `nomination/`, and `confirmation/`. Preserve old roots. Proposed interfaces and files below require implementation or registration; they are not claims of existing executable commands.

| Order | Task | Completion evidence |
|---|---|---|
| 0 | Freeze cycle scope and evidence | Plan/code identities, references, panel/exclusion manifests, cycle ledger and compute reservations |
| 1 | D0 repeatability | Old/new contracts, per-seed joins, first-divergence traces, bounded diagnostic outcomes and disposition |
| 2 | D1 existing 500k ranking | Six exact checkpoints, complete common-panel outcomes, parent comparison and at most one nominee |
| Parallel with D0/D1 | Round protocol implementation | Versioned matrix/stage/LR/fork support and targeted replay receipts; no scored training before D0 exit |
| 3 | Round 1 | Three recipes, three paired seeds, exact budget receipts, all screening points, frozen selections and complete ranking |
| 4 | Optional rounds 2 and 3 | Evidence-driven registrations, same-parent controls, per-round decisions, lineage and resource reconciliation |
| 5 | Common nomination | Frozen deduplicated candidate list, at most six common-panel evaluations and a single nomination/skip decision |
| 6 | Optional sole confirmation | Pair-specific power/registration, complete fresh outcomes, analysis, deployment disposition and cycle closeout |

Publish small readable outcome/selection/curve tables and manifests alongside hashes, with accessible artifact locations. The root cluster evidence directory is `/mnt/data/zhaofeng/projects/workspace/spire-advisor-combat-macro-policy/`; do not assume a hash and an inaccessible path provide independent reproducibility. Exclude game binaries, weights and large raw dumps from ordinary documentation commits unless their distribution is separately appropriate.

After each completed stage, update a concise status document with what finished, which checkpoint is the research parent and validated incumbent, new decisions/games/GPU-hours, the next registered action, and any blocker. End the cycle with a best-policy table and uncertainty, all unsuccessful configurations, the diagnostic explanation or remaining uncertainty, and the next research hypothesis. Avoid presenting power, development maxima or partially completed runs as achieved win rate.

**Immediate cluster instruction:** recover the old/new fixed-parent outcome tables and exact U 500k checkpoints, register bounded D0/D1, and establish the stable evaluator. Prepare the new round protocol and state-migration checks concurrently. Proceed through the registered research cycle only within its explicit budgets and transition rules.

## 11. Pinned sources

- **S1:** [Completed C-fixed/A0 validation](https://github.com/Roushelfy/spire-advisor/blob/b2061fa335789167b01b2709c51a8b5f02ac7882/docs/experiments/c-validation-result.md).
- **S2:** [Completed 9M continuation results and resources](https://github.com/Roushelfy/spire-advisor/blob/b2061fa335789167b01b2709c51a8b5f02ac7882/docs/experiments/c-continuation-result.md).
- **S3:** [Continuation registration and A1 restart disclosure](https://github.com/Roushelfy/spire-advisor/blob/b2061fa335789167b01b2709c51a8b5f02ac7882/docs/experiments/c-continuation-registration.md).
- **S4:** [Previous fixed-endpoint plan](https://github.com/Roushelfy/spire-advisor/blob/5e7f892a3f7b1a575cfefb72ff0e58d2d9d95d5b/docs/experiments/c-validation-and-continuation-plan.md).
- **S5:** [Existing checkpoint preparation and outcome analysis](https://github.com/Roushelfy/spirenet/blob/998080cd80bb80ebea9f1351b167b39290423ccb/py/scripts/winrate_continuation_outcomes.py).
- **S6:** [Existing branch/stage/RNG implementation](https://github.com/Roushelfy/spirenet/blob/998080cd80bb80ebea9f1351b167b39290423ccb/py/spire/continuation.py).
- **S7:** [Existing fixed-matrix registration](https://github.com/Roushelfy/spirenet/blob/998080cd80bb80ebea9f1351b167b39290423ccb/py/scripts/winrate_continuation_wave.py).
- **S8:** [Learner restore/LR/EMA behavior](https://github.com/Roushelfy/spirenet/blob/998080cd80bb80ebea9f1351b167b39290423ccb/py/spire/learner.py).
- **S9:** [Training continuation entry and stop handling](https://github.com/Roushelfy/spirenet/blob/998080cd80bb80ebea9f1351b167b39290423ccb/py/spire/train.py).
- **S10:** [Current replay and training audit](https://github.com/Roushelfy/spirenet/blob/998080cd80bb80ebea9f1351b167b39290423ccb/py/scripts/verify_continuation_replay.py), [audit](https://github.com/Roushelfy/spirenet/blob/998080cd80bb80ebea9f1351b167b39290423ccb/py/scripts/audit_continuation_training.py).
- **S11:** [Bounded two-policy confirmation implementation](https://github.com/Roushelfy/spirenet/blob/998080cd80bb80ebea9f1351b167b39290423ccb/py/scripts/winrate_fixed_pair.py).
