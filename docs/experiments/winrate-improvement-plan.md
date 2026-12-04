# Win-rate improvement: next-stage research and execution plan

**Status:** historical broad research plan. The P0-P5 study is complete; see the [screening and replication results](winrate-screening.md) and [sealed confirmation retaining A0](winrate-confirmation.md).
**Updated:** 2026-12-04 (America/New_York).
**Branch:** `research/combat-macro-policy`.
**Preceding experiment:** [combat/macro design and completed comparison](combat-macro-policy.md#11-completed-ironclad-a10-comparison).
**Audited training implementation:** `Roushelfy/spirenet@18ca38da759221afed537abfbac62b533fead8e8`.
**Implementation repository:** [Roushelfy/spirenet, research branch](https://github.com/Roushelfy/spirenet/tree/research/combat-macro-policy).

**Current plan:** [Validate the current C policy and compare C/A1 continuation](c-validation-and-continuation-plan.md), following the completed [C-focused phase](c-specialist-status.md). The [C research roadmap](c-specialist-improvement-plan.md) superseded this document's cross-architecture selection and C-route stopping rules. The current plan preserves C as the main line, registers fixed-C confirmation against A0, and allocates 9M new decisions: 6M for C continuation/staged unfreezing plus 3M for A1-CONT. It keeps A1-fixed immutable and treats cross-route continuation as a practical comparison from different selected parents. The original protocol below is historical; its budgets and unresolved-work statements are not current launch instructions.

## 1. Objective and decisions

The objective is to maximize **complete-run win probability** under the declared game rules and player-visible information boundary. Independent combat and macro models are one candidate, not a requirement for the final system. Spend further compute on the routes that produce the strongest validated policy, including a better single model, partial sharing, improved training data, or search.

Maintain two result tracks:

1. **Policy-only:** a fixed checkpoint and fixed inference/rule configuration, with no lookahead search. Retain EMA/greedy as the initial comparison contract. Online weights, stochastic inference, ensembles, or rule changes are additional explicitly named variants.
2. **Search-assisted:** a fixed policy plus a fixed public-information search procedure and budget. Report complete-run wins together with additional simulated decisions, CPU/GPU time, and latency. A search-assisted gain is not a policy-only gain; a distilled student must be evaluated again without search.

For the first phase, retain Ironclad, standard A10, no card bans, game v0.114.0, the pinned Host/tokenizer/catalog, and the reviewed release's `reset_flags=15131`. Preserve the original reward/GAE and rule contract in diagnostic architecture comparisons. A game/version/observation change starts a separately identified experiment and requires new baselines. [S1, S2]

### 1.1 References and success criteria

| Reference or goal | Definition and use |
|---|---|
| **A0** | Immutable original S49 EMA. The previous panel reported 87.13%; rerun it on each new comparison panel rather than treating that percentage as a universal constant. |
| **A1-ref** | The exact resolved single-model continuation recipe from the completed experiment. It controls for continuation training. |
| **C-ref** | The exact independent-expert recipe from the completed experiment. It controls for proposed C-specific changes. |
| **R-star** | The strongest distinct eligible reference checkpoint selected on development data before the next sealed test. Initially A0; the preregistered reference pools may include an improved single-model recipe. A challenger is never compared against itself. Its identity is frozen before final evaluation. |
| **Engineering goal** | Reconstruct the completed study; verify real-checkpoint parity and resume behavior; account for effective samples and per-expert updates. |
| **Near-term research goal** | Find a reproducible improvement trend over the matched training control, and understand whether it comes from combat, macro decisions, value estimation, or data/optimization changes. Matching A1 is recovery, not a win-rate improvement over A0. |
| **Final adoption goal** | A development-selected fixed challenger clears the preregistered paired comparison against both R-star and A0 on fresh seeds. Deduplicate identical references. Any credible positive gain can qualify; 1 percentage point is a power-planning target, not a minimum adoption threshold. |
| **Stretch target** | Reach at least 90% policy-only Ironclad A10 wins, with uncertainty reported on the same fresh panel as the references, then continue improving. This is an aspiration, not a predicted result or a stopping ceiling. |

A lower combat damage figure, more saved potions, higher relic counters, better value loss, or higher training reward cannot substitute for more complete-run wins. Resource and state metrics explain behavior and expose failure modes.

The primary final estimand is **the win probability of the exact policy we would deploy**, conditional on its frozen checkpoint and inference procedure. Training seeds are part of development and candidate selection. An additional claim about the *average training method* needs a separate multi-training-seed analysis; do not conflate the two.

All trainable recipes, including recipes named as controls, can become the final challenger. Register the eligible reference pool for each recipe before scoring: it includes A0 and the relevant distinct baseline recipes, excluding the challenger recipe's own replicas. Do not remove a difficult reference after seeing its score. If improved single-model continuation wins development, it becomes the challenger rather than being rejected for failing to beat itself. If the selected policy is already the incumbent, retain it without claiming a new improvement. A0 is the incumbent for this phase; a later phase with a different incumbent must also include that incumbent in its acceptance protocol and adjust multiplicity/cost accordingly.

## 2. Starting evidence and unresolved questions

The completed comparison reported A0 87.13%, A1 86.90%, B 86.56%, and C 85.67%. B minus A1 was -0.34 percentage points, with 95% CI [-1.43, +0.75]; C minus A1 was -1.23 points, with CI [-2.29, -0.19]. Each trainable arm used three training seeds and 1M environment decisions per run. A separate 128-seed development panel selected midpoint/final checkpoints before the common 3,356-seed evaluation. These are results of that protocol, not proof that all independent-expert training is inferior. [S1]

Static review of the published implementation found:

- Formal evaluation consistently uses EMA and greedy inference. The sample-versus-greedy explanation does not explain this comparison. [S2]
- C routes by `G.IN_COMBAT`, restores mixed-batch row order, and preserves the shared history/rule state. GAE is computed on the original trajectory; combat termination does not zero the next macro value. [S3, S4]
- C preserves global loss denominators and advantage normalization. It does not automatically assign half the loss to each mode. [S5]
- C has separate AdamW states, but the learner combines parameter blocks for gradient clipping and, when enabled, uses aggregate KL for learning-rate control and early stopping. This is a candidate mechanism, not a confirmed cause of the regression. [S3, S5]
- The initializer transfers shaping age when the required checkpoint fields exist. Fresh optimizer/EMA initialization is common to A1/B/C; do not assume an unconditional shaping restart or attribute C's extra loss to a shared restart without evidence. [S6]
- The public report records B parity on 72 real Host decisions. C has synthetic small-model tests; corresponding real S49/Host/production-backend parity evidence is not included in the public report. This is an evidence gap, not proof that it was never tested. [S1, S7]

The public summary names and hashes the original artifacts but does not include their contents. The first task is to make the existing evidence readable and reconstruct the result, not to request a new training run. Preserve the original negative result and all original artifacts.

## 3. Execution sequence and bounded budgets

All numbers below are **proposed allocations**. They are not records of consumed resources. Measure throughput on the actual hardware, write the phase protocol, and use a phase-level compute ledger before scheduling its matrix. GPU-hours refer to allocated GPU time with GPU model recorded; CPU/Host cost and wall time are separate.

| Phase | Work and initial allocation | Exit decision |
|---|---|---|
| **P0: reconstruct and verify** | Read existing artifacts; implement missing diagnostics; real-frame parity and a small fixed-replay resume test. No new large PPO run. | Result, identities, parity, and accounting are explainable. |
| **P1: locate the regression** | Four-way A1/C composition on a fixed 256-game subset of the opened panel, for all three existing training seeds. With compatible archived A1/C results, only 1,536 mixed-pair games are new. P0+P1 planning cap: **5 GPU-hours**. | Identify the most plausible contributor, or explicitly record that the evidence is inconclusive. |
| **P2: bounded screening** | At most **6 configurations including matched controls**, **2 training seeds each**, **0.5M decisions per run**: at most **6M decisions**. Save at 0.25M/0.5M; score on 256 shared screening seeds. At most 6,144 candidate evaluations plus cached references. Planning cap: **15 GPU-hours** including evaluation. | Select the highest-ranked recipes that fit P3 together with their required controls. |
| **P3: controlled comparison** | At most **3 training recipes including all necessary controls**, **3 fresh predeclared training seeds**, **2M decisions each**: at most **18M decisions**. Two candidates fit only when they share a valid control; otherwise reduce the candidate count. Save at 0.5M/1M/2M with equal selection opportunities. Planning cap: **25 GPU-hours**, including staged development evaluation. | Nominate one challenger recipe and one trainable reference, or stop unpromising routes. |
| **P4: replication and optional extension** | Add **2 fresh seeds** to the challenger/control, reaching 5 each: at most **8M additional decisions** at the 2M budget. Initial planning cap: **15 GPU-hours** including development evaluation. A separate 2M-to-5M extension is conditional, not automatic. | Freeze the actual challenger and reference checkpoints, inference settings, and final protocol. |
| **P5: confirmation** | One fixed challenger, R-star, and A0 on a new sealed panel. At most 3N games; 2N if R-star is A0. Determine N and the compute envelope from development discordance and measured throughput before opening outcomes. | Adopt a supported improvement; otherwise retain the incumbent and record negative/inconclusive evidence. |

P0-P3 have a combined initial planning envelope of **45 GPU-hours**; P4 adds at most 15 before any optional longer-budget study. These caps trigger a documented scope/budget decision, not silent truncation represented as a completed matched experiment. Finish and validate already scheduled evaluation shards under the declared retry policy. Record any cap-triggered training stop and exclude it from claims requiring the full budget.

The earlier report's 18.7825 GPU-hours for 33,560 sealed games corresponds to about **0.56 GPU-hours per 1,000 games**. This is only a provisional estimate for similar policy-only jobs, not a throughput guarantee for a new architecture, hardware setup, or search. At that rate, 8,000 seeds across three fixed policies would cost about 13.4 GPU-hours; testing eleven checkpoints would cost about 49.2. [S1]

The exploration menu in Section 7 is not a request to launch its Cartesian product. Controls consume screening slots. Select at most four changed recipes plus the controls they require, using P0/P1 evidence, and register those exact configurations before P2.

The tabulated evaluation counts assume **one scored weight type (EMA)** and the specified checkpoint slots. Online/EMA comparisons, extra inference variants, and bounded panel extensions consume additional evaluation slots within the phase cap or require a prospectively revised ledger. They are not free additions. For P4, the two-recipe replication budget covers the challenger and strongest relevant trainable reference; another mechanism-control recipe may retain its three-seed P3 evidence. Replicating that third recipe to five seeds needs an explicitly added allocation.

A full P3 development matrix can require `9 * 3 * 256 + 9 * 2 * 1024 = 25,344` candidate games before reference games. That already consumes about 14.2 GPU-hours at the old evaluation rate, leaving limited headroom for 18M training decisions within the 25-hour cap. Measure the actual rates and reduce the registered matrix before launch if necessary; the proposed maximum matrix is not guaranteed to fit the cap.

## 4. P0: evidence, correctness, and effective training accounting

### 4.1 Reconstruct the completed experiment

Materialize and hash-check `REPORT.md`, `results.json`, `protocol.json`, `selection.json`, all panel manifests, `resource-audit/final-pairing-audit.json`, per-shard outcomes, and the interrupted shard's one-game retry. For each of the nine runs, retain `config.json`, `metrics.jsonl`, `episodes.jsonl`, `train_state.json`, selected checkpoint hashes, resume records, and scheduler accounting.

Produce `diagnostics/reproduction.json` and a readable report that:

1. Recomputes wins, denominators, per-training-seed differences, and the published paired intervals.
2. Verifies exactly one final outcome for each checkpoint/game-seed pair; confirms the 255 retained outcomes were not replaced during the one-game retry.
3. Verifies checkpoint identity at evaluation time, including weight type and architecture flags, not merely a reusable path string.
4. Separates total training decisions from the selected checkpoint's training milestone.
5. Resolves actual reward, GAE, shaping age, LR/schedules, epochs, batch sizes, exploration, acting weights, EMA rules, filters, staleness limits, and actor/learner backends. Do not substitute a historical S49 configuration for the executed configuration.
6. Checks training/development/test separation, and records all resumes and all discarded work.

**Gate:** no unexplained mismatch with the recorded report. Missing data is recorded as missing; hashes alone do not reproduce a result. Keep inaccessible artifacts as a concrete open task rather than inventing their values.

### 4.2 Verify initial behavior using the actual S49 checkpoint

Collect at least **1,000 real Host decision frames** with coverage across both modes, nested `CARD_SELECT`, combat entry/exit, event-triggered combat, boss/act transitions, potion targets, nonzero history/cycle restrictions, single-mode and mixed batches, and graph bucket/action-size growth. A frame count alone is not a coverage gate.

For initialization parity, compare A0 with B and C constructed from the same A0 release weights. Separately, before composition evaluation, compare each selected trained A1 checkpoint with a routed wrapper that uses that exact A1 checkpoint in both branches; a trained A1 is not expected to equal A0. Use the actual tokenizer/history/rules, vocabulary/catalog, reset flags, dtype, backend, and batch-shape configuration. Save frame/input digests, mode, action-row semantics, masks, finite logits, normalized probabilities, value/pwin, selected action, and behavior log-probability.

Acceptance requirements:

- Source weights and each initial corresponding tensor are exactly equal; C has independent parameter storage.
- Semantic inputs, legal masks, action mappings, history/cycle state, and mode ownership match exactly.
- Identical deterministic numerical paths should agree exactly. For shape-dependent FP32 or BF16 differences, measure unchanged-baseline repeatability across the same shapes first and freeze justified tolerances before comparing the split. Do not reuse a permissive synthetic-test tolerance without real-checkpoint calibration.
- Explain every greedy-action mismatch. A high-margin mismatch is a failure; near-tie cases require logged logits and tie-breaking analysis, not dismissal by aggregate win rate.
- Small controlled transitions validate terminal, cap, truncation, and combat handoff semantics. Terminal/error frames do not become fabricated policy actions.

If needed, add a **64-game initial-pair smoke panel** after frame verification. This checks integration; it cannot detect a one-point performance gain. Reuse matching A0 games only when the entire evaluation contract matches.

### 4.3 Verify resume and CUDA Graph publication separately

For learner state, compare uninterrupted updates with save/reconstruct/resume using the **same saved segments, minibatch order, and RNG**. Check online/EMA tensors, both AdamW states, update/version/sample counters, per-expert EMA steps, schedules, and Torch/NumPy/CUDA RNG. Extend existing unit-level roundtrip coverage with a real fixed replay. [S7]

For inference, cover eager/capture/replay, checkpoint reload, mixed/all-combat/all-macro batches, shape growth, and two in-flight batches. Launch with pair version v, refresh to v+1, then launch again: the first batch must correspond to v and the next to v+1, without partial pair publication. Record `active_expert + pair_version`; the current pair is published atomically, so do not invent independently published expert versions.

Do not require asynchronous real games to be step-for-step identical after restarting actors. Fixed replay isolates resume correctness; real runs separately require coherent versions, correct counters, and explained discarded tails.

### 4.4 Add the missing per-mode accounting and optimization diagnostics

The current implementation already reports `mode_samples.*.{collected,kept,kept_multi_action}`, C's `experts.*.{samples,ema_steps,value_support_saturated,explained_variance}`, and aggregate optimization metrics. Reuse them. `samples_seen` counts input rollout rows; it does not count unique rows actually reached after KL early-stop. [S5]

| Add or reconcile | Required interpretation |
|---|---|
| Actual unique policy/value/aux rows | Distinguish eligible input rows from rows that really contributed to backward passes. |
| Policy/value/aux exposures | Include repeated PPO epochs; do not call repeated exposure new data. |
| Optimizer steps, actual LR, parameter displacement | Per expert, not just a common nominal LR or the global learner update count. |
| Approximate KL, ratio quantiles, clip fraction, entropy | Per `IN_COMBAT` mode and, where useful, decision kind; identify which expert triggers a guard. |
| Policy/value/aux losses and gradient norms | Per expert before clipping; record applied clip factors and shared-parameter gradients separately for B/partial sharing. |
| Advantage/return distributions | Before/after normalization, loss denominators, and any intentional mode reweighting. |
| Value diagnostics | Target-support overflow separately from predicted boundary probability mass; fixed-policy return and pwin calibration. |
| Data age and throughput | Pair-version lag, staleness drops, mode batch sizes, collection/inference/learner time, and peak memory. |

Reconcile rollout added/released/dropped/pending steps and the ring equation:

`put_samples = taken_samples + evicted_samples + stale_dropped_samples + remaining_samples`.

Use scoped counters and account separately for practice, scout, fork, and replay streams. At the decision-budget stop, unpublished unfinished tails can be dropped while `finish_input()` drains only the already-published ring. Preserve the declared interaction budget and report these differences; do not silently give a slower arm extra interaction until sample counts match. [S4]

Plot wins against environment decisions, actual policy exposures, and GPU-hours. These answer different questions. Equal environment decisions and equal compute are separate comparison protocols.

## 5. P1: identify which behavior needs improvement

### 5.1 Four-way composition using existing weights

Use each of the three matched A1/C training-seed pairs:

| Combat policy | Macro policy | Diagnostic question |
|---|---|---|
| A1 | A1 | Matched continuation reference; verify its wrapper first. |
| C combat | A1 | Does replacing combat behavior reduce wins? |
| A1 | C macro | Does replacing macro behavior reduce wins? |
| C combat | C macro | Does the complete learned pair exhibit an interaction problem? |

Choose a fixed 256-game subset of the **already-opened** 3,356-seed panel using a registered rule independent of outcome (for example, its original first 256 entries). Do not choose only seeds on which C lost. Reuse archived A1/C outcomes only when weights, seeds, Host, inference, and rules match exactly. Two mixed pairs times three training seeds times 256 games then require **1,536 new games**. Otherwise budget all four combinations: 3,072 games.

Expand the diagnostic subset to 512 only when directions are ambiguous or disagree across training seeds. This is a bounded diagnostic extension, not a confirmatory significance test. Cross-pair results are not an additive causal decomposition: changing one partner changes the states encountered by the other.

Interpretation guides the next experiment:

- Combat replacement is worse: inspect tactical actions, combat value/advantages, potion timing, and combat updates.
- Macro replacement is worse: inspect deck/route/shop decisions, entry-state quality, macro value error, and macro samples per optimizer step.
- Both mixed pairs outperform C/C: inspect co-adaptation and value/target interactions.
- No clear side: retain the uncertainty; prioritize a small conservative single-model experiment rather than assuming a router bug.

### 5.2 Paired failure review

Review a stratified sample of A1-win/C-loss games, retaining C-win/A1-loss and common-loss games as controls. First inspect about **30-50 paired cases** across acts/encounters; expand only to resolve a specific hypothesis. Save the first meaningful decision divergence, relevant public frames/actions/probabilities, entry HP/potions/deck, subsequent resources, and terminal reason.

Separate infrastructure/invalid/cap problems, tactical hypotheses, poor entry-state/construction hypotheses, resource-timing hypotheses, and unresolved cases. A death room is not a root cause. An unused potion at death is not automatically an error; check availability, legality, and a plausible beneficial use. Conditional damage among survivors must be accompanied by survival and unconditional outcomes.

Where supported, use public-information-consistent snapshot continuations to test a proposed alternative. Do not reconstruct a counterfactual using the actual hidden future and present it as an action the policy could legitimately know.

### 5.3 Handoff value diagnostics

Record transition identity, both modes, rewards/components, pair version, both active values, discount span, terminal/truncation classification, and eventual outcome. Verify:

`delta_t = r_t + gamma * V_next_active(s_next) - V_current_active(s_t)`.

A macro transition spanning k primitive decisions uses the appropriate discounted reward sum and `gamma^k`. Do not require values at two different pre/post-combat states to be equal. Evaluate bias, MAE, explained variance, and pwin calibration against complete continuations from a fixed pair, stratified by entry/exit, act, encounter, low HP, and potion availability. Training-time bootstrapped returns and independent completed-game calibration must be distinguished.

## 6. Candidate selection and training protocol

### 6.1 Screening and replication

Freeze the exact P2 recipe list after diagnosis, including controls for every required infrastructure change. Suggested training RNG seed IDs are P2 `{41001,41002}`, P3 `{42001,42002,42003}`, and P4 additions `{42004,42005}`; these are proposed identifiers, not the game-seed panels. Persist them and the game-seed generator/exclusion policy in the phase protocol.

Use a shared **256-seed screening panel**. At P2, select each run's highest-win eligible checkpoint on that panel. At P3, screen the eligible 0.5M/1M/2M checkpoints there, retain the two highest-win checkpoints per run, evaluate those on a disjoint **1,024-seed ranking/selection panel**, and select that run's highest-win checkpoint on the ranking panel. References receive the same opportunities. All five training seeds remain in the report; do not retain only the best three.

P4's two additional training seeds use the same 0.5M/1M/2M milestone list, top-two filtering, ranking panel, and tie rules as P3. They receive no extra checkpoint or weight-type attempts. Any longer-budget extension applies the same newly registered opportunities to both recipes.

For equal development win counts, prefer the less expensive inference procedure, then the later eligible checkpoint, with a final deterministic SHA ordering if needed. Register this tie rule before selection. A new inference rule or ensemble is a new candidate and consumes selection opportunities.

Rank recipes by the **mean selected-checkpoint development win rate over every assigned training seed**; break ties by the worst-seed win rate, then inference cost, then fixed recipe ID. Report matched-control paired differences alongside this ranking, but do not rank only by gain over a weak control. Subject to engineering gates and the control-slot limit, advance the highest-ranked recipes; controls themselves remain eligible to win. Pause the rest as budget allocation, not proof that they are inferior. Select the final concrete checkpoint by its 1,024-seed score from the finalist's eligible checkpoints across all five training seeds, using the same tie rule, then freeze it before final testing.

Small panels are screens, not proof; do not demand significance from 256 games. A route with an exploratory paired 95% upper bound below zero against its matched control can be stopped for futility once its engineering issues are resolved. If uncertainty spans gains and losses and affects the last available promotion slot, allow **one** registered screening extension from 256 to 512 games, subject to the phase cap, evaluating only already-locked candidates; otherwise record the unresolved ranking and apply the deterministic rule. The extension is development selection, not a new significance claim. Do not add new checkpoints/weight types during that extension or endlessly add checkpoints or seeds until a route looks positive.

P3 defaults to fresh runs from the same initial checkpoint so recipe comparisons do not inherit unequal prior optimization. Reuse a P2 run only if its recipe, schedules, RNG/state, eligible checkpoints, and continuation contract were frozen compatibly; count all its earlier interactions and selection cost.

### 6.2 When to increase training duration

Extend only the final challenger recipe and the matched single-model control from 2M to **5M decisions per seed** if development curves remain promising, diagnostics are stable, and the 2M evidence suggests useful learning rather than immediate degradation. Freeze checkpoints at 3M and 5M and the selection rule before extension. Across five seeds and two recipes, this is **30M additional decisions**, which needs its own measured compute envelope in the protocol.

Do not infer that C needs twice the training budget merely because it stores twice the parameters. Report total interactions, per-mode unique samples/exposures, update counts, and compute. A larger-budget best-policy search is valid, but it is not an equal-budget architectural comparison.

### 6.3 Conditions that stop or redirect a route

- Stop a broken run on non-finite targets/gradients, action/mask mismatch, corrupted checkpoints, incoherent pair versions, or unreconciled accounting; retain the incident and incomplete-run costs.
- A global KL signal alone cannot establish per-expert stability. Diagnose the affected expert before changing multiple controls.
- After two focused C corrections fail to produce a reproducible development improvement trend, pause C and allocate the next slots to the best single/shared model or search. C can return if new evidence identifies a different failure mechanism.
- A model that stays near A0 only because its online/EMA weights barely move has demonstrated preservation, not improvement.
- If an experiment hits its phase cap, report it as partial/inconclusive; do not quietly lower the success standard.

## 7. Exploration menu, ordered by expected diagnostic value

Each item below is a separate hypothesis. Proposed values are starting points for small registered experiments, not descriptions of the completed formal runs or claims of optimality.

### 7.1 Conservative continuation and EMA behavior

**Hypothesis:** a strong released policy with fresh Adam state needs a more conservative continuation update.

- First compare A1-ref LR `eta_ref` with **0.25 * eta_ref**, holding all other resolved settings fixed. Add **0.5 * eta_ref** only if the first comparison warrants it; do not simultaneously sweep entropy, reward, epochs, and GAE.
- Where allocated in the protocol, evaluate greedy online and greedy EMA at the same milestones, recording distance to A0 and each other. Their game counts consume separate evaluation slots; the default scored weight type remains EMA. Use only the predeclared weight-selection rule for ranking.
- In a separate experiment, compare current EMA warm-up with an explicitly implemented fixed-decay-from-initial-EMA mode. Merely increasing `ema_decay` does not disable the existing first-step warm-up. This is a new initialization rule, not restoration of the author's missing optimizer state. [S6, S8]

Advance when complete-run improvement survives additional training seeds. Stop if lower LR only prevents learning, value quality deteriorates, or a near-frozen EMA hides an increasingly poor online policy.

**Availability:** LR/schedules and both weight types already exist; fixed-decay initialization requires implementation and checkpoint/resume coverage.

### 7.2 C-specific update controls

**Hypothesis:** the sparse mode has noisy or excessive parameter updates, or aggregate controls couple the experts unhelpfully.

Run the unchanged C-ref with complete telemetry first. Then choose one factor:

| Candidate | Isolated change | Evidence that would justify it |
|---|---|---|
| **C-KL** | Per-expert KL LR control/early-stop using the reference threshold semantics; define how the other expert continues. | One expert drifts while aggregate KL looks acceptable, or one guard unnecessarily halts both. |
| **C-LR** | Reduce only the implicated expert's LR to 0.5 of its reference value; 0.25 is a subsequent bounded test. | Excess parameter displacement or noisy gradients localized to that mode. |
| **C-CLIP** | Compare global clipping with explicitly calibrated per-expert clipping. | Clipping diagnostics show harmful coupling. Using the same scalar cap on each block changes the total norm budget and must be reported. |
| **C-ACC** | Accumulate sparse-mode gradients to a minimum effective sample count under a fixed staleness bound. | Many updates rely on very few unique samples. |

Keep the global loss denominator and advantage-normalization contract in the first controls. Mode balancing, separate normalization, extra macro epochs, or changed auxiliary weights are additional experiments. Accumulation requires explicit denominator/scaling, optimizer/EMA clocks, flush rules, and sample-age accounting; never replay old PPO trajectories as though they were new on-policy data.

Advance only if the predicted abnormality improves and full-run results improve. A prettier KL curve alone is insufficient. These controls require implementation beyond the existing two AdamW instances. [S3, S5]

### 7.3 Sharing and value-estimator alternatives

**Hypothesis:** C loses useful shared representations or its independently adapting critics supply noisier continuation targets.

1. Retain **B** as the existing inexpensive shared-trunk/shared-value control. Its current result is inconclusive, not an improvement.
2. Try a **6+2 partial-sharing candidate**: shared embeddings and the first six of the original eight Transformer blocks; separate final two blocks, output normalization, complete pointer heads, and value/auxiliary heads. Treat this as a proposed starting split, not an established optimum. This first variant restores early representation sharing while keeping C's separate value heads; a shared value estimator is a distinct factor. Write a parameter-ownership map for mechanism encoders, conditioning, and global/action injections at their actual forward locations. Shared parameters have one optimizer/EMA state and receive one update after both modes' gradients are accumulated; they must not be stepped once by each expert optimizer. Initialize corresponding branches from A0 and require initial parity. Try 4+4 only if 6+2 gives a useful trend. [S9]
3. If value diagnostics implicate the critic, compare fixed actor architecture with a **single public-state value estimator**, versus its original value design. A full separate public critic adds encoder cost; a shared value MLP attached to two drifting, unrelated latent spaces is not an equivalent design.
4. A brief frozen-A0-value diagnostic may test sensitivity to critic drift, but it becomes off-policy as actors change. It is not the default long-term training method.

Partial sharing and a public shared critic need new implementation and explicit model/optimizer/EMA accounting. The existing `ppo.critic` is a privileged training tower, not a ready-made shared public critic; it is a distinct later experiment. C currently rejects that tower. [S10]

Advance on full-run improvement with explainable value/representation behavior. Stop if only value loss improves, the extra model cost is unacceptable for the chosen track, or the split adds complexity without gains.

### 7.4 Better training-state coverage

**Hypothesis:** at high win rates, a small uniform continuation budget contains too few informative failures and rare useful states.

- Start with existing `hard_case.mode=seed_replay`, off versus **p_hard=0.10**; consider **0.20** only after a positive trend. This is an episode fraction, so also record its decision/exposure fraction.
- Use the **current policy to generate new trajectories** on failed training seeds. Keep pool age/repetition bounds and a large fresh-normal component. No evaluation or diagnostic seed enters the pool.
- Only later add safe mid-run resampling or rare-state forks. Honor existing Host/transport/screen restrictions and count every extra simulated decision.
- Stratify coverage across acts, encounters, low-resource entries, rare card/relic combinations, and recoverable failure types. A curriculum must not spend nearly all its budget on a few hopeless or memorized states. [S11]

Advance if fresh-seed complete-run wins improve. Stop if gains are confined to the replay bank or normal-game performance falls. Do not compare a hard-case training win-rate curve directly with a normal-seed evaluation rate.

### 7.5 Preserve strong behavior with a frozen teacher

**Hypothesis:** useful new behaviors are offset by forgetting well-learned decisions.

Use a frozen A0 EMA teacher with the existing phase-1 kickstart path, initially **policy KL only (`v_coef=0`)**. The first proposed comparison is **`pi_coef=0` versus `pi_coef=0.05`**, with the same resolved settings otherwise; 0.05 is a starting hypothesis, not a calibrated optimum. Record the KL-gradient/PPO-policy-gradient norm ratio after the student has moved from A0. At identical initialization the KL gradient can be zero, so it cannot determine a coefficient from an initial gradient ratio. If a later experiment uses gradient-ratio calibration, perform a counted training-only pilot, specify a near-zero-norm fallback, freeze the resulting coefficient before scoring, and start matched scored runs from the same initialization. A teacher can constrain learning too strongly, so any decay/release schedule must be numeric and registered before that experiment rather than chosen from evaluation results.

The existing path requires **online acting and `confident_keep=1`**. Use a control with those same settings; if that consumes another control slot, reduce the number of experimental recipes. Do not attribute the effect of changing actor weights or filtering to the teacher. C currently rejects kickstart and needs a routed teacher implementation before this option is available. [S12]

Advance if common-state performance is retained while new-state and full-run performance improve. Stop if the student merely reproduces A0 or the improvement disappears after teacher release.

### 7.6 Staged adaptation

**Hypothesis:** limiting early representation drift helps a strong initial model adapt safely.

Compare full-model continuation with a predeclared head/upper-block warm-up followed by unfreezing. A candidate first schedule is **the first 10% of the fixed decision budget**, then full training; do not tune stage length across many checkpoints. Specify which action/value/aux/mechanism modules train at each stage and persist parameter-group, optimizer, EMA, and schedule transitions. Simply setting `requires_grad=False` is not a complete resume-safe implementation.

For C, freezing one partner for a short diagnostic is allowed, but all subsequent training data must be recollected under the current pair. Long independent training against stale partners is a different experiment. Advance only if the final same-budget policy improves; lower early volatility alone does not qualify.

### 7.7 Align the learning objective with complete-run wins

**Hypothesis:** the resolved progress rewards, HP shaping, discounting, or auxiliary objectives may favor behavior that does not maximize the desired win probability.

First recover the actual formal reward, shaping age, and gamma/lambda. The code contains progress/elite/boss/terminal and HP terms, but that does not prove the executed coefficients or discount. Discounted shaped return is not automatically identical to undiscounted win probability. [S13]

After the correctness and architecture diagnostics, make one change at a time: lower the resolved progress-reward scale, change its fade schedule, or study a terminal-win-centered value/return formulation. Preserve exploration and capacity controls. A more win-aligned target can have higher variance or require critic adaptation; inspect return scale/support, calibration, and learning curves before extending a run. Keep caps/stall handling explicit so a longer-horizon objective does not reward indefinite delay.

Retain an objective change only if fresh full-run wins improve. Do not select it because its own numerically rescaled return is larger.

### 7.8 Persistent resources: observations and auxiliaries before extra bonuses

**Hypothesis:** better representation of resources carried between rooms improves decisions about immediate survival and future strength.

The current observation contract exposes HP/max HP, potions, relic state, and card variables, but `15131` does **not** enable `DECK_IN_COMBAT`. Card preview variables are not automatically permanent growth, and frame row IDs are not persistent card-instance IDs. The base reward's `Facts` does not itself track potion/relic/growth state. [S13, S14]

Create a public diagnostic sidecar first:

- Compare the pre-combat public deck with the first post-combat public deck as multisets of full public descriptors; mask ambiguous same-name-instance matching.
- Separate gains, removals, upgrades, transforms, temporary buffs, and genuine persistent changes.
- Record potion use/discard/acquisition/capacity and relic counter/status/armed/used-up state separately. Unknown counters remain missing, not zero.
- Start Ironclad growth fixtures with **Feed and max-HP changes**. Genetic Algorithm is a later character-appropriate extension; verify all examples against the pinned game/catalog.
- Check temporary effects disappearing, cyclic counter resets, one-use relic charges, and terminal HP encoding. Do not label a WIN sentinel as losing all remaining HP.

Only after label validation, try one masked auxiliary target at a time: post-combat max HP, potion state, selected reliable relic states, or verified permanent-card deltas. Begin with a small coefficient calibrated on training data, and retain it only when full-run wins improve. An observation migration needs explicit checkpoint migration and the same new observation for its control.

Avoid fixed rewards for merely saving potions, increasing a raw relic counter, or triggering Feed. These can encourage hoarding or delaying combat. If an additional potential is tested, use:

`r'_t = r_t + beta * (gamma * Phi(s_next) - Phi(s_t))`.

Use one consistent public-state potential across modes, the correct `gamma^k` for an aggregated macro transition, zero potential at genuine terminals, and explicit truncation bootstrap. Freeze/version both the potential and beta for this experiment. Reward clipping, shaping terms that depart from the potential-difference form, a changing potential/coefficient, or inconsistent discount/boundary handling can invalidate the telescoping argument. A fixed approximate potential still telescopes; function approximation and finite optimization separately limit what can be concluded about the learned policy.

Critic predictions, return targets, and bootstrap must use the newly shaped return units. Relative to the return before this added potential, define the migration `V_new(s) = V_old(s) - beta * Phi(s)` under the stated terminal assumptions, or document an explicit refitting procedure, and recheck the distributional value support. The old objective may already include HP shaping. Do not also add a separate end-of-combat resource-potential bonus to an unadjusted continuation value, which would double-count the new term.

### 7.9 Search for a stronger policy, then distill it

**Hypothesis:** additional decision-time computation can find better combat sequences or resource decisions than another small PPO continuation budget.

The existing `exit_teacher` supports a fixed checkpoint with `--ab-paired-lift --no-shards`. Begin with the best fixed policy and **combat search only** on a development panel; use small and larger registered budgets, count all search branches, and compare against the exact no-search policy. Existing public-information resampling and safe-screen restrictions are part of the contract. Do not expose actual hidden draw order or future RNG to a deployable search policy. [S15]

Use search budgets that produce measured cost profiles near **2x, 4x, and 8x** the baseline's aggregate inference/Host work, if feasible; log actual costs rather than assuming the ratios. Investigate selective invocation at high-uncertainty or high-risk decisions only after calibrating those triggers on development data. Report p50/p95 latency and full-game wall time as well as wins.

Macro search is a separate extension. The current implementation calls it experimental and forbids some screen types; do not enable it indiscriminately for every event/reward/shop-like screen. First demonstrate paired lift on supported public states. [S15]

Generate search labels and run ExIt only after search itself improves complete-run development outcomes. Then verify that the distilled **no-search** student improves on new seeds, rather than merely fitting teacher choices. The current ExIt training path is available for the ordinary single model; C explicitly rejects it and requires new integration. Honor label age, capacity, gain thresholds, and KL guards. [S16]

Search and distillation can become the main route if they produce the largest reliable gain. They need not preserve the dual-expert architecture.

### 7.10 Later directions

After the first successful route, investigate calibrated ensembles or a simple state-dependent selector, longer-horizon macro planning, stronger public-history/resource representations, and broader character coverage. Use held-out policy disagreements to identify where diversity is useful; do not select whichever uncalibrated critic is most optimistic. Treat an ensemble as a new inference configuration with its own cost and sealed evaluation.

Compression/distillation is useful after a stronger teacher exists. A smaller student is a latency/cost hypothesis, not a necessary win-rate improvement. Width changes cannot directly reuse all original tensors; routed B/C teachers also need architecture-aware loaders. Cross-character transfer requires separate baselines and per-character results; an Ironclad gain does not imply universal improvement. [S9, S12]

## 8. Final evaluation and decision rule

### 8.1 Panel separation

Maintain four named roles: training, opened diagnostics, development screening/ranking, and fresh final confirmation. The old 3,356-seed panel is now opened diagnostic/development material and remains excluded from training/replay. It cannot substantiate a new post-tuning effectiveness claim.

Reserve a new pool, initially **20,000 unique game seeds**, before final evaluation. Keep it disjoint from all training/replay, old diagnostic, and new development panels. Persist hashes and exclusion checks. Freeze one challenger, R-star, A0, their content hashes, weight types, inference/search settings, and a fixed final N before reading final outcomes.

Each shard records checkpoint SHA at launch, code/config/Host hashes, exact expected seeds, action RNG policy if applicable, outcome categories, cap/timeout/retry behavior, and completion. Infrastructure interruptions retry only missing outcomes under a logged rule; do not selectively replace losses. Report all invalid/cap outcomes in the declared denominator.

### 8.2 Power planning

Use **1.0 percentage point** as the initial planning effect. Let q be the paired development win/loss discordance and q_U its **one-sided 95% Wilson upper bound**, computed for each frozen comparison on the ranking panel. A useful approximate fixed-checkpoint calculation is:

`N approximately (1.96 + 0.84)^2 * q_U / 0.01^2`.

| Illustrative q_U, not a measured result | Approximate N for the planning effect |
|---:|---:|
| 0.05 | 3,920 |
| 0.10 | 7,840 |
| 0.20 | 15,680 |

Plan initially for roughly **4,000-16,000 seeds**. Start with the larger unique-comparison estimate, impose a 4,000-seed minimum, and round upward to a multiple of 256. Simulate **20,000 studies** of the joint decision under a registered alternative with the challenger one point above the stronger reference; preserve the references' joint outcome relationship and report a Monte Carlo interval. Target at least **80% joint power**, increasing N in 256-seed increments before unsealing if needed. Freeze the simulation/alternative-construction code, Monte Carlo acceptance rule, and RNG with the protocol. The analytic formula is an approximation, not a guarantee of joint power. Detecting half the effect can need about four times the games. If the reserved pool or compute cap cannot deliver the planned sensitivity, enlarge it or document the reduced sensitivity before unsealing; do not cap N and still claim the original power.

A sealed interval containing zero is inconclusive, not proof of equivalence. A gain smaller than one point may be valuable and can qualify if the predeclared decision rule supports it.

### 8.3 Fixed-checkpoint primary decision

For the chosen challenger, evaluate paired differences versus R-star and A0, using the same game seeds. Use a predeclared **100,000-replicate paired game-seed bootstrap** and fixed RNG. Preserve the joint outcome vector when resampling multiple policies; an implementation can resample joint binary-pattern counts instead of constructing a huge games-by-replicates array.

For at most two unique comparisons, use **97.5% one-sided lower bounds for each**, a conservative **nominal** family-wise one-sided error budget of at most 0.05; bootstrap coverage is approximate. Require both bounds to exceed zero; deduplicate R-star=A0. Report two-sided intervals and an exact paired-test sensitivity analysis as well, without switching the acceptance rule after seeing results.

Also report absolute win rates, per-act/encounter failures, invalid/cap/stall rates, and costs. A performance claim must name the game version, character, difficulty, policy-only/search track, and inference procedure. The same fresh comparison should show whether the stretch target was attained; do not compare a new model's new-panel percentage directly with A0's old 87.13%.

Do not choose among several challengers after reading sealed outcomes. A failed challenger returns to development; a later confirmation needs a new panel or an independently preregistered sequential design.

### 8.4 Optional training-method claim

If a broader architecture/training-method claim is useful, evaluate the selected checkpoint for **all five training seeds** per method and apply paired training-seed-by-game-seed resampling. Five learned challengers, five learned baselines, and A0 cost **11N games**, compared with at most 3N for the primary deployed-checkpoint question.

Game seeds cannot eliminate between-training-seed uncertainty. Plan power using the full development matrix and add training replications if that variance dominates. Keep this optional claim and its compute separate from confirming the best concrete policy.

## 9. Artifacts, implementation work, and progress tracking

Use a new run root such as `runs/phase2-winrate/<study-id>/`; retain the original `runs/formal-20261204/` unchanged. Large binaries stay in the existing project data store. Publish small manifests, readable summaries, and accessible data locations so a later reviewer can inspect more than hashes.

| Planned artifact | Contents |
|---|---|
| `manifest.json`, `protocol.json` | Source/game/Host/weights/config identities; objective; exact recipe list; budgets; seed roles; metrics; decision rules. |
| `diagnostics/reproduction.json` | Recomputed original results, pairing/retry checks, and unresolved provenance issues. |
| `diagnostics/parity/` and `diagnostics/resume/` | Real-frame corpus/index, coverage, tolerances, weight/version checks, fixed-replay reports. |
| `diagnostics/accounting.json`, `training-by-mode.parquet` | Reconciled actor/rollout/ring/learner counts and actual exposures/updates. |
| `diagnostics/handoffs.parquet`, `failures.jsonl` | Value/return calibration and paired failure evidence, including unresolved cases. |
| `diagnostics/resource-coverage.json` | Resource visibility, reliable labels, missing/ambiguous masks, and controlled fixtures. |
| `development/`, `selection.json` | Every eligible checkpoint's scores, rule application, all five seed results, and the final frozen identities. |
| `final/`, `REPORT.md`, `results.json` | Paired complete outcomes, uncertainty, acceptance result, limitations, and the retained/replaced incumbent. |
| `resource-audit/` | Training/evaluation/search CPU/GPU/wall-time costs, including failed and discarded experiments. |

Proposed implementation tasks in the training repository:

- Extend learner diagnostics and effective-row/exposure counters; retain current algorithm semantics for the instrumentation control.
- Add `py/scripts/verify_combat_macro_parity.py`, `verify_specialist_resume.py`, `audit_effective_samples.py`, `analyze_handoffs.py`, and `analyze_paired_failures.py`.
- Extend `py/tests/test_specialists.py` for meaningful state/version/optimizer invariants and add resource-label tests when those labels are implemented.
- Extend composition evaluation and final analysis to identify mixed checkpoint pairs by content hash, preserve joint pairing, and support the fixed-checkpoint final estimand.
- Add only the selected experimental feature flags and their resume semantics; do not implement the full exploration menu in advance.

These script names and schemas are **planned interfaces**, not commands claimed to exist in the audited commit.

### 9.1 Immediate executor checklist

- [ ] **W0:** publish/materialize the original small artifacts and resolved configurations; reproduce the reported comparison.
- [ ] **W1:** complete the real-checkpoint C/A1-wrapper parity and fixed-replay resume reports.
- [ ] **W2:** reconcile current sample accounting and add missing per-expert optimization/exposure metrics.
- [ ] **W3:** run the bounded mixed-pair diagnostic; write a ranked hypothesis report with supporting and contradicting evidence.
- [ ] **W4:** freeze the P2 candidate/control matrix, panels, numeric budgets, and screening rules; execute the bounded screen.
- [ ] **W5:** advance at most three recipes including all required matched controls to P3; reduce candidate count when controls differ; publish complete learning curves and all seed results.
- [ ] **W6:** replicate the finalist/control to five seeds; conditionally extend duration only under the registered rule; freeze selected artifacts.
- [ ] **W7:** preregister final sample size and compute, run the fresh sealed comparison, and retain or replace the incumbent according to the result.

Every phase report must say: what was tested, what changed relative to its control, what was learned, what remains uncertain, which candidates were stopped, what compute was spent, and the next concrete decision. Completion of a diagnostic is not completion of a win-rate improvement.

## 10. Source references

Source facts above refer to these pinned revisions. Experiment choices, budgets, thresholds, new script names, and architecture variants are proposals in this document.

- **S1:** [Completed Ironclad A10 report](https://github.com/Roushelfy/spire-advisor/blob/d2a155548833d4373ede6c926382b5a005c68954/docs/experiments/combat-macro-policy.md#11-completed-ironclad-a10-comparison).
- **S2:** [Formal evaluation runner](https://github.com/Roushelfy/spirenet/blob/18ca38da759221afed537abfbac62b533fead8e8/py/scripts/eval_combat_macro.py), [selection and paired analysis](https://github.com/Roushelfy/spirenet/blob/18ca38da759221afed537abfbac62b533fead8e8/py/scripts/analyze_combat_macro.py).
- **S3:** [Expert routing, shared heads, and optimizers](https://github.com/Roushelfy/spirenet/blob/18ca38da759221afed537abfbac62b533fead8e8/py/spire/specialists.py).
- **S4:** [Rollouts, GAE, queues](https://github.com/Roushelfy/spirenet/blob/18ca38da759221afed537abfbac62b533fead8e8/py/spire/rollout.py), [actor state and inference](https://github.com/Roushelfy/spirenet/blob/18ca38da759221afed537abfbac62b533fead8e8/py/spire/actor.py).
- **S5:** [Learner losses, diagnostics, and update controls](https://github.com/Roushelfy/spirenet/blob/18ca38da759221afed537abfbac62b533fead8e8/py/spire/learner.py).
- **S6:** [EMA initialization and training configuration](https://github.com/Roushelfy/spirenet/blob/18ca38da759221afed537abfbac62b533fead8e8/py/spire/train.py#L1029-L1071).
- **S7:** [Existing specialist tests](https://github.com/Roushelfy/spirenet/blob/18ca38da759221afed537abfbac62b533fead8e8/py/tests/test_specialists.py).
- **S8:** [EMA warm-up formula](https://github.com/Roushelfy/spirenet/blob/18ca38da759221afed537abfbac62b533fead8e8/py/spire/trainstep.py#L696-L699).
- **S9:** [Model and mechanism modules](https://github.com/Roushelfy/spirenet/blob/18ca38da759221afed537abfbac62b533fead8e8/py/spire/model.py), [initial architecture/parameter plan](combat-macro-policy.md#3-architecture-and-parameter-allocation).
- **S10:** [Privileged critic implementation](https://github.com/Roushelfy/spirenet/blob/18ca38da759221afed537abfbac62b533fead8e8/py/spire/critic.py), [C compatibility restrictions](https://github.com/Roushelfy/spirenet/blob/18ca38da759221afed537abfbac62b533fead8e8/py/spire/train.py#L2881-L2886).
- **S11:** [Hard-case replay and safe forks](https://github.com/Roushelfy/spirenet/blob/18ca38da759221afed537abfbac62b533fead8e8/py/spire/hard_case.py).
- **S12:** [Kickstart teacher/student support](https://github.com/Roushelfy/spirenet/blob/18ca38da759221afed537abfbac62b533fead8e8/py/spire/kickstart.py), [configuration restrictions](https://github.com/Roushelfy/spirenet/blob/18ca38da759221afed537abfbac62b533fead8e8/py/spire/train.py#L490-L530).
- **S13:** [Reward facts, base rewards, and auxiliary targets](https://github.com/Roushelfy/spirenet/blob/18ca38da759221afed537abfbac62b533fead8e8/py/spire/rewards.py).
- **S14:** [Schema and reset flags](https://github.com/Roushelfy/spirenet/blob/18ca38da759221afed537abfbac62b533fead8e8/py/spire/schema.py), [card observations](https://github.com/Roushelfy/spirenet/blob/18ca38da759221afed537abfbac62b533fead8e8/host/SpireHost.Obs/Encoding/ObsEncoder.Cards.cs), [item observations](https://github.com/Roushelfy/spirenet/blob/18ca38da759221afed537abfbac62b533fead8e8/host/SpireHost.Obs/Encoding/ObsEncoder.Items.cs).
- **S15:** [Public-information search and paired lift runner](https://github.com/Roushelfy/spirenet/blob/18ca38da759221afed537abfbac62b533fead8e8/py/spire/exit_teacher.py).
- **S16:** [ExIt buffer and label handling](https://github.com/Roushelfy/spirenet/blob/18ca38da759221afed537abfbac62b533fead8e8/py/spire/exit_buffer.py), [learner integration](https://github.com/Roushelfy/spirenet/blob/18ca38da759221afed537abfbac62b533fead8e8/py/spire/learner.py#L2315-L2576).
