# Validate the current C policy and improve continuation training

**Status:** prospective plan; this documentation change does not launch evaluation or training.
**Updated:** 2026-12-04 (America/New_York).
**Branch:** `research/combat-macro-policy` in both forks.
**Reviewed implementation:** `Roushelfy/spirenet@6cddb03a038797210513ceb3b89489d5d7f576c3`.
**Preceding study:** [completed C specialist results](c-specialist-status.md), report frozen at advisor commit `15aa4a19254f58f7dd3a267b8e3d4ecbad103965`.
**Training handoff:** [SpireNet execution plan](https://github.com/Roushelfy/spirenet/blob/research/combat-macro-policy/docs/WINRATE_RESEARCH_PLAN.md).

## 1. Decision and relationship to the previous protocol

Run two distinct tasks:

1. **V: validate the current fixed C policy against A0.** Determine whether an improvement already exists, without requiring more training first.
2. **U: compare ordinary continuation with staged unfreezing.** Test whether C can improve further under a bounded new allocation.

The confirmation checkpoint is immutable. U trains separate copies and cannot replace that checkpoint during V. V can execute while U engineering and training proceed, subject to the common compute cap. Both continue the research route of two independent, full combat/macro actors.

This is an explicit prospective amendment to the [preceding C plan](c-specialist-improvement-plan.md). For V, it replaces the old requirement to match A1 on development and then beat both A0 and A1 in confirmation. The new primary question is whether one fixed C policy improves on the current A0 deployment baseline. It does not claim superiority to A1 or that the average C training method is better than single-model training.

Preserve the original C3 G2 decision and its `confirmation/gate-decision.json`: that study did not pass its registered gate and opened zero fresh confirmation games. Do not edit that decision into a success, repurpose its result namespace, or fabricate an old selection record for a new launcher. Register V under a new study/protocol identity before new outcomes are opened. [S1, S2]

| Item | Starting evidence or new goal |
|---|---|
| Current best C | C-LR25-both / seed 52004 / 1M / EMA-greedy: 913/1,024 development wins, 89.16% |
| Same-panel A0 | 887/1,024, 86.62%; best-C point difference +2.54 percentage points |
| C recipe robustness | Five-seed development mean 87.71%, versus C-ref 85.74%; all five paired seed differences positive |
| Why old G2 stopped | A1-fixed won 921/1,024; C did not meet the additional A1 condition |
| V goal | Fresh paired evidence that this exact C policy has higher complete-run win probability than A0 |
| U goal | Improve complete-run performance beyond ordinary continuation and beyond the frozen parent |
| Long-term goal | Continue improving independent experts; 90% policy-only Ironclad A10 remains an aspiration |

These development percentages are not fresh confirmation results. The preceding +1.97 pp interval compares new C with C-ref, not A0. The teacher coefficient 0.05 follow-up was inconclusive and did not replace best C. [S1]

## 2. Freeze identities and recover readable evidence

| Role | Exact policy identity |
|---|---|
| **C-fixed**, also U's parent | C-LR25-both / 52004 / 1M; SHA-256 `462b11ef53b633ec302d3d2b2f123c8566e360246a1d26ebbb53dd4f5517b3fd` |
| **A0** | S49 Ironclad EMA / version 41954; SHA-256 `7834cb9f99c75aaee9eb7b919f4fcf1b2ed443b529907e9d014df23ee33fc686` |
| Optional A1 | A1-LR25 / 42001 / 1M; SHA-256 `bec4928456936f76dd154125a7797ad92f3017cb0d8140d699f7aee38470c8d0` |

Recover and hash-check artifacts from the existing authorized project data store. U requires the full training checkpoint: online and EMA weights, Adam state, return-normalization state, schedules, counters, and learner RNG. If evaluation used a separate EMA export, record both hashes and verify its acting tensors against the full checkpoint; an inference export need not contain optimizer state.

Recover the 1,024-row development outcomes for **this C-fixed and A0**, their panel manifest, selection receipts, and runtime identities. Join by exact game seed, with one finalized outcome per policy per seed. Publish a small readable paired table containing outcome, checkpoint hash, source/evaluator identity, cap/invalid status, and shard receipt. An inaccessible artifact path and hash do not enable independent reproduction.

Retain game v0.114.0, standard Ironclad A10, no card bans, `reset_flags=15131`, public observations, pinned Host/catalog/vocabulary/tokenizer, rules, and EMA/greedy policy-only inference. Record backend and batching settings. A game, observation, rule, or inference change requires its own matched baseline and is outside this amendment.

## 3. V: new two-policy confirmation

### 3.1 Primary comparison and optional A1

Default to **C-fixed and A0**, sharing fresh game seeds. The estimand is their complete-run win-rate difference, conditional on these frozen deployable policies. The five-seed C average is not a deployable challenger; do not reselect C from fresh outcomes.

A1 is not required. If added on the same panel, freeze its identity, descriptive secondary analysis, and budget before any outcomes are opened. It does not gate the C-versus-A0 primary conclusion. A formal additional claim against A1 needs a preregistered multiplicity procedure, such as testing it only after the primary comparison passes. An unregistered later comparison is exploratory or uses another fresh panel.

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

## 4. U: a new 6M-decision continuation comparison

### 4.1 Matched matrix and endpoint

| Arm | Starting state | First 100,000 new decisions | Remaining 900,000 | Replicas |
|---|---|---|---|---|
| **C-CONT** | Full current best-C checkpoint | All parameters train | All parameters train | 3 new paired seeds |
| **C-UNFREEZE10** | Exactly the same full checkpoint | Only final blocks/heads train in both experts | All parameters train | The same 3 seeds |

Each run generates exactly **1,000,000 new environment decisions**; six runs use **6,000,000**. Proposed seed IDs are 54001, 54002, and 54003; check manifests and freeze any replacements before launch. Exclude all evaluation seeds from derived training episode streams.

This is a new allocation, not the old study's remaining 106,784 decisions. Preserve the parent's effective base LR `7.5e-6`, global KL/clipping controls, reward/GAE, expert loss coefficients, EMA acting/decay, confidence thinning, features/rules, and inherited optimizer/schedule ages. The only scored treatment difference is the initial parameter-training schedule.

Save and screen after **250,000, 500,000, and 1,000,000 additional decisions**. The parent was already trained for 1M, so the final milestone is approximately 2M along this lineage. It is not the parent's original 1M checkpoint.

The primary exploratory comparison is the three-seed mean complete-run difference **at the fixed additional 1M endpoint**, UNFREEZE10 minus C-CONT. Earlier checkpoints describe curves; they cannot replace the endpoint or obtain unregistered ranking slots.

### 4.2 Exact frozen-stage parameter scope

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

All parameters already exist in the trained parent. Construct and load the complete optimizer before applying the stage mask. Keep parameter groups and ordering intact. Frozen parameters have `requires_grad=False` and `grad=None`; their existing Adam moments and per-parameter steps remain unchanged. Do not delete/re-add groups, zero moments, or use LR=0 as a freeze substitute. Unfreezing resumes those same states.

Keep frozen online and EMA tensors independently unchanged even if they differ at the parent. Add a parameter-level EMA mask: current `_ema_step()` updates all parameters of an accepted expert and does not implement layer freezing. Active suffixes update normally and expert EMA clocks continue. At unfreezing, preserve tensors and the current clock; do not copy online into EMA, restart warm-up, or reset LR/shaping age. [S5]

Audit `named_buffers()` as well as parameters, including nonpersistent buffers absent from `state_dict()`. Frozen modules cannot mutate forward state. Preserve active-suffix training behavior rather than switching the whole network to another mode as an additional treatment.

### 4.4 Boundary, counters, and RNG

The 10% boundary uses this branch's **new actor-generated decisions**, including rows later dropped from learning. It does not use parent age, learner-admitted rows, optimizer updates, or one expert's samples.

Use a matched internal stop at exactly 100,000 new decisions in **both arms**: stop actors, account for pending/queued/dropped rows under existing finalization semantics, save the pair and matching run-state receipt, then resume. Only the candidate changes to full training. This boundary is unscored. Match the restart procedure and account for its truncations, drops, and compute.

Keep three concepts separate: parent's generated decisions, this branch's new generated decisions, and their lineage total. Learner `updates/version/samples_seen`, return-normalization state and expert clocks continue from the parent. Each new run directory starts local generated decisions at zero; subsequent restarts retain its cumulative total. Do not copy the parent's `train_state.json` into a new branch. Use the same parent `initial_updates` for every milestone so verification covers all this branch's updates, including before the 100k boundary. Exact milestone freezing requires the matching budget stop and checkpoint, not an arbitrary timed snapshot. [S6, S9]

On first branch creation, load the full parent and then apply registered new RNG streams for environment/actor, PPO shuffle/learner randomness, and confidence filtering. Changing only a top-level seed is insufficient because loading restores learner RNG. Match stream rules between arms for each seed; make the three replicates distinct. Mark fork initialization as done once.

On ordinary branch resume, restore that branch's learner RNG without another fork reseed. Actor/game state is not resumed seamlessly by current code: supervisor restarts increment `run_start` and generate recorded new episode streams. Preserve this existing restart contract and match the boundary in both arms; do not promise restoration of unsaved in-progress games. [S5, S6]

### 4.5 Metadata and minimal validation

Register parent/export hashes, arm/seed, inherited counters, new-decision budget, 100k threshold, parameter-manifest hash, and RNG-fork specification. Each checkpoint/atomic receipt binds local decisions, `stage_for_next_update`, fork-initialization flag, boundary transition identity, `run_start`, source/config hashes, and learner checkpoint. `requires_grad` is not saved in ordinary `state_dict`; reapply the mask before the first training forward after loading.

Current code has whole-expert accepted/blocked updates and local-decision milestones, but no parameter-stage state machine. Implement parameter-level freeze/EMA support, stage metadata, one-time branch RNG initialization, and prefix/suffix telemetry before scoring. These are planned features, not existing CLI switches. [S3, S5, S6, S9]

Use a small fixed real replay to verify:

1. Freezing disabled reproduces ordinary continuation updates.
2. With existing momentum, weight decay, and online/EMA differences, frozen tensors/buffers/Adam states stay identical while the suffix learns.
3. Unfreezing permits prefix updates without resetting states or clocks.
4. Save/resume across the transition reproduces deterministic learner updates and does not repeat fork initialization.

Add only the actor/run-state check needed for exact local budgets. Optional unscored rollout/throughput probes have an aggregate ceiling of **65,536 new decisions**, one 32,768-decision probe per arm. They do not replace the parent or select recipes; failures count inside this allowance. No full historical rerun is required.

## 5. U evaluation and research decisions

Reuse the existing opened 256-seed screen and disjoint 1,024-seed ranking panels under the same contract. Exclude them from training and V. This wave has no broad hyperparameter sweep.

| Evaluation | Calculation | Maximum games |
|---|---|---:|
| Curve screen | 2 arms x 3 seeds x 3 milestones x 256 | 4,608 |
| Fixed-endpoint ranking | 2 arms x 3 seeds x 1 endpoint x 1,024 | 6,144 |
| Frozen parent | Once per panel; reuse exact compatible cache | 1,280 |
| **U development ceiling** | | **12,032** |

With a complete parent cache matching checkpoint/panel/source/Host/inference identities, only **10,752** new games are needed. Additional A0/A1 references or extra checkpoint rankings require a separate prospective allocation.

Rank all six valid fixed 1M endpoints, irrespective of early screening order. Report every seed, UNFREEZE10 minus C-CONT, and both arms minus parent. Use matched training-seed and common-game-seed resampling for descriptive intervals; three policies on the same 1,024 scenarios do not create 3,072 independent scenarios. Show curves against new decisions, applied exposure, and allocated GPU-hours.

The registered three-seed comparison and advancement decision require all six valid exact-budget endpoints. If a pair remains incomplete, label U incomplete and report available outcomes descriptively. Do not replace seeds, change the denominator, or claim the original promotion rule passed. A repair retains the registered arm/seed identity and cannot selectively rerun a completed unfavorable result.

The development target is at least +0.5 pp mean endpoint improvement over the parent, a positive paired mean over C-CONT, and a positive treatment difference in at least two of three seeds. These are screening targets, not proof from three seeds. Combine them with uncertainty and verified stage behavior. Meeting them nominates further replication under a separately recorded allocation; two extra seeds or longer runs are not automatically included in 6M.

Among evaluated endpoints, select a proposed research replacement by ranking wins, then smaller training seed, then fixed arm ID. Replace the development research incumbent only when it improves on the parent under the same panel/contract; retain the parent on ties. Ordinary continuation can itself produce a valid C improvement. If unfreezing only loses less than the control but stays below the parent, report that narrower result without claiming a new best C.

Early milestones may motivate a subsequent bounded candidate evaluation but cannot rewrite this wave's endpoint comparison. A future U candidate requires a different fresh confirmation panel, comparing with the **then-current validated/deployed incumbent**. If V has promoted C-fixed, merely beating old A0 is not sufficient to replace it.

## 6. New budgets and scheduling

| Allocation | Ceiling | Meaning |
|---|---:|---|
| V scored confirmation | `2N`, at most 32,768 games | N fixed by the new paired power calculation |
| V launch/pairing smoke | 64 opened diagnostic games | Separate from fresh N, no selection |
| U scored training | 6,000,000 new decisions | Six exact 1M runs |
| U optional probes | 65,536 new decisions | New U collection at most 6,065,536 including probes |
| U development | 12,032 games, or 10,752 with parent cache | All scheduled milestones and references |

These are new allocations. Leave the completed 39,893,216-decision study, its unused reserve, and its result identities intact.

Before each phase, freeze numeric GPU-hour, CPU-hour, wall-time, and concurrency caps using the actual hardware and measured throughput. For V, budget `2N` at the slower C-fixed/A0 evaluation rate plus 25% contingency. For U, use the slower eligible arm's training/evaluation rates plus 25%, including the common restart and all evaluations. Contingency includes ordinary failed launches/retries; further extensions need a recorded prospective amendment. Record probes, CPU statistics, and audits separately.

Keep combined V/U submissions within the existing reported account-wide ceiling of 32 `rtx-mid` GPUs, accounting for other active tasks. V is the first scored priority. U engineering can proceed immediately, and its scored training can run concurrently when capacity permits. U never mutates V's frozen artifact.

Stop submissions for a concrete identity, illegal-action, non-finite, stage-invariance, or unresolved accounting failure. Preserve completed evidence and document the repair/disposition. A compute cap cannot turn a truncated run into an exact-budget endpoint. The default U comparison completes the fixed budget unless an engineering failure prevents valid execution; any performance-based stopping or extension must be registered prospectively.

## 7. Execution order and deliverables

Use a new root such as `runs/c-validation-continuation/<study-id>/`, with separate `validation/` and `continuation/` subdirectories. These are proposed artifact names, not already implemented commands.

| Priority | Work | Completion evidence |
|---|---|---|
| 1 | V0: lock current result | `references.json`, parent/export correspondence, readable paired rows, old-G2 amendment record |
| 2 | V1: bounded registration | `validation/protocol.json`, panel/exclusion hash, power/numerical receipts, new adapter, runtime identity checks, numeric caps |
| 3 | V2: evaluate and conclude | Complete paired outcomes, launch/retry/resource receipts, fixed analysis, `validation/decision.json` |
| Parallel | U0: stage implementation | Parameter manifest, freeze/EMA/state/RNG contract, targeted tests, deterministic replay, optional probes |
| After U0 | U1: six branches | Six exact endpoints, stage receipts, complete mode/prefix/suffix and process-lifetime ledgers |
| After U1 | U2: endpoint comparison | Bounded development ledger, all seed outcomes, endpoint/parent contrasts, curves and next decision |

Publish readable summaries and accessible small evidence manifests beside hashes. Record the plan and implementation commits, policy identities, and artifact locations. Separate V's formal result, U's development results, and simulations. A power simulation is neither a newly played game nor a policy win rate.

**Immediate cluster task:** verify current C-fixed/A0 identities and paired development outcomes, then compute/register the bounded two-policy confirmation. Prepare the U stage implementation concurrently. This change records planning only.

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
