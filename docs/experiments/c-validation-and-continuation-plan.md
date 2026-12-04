# Validate the current C policy and compare C/A1 continuation

**Status:** historical protocol for the completed V/U studies. See the [formal validation](c-validation-result.md) and [9M continuation result](c-continuation-result.md). The original protocol below remains unchanged as experimental history.
**Updated:** 2026-12-04 (America/New_York).
**Branch:** `research/combat-macro-policy` in both forks.
**Reviewed implementation:** `Roushelfy/spirenet@6cddb03a038797210513ceb3b89489d5d7f576c3`.
**Preceding study:** [completed C specialist results](c-specialist-status.md), report frozen at advisor commit `15aa4a19254f58f7dd3a267b8e3d4ecbad103965`.
**Training handoff:** [SpireNet execution plan](https://github.com/Roushelfy/spirenet/blob/research/combat-macro-policy/docs/WINRATE_RESEARCH_PLAN.md).
**A1 amendment:** add a bounded single-model continuation arm to the [initial 6M C continuation plan](https://github.com/Roushelfy/spire-advisor/blob/4fdf280dfe8bade469c3cb5a6f66936c18c500d3/docs/experiments/c-validation-and-continuation-plan.md); preserve C's 6M allocation and V's fixed-policy protocol.

**Current execution plan:** [Continuous C improvement](c-continuous-improvement-plan.md): explain fixed-parent repeatability, score the existing 500k C policies, then run at most three bounded C research rounds with at most 27M new decisions and one final confirmation. The new rounds use an explicitly registered screen-selected checkpoint statistic; that prospective choice does not alter this completed study's fixed-1M endpoint or unsuccessful advancement decision.

## 1. Decision and relationship to the previous protocol

Run two distinct tasks:

1. **V: validate the current fixed C policy against A0.** Determine whether an improvement already exists, without requiring more training first.
2. **U: compare C continuation, C staged unfreezing, and A1 continuation.** Preserve 6M decisions for the two C arms and add 3M for a contemporary single-model continuation reference, for 9M scored decisions in total.

The confirmation checkpoint is immutable. U trains separate copies and cannot replace that checkpoint during V. V can execute while U engineering and training proceed, subject to the common compute cap. C remains the main research route, with two independent full combat/macro actors. A1 retains one original full network and a bounded opportunity to produce a stronger deployable policy.

The ultimate objective is complete-run win probability. The selected A1-LR25 previously scored 86.61% versus A0's 86.78% on 13,312 fresh paired seeds (difference -0.17 pp, 95% paired interval [-0.82, +0.48]); its five-seed development mean change from 1M to 2M decisions was +0.00 pp. These results motivate a limited continuation experiment, not permanent retirement of A1 or an assumption that longer training will help. The current opened ranking scores of A1-fixed 921/1,024 and C-fixed 913/1,024 do not establish fresh superiority of either route. [S1, S11, S12]

This is an explicit prospective amendment to the [preceding C plan](c-specialist-improvement-plan.md). For V, it replaces the old requirement to match A1 on development and then beat both A0 and A1 in confirmation. The new primary question is whether one fixed C policy improves on the current A0 deployment baseline. It does not claim superiority to A1 or that the average C training method is better than single-model training.

Preserve the original C3 G2 decision and its `confirmation/gate-decision.json`: that study did not pass its registered gate and opened zero fresh confirmation games. Do not edit that decision into a success, repurpose its result namespace, or fabricate an old selection record for a new launcher. Register V under a new study/protocol identity before new outcomes are opened. [S1, S2]

| Item | Starting evidence or new goal |
|---|---|
| Current best C | C-LR25-both / seed 52004 / 1M / EMA-greedy: 913/1,024 development wins, 89.16% |
| Same-panel A0 | 887/1,024, 86.62%; best-C point difference +2.54 percentage points |
| C recipe robustness | Five-seed development mean 87.71%, versus C-ref 85.74%; all five paired seed differences positive |
| Why old G2 stopped | A1-fixed won 921/1,024; C did not meet the additional A1 condition |
| V goal | Fresh paired evidence that this exact C policy has higher complete-run win probability than A0 |
| U goal | Improve each route beyond its frozen parent; test C staged unfreezing against C continuation and compare practical C/A1 continuation outcomes |
| Long-term goal | Maximize validated complete-run win probability, with C as the main research line; 90% policy-only Ironclad A10 remains an aspiration |

These development percentages are not fresh confirmation results. The preceding +1.97 pp interval compares new C with C-ref, not A0. The teacher coefficient 0.05 follow-up was inconclusive and did not replace best C. [S1]

## 2. Freeze identities and recover readable evidence

| Role | Exact policy identity |
|---|---|
| **C-fixed**, parent of U's two C arms | C-LR25-both / 52004 / 1M; SHA-256 `462b11ef53b633ec302d3d2b2f123c8566e360246a1d26ebbb53dd4f5517b3fd` |
| **A0** | S49 Ironclad EMA / version 41954; SHA-256 `7834cb9f99c75aaee9eb7b919f4fcf1b2ed443b529907e9d014df23ee33fc686` |
| **A1-fixed**, required U parent/reference and optional V reference | A1-LR25 / 42001 / 1M; SHA-256 `bec4928456936f76dd154125a7797ad92f3017cb0d8140d699f7aee38470c8d0` |

Recover and hash-check artifacts from the existing authorized project data store. U requires the full training checkpoint for each parent: online and EMA weights, Adam state, return-normalization state, schedules, counters, and learner RNG. If evaluation used a separate EMA export, record both hashes and verify its acting tensors against the full checkpoint; an inference export need not contain optimizer state. A1-fixed and C-fixed remain immutable. Their trainable descendants use new run directories, identities, and output paths. Missing A1 training state blocks A1-CONT rather than permitting an unregistered EMA-only or fresh-optimizer substitution.

Recover the 1,024-row development outcomes for **this C-fixed and A0**, their panel manifest, selection receipts, and runtime identities. Join by exact game seed, with one finalized outcome per policy per seed. Publish a small readable paired table containing outcome, checkpoint hash, source/evaluator identity, cap/invalid status, and shard receipt. An inaccessible artifact path and hash do not enable independent reproduction.

Retain game v0.114.0, standard Ironclad A10, no card bans, `reset_flags=15131`, public observations, pinned Host/catalog/vocabulary/tokenizer, rules, and EMA/greedy policy-only inference. Record backend and batching settings. A game, observation, rule, or inference change requires its own matched baseline and is outside this amendment.

## 3. V: new two-policy confirmation

### 3.1 Primary comparison and optional A1

Default to **C-fixed and A0**, sharing fresh game seeds. The estimand is their complete-run win-rate difference, conditional on these frozen deployable policies. The five-seed C average is not a deployable challenger; do not reselect C from fresh outcomes.

A1-fixed is not required in V; A1-CONT is a required arm of U. If A1-fixed is added on V's panel, freeze its identity, descriptive secondary analysis, and budget before any outcomes are opened. It does not gate the C-versus-A0 primary conclusion. A formal additional claim against A1 needs a preregistered multiplicity procedure, such as testing it only after the primary comparison passes. An unregistered later comparison is exploratory or uses another fresh panel. Never insert an A1-CONT checkpoint into this fixed-C confirmation.

Even if A1 is present, compute the primary decision from the `[C-fixed, A0]` two-column matrix. Do not use a three-column `passes_all` result as the primary gate; analyze A1 in its separately registered branch.

At fixed N, the default costs `2N` games. Adding A1 costs `3N`, a 50% increase. No A1 games are included in the default allocation below.

### 3.2 Determine N from the actual selected pair

N is **not yet computed in this document**. Fix it in the run protocol from C-fixed/A0 paired development data before collecting fresh results.

| Planning field | Required setting |
|---|---|
| Input | One paired binary outcome row for current C-fixed and A0 per development seed |
| Planning effect | `p(C) = p(A0) + 0.01` |
| Alternative | Freeze the current two-column `alternative()` rule: preserve A0's marginal distribution and move C outcome mass within reference cells to attain the target; publish the four joint probabilities |
| Simulations | 20,000 simulated studies at each examined N; fixed power RNG |
| Required power | Lower two-sided 95% Monte Carlo Wilson bound at least 80% |
| N grid | Multiples of 256, at or above 4,096 and any larger conservative analytic starting estimate |
| N ceiling | 16,384 seeds; an explicit finite limit passed to the planner |
| Final analysis | 100,000 paired bootstrap replicates; fixed analysis RNG; `inverted_cdf` quantiles |

`winrate_confirmation.py` already accepts two or three columns. Reuse and verify its two-column statistics. Check the conditional-bootstrap planning proxy against the finite 100,000-draw final rule for this pair's distribution, recording the numerical tolerance and result. Reuse valid tests; add only coverage required for the new inputs and bounded registration. [S7]

Do not reuse the C2 candidate's 14,080-seed preflight: both checkpoint and primary comparisons differ. If no N within the ceiling meets the target, amend the allocation before opening outcomes or defer V. The one-point planning effect is neither a forecast nor a minimum observed gain required for success. [S1]

### 3.3 Panel, registration, and launch evidence

Generate a new panel excluded from all known training/replay seeds, opened development/diagnostic panels, and prior sealed panels. Freeze it before U rollout collection and include it in U's seed exclusions. Store generation rules and the cross-study exclusion manifest. This panel remains excluded from training/replay after opening.

Before submission, publish protocol/hash, exact checkpoint/source hashes, environment/inference manifest, N/power receipt, analysis RNG/quantiles, ordered shard jobs, compute caps, retries, and the old-study amendment link. Verify actual runtime identities at launch. Any required new code receives its own frozen implementation SHA; the reviewed SHA above does not imply new orchestration already exists.

Add a new explicit registration mode, such as the proposed `fixed_policy_pair_v1`. The statistical functions support two policies, but `winrate_final.py` registration remains coupled to the broad study's P2/P3/P4 evidence, R-star selection, and P5 directory; its old planner can use `pool_size=None`. New orchestration must bind this study's two identities, source selection and old deferred-G2 record, finite bounds, and complete exclusions. Preserve old registrations. Do not disable their gates, forge their inputs, or silently enlarge a reserve. [S7, S8]

Reuse the shard runner's source/checkpoint/panel/job hashes, launch receipts, immutable task identity, and missing-only retry handling. Keep V's frozen files separate from U outputs, never following a mutable `latest.pt` path. A launch/pairing smoke may use at most **64 completed games total** on opened diagnostic seeds; both policies count. Reuse compatible cached checks where possible. This smoke cannot select a different checkpoint and is separate from fresh N. [S10]

### 3.4 Analysis and disposition

For each seed, use `d = win(C) - win(A0)`. Resample paired rows, or exactly equivalent joint binary counts. Report absolute rates, paired difference/95% interval, C-only/A0-only wins, exact paired-test sensitivity, and all cap/invalid outcomes.

**Primary success:** the 95% two-sided paired bootstrap interval for C minus A0 has lower bound strictly greater than zero. This is the existing 97.5% one-sided lower-bound rule for one contrast. A sensitivity test cannot replace it after outcomes are seen.

| Result | Decision |
|---|---|
| Lower bound greater than zero | Confirm this C exceeds A0 under the fixed contract; promote it to the validated strategy baseline after applicable inference integration checks |
| Interval includes zero | Record an inconclusive result; keep A0 deployed and continue C research |
| Upper bound less than zero | Record evidence of regression; keep A0 and analyze paired failures |

Keep N, checkpoint, seeds, and analysis fixed. Completed losses, invalid-action failures, and decision/turn caps retain their registered denominator. Retry only unresolved infrastructure outcomes with the original seed/policy identity. Count failed launches and retries in compute. Unresolved missing rows mean an incomplete confirmation, not permission to drop them. Do not append seeds because the result is close to the threshold.

V supports a fixed-policy claim, not an average-training-method claim. Once opened, its panel cannot confirm a tuned U descendant.

## 4. U: a new 9M-decision continuation comparison

### 4.1 Matched matrix and endpoint

| Arm | Starting state | First 100,000 new decisions | Remaining 900,000 | Replicas |
|---|---|---|---|---|
| **C-CONT** | Full current best-C checkpoint | All parameters train | All parameters train | 3 new paired seeds |
| **C-UNFREEZE10** | Exactly the same full checkpoint | Only final blocks/heads train in both experts | All parameters train | The same 3 seeds |
| **A1-CONT** | Full selected A1-LR25 checkpoint | All parameters train | All parameters train | The same 3 new seed assignments |

Each run generates exactly **1,000,000 new environment decisions**; nine runs use **9,000,000**: 6M for C and 3M for A1. Proposed seed IDs are 54001, 54002, and 54003; check manifests and freeze any replacements before launch. Use the same registered seed-to-stream rules across arms, with distinct continuation randomness for each replicate. Exclude all evaluation seeds from derived training episode streams. These are three stochastic continuation forks per selected parent, not three independent end-to-end retrainings from S49.

This is a new allocation, not the old study's remaining 106,784 decisions. The two C arms preserve their parent's effective base LR `7.5e-6`, global KL/clipping controls, reward/GAE, expert loss coefficients, EMA acting/decay, confidence thinning, features/rules, and inherited optimizer/schedule ages. Within this C pair, the only scored treatment difference is the initial parameter-training schedule.

A1-CONT restores the selected A1-LR25 parent and its resolved low-LR configuration, full optimizer/EMA state, and inherited schedule ages. Publish the actual resolved LR and configuration; do not infer them from the recipe name, copy C-only optimizer controls, add specialist routing, or reset Adam. A1 trains all of its original parameters throughout. It has no frozen-layer treatment or two-expert checkpoint/clock contract. Keep the environment, observations, run objective, evaluation inference, added decision budget, and evaluation opportunities common. Record any inherited recipe differences explicitly.

Retain A1's ordinary `SpireNet`, one AdamW, and its actual single `ema_steps`; do not invoke expert wrappers or require `expert_ema_steps`, expert-clock histories, or `accepted_experts`. Verify the saved clock rather than silently accepting a legacy missing-field fallback. The generic diagnostics parameter partition is `shared`. Check the parent learner backend: current milestone diagnostics require the eager path. If its recorded backend differs, register and verify the backend change before scoring instead of claiming an unchanged recipe. [S5, S9]

The cross-route comparison asks which continuation path from the current selected parents produces stronger practical policies. The parents and prior training/selection histories differ, so it cannot isolate the causal effect of single versus dual networks. Equal new environment decisions also do not imply equal applied rows or GPU cost; report both. A clean architecture comparison would need a separately registered common initialization and complete training budget.

Save and screen after **250,000, 500,000, and 1,000,000 additional decisions**. Both selected parents were already trained for 1M, so each final milestone is approximately 2M along its own lineage. It is not either parent's original 1M checkpoint.

The primary C exploratory comparison remains the three-seed mean complete-run difference **at the fixed additional 1M endpoint**, C-UNFREEZE10 minus C-CONT. Also preregister A1-CONT minus A1-fixed, each C arm minus C-fixed, and each C arm minus A1-CONT as descriptive practical comparisons. Earlier checkpoints describe curves; they cannot replace the endpoint or obtain unregistered ranking slots.

### 4.2 Exact frozen-stage parameter scope

This section's parameter-stage treatment applies only to C-UNFREEZE10. C-CONT and A1-CONT retain full-parameter training.

Export every actual parameter's name, shape, dtype, count, expert, and stage ownership. Full roots are `experts.combat.` and `experts.macro.`. Use this allowlist relative to each root:

| Trainable prefix | Purpose |
|---|---|
| `blocks.6.*`, `blocks.7.*` | Last two Transformer blocks, zero-based |
| `out_norm.*` | Output normalization |
| `act_refs.*`, `act_ctx.*`, `act_score.*` | Complete original pointer scorer |
| `val_dist.*` | Existing distributional value head |
| `aux_head.*` | Existing win/floors/HP auxiliary heads |

Freeze all other existing parameters: blocks 0-5, embeddings/static priors, input/link projections, conditioning, and enabled history, forecast, plan, and mechanism modules. Some mechanisms affect action scores; that does not add them to the allowlist. Assert two eight-layer experts and the parent's existing distributional head. The scalar `value_head` is an alternative architecture, not a head to create. Hash the manifest and reject unexplained ownership/architecture changes. [S4]

Keep two separate full networks, public routing, legal candidates, histories, complete-trajectory GAE, cross-mode bootstrap, and pair publication. Frozen parameters do not remove any policy/value predictions or change game terminal semantics.

### 4.3 Adam, EMA, buffers, and inherited schedules

The freezing operations below apply to C-UNFREEZE10; both full-training controls retain their original optimizer and EMA update paths.

All parameters already exist in the trained parent. Construct and load the complete optimizer before applying the stage mask. Keep parameter groups and ordering intact. Frozen parameters have `requires_grad=False` and `grad=None`; their existing Adam moments and per-parameter steps remain unchanged. Do not delete/re-add groups, zero moments, or use LR=0 as a freeze substitute. Unfreezing resumes those same states.

Keep frozen online and EMA tensors independently unchanged even if they differ at the parent. Add a parameter-level EMA mask: current `_ema_step()` updates all parameters of an accepted expert and does not implement layer freezing. Active suffixes update normally and expert EMA clocks continue. At unfreezing, preserve tensors and the current clock; do not copy online into EMA, restart warm-up, or reset LR/shaping age. [S5]

Audit `named_buffers()` as well as parameters, including nonpersistent buffers absent from `state_dict()`. Frozen modules cannot mutate forward state. Preserve active-suffix training behavior rather than switching the whole network to another mode as an additional treatment.

### 4.4 Boundary, counters, and RNG

The 10% boundary uses this branch's **new actor-generated decisions**, including rows later dropped from learning. It does not use parent age, learner-admitted rows, optimizer updates, or one expert's samples.

Use a matched internal stop at exactly 100,000 new decisions in **all three arms**: stop actors, account for pending/queued/dropped rows under existing finalization semantics, save the appropriate single-model or expert-pair checkpoint and matching run-state receipt, then resume. Only C-UNFREEZE10 changes to full training; C-CONT and A1-CONT remain fully trainable. This boundary is unscored. Match the restart procedure and account for its truncations, drops, and compute.

Keep three concepts separate: parent's generated decisions, this branch's new generated decisions, and their lineage total. Learner `updates/version/samples_seen`, return-normalization state and applicable EMA clocks continue from each arm's own parent. Each new run directory starts local generated decisions at zero; subsequent restarts retain its cumulative total. Do not copy the parent's `train_state.json` into a new branch. For every milestone of one arm use that arm's same parent `initial_updates`, so verification covers all of its updates including before the 100k boundary. A1 and C can have different parent counters; do not give A1 the C pair's version, optimizer, or expert fields. Exact milestone freezing requires the matching budget stop and checkpoint, not an arbitrary timed snapshot. [S6, S9]

On first branch creation, load the full parent and then apply registered new RNG streams for environment/actor, PPO shuffle/learner randomness, and confidence filtering. Changing only a top-level seed is insufficient because loading restores learner RNG. Match stream rules between arms for each seed; make the three replicates distinct. Mark fork initialization as done once.

On ordinary branch resume, restore that branch's learner RNG without another fork reseed. Actor/game state is not resumed seamlessly by current code: supervisor restarts increment `run_start` and generate recorded new episode streams. Preserve this existing restart contract and match the boundary in all three arms; do not promise restoration of unsaved in-progress games. [S5, S6]

### 4.5 Metadata and minimal validation

Register each arm's parent/export hashes, architecture, arm/seed, inherited counters, new-decision budget, 100k threshold, parameter-manifest hash, and RNG-fork specification. Each checkpoint/atomic receipt binds local decisions, `stage_for_next_update`, fork-initialization flag, boundary transition identity, `run_start`, source/config hashes, and learner checkpoint. A1-CONT uses an explicit all-trainable stage without fabricated expert state. `requires_grad` is not saved in ordinary `state_dict`; reapply any mask before the first training forward after loading.

Current code has whole-expert accepted/blocked updates and local-decision milestones, but no parameter-stage state machine. Implement parameter-level freeze/EMA support, stage metadata, one-time branch RNG initialization, and prefix/suffix telemetry before scoring. These are planned features, not existing CLI switches. [S3, S5, S6, S9]

Use a small fixed real replay to verify:

1. Freezing disabled reproduces ordinary continuation updates.
2. With existing momentum, weight decay, and online/EMA differences, frozen tensors/buffers/Adam states stay identical while the suffix learns.
3. Unfreezing permits prefix updates without resetting states or clocks.
4. Save/resume across the transition reproduces deterministic learner updates and does not repeat fork initialization.
5. A1-CONT restores its original single-model weights, Adam/EMA/normalization/counters exactly; the unchanged all-trainable path matches ordinary A1 continuation, survives the matched 100k restart, and leaves A1-fixed's artifact untouched.

Add only the actor/run-state check needed for exact local budgets. Retain the existing optional C rollout/throughput allowance of **65,536 new decisions** in aggregate, one 32,768-decision probe per C arm, including failed attempts. A1 uses compatible existing timing evidence and deterministic restore/replay checks by default; an additional rollout probe requires a separately recorded allowance before collection. Probes do not replace either parent or select recipes. No full historical rerun is required.

## 5. U evaluation and research decisions

Reuse the existing opened 256-seed screen and disjoint 1,024-seed ranking panels under the same contract. Exclude them from training and V. This wave has no broad hyperparameter sweep.

| Evaluation | Calculation | Maximum games |
|---|---|---:|
| Curve screen | 3 arms x 3 seeds x 3 milestones x 256 | 6,912 |
| Fixed-endpoint ranking | 3 arms x 3 seeds x 1 endpoint x 1,024 | 9,216 |
| C-fixed reference | Once per panel; reuse exact compatible cache | 1,280 |
| A1-fixed reference | Once per panel; reuse exact compatible cache | 1,280 |
| **U development ceiling** | | **18,688** |

With both complete parent caches matching checkpoint/panel/source/Host/inference identities, only **16,128** new games are needed; one valid parent cache gives **17,408**. The A1 arm adds 2,304 screening and 3,072 ranking games, **5,376** candidate games in total, plus up to 1,280 reference games if its cache is incompatible. Additional references or extra checkpoint rankings require a separate prospective allocation. Never treat a score from another panel or source contract as a compatible cached reference.

Rank all nine valid fixed 1M endpoints, irrespective of early screening order. Report every seed, C-UNFREEZE10 minus C-CONT, each arm minus its own frozen parent, and each C arm minus A1-CONT. Use matched continuation-seed and common-game-seed resampling for descriptive intervals; three policies on the same 1,024 scenarios do not create 3,072 independent scenarios. These continuations are conditional on one selected parent per route, not independent replications of the entire architecture-training pipeline. Show curves against new decisions, applied exposure, and allocated GPU-hours, including filtering/staleness and combat/macro exposures where available.

The full U summary and cross-route nomination require all nine valid exact-budget endpoints. The primary C comparison requires its six C endpoints; each C-versus-A1 contrast requires the six endpoints in those two arms; an own-parent contrast requires its three endpoints and valid parent reference. A complete six-run C comparison may be reported under its own preregistered rule while A1 is pending, explicitly stating that the full wave is incomplete; A1 failures cannot erase valid C evidence. An incomplete contrast stays descriptive and cannot pass its advancement rule. Do not replace seeds or change denominators. A repair retains the registered arm/seed identity and cannot selectively rerun a completed unfavorable result.

For C-UNFREEZE10, retain the development targets of at least +0.5 pp mean endpoint improvement over C-fixed, a positive paired mean over C-CONT, and a positive treatment difference in at least two of three seeds. For A1-CONT and C-CONT, the continuation signal is at least +0.5 pp mean improvement over their own frozen parent and positive parent differences in at least two of three seeds. Report uncertainty and all outcomes even if a target is missed. These guide further replication, not proof from three continuation forks; extra seeds, longer runs, or a broad A1 sweep are not automatically included in 9M.

Maintain separate A1 and C research incumbents. Within each route, select a proposed replacement from that route's evaluated endpoints by ranking wins, then smaller training seed, then fixed arm ID; replace its frozen parent only when the score strictly improves under the same panel/contract, retaining the parent on ties. A1 does not consume C's two experimental slots or retire the C research route. Ordinary continuation can itself improve either route. If unfreezing only loses less than C-CONT but stays below C-fixed, report that narrower result without claiming a new best C.

For the next resource decision, prioritize further A1 work when its continuation signal is positive and replicated; if A1 is flat or regresses while C improves, keep most resources on C. A promising C training change may later receive a small A1 ablation under a new allocation. After all nine endpoints and both references are available, report the strongest development candidate across both routes under the same fixed ordering, retaining the then-current incumbent on an exact score tie when it is among evaluated policies. This is only a nomination for a new protocol; it does not establish statistical superiority or change deployment. Validated win rate, not architecture preference, determines a future deployment replacement.

Early milestones may motivate a subsequent bounded candidate evaluation but cannot rewrite this wave's endpoint comparison. A future U candidate requires a different fresh confirmation panel, comparing with the **then-current validated/deployed incumbent**. If V has promoted C-fixed, merely beating old A0 is not sufficient to replace it.

## 6. New budgets and scheduling

| Allocation | Ceiling | Meaning |
|---|---:|---|
| V scored confirmation | `2N`, at most 32,768 games | N fixed by the new paired power calculation |
| V launch/pairing smoke | 64 opened diagnostic games | Separate from fresh N, no selection |
| U scored training | 9,000,000 new decisions | Nine exact 1M runs: C 6M plus A1 3M |
| U optional C probes | 65,536 new decisions | New U collection at most 9,065,536 including probes; no extra A1 rollout probe included |
| U development | 18,688 games, or 16,128 with both parent caches | All scheduled milestones and both references; 17,408 with one parent cache |

These are new allocations. Leave the completed 39,893,216-decision study, its unused reserve, and its result identities intact.

Before each phase, freeze numeric GPU-hour, CPU-hour, wall-time, and concurrency caps using the actual hardware and measured throughput. For V, budget `2N` at the slower C-fixed/A0 evaluation rate plus 25% contingency. For U, sum the arm-specific training/evaluation estimates, conservatively using the slower compatible measured rate where needed, then add 25%, including the common restart and all evaluations. Publish A1's actual cost separately; a 50% increase in scored decisions does not imply exactly 50% more GPU time. Contingency includes ordinary failed launches/retries; further extensions need a recorded prospective amendment. Record probes, CPU statistics, and audits separately.

Keep combined V/U submissions within the existing reported account-wide ceiling of 32 `rtx-mid` GPUs, accounting for other active tasks. V is the first scored priority. U engineering can proceed immediately, and its scored training can run concurrently when capacity permits. U never mutates V's frozen artifact.

Stop submissions for a concrete identity, illegal-action, non-finite, stage-invariance, or unresolved accounting failure. Preserve completed evidence and document the repair/disposition. A compute cap cannot turn a truncated run into an exact-budget endpoint. The default U comparison completes the fixed budget unless an engineering failure prevents valid execution; any performance-based stopping or extension must be registered prospectively.

## 7. Execution order and deliverables

Use a new root such as `runs/c-validation-continuation/<study-id>/`, with separate `validation/` and `continuation/` subdirectories. These are proposed artifact names, not already implemented commands.

| Priority | Work | Completion evidence |
|---|---|---|
| 1 | V0: lock current result | `references.json`, parent/export correspondence, readable paired rows, old-G2 amendment record |
| 2 | V1: bounded registration | `validation/protocol.json`, panel/exclusion hash, power/numerical receipts, new adapter, runtime identity checks, numeric caps |
| 3 | V2: evaluate and conclude | Complete paired outcomes, launch/retry/resource receipts, fixed analysis, `validation/decision.json` |
| Parallel | U0: stage and continuation readiness | Both full parents and resolved configs; C freeze/EMA/state contract; shared fork/resume checks; A1 single-model restore; optional C probes |
| After each arm's U0 checks | U1: nine branches | Nine exact endpoints, correct single/pair state, stage receipts, complete update and process-lifetime ledgers |
| After U1 | U2: endpoint comparison | Bounded development ledger, all seed outcomes, own-parent and cross-route contrasts, curves and next decision |

Publish readable summaries and accessible small evidence manifests beside hashes. Record the plan and implementation commits, policy identities, and artifact locations. Separate V's formal result, U's development results, and simulations. A power simulation is neither a newly played game nor a policy win rate.

**Immediate cluster task:** verify current C-fixed/A0 identities and paired development outcomes, then compute/register the bounded two-policy confirmation. In parallel, recover the full A1-fixed parent and resolved recipe, verify its single-model continuation path, and prepare the C stage implementation. Register all three U arms before scoring; each can start after its applicable readiness checks and shared seed exclusions are complete. This change records planning only.

## 8. Pinned sources

- **S1:** [Completed C study, identities, curves, and closeout](https://github.com/Roushelfy/spire-advisor/blob/15aa4a19254f58f7dd3a267b8e3d4ecbad103965/docs/experiments/c-specialist-status.md).
- **S2:** [Previous C protocol and staged-unfreezing proposal](https://github.com/Roushelfy/spire-advisor/blob/c94691e27893faef3cc8a004540dcd6696b3917d/docs/experiments/c-specialist-improvement-plan.md).
- **S3:** [Existing expert/teacher update contract](https://github.com/Roushelfy/spirenet/blob/6cddb03a038797210513ceb3b89489d5d7f576c3/docs/experiments/c-update-contract.md).
- **S4:** [Actual model modules](https://github.com/Roushelfy/spirenet/blob/6cddb03a038797210513ceb3b89489d5d7f576c3/py/spire/model.py).
- **S5:** [Learner EMA, checkpoint, and RNG behavior](https://github.com/Roushelfy/spirenet/blob/6cddb03a038797210513ceb3b89489d5d7f576c3/py/spire/learner.py).
- **S6:** [Training branches, local budgets, and actor restarts](https://github.com/Roushelfy/spirenet/blob/6cddb03a038797210513ceb3b89489d5d7f576c3/py/spire/train.py).
- **S7:** [Two-/three-policy confirmation statistics](https://github.com/Roushelfy/spirenet/blob/6cddb03a038797210513ceb3b89489d5d7f576c3/py/scripts/winrate_confirmation.py).
- **S8:** [Earlier-study registration and orchestration](https://github.com/Roushelfy/spirenet/blob/6cddb03a038797210513ceb3b89489d5d7f576c3/py/scripts/winrate_final.py).
- **S9:** [Local milestone and inherited-update verification](https://github.com/Roushelfy/spirenet/blob/6cddb03a038797210513ceb3b89489d5d7f576c3/py/scripts/verify_winrate_milestone.py).
- **S10:** [Shard identities, receipts, and retry handling](https://github.com/Roushelfy/spirenet/blob/6cddb03a038797210513ceb3b89489d5d7f576c3/py/scripts/winrate_shards.py).
- **S11:** [A1-LR25 selection and five-seed continuation curves](https://github.com/Roushelfy/spire-advisor/blob/4fdf280dfe8bade469c3cb5a6f66936c18c500d3/docs/experiments/winrate-screening.md).
- **S12:** [Previous fresh A1/A0 confirmation](https://github.com/Roushelfy/spire-advisor/blob/4fdf280dfe8bade469c3cb5a6f66936c18c500d3/docs/experiments/winrate-confirmation.md).
