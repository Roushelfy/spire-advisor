# C-focused research: improve the independent combat/macro pair

**Status:** registered plan for the completed C0-C3/W4 study; see the [results and closeout](c-specialist-status.md). The original protocol below remains as history and the broader C research roadmap.
**Updated:** 2026-12-04 (America/New_York).
**Branch:** `research/combat-macro-policy` in both forks.
**Decision:** keep C as the main research route, following the user's direction after the completed broad win-rate study.
**Reviewed training source:** `Roushelfy/spirenet@aa669da36b01fd9918cde0a29960aae321cbe5c6`.
**Preceding result:** [sealed confirmation and retained A0](winrate-confirmation.md).
**Implementation handoff:** [SpireNet research plan](https://github.com/Roushelfy/spirenet/blob/research/combat-macro-policy/docs/WINRATE_RESEARCH_PLAN.md).

**Current execution plan:** [Validate the current C policy and compare C/A1 continuation](c-validation-and-continuation-plan.md). Its V protocol evaluates the frozen best C against A0 as the primary comparison; it prospectively replaces this phase's A1-dependent G2/G3 gate for that new study, while preserving the completed G2 deferral and all results. Its amended U protocol preserves 6M decisions for C-CONT versus C-UNFREEZE10 and adds 3M for A1-CONT, for 9M total. A1-fixed stays immutable while a separate full-state copy trains. The C-only slot rule below belongs to the completed phase; the new A1 arm does not consume either C slot. The old 40M allocation is closed and does not fund these new tasks.

## 1. Objective and decisions that replace the previous plan

Improve **complete-run win probability with a C policy: two independent, full combat and macro actors**. Preserve specialization while improving optimization, retention of pretrained behavior, long-term value estimation, and eventually learning from search.

All new recipe, replication, and challenger slots in this phase belong to C. A0 and the previously selected A1-LR25 remain frozen references; their development scores cannot take a C advancement slot. This supersedes the cross-architecture promotion rule and the rule to pause C after two unsuccessful corrections in the [previous broad plan](winrate-improvement-plan.md). Negative evidence retires a particular recipe, updates the next C hypothesis, and remains in the record. It does not automatically end the C research route.

Maintain two separate records:

- **Deployment incumbent:** A0, until a fixed C policy passes fresh confirmation.
- **Research incumbent:** the best development-selected C pair, even while it remains below A0. Record its exact pair checkpoint, recipe, training seed, selection rule, and inference contract.

The winner of a new wave does not automatically overwrite the research incumbent. Compare their exact policies on the same opened ranking panel and inference contract; retain the existing incumbent on a tie or regression. This is development selection, not a confirmatory claim. In later waves, C-base replaces C-legacy in the frozen-reference evaluation slot rather than silently adding another arm.

The final objective is still more wins. Lower combat damage, fewer potions used, higher relic counters, more permanent growth, smaller KL, or better value loss are diagnostic or intermediate outcomes. None independently establishes an improved policy. A combat expert should sometimes spend HP or a potion to improve the chance of winning the whole run.

### Goals

| Goal | Measurable target | Interpretation |
|---|---|---|
| G0: trustworthy C training | Correct mode telemetry; reconciled sample/update ledger; isolated expert updates; reproducible paired checkpoint resume | Required before scored training |
| G1: improve the C recipe | Target at least +1 percentage point over budget-matched C-ref on development, with multiple training seeds and the mechanism measured | A planning target, not a small-screen significance requirement |
| G2: justify confirmation cost | Five-seed development mean at least +0.5 pp over same-panel A0, at least 3/5 seed-selected policies above A0, and the selected checkpoint at least matches both frozen references | A development spending gate, not evidence of a confirmed gain |
| G3: deploy a better C pair | Fresh paired confirmation has positive preregistered lower bounds against A0 and frozen A1-LR25 | Final adoption criterion |
| Stretch target | At least 90% policy-only Ironclad A10 wins on a fresh panel, with intervals and same-panel references | An aspiration, not a forecast or a ceiling on further work |

Recovery relative to old C is useful progress. It is distinct from exceeding A0. Keep recording both, without substituting the historical three-seed mean for a real deployable checkpoint.

## 2. What the completed work does and does not establish

| Evidence | Current conclusion | Consequence for this phase |
|---|---|---|
| Original study: A0 87.13%, A1 86.90%, C 85.67%; C minus A1 -1.23 pp, 95% CI [-2.29, -0.19] | The original C recipe underperformed under that protocol | Preserve the result; improve the recipe rather than repeat it indefinitely [S1] |
| Broad study final: A0 11,552/13,312 = 86.78%; A1-LR25 11,530/13,312 = 86.61%; difference -0.17 pp, 95% CI [-0.82, +0.48] | The selected A1 continuation did not beat A0; A0 remains incumbent | Freeze that A1 checkpoint as a reference, not the next training main line [S4] |
| C-ref 86.52% versus C-combat-LR50 84.57% in the two-seed 0.5M screen; difference -1.95 pp, CI [-7.42, +3.91] | Combat-only half LR already has negative, uncertain screening evidence | Do not present the identical recipe as an untried fix [S3] |
| Replacing C combat with A1 combat improved the diagnostic point estimate by 1.82 pp; interval [-1.11, +4.88]; larger combat KL tail | Combat updates deserve attention; mixed-policy trajectories and uncertainty prevent a causal conclusion | Test isolated update mechanisms, not a claim that combat is the sole cause [S2] |
| C value calibration was worse on each policy's own complete trajectories | A plausible value-learning issue, not a controlled same-state explanation | Add fixed-policy continuation diagnostics before changing the critic [S2] |
| Actual primitive discount 1.0 and shaping scale 0.25 | Earlier speculation based on a default discount does not describe these runs | Freeze the recovered reward/discount configuration initially [S2] |
| Real-frame parity, atomic pair refresh, and deterministic fixed-replay resume were reported | Substantial engineering work is already complete | Regress the changed paths; do not repeat the entire historical study without a concrete risk [S2] |

The broad phase trained 31M new environment decisions, but only C-ref and C-combat-LR50 entered its C screen; C did not advance to its longer replication stages. Per-expert KL controls, per-expert clipping, C teacher regularization, shared public critics, resource auxiliary training, and C search distillation remain untested by that study. [S3, S5-S9]

The published reports provide summaries and artifact paths/hashes. They do not contain all raw training and paired evaluation rows. C0 must retrieve the specific configurations and checkpoint identities it needs from the project data store. Do not describe those underlying records as independently reverified merely because their summaries are public.

## 3. Fixed architecture, environment, and reference identities

### 3.1 Default C contract

- Two full independent copies of the S49-compatible network: width 384, 8 Transformer layers, 8 attention heads, FFN width 1536, the original legal-candidate pointer head, and the original 51-bin value head. Each S49 Ironclad copy has 19,436,140 parameters; the pair has 38,872,280. Keep checkpoint-specific mechanism modules and auxiliary heads. [S1]
- Separate parameter storage, AdamW state, EMA state, and expert update clocks. A single decision invokes the active expert; storage doubling does not imply two actor forwards for every decision.
- Route by public `G.IN_COMBAT`, including nested combat selections. Keep the actual shared session/history/rule contract and restore original mixed-batch row order. Do not enable a new history feature merely because a shared session history is retained.
- Compute returns and GAE on the original complete trajectory before routing training rows. Combat termination does not terminate the run or remove macro continuation value.
- Initially preserve global loss denominators, advantage normalization, reward, auxiliary coefficients, exploration, and EMA schedule. Independent networks do not imply assigning each mode 50% of the loss.
- Keep game v0.114.0, standard Ironclad A10, no card bans, `reset_flags=15131`, pinned Host/catalog/vocabulary/tokenizer, and EMA/greedy policy-only evaluation. Changes to these are separate variants with fresh matched references.
- Retain the supported CUDA Graph actor/eager public learner arrangement. New training features require integration; do not enable unsupported learner graph/teacher/critic combinations by removing validation. [S5-S8]

### 3.2 References

| Name | Frozen or trained? | Identity and role |
|---|---|---|
| A0 | Frozen | Released S49 EMA; preserve exact file SHA and inference/rule settings |
| A1-fixed | Frozen | Prior selected A1-LR25, training seed 42001, checkpoint at 1M decisions; retrieve and freeze the exact SHA before new scores [S3, S4] |
| C-legacy | Frozen | One original C checkpoint selected using archived development results only; choose highest original development win rate, then the original checkpoint tie rule, then smallest training seed; freeze identity before new scores |
| C-ref | Newly trained | Recovered original C recipe, with observational diagnostics corrected, using the same new seeds and decision budgets as its candidate |
| C-base | Versioned research incumbent | Best previously selected C recipe/pair; in later waves its own budget-matched continuation is the control |
| C-candidate | Newly trained | A preregistered C variant with an isolated, declared change |

For the first wave and its replications, restart both experts from the same S49 EMA, declare fresh optimizer initialization, and preserve the recovered shaping/EMA age semantics. Later waves may continue from one frozen best-C pair, but candidate and control must share that starting pair and the same optimizer, EMA, schedule, and reset/retain decisions. A restarted S49 candidate and a resumed C control are not an isolated comparison.

## 4. C0: establish trustworthy diagnostics and update semantics

### 4.1 Fix the mode-loss logging defect first

At the reviewed source, `ModeDiagnostics.loss_sums` is a NumPy array indexed by Python booleans in both accumulation and export. Scalar Boolean indexing does not select row 0 or row 1: macro contributions disappear, combat contributions broadcast across both rows, and exported loss dictionaries have the wrong structure. Use explicit integer mode indices in both places. This is a diagnostic defect; detached logging does not supply the PPO gradients, and it does not invalidate the recorded game outcomes. Mark affected historical `weighted_loss_sums` as unusable. [S5]

Required verification:

1. Known, unequal nonzero combat and macro contributions produce all seven existing scalar keys in each mode; all-combat/all-macro inputs preserve the schema.
2. For each tracked component, the two mode sums equal that component's global contribution with the documented entropy sign. Explicitly list untracked losses, such as any enabled uniform/teacher term; do not claim to reconstruct total optimizer loss from incomplete fields.
3. Distinguish completed-backward from successfully-applied contributions and unique rows from repeated epoch exposures. Include a skipped/non-finite minibatch case.
4. Fixed real replay with logging on/off leaves model, optimizer, and EMA updates unchanged under the same deterministic backend and RNG.

Do not rewrite old logs as if missing macro losses had been recovered. A rerun can produce new replay diagnostics; it cannot reconstruct unrecorded historical contributions without the exact original data and execution state.

### 4.2 Per-expert update contract

Publish an explicit accepted-expert set for each optimizer step. The same decision must drive optimizer, EMA, counters, and telemetry. The current optimizer/EMA code detects activity through `grad is not None`; guard/freeze support must also clear blocked gradients and skip the blocked expert's updates. A zero LR or a zero-valued gradient tensor is insufficient to freeze Adam moments, weight decay, or EMA clocks. The existing combat LR multiplier is strictly positive and is not a freeze interface. [S6, S7]

For a fully blocked expert, freeze online parameters/buffers, Adam state/steps, EMA parameters/buffers, and expert EMA steps. Its policy still acts when routed to it and supplies its frozen published value prediction for complete-run bootstrap; do not zero or skip that value. The other expert may train using fresh trajectories collected under the current pair. Publish both experts atomically with a common pair version and attached expert clocks.

Cover combat-only, macro-only, mixed, one-blocked, both-blocked, and non-finite cases. Test a blocked expert with pre-existing nonzero Adam momentum and weight decay, not just an empty optimizer. Guard-disabled fixed replay must match the reference. Save/resume must preserve stages, clocks, LR scales, RNG, and the declared checkpoint boundary. Keep update-boundary checkpoints unless pending gradients and their metadata are deliberately supported.

### 4.3 Training and evidence ledger

For each mode, distinguish generated unique decisions, accepted learner rows, filtered/stale/version-mismatched drops, unique backward/applied rows, repeated exposures, policy versus value-only rows, and actual expert optimizer/EMA steps. Record the denominator and reason for every drop. Log actual group LR, policy KL/ratio/clip fraction, gradient norm before/after clipping, parameter displacement, and checkpoint/pair identity.

Pair-version lag and expert update-clock lag answer different questions. Record both; do not label the existing pair version as two independent expert versions. Empty denominators mean no observation, not zero KL or zero error. Report wins against environment decisions, applied exposure, and allocated GPU-hours separately.

The primary training comparison is **environment-decision matched**. If a variant improves throughput or loses fewer rows to staleness, disclose the resulting effective-data difference. A short identical-input replay can test the update mechanism at matched exposure. It does not make the entire online experiment simultaneously data- and compute-matched.

**C0 exit:** recovered C-ref config and all frozen checkpoint hashes; corrected telemetry and validity manifest; targeted parity/resume/update checks passed; source/environment manifests complete; a short C throughput benchmark has produced finite phase compute caps. Reuse existing valid artifacts. C0 is not another full reproduction project.

## 5. First scored wave: stabilize C optimization with isolated changes

Let `eta_ref`, `clip_ref`, `kl_lr_target_ref`, and `target_kl_ref` denote the recovered executed C configuration, not values copied from a release JSON. Register their actual numbers before launching. For example, if `eta_ref = 3e-5`, the quarter-rate candidate uses `7.5e-6`. A disabled reference KL mechanism cannot silently become an enabled control; resolve and document that case before the matrix is frozen.

| Recipe | Single change from C-ref | Settings retained |
|---|---|---|
| **C-ref** | No optimizer change; corrected observational telemetry | Recovered global soft KL brake, hard stop, clipping, and LR |
| **C-KL-LR** | Independent soft KL LR brake for combat and macro, using the reference threshold | Keep the original global hard stop, clipping, loss denominator, and base LR |
| **C-CLIP** | Clip the two parameter blocks separately; each active block gets `clip_ref / sqrt(2)` when both are active, or `clip_ref` when only one is active | Global KL controls and base LR |
| **C-LR25-both** | Both experts use `0.25 * eta_ref` | Global KL controls, clipping, and all other coefficients |

This wave has three innovation slots and one matched control. Do not bundle KL, clipping, LR, EMA, and teacher changes into a single candidate. Combat-only LR 0.5 is already an explored recipe; an optional combat-only 0.25 variant belongs to a later explicit wave.

Retain the reference whole-minibatch non-finite skip rule. Allowing the other expert to update when one has non-finite gradients is a separate acceptance-rule experiment, not an implicit consequence of per-expert clipping.

### KL details

For C-KL-LR, compute each expert's KL on its actual valid policy rows using the same behavior mixture, temperature, masks, and proximal convention as the reference. With no policy rows, report KL as unobserved and retain the iteration's existing LR scale (1 before its first observation); allow ordinary value/auxiliary updates at that scale unless the expert is already blocked. No valid gradient means no optimizer/EMA step. Each expert's retained LR scale can only decrease within a PPO iteration and resets at the next iteration, following the existing soft-brake semantics. Preserve the full-batch policy/value loss denominators; a mode-specific KL average is not mode-balanced loss training.

Keep the reference hard-stop timing in this first wave. A later **C-KL-STOP** variant may stop subsequent updates for only the offending expert while allowing its partner to continue. It must stop that expert's policy, value, and auxiliary updates together: suppressing policy loss alone still permits its shared actor trunk to drift. Specify whether the triggering step is already applied; a pre-step rejection is another change. [S6]

### Clipping details

Giving both experts the full old cap permits a combined norm up to `sqrt(2) * clip_ref`. The proposed first clipping test keeps the maximum combined norm budget comparable while changing allocation between blocks. Count active blocks from the final accepted experts with gradients, including value-only updates, not just modes appearing in observations. Log that count and actual scaling. A later larger-cap variant must be named separately. Do not interpret an equivalent norm cap as identical Adam displacement.

### What advances

Use the C1 screening and C2/C3 rules in Sections 7-8. The mechanism must behave as specified, but smaller KL or displacement alone does not win the comparison. If all innovative recipes have technical faults, return to C0. If they are valid but uncertain, advance the highest-ranked C innovation with its C-ref control; small-screen confidence intervals need not exclude zero.

## 6. Ordered C exploration after the first wave

This is a queue of hypotheses, not a request to launch every row at once. Each later wave uses the current C-base, one matched control, at most three variants, and a registered budget. It must replace unstarted allocations within the current envelope or receive a separately documented phase allocation before launch. Keep every negative result. Continue down the queue when a recipe fails.

### 6.1 Retain pretrained behavior with a frozen A0 teacher

Implement C-compatible policy regularization from one frozen A0 EMA teacher on the same public observations and legal action rows. Start with matched **C-T0** (`pi_coef=0`) and **C-T05** (`pi_coef=0.05`), `v_coef=0`, no additional smoothing, and a fixed coefficient for the first screen. Try 0.20 only in a later bounded comparison if 0.05 has evidence of useful retention. Teacher/student equality at S49 initialization gives zero KL gradient; it is not a valid point for gradient-based coefficient calibration.

The reviewed C learner explicitly rejects kickstart/ExIt and its routed forward path does not accept a teacher. Add a route-aware adapter, batch-row restoration, legal-mask and padding alignment, teacher hash, and resume-safe schedule metadata. The teacher has no gradient. Preserve global loss denominators and route student gradients to the declared expert. A zero coefficient must reproduce its matched control. [S6, S8]

Extend eager mode diagnostics to the teacher path: the current diagnostics/teacher compatibility check also blocks it. Retain telemetry and add detached per-mode teacher KL/contributions, covered-component sums, and applied-update accounting. Do not disable diagnostics to bypass integration. Verify immutable teacher state and that its loss cannot update a blocked/frozen student expert.

Existing kickstart requires online acting and `confident_keep=1`. If reused, both C-T0 and C-T05 must use those settings. First record the bridge from the preceding C-base; do not attribute acting-weight and thinning changes to teacher regularization. Evaluate EMA/greedy under the common final contract. Add coefficient decay only as a subsequent preregistered factor. Success means more complete-run wins with retained useful behavior, not merely reproducing A0 forever.

### 6.2 Stage adaptation and control optimizer/EMA drift

Compare full training from the beginning against **C-UNFREEZE10**: for the first 10% of the declared decision budget, each independent expert trains its final two Transformer blocks, output normalization, full action head, and value/auxiliary heads; then unfreeze the rest. Register a complete parameter ownership table, including embeddings, conditioning and mechanism modules. The first six blocks remain separate copies; freezing is not parameter sharing.

Preserve Adam state for already trained parameters and declare initialization for newly unfrozen parameters. Freeze means no residual-gradient/weight-decay/moment update and no change to the frozen parameters' online or EMA tensors/buffers. The current expert-wide EMA loop requires a parameter-level exclusion: resumed best-C online and EMA weights can differ, so an ordinary EMA interpolation would otherwise move the supposedly frozen representation. Active parameters keep the original expert EMA clock; unfreezing neither resets that clock nor silently copies online weights into EMA. Save the stage and boundary in the paired checkpoint; test resume across that boundary. A short complete-partner freeze may diagnose interference, but switching partners requires fresh trajectories, not indefinite PPO reuse of old behavior data.

Keep the existing expert EMA warm-up as the control. Fixed-decay EMA, sample-count-based clocks, or different expert decays are separate variants. Judge the complete equal-budget curve: an early benefit that disappears after unfreezing is insufficient for promotion.

### 6.3 Improve value learning while retaining two independent actors

First evaluate fixed C pairs on held-out, complete continuations. Stratify value bias/MAE, pwin calibration, and support overflow by combat-to-macro, macro-to-combat, act, low HP, and resource state. Use the same public states/continuations for a controlled comparison of estimators where feasible. Separate true completed returns from truncated bootstraps. The previous own-policy calibration is useful evidence but not this controlled test. [S2]

At a one-step handoff, inspect `r_t + gamma * V_next_active(s_next) - V_current(s)`. For a span of `k` primitive decisions use the discounted reward sum and `gamma^k`. Different before/after states need not have equal values. The existing complete-trajectory GAE already includes cross-mode continuation, so adding an identical handoff loss is extra weighting, not restoration of a missing target.

If calibration supports a value problem, test **C-Vshared**: keep the two full independent actors and add a separate public-state critic covering both modes. Stored rollout values and GAE bootstrap come from that critic; actor pair and critic form one versioned checkpoint/publication bundle. Count the third encoder, its optimizer/EMA, and extra training compute. The existing privileged `ppo.critic` is not a ready-made implementation of this design. [S8]

Pin whether collection uses online or EMA critic weights and keep values/bootstraps tied to the coherent behavior bundle; never refresh the critic independently of its actor pair. Critic gradients do not flow through either actor. Actor guards block their corresponding actor/local losses; the standalone critic uses its own finite-update acceptance and clock. Coupled actor/critic freezing is another declared condition. Report shared-critic calibration separately from retained actor-local value predictions; a metric sourced from stored rollout values must not silently keep an actor-value label after its source changes.

For the first critic-source ablation, retain the actors' existing local value/auxiliary losses at the same coefficients while changing only the advantage/bootstrap source and adding the critic's required training. Removing local value losses is a later ablation. Pin critic initialization, support, LR and coefficients. A frozen A0 value estimator can be a short diagnostic anchor, but becomes off-policy as C changes and is not the proposed permanent critic.

An optional lower-cost hypothesis is cross-mode value-only supervision for each independent expert using the same current-pair return targets. Register its added weight, compute, and intended off-mode gradient paths. It deliberately changes the usual absent-expert update invariant and must not be presented as an invisible extension of C-ref.

### 6.4 Learn persistent-resource consequences before changing rewards

Begin with one validated auxiliary target, preferably Feed/max-HP growth or post-combat potion state. Build public-state labels for post-combat HP versus max HP, potion identity/slots/use/discard/acquisition, selected relic counter phase/armed/used-up states, and permanent card changes. Preserve ambiguity masks for same-name cards, upgrades/transforms, counter wraparound, and incomplete matching.

Under flags 15131 the permanent deck is visible in macro frames but absent in combat frames. Card previews can include temporary effects. Use the raw public variables/flags and first valid post-combat deck, not a convenient summary that drops needed fields; mask unavailable labels. Future public outcomes may supervise a prediction but must not enter the current policy input. [S2]

Include the known WIN-terminal HP=0 encoding sentinel in label tests: it is not a real zero-HP post-combat outcome. A last-decision HP fallback is a named proxy, not observed final HP. Mask final-battle growth/resource labels when no real post-combat public state exists, and do not generate completed-combat labels from a decision/turn cap or truncation. [S10]

Start with auxiliary coefficients 0 versus 0.01 after normalizing the target/loss and documenting its scale; this is a proposed starting grid, not a known optimum. Ensure disabled new heads preserve old inference/checkpoint behavior and that guard/freeze rules also govern auxiliary gradients. Keep one target type per initial experiment. Require complete-run improvement before retaining it.

Do not directly reward raw relic counters, each saved potion, or every growth-card use. If a later experiment adds potential shaping, use a frozen cross-mode public potential and `r' = r + beta * (gamma^k * Phi(s_next) - Phi(s))`, with the correctly discounted span reward, true-terminal potential zero, and valid truncation bootstrap. For constant beta, keep value units consistent with `V' = V - beta * Phi`; check distributional support. An approximate fixed potential still telescopes; moving potentials, inconsistent boundaries, clipping, or incompatible value targets can change the argument. Select beta on training/development data in a separately named reward experiment.

### 6.5 Improve C with public-information search, then distill it

1. **Search inference adapter.** At every simulated state and leaf, route the frozen pair by mode and preserve public history/rules. One search tree uses one coherent pair snapshot. Start on the already supported combat Host screens; separately validate nested selections and combat exit. Search budget zero must match C policy inference. No actual hidden future deck order or hidden RNG becomes a deployment input.
2. **Measure search lift.** Compare the same frozen C checkpoint with/without a fixed bounded search budget on opened paired development seeds, reporting full-run wins, uncertainty, Host branch decisions, CPU/GPU cost, and latency. Only a useful complete-run gain justifies large-scale label generation.
3. **Separate supervised distillation.** Start with combat labels routed only to the combat expert, preserving the full C pair. Record public action identities/masks, mode, both expert hashes, teacher pair lineage/version, search budget, quality/uncertainty, vocabulary/flags, and label age. Cross-lineage version subtraction is not a valid age measure.
4. **C-compatible joint PPO/ExIt.** Add this only after inference and supervised routing pass. Preserve on-policy behavior log-probabilities/returns; search labels are an auxiliary supervised objective, not fabricated PPO behavior. Extend mode diagnostics to distinguish PPO, teacher, and ExIt exposures/contributions and accepted updates; the current diagnostics path independently rejects ExIt, and disabling the ledger is not a solution. Test freeze/guard, EMA/optimizer clocks, provenance, save/resume, and atomic publication before removing existing incompatibility checks.

`exit_teacher.py` currently calls `ctx.net(collated_batch)`, whereas `RoutedSpireNet` exposes `forward_samples()` without the equivalent ordinary forward. Loading a C checkpoint or deleting an assertion does not complete the integration. [S7-S9]

The final distillation outcome is the **no-search C student's** complete-run win rate. A stronger search teacher or lower imitation loss is not itself that result. Keep search-assisted and policy-only leaderboards separate.

### 6.6 Conditional later directions

- **Coverage:** if failures cluster in reproducible training-generated states, compare 0% versus 10% targeted fresh trajectory collection under the current pair. Distinguish replaying a training game seed from reusing old PPO transitions; never train on evaluation seeds. A weak A1-hard10 result does not prove C-specific coverage cannot help.
- **Macro exposure:** diagnose unique data, staleness, and effective updates before trying accumulation or resampling. Extra macro epochs, per-mode denominators, and 50/50 loss weighting are separate changes, not bookkeeping fixes.
- **Partial sharing:** a 6+2 shared-early-block design is an optional later causal comparison if representation evidence warrants it. It changes the independent-C architecture and cannot automatically replace the two-full-actor main line. No first-wave slot is allocated to it.
- **Capacity/compression:** retain both 19.4M actors initially. Shrinking the macro network is a later deployment tradeoff after a successful C policy exists; sparse decisions alone do not establish that less capacity is sufficient.

## 7. Bounded training and compute allocation

### 7.1 First allocation: 38M core decisions, at most 40M including reserve

| Phase | C training matrix | New environment decisions | Purpose |
|---|---|---:|---|
| C0 / reserve | Targeted diagnostics, implementation smoke runs, or one registered rescue experiment | At most 2M across all such work | Close concrete risks; no automatic extra sweep |
| C1 | Four recipes in Section 5, two seeds each, 1M per run | 8M | Choose one C innovation |
| C2 | Chosen C innovation and C-ref, three new seeds, 3M per run | 18M | Replicate and observe longer learning |
| C3 | Surviving recipes, normally the same two, two further seeds each, 3M per run | At most 12M | Reach five training seeds per surviving recipe |
| **Core / total ceiling** | All new training slots remain C | **38M / 40M** | Conditional stages, not unconditional job submission |

Proposed training seed IDs are 51001/51002 for C1, 52001/52002/52003 for C2, and 52004/52005 for C3. Confirm disjointness from existing training manifests before launch; if occupied, replace and register the entire seed list before scoring. Derive and record environment, actor sampling, filtering, and PPO-shuffle RNG streams from each replicate identity. Pair recipes on the same seed assignment without claiming policy-dependent trajectories remain identical.

C1 scores only the fixed 1M checkpoint. C2/C3 save and score fixed 1M and 3M milestones; select one checkpoint per run on screen, with ties going to 3M. Other safety checkpoints cannot acquire extra selection opportunities. The first scored screen is 1M, not a new 0.5M elimination based on the previous noisy result.

If the innovation retires after C2, C-ref may alone complete seeds 52004/52005, or the wave may stop. That continuation uses at most 6M additional decisions, 1,024 screen games, and 2,048 ranking games. A replacement innovation starts a separately registered comparison; never combine its runs with the retired recipe's three seeds to claim five-seed replication. Released allocations remain unspent until a dated amendment assigns them. A sole surviving C-ref still needs all five seeds and G2 to enter confirmation.

If a candidate fails, stop that recipe and account for spent decisions. Reassign only unstarted allocations through a dated amendment that names the next C hypothesis, controls, milestones, and evaluation cost. Do not exceed 40M by treating each menu item as a fresh entitlement. Longer 3M-to-5M training or a subsequent wave of up to four recipes times two seeds times 1M needs a separate, explicit allocation or replacement of unused slots. Do not discard completed negative runs.

### 7.2 Development evaluation budget

Choose disjoint **256-seed screen** and **1,024-seed ranking** panels deterministically from previously opened seeds, without selecting for outcome. Cache frozen reference results when the exact panel/checkpoint/Host/inference contract matches. Previously opened panels, including all 13,312 final seeds, remain excluded from training/replay and cannot become fresh confirmation again.

| Evaluation | Maximum completed games |
|---|---:|
| C1: 4 recipes x 2 seeds x 1 checkpoint x 256 | 2,048 |
| C2 screen: 2 recipes x 3 seeds x 2 checkpoints x 256 | 3,072 |
| C2 ranking: one shortlisted checkpoint per run, 2 x 3 x 1,024 | 6,144 |
| C3 screen: 2 x 2 x 2 x 256 | 2,048 |
| C3 ranking: 2 x 2 x 1,024 | 4,096 |
| A0, A1-fixed, C-legacy: each once on both panels | 3,840 |
| **Core development ceiling** | **21,248** |

C0 may additionally use at most **256 newly executed diagnostic complete games**, with all policies/compositions counted, selected from opened data or a declared diagnostic-only seed pool. Reuse existing traces first. A failure-enriched diagnostic sample cannot estimate the population win rate. Its cost is separate from the 21,248 core scored games and from training decisions.

Any rescue receiving scored selection opportunities must use explicitly reassigned, still-unstarted development games within the 21,248 ceiling, or a separately registered evaluation allocation. The 2M training reserve does not authorize extra screens. Diagnostic-only games cannot be relabeled as an unbudgeted selection panel.

### 7.3 Compute caps and sample efficiency

C0/reserve has an initial combined ceiling of **4 allocated GPU-hours and 32 allocated CPU-hours** on the declared comparable hardware; a hardware change requires rebudgeting before launch. Use a short C-specific training/evaluation benchmark to set numeric caps for C1-C3. For each phase, provision training decisions and scheduled evaluation games at the slowest measured eligible recipe rate plus a 25% contingency, then freeze a numeric GPU/CPU/wall ceiling in its protocol. Record allocation, utilization, failed jobs, and retry cost separately.

The prior broad study used 56.993 allocated GPU-hours overall; its PPO training arrays used about 9.254 hours. That imbalance motivates fewer checkpoint evaluations here; it does not predict C's exact runtime on another hardware/configuration. [S3, S4]

When a cap is exhausted, stop new submissions, publish spent work and the next bounded C allocation, and preserve valid completed outcomes. Do not extend a final panel after observing a borderline result. Generated decisions, learner rows, repeated exposures, search branches, and allocated GPU-hours are separate budget measures.

## 8. Promotion, confirmation, and claims

### 8.1 Development decisions

- **C1:** among valid C innovations, choose highest two-seed mean screen wins, then highest worst-seed wins, then lower measured inference cost, then lexicographic recipe ID. Keep C-ref as its paired control. No significance requirement on 256 games. A technical-invalid recipe is ineligible until corrected under a registered reserve allocation.
- **C2:** report mean and each seed's ranking difference against C-ref, C-legacy, and A0. Define substantial recipe regression as a mean of at most -3 pp against C-ref, all three paired training-seed differences negative, and a paired diagnostic 95% interval with upper bound below zero. That retires the innovation, not C. If uncertainty remains without this consistent regression or a failed mechanism, replication to five seeds is allowed.
- **C3:** choose among surviving five-seed C recipes by mean ranking wins, then worst seed, inference cost, and recipe ID. Within it, select the fixed checkpoint by ranking wins, then later milestone, then smaller training seed. Both C-ref and the innovation are eligible C challengers. If C-ref wins, describe the result as a reference/budget outcome rather than success of the proposed mechanism. This wave-selected policy is distinct from the research incumbent; preserve an existing stronger incumbent under Section 1. Historical incumbent status alone does not bypass this phase's five-seed/G2 qualification for a new final test.
- **Final-cost gate:** apply G2, evidence integrity, and the power/cost test below before consuming fresh seeds. If unmet, retain the best C research checkpoint and spend remaining/newly allocated work on the next C hypothesis. A0 stays deployed. Do not pay for a large sealed test just to reconfirm an obvious development deficit.

Development intervals are descriptive after screening and checkpoint selection. Resample paired game-seed rows and matched training seeds where appropriate; show all replicas and selection opportunities. Do not call the development intervals confirmatory. If one recipe is retired before five replicas, do not manufacture a five-seed method comparison from three shared seeds.

### 8.2 Fresh fixed-policy confirmation

Freeze exactly one C checkpoint, A0, and A1-fixed before opening new outcomes. The estimand is the win probability of these **fixed deployable policies** on new games, not the average performance of an unobserved training algorithm.

1. Generate a new sealed panel disjoint from every training, opened development, diagnostic, and prior sealed panel. Record seed-generation procedure, panel hash, exclusion audit, source/environment/checkpoint hashes, inference settings, retry/cap rules, and selection record in a timestamped accessible protocol before launching.
2. Plan fixed N from development paired discordance. The planning alternative sets C one percentage point above the stronger frozen reference while preserving the joint reference outcome distribution; preregister how C's conditional outcomes/correlation are constructed. Freeze the power estimator, RNG, and 256-seed N grid; use 20,000 simulations per candidate N and require the simulated power's 95% Monte Carlo lower bound to reach 80%. If a planning approximation to the final bootstrap rule is used, name and validate it rather than calling it the exact test. Set **N <= 16,384**, or at most **49,152 completed games** for the three policies. If the required N exceeds this allocation, amend the budget before outcomes are opened or defer confirmation; do not claim the power target was met.
3. Use the same game seeds for all three policies. Jointly bootstrap paired game-seed rows 100,000 times with frozen analysis RNG and quantile convention. Require both 97.5% one-sided lower bounds, C minus A0 and C minus A1-fixed, to be greater than zero. Report absolute rates, paired differences, two-sided intervals, discordant counts, and all invalid/capped outcomes.
4. Preserve all completed failures and cap outcomes under the registered rule. Retry only missing/unresolved infrastructure outcomes; no checkpoint switching, outcome-dependent replacement seeds, or optional panel expansion.
5. Adopt C only if it passes. Otherwise retain A0 and continue the documented C research queue. Once inspected, this panel also becomes opened data and is unavailable for confirming a later tuned challenger.

One percentage point is a power-planning effect, not a minimum observed gain for adoption. The frozen A1 reference provides a strong practical comparator but is not a newly budget-matched algorithm experiment. A claim that C training is better *on average* than A1 training requires separately budgeted matched A1 replicas and fresh multi-training-seed evaluation; it is outside this C-first allocation.

## 9. Work packages, artifacts, and progress reporting

Use a new root such as `runs/c-specialist/<study-id>/`; preserve the historical `runs/formal-20261204/` and `runs/phase2-winrate/ironclad-a10-20261204/` artifacts. Every future implementation/result commit should link this plan revision and its own source SHA. Names below are planned deliverables, not existing commands.

| Work package | Concrete deliverables | Done when |
|---|---|---|
| W0: identities and diagnostics | `protocol.json`, `references.json`, `diagnostics/mode-telemetry-schema.json`, `diagnostics/historical-field-validity.json`, `py/tests/test_mode_diagnostics.py` | Configs/hashes resolved; logging defect and regression cases closed |
| W1: update controls | `docs/experiments/c-update-contract.md`, `py/tests/test_specialist_update_controls.py`, `diagnostics/c-update-controls.json` | Isolated controls, accepted-expert semantics, parity/resume and atomic publication verified |
| W2: bounded C1 | Four resolved configs, eight runs, exact 1M milestones, sample/compute ledger, all screen rows, `c1/selection.json` | One innovation chosen with C-ref and no undeclared selection opportunities |
| W3: C2/C3 | Six then four runs, registered checkpoints, ranking rows, five-seed report and learning curves | Recipe disposition and G2 decision supported by complete evidence |
| W4: next C mechanism | Matched-control protocol for teacher, stage, value, resources, or search; relevant integration tests | One hypothesis implemented and budgeted, not several implicit changes |
| W5: fresh confirmation | Frozen selection/protocol, accessible seed/checkpoint manifests, raw paired outcomes, runtime receipts, analysis and incumbent records | Final adoption rule applied to the one frozen C challenger |

Publish readable summaries and accessible small manifests beside SHA-256 hashes. A hash without access to its underlying artifact is an identity claim, not sufficient evidence for an independent audit. Keep model/game files in their existing authorized data location and publish their identities rather than redistributing game assets.

At each checkpoint report: current best C and A0 deployment identity; completed/queued work; wins and uncertainty by training seed; unique/applied samples and staleness by expert; optimizer/EMA/KL evidence; decisions and compute spent/remaining; and the next specific hypothesis. Explicitly label implemented, validated, trained, and merely proposed items. This documentation commit completes planning only.

## 10. Source references

- **S1:** [Original design and completed A0/A1/B/C study](https://github.com/Roushelfy/spire-advisor/blob/80db2d262e6d38ad2cfa3df06a01713b7e6ac829/docs/experiments/combat-macro-policy.md).
- **S2:** [Reproduction, composition, calibration, and resource-visibility report](https://github.com/Roushelfy/spire-advisor/blob/80db2d262e6d38ad2cfa3df06a01713b7e6ac829/docs/experiments/winrate-diagnostics.md). Its final screening-status paragraph is a historical snapshot superseded by S3/S4.
- **S3:** [Completed broad screening and replication](https://github.com/Roushelfy/spire-advisor/blob/80db2d262e6d38ad2cfa3df06a01713b7e6ac829/docs/experiments/winrate-screening.md).
- **S4:** [Completed 13,312-seed confirmation](https://github.com/Roushelfy/spire-advisor/blob/80db2d262e6d38ad2cfa3df06a01713b7e6ac829/docs/experiments/winrate-confirmation.md).
- **S5:** [Mode diagnostics and Boolean array indexing](https://github.com/Roushelfy/spirenet/blob/aa669da36b01fd9918cde0a29960aae321cbe5c6/py/spire/mode_diagnostics.py).
- **S6:** [Learner: routed forward, global KL/clipping, diagnostics, and expert EMA](https://github.com/Roushelfy/spirenet/blob/aa669da36b01fd9918cde0a29960aae321cbe5c6/py/spire/learner.py).
- **S7:** [Routed experts and optimizer ownership](https://github.com/Roushelfy/spirenet/blob/aa669da36b01fd9918cde0a29960aae321cbe5c6/py/spire/specialists.py).
- **S8:** [Training configuration and specialist compatibility restrictions](https://github.com/Roushelfy/spirenet/blob/aa669da36b01fd9918cde0a29960aae321cbe5c6/py/spire/train.py).
- **S9:** [Search teacher inference integration](https://github.com/Roushelfy/spirenet/blob/aa669da36b01fd9918cde0a29960aae321cbe5c6/py/spire/exit_teacher.py).
- **S10:** [Reward and HP terminal-sentinel handling](https://github.com/Roushelfy/spirenet/blob/aa669da36b01fd9918cde0a29960aae321cbe5c6/py/spire/rewards.py).
