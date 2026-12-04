# Combat and macro policy specialists

**Status:** the [formal Ironclad A10 comparison](#11-completed-ironclad-a10-comparison) finished on 2026-12-04.
**Created:** 2026-12-03 (America/New_York).
**Branch:** `research/combat-macro-policy`.
**Fork base:** `Roushelfy/spire-advisor@8206a105dabb4c090b351b7977f1186e07302614`.

Sections 1–10 record the original design for separate combat and out-of-combat (macro) policies. Section 11 records the completed SpireNet training and sealed evaluation.

**Latest results.** The [fixed C versus A0 validation](c-validation-result.md) completed on 13,056 paired seeds and retained A0 as the deployment incumbent. The [C/A1 continuation comparison](c-continuation-result.md) completed nine exact 1M runs and retained both research parents. Staged unfreezing averaged 1.465 percentage points above ordinary C continuation on the fixed endpoint ranking panel. The [preceding C study](c-specialist-status.md) and the [broader C roadmap](c-specialist-improvement-plan.md) document the earlier experiments.

**Current plan.** [Continuous C improvement](c-continuous-improvement-plan.md) checks fixed-parent repeatability, evaluates the saved 500k C policies, and registers up to three bounded C rounds: at most 27M new decisions, 100 GPU-hours and one final confirmation. This is a prospective research cycle, not launched work or evidence that C has surpassed A0.

## 1. Research question and initial decisions

**Hypothesis:** independent combat and macro policies may reduce interference between decision types and improve specialization. The experiment will measure whether that improves complete-run performance under explicitly reported interaction and compute budgets.

The first independent-policy implementation should use two full copies of the same trained, character-specific SpireNet checkpoint:

- **Combat expert:** card sequencing, targets, combat selections, potion timing, and end-turn decisions. It should manage survival and damage together with the value of resources and permanent growth carried into later rooms.
- **Macro expert:** card rewards, routing, shops, events, rest sites, and other decisions outside an active combat. It should construct and preserve a state that the current combat expert can use effectively.
- Both start with the original entity Transformer, observation contract, legal-action representation, and complete checkpoint configuration.
- Each expert has its own parameters, policy head, value head, auxiliary heads, optimizer, and EMA state. Their value functions have the same complete-run return semantics.
- A deterministic router selects one expert at each valid decision. The first version has no learned gating policy, additional manager network, or mandatory third critic network.
- Preserve the established reward and exploration configuration for the first architecture comparison. Additional resource shaping, compression, search, and curriculum changes are subsequent experiments.

The primary outcome is held-out **complete-run win rate**, with uncertainty and resource/compute costs reported. Low combat damage and resource conservation are diagnostics, not substitutes for winning the run.

## 2. Scope, source versions, and repository responsibilities

This branch starts from the fork's existing `main`; it does not synchronize the fork to a newer upstream revision. The architecture discussion also inspected upstream advisor revision `7dbeca68faed29c100c9895422b6f6b3d2c0b118`. That revision is a reference, not an implicit dependency update. Before implementation, select one compatible advisor/host/trainer/checkpoint combination and record it explicitly.

| Component | Existing location | Planned responsibility |
|---|---|---|
| Model, entity encoding, and pointer scoring | `server/spire/model.py` | Instantiate compatible experts; retain the original model contract |
| Schema and tokenization | `server/spire/schema.py`, `server/spire/tokenize.py` | Preserve public observation and action semantics |
| Inference/session integration | `server/infer.py` | Route without resetting run history, rule state, or the game session |
| Decision and observation capture | `mod/src/Decisions/`, `mod/HostSrc/SpireHost.Obs/Encoding/` | Verify combat membership and persistent-state visibility |
| UX rules | `server/ux_guard.py` | Preserve baseline behavior and expose override diagnostics |
| PPO collection, learner, rewards, GAE, and training configuration | Upstream `YuuLuo/spirenet`, principally `py/spire/` and `py/configs/runs/` | Implement and train the paired policy in a corresponding training checkout |
| This commit | This document | Record the design, experiment protocol, and gates |

The advisor repository is the integration and deployment surface; it is not the complete PPO training system. A future implementation must pin a compatible training checkout rather than assume that editing this repository alone provides a training command. The training source reviewed for this plan is `YuuLuo/spirenet@192d5c650e8156481db515c67fc5fa182e6c7a13` [S5-S8].

Prerequisites for executable work are the matching game/host environment, training checkout, original checkpoint, vocabulary/catalog/localization data, and available compute. None are provisioned by this documentation commit.

## 3. Architecture and parameter allocation

### 3.1 Initial independent experts

The following dimensions match the reviewed v2.1 release manifest. The checkpoint's full metadata, not just the `19m` preset name, is authoritative [S1, S5].

| Setting | Combat | Macro |
|---|---:|---:|
| Entity Transformer width | 384 | 384 |
| Transformer layers | 8 | 8 |
| Attention heads | 8 | 8 |
| FFN hidden width | 1536 | 1536 |
| ID embedding width | 96 | 96 |
| Conditioning width | 64 | 64 |
| Static-prior hidden width | 128 | 128 |
| Policy output | Original candidate-action pointer scorer | Same |
| Value output | Original 51-bin distributional head | Same |
| Value support in reviewed release | [-0.5, 2.5] | Same |
| Initialization | Same selected checkpoint | Same selected checkpoint |

Preserve all checkpoint-specific mechanism modules, tokenizer options, reset flags, plan settings, feature dimensions, and auxiliary-head definitions. Do not silently turn optional modules on or off while cloning. Initialization must create independent parameter storage, not two references to one network.

The released checkpoints contain approximately 18.45M-19.47M parameters each. For example, `IRONCLAD-S49-v41954-ema.pt` has 19,436,140 parameters, so two complete copies contain **38,872,280 parameters**. This is the recommended first character/checkpoint for the pilot because it also supports a concrete permanent-growth diagnostic with Feed; broader character coverage follows a successful pilot. This selection is a proposed experiment choice, not a claim that Ironclad is the easiest training task [S5].

### 3.2 What doubles, and what does not

Two independent experts have approximately twice the parameter storage and, when both train, twice the optimizer-state storage. A decision invokes only the active expert. For combat and macro decision counts `N_C` and `N_M`, policy forward work is approximately `N_C * C_C + N_M * C_M`, not two complete forward passes per decision.

Batch fragmentation, weight distribution, bootstrap evaluation, and learner scheduling can still change throughput. Measure peak memory, latency, actor throughput, and learner GPU time. Activation memory depends on the schedule and batch sizes; sample efficiency is an experimental outcome. An additional standalone critic encoder, if introduced later, must be counted separately.

### 3.3 Architecture controls and later alternatives

| ID | Architecture | Purpose |
|---|---|---|
| A0 | Frozen original checkpoint | Reference behavior and original complete-run performance |
| A1 | Original single model, continued training | Controls for the benefit of additional training |
| B | Shared original trunk, two complete pointer heads, shared value head | Tests whether separate action scoring is sufficient |
| C | Two complete independent models | Main proposed route |
| D, later | Shared entity encoder/early blocks, separate later blocks and heads | Tests partial sharing after B/C results |
| E, later | A smaller student for one expert | Tests whether specialization can be retained with fewer parameters |

For B, duplicate `act_refs`, `act_ctx`, and `act_score`, initialize both copies from the original, and initially leave mechanism encoders and other modules shared. At width 384 this adds **738,048 parameters** for the second pointer head; extra value/auxiliary or mechanism branches, if added, require separate accounting. Only duplicating `act_score` is a different, smaller ablation [S1].

For E, the existing `6.5m` preset (`d_model=256`, 6 layers, 8 heads, `d_ff=960`, `d_id=64`) is one candidate, not a selected optimum. Its exact size depends on vocabulary and additional modules. A width-changing student needs distillation or new training; it cannot directly load the complete 384-wide state dict. Fewer same-width blocks are another compression candidate, also requiring recovery training [S1].

Do not assume that macro decisions need a small network merely because they occur less frequently. They must represent deck interactions, economy, route risk, and the abilities of the current combat partner. Select capacity using the validation results.

## 4. Mode routing and handoff contract

### 4.1 Decision ownership

Use the public `G.IN_COMBAT` state on a valid decision frame as the primary mode discriminator. Retain decision kind, subkind, and parent context for validation. In the existing encoder, combat membership depends on an active combat in a combat room; combat card selection can still have `DecisionKind.CardSelect` [S2, S3].

| Decision context | Expert |
|---|---|
| Card play, target choice, potion use, end turn in active combat | Combat |
| Discard, exhaust, discover, copy, or other nested selection during combat | Combat |
| First valid reward or other macro decision after combat resolves | Macro |
| Map travel, shop, rest site, event, chest, card reward | Macro |
| Card upgrade/removal/transform selection originating outside combat | Macro |
| Potion use/discard permitted outside combat | Macro |
| Event entering a fight | Macro before entry; combat at the first active-combat decision |
| Terminal, error, or frame with no decision to take | Outcome/error handling, not a fabricated policy action |

Do not route by action verb, room name alone, or `Kind == COMBAT`. A potion action can occur outside combat; a card-selection screen can belong to either mode.

### 4.2 Shared run state and checkpoint pair

Keep both experts resident when resources permit and choose the forward target without reloading the game session. In the existing advisor, `reload_model` replaces the UX guard and clears `self.games`; using it at each combat boundary would violate this contract [S4].

The pair must initially share the same vocabulary, catalog/localization, tokenizer configuration, public-history semantics, reset flags, character, and game version. Check these before starting a run. Incompatible pairs must be reported explicitly rather than silently combined.

Maintain one authoritative run history and existing rule/session state across handoffs. Each expert can maintain its own device buffers, but the semantic state must not diverge. Preserve existing reset behavior at the boundaries where the original pipeline resets it; do not invent new history resets at specialist changes.

Record both checkpoint identities and versions as a single deployable pair. Future training publication should update a coherent pair at a documented collection boundary. Rollouts must identify both behavior-policy versions so that policy staleness and changing partner distributions are visible.

## 5. Observation and persistent-resource contract

### 5.1 Preserve the baseline first

Keep the original public-state entity representation and environment-generated legal candidates in both experts. Do not prune features merely because they seem specific to the other mode. Unknown draw order, future RNG outcomes, and other unavailable information must not be introduced into the deployed actors.

The current schema can expose relic counters/status/flags and card variables, but a displayed field is not proof of correct persistent semantics. In particular, the master deck is not necessarily encoded during combat unless the relevant observation option is enabled. Audit the selected checkpoint's actual inputs before claiming that every growth state is visible [S2].

If essential public persistent information is missing, treat adding it as a separate observation migration. Specify the new fields and compatibility change, validate their semantics, and apply the same observation change to comparison baselines. Do not attribute an observation improvement to expert separation.

### 5.2 State carried across a combat

The continuation value should be able to distinguish the following after automatic battle resolution and before the first macro decision:

| Resource | Required distinction | Example diagnostic |
|---|---|---|
| Current and maximum HP | Survival margin versus permanent max-HP growth | Feed growth versus current-HP cost |
| Potion inventory | Type, remaining slots, consumption, acquisition, and retention | A potion spent now versus saved for a later encounter |
| Gold and persistent inventory | Resources actually retained after resolution | Gold-producing actions versus the risk of extending combat |
| Relic state | Persistent counter phase, remaining charges, used-up status; reset scope | Pen Nib/Nunchaku trigger use and carryover; Lizard Tail charge |
| Master-deck instances | True permanent card values, upgrades, enchantments, removal/transform outcomes | Genetic Algorithm instance growth |
| Future public context | Remaining route, known encounter context, deck/relic interactions | Value of growth with many rooms remaining versus the final fight |

Examples must be confirmed against the pinned game/catalog version. Do not import names or mechanics from another game version solely because they appear in a conservative guard list.

Stable per-instance matching or a semantically equivalent public descriptor is needed for diagnostics. Observation row numbers are frame-local and must not be treated as persistent card IDs. Two copies of the same card with different accumulated growth must remain distinguishable where their public state differs.

Temporary combat upgrades, strength/block modifiers, generated temporary cards, and preview values are not automatically permanent growth. A variable named `BASE` is not sufficient evidence of permanence. Validate actual post-combat master-deck state and relic reset semantics with controlled host transitions.

## 6. Reward, value, and credit assignment

### 6.1 First experiment: preserve the complete-run objective

The reviewed upstream base reward contains floor progress, elite/boss wins, terminal outcome, and HP potential shaping. It is not simply negative HP loss plus a fixed potion cost [S6]. Preserve the resolved baseline reward configuration, including any scheduled coefficients or optional training terms selected for the baseline.

Both value heads learn the same subsequent-run return and use compatible reward units, discounting, target construction, and value scaling. For a normal decision transition:

$$
\delta_t = r_t + \gamma V_{m_{t+1}}(s_{t+1}) - V_{m_t}(s_t),
$$

where the mode `m` selects combat or macro. A combat ending is not by itself a run terminal. Its continuation target uses the next macro state's value. Entering combat similarly uses the combat expert's value. Use zero continuation only at terminal boundaries defined by the chosen run-outcome protocol; preserve the configured distinction between actual terminal outcomes, caps treated as failures, truncations, and dropped/aborted episodes.

The two value heads do not need shared parameters. Avoid independently drifting return-normalization scales; if normalization is later added, convert both predictions into the same units before a handoff. Sharing one small value MLP on top of two independently changing latent spaces is a separate design, not an automatic common critic.

### 6.2 Macro/micro GAE

Reuse and adapt the upstream macro/micro return logic rather than discarding its time semantics [S7]:

- Combat GAE can stop its trace at a combat boundary while retaining the next state's value in the TD target.
- A macro transition spanning `k` decision steps accumulates all intervening rewards with their discounts and bootstraps using `gamma^k`.
- Segment boundaries and collector cuts must preserve the next-mode value and appropriate terminal/truncation masks.
- A collector cut in a fight must not be labeled a completed fight; auxiliary post-combat targets remain masked until observed.

The training notes distinguish reward and GAE discount settings, and the reward implementation states assumptions for potential shaping [S6, S8]. Phase 0 must resolve the actual checkpoint/run configuration and effective discount path in code. Do not copy a single gamma from prose or silently change the baseline's objective while introducing two experts. Any correction of discount/shaping consistency must be documented and applied to all affected controls.

### 6.3 Relic counters and permanent growth

Represent these resources in the persistent state and continuation value first. Do not add a uniform positive reward for each increase in a counter or card statistic in the initial experiment.

- Counter value depends on phase and trigger timing. A reset from 9 to 0 can mean a useful effect was consumed, not a nine-unit loss.
- Permanent growth depends on remaining opportunities to use the card, draw probability, deck synergy, and possible future removal or transformation.
- Preparing a useful counter or growing a card by extending a low-risk fight can be legitimate. Repeated actions without improved future outcomes are not evidence of better play.
- After the run is won, retained resources have no further continuation value. Current-fight contributions still matter before victory.

Record growth and resource outcomes as diagnostics. Optional auxiliary predictions of resolved combat outcome, potion inventory, or verified persistent deltas can be studied later with explicit target masks and coefficients. They do not replace the full-run value objective.

### 6.4 Optional later potential shaping

If credit assignment remains inadequate after observability and bootstrap correctness are established, test contextual potential shaping as a separate arm:

$$
r'_t = r_t + \gamma\Phi(s_{t+1}) - \Phi(s_t).
$$

Use the same effective transition discount as the return definition, define terminal potential consistently, and use the corresponding transformed value `V'(s) = V(s) - Phi(s)`. For a `k`-step segment, the potential contribution is `gamma^k * Phi(s_next) - Phi(s_start)`. Do not add a terminal resource bonus on top of an unadjusted continuation value and thereby count the same value twice.

If `Phi` is learned, freeze/version it for a collected batch and its PPO updates; stored rewards, advantages, old predictions, and bootstrap values must use a consistent version and scale. This is an experimental stabilizing convention, not a guarantee of improved learning. If reward scaling changes, inspect distributional-value support and clipping/saturation rather than blindly keeping the original [-0.5, 2.5] range.

## 7. Training plan

### 7.1 Initialization and resolved configuration

1. Start with Ironclad at the chosen standard A10 setting and matching game version. Keep the character, ascension, mode, seeds, and observation configuration identical across A0/A1/B/C. Expand to additional characters only after the first-character gates pass.
2. Select one explicit checkpoint weight set, preferably the released EMA weights for an accessible initial baseline. Record file SHA-256, checkpoint version, complete model/tokenizer configuration, vocabulary/catalog/localization hashes, and reset flags.
3. Initialize A1, B, and C from the same selected policy/value weights. Restart optimizers consistently across these arms if matched optimizer state is unavailable. Do not attach online optimizer moments to unrelated EMA weights.
4. Retain the original auxiliary heads and their target masks. Initialize both experts' EMA states consistently from their selected starting weights.
5. Resolve and record learning rate/schedule, clipping, entropy/exploration by decision kind, temperature, value/auxiliary coefficients, epochs, minibatch size, gamma/lambda handling, advantage normalization, staleness limits, and existing replay/teacher terms. Initially match the selected continuation-training baseline instead of inventing new values per specialist.
6. Record an explicit numeric data budget and compute envelope after the stability pilot, before the effectiveness experiment. This plan does not authorize a training launch or prescribe GPU hardware that has not been checked.

### 7.2 Rollout and learner changes to implement later

A rollout is produced by the current combat/macro pair acting together in one complete game. Record ordinary frame/action/reward data plus mode, combat ID, selected expert version, partner version, pair version, behavior log-probability, temperature/exploration information, legal masks, outcome classification, and enough next-state information for correct bootstrap.

Compute targets on the original temporal sequence before separating samples for expert updates. Route a sample's policy and value losses to its owning expert. Keep the existing behavior-policy correction semantics: do not infer an old log-probability from whichever expert is currently loaded. An inference-only override and a behavior sampling distribution must not be silently conflated.

Use separate optimizers for the independent networks. Publish updated policy pairs at a defined collection boundary and track the original asynchronous collector's staleness rules for both expert versions. A heavily changed partner changes the state distribution even if the selected expert's weights are unchanged; measure this instead of assuming all historical transitions remain current-policy data.

Joint continuation training is the default. Freezing one partner or alternating training can diagnose interaction effects, but these are separate experiments and require newly collected data for the resulting policy pair. Do not update one network for a long period against a frozen partner and assume the final independently trained pair will compose well.

### 7.3 Data balance and optimization

Combat and macro sample counts will differ. Preserve each decision's original loss weighting for the primary comparison, apart from the required routing. For shared-head B, shared parameters must receive the same explicit aggregation convention as the single-model baseline.

Record the loss-reduction denominator and per-expert scaling in the resolved configuration. Taking independent means over split minibatches is not automatically equivalent to a global per-decision mean: with N total samples and N_m samples for a mode, its unscaled gradient can change by a factor of N/N_m. Match the declared baseline weighting for the primary comparison; intentional mode reweighting is a separate optimization choice, even when nominal learning rates are identical.

A sparse macro batch may accumulate across collection segments within the allowed staleness window. Do not automatically force a 50/50 mix, repeat rare macro samples for extra PPO epochs, or independently normalize advantages and call it an unchanged training objective. Any balancing change must be specified, logged, and separated as an ablation.

For each expert, log sample counts, updates, effective loss weights, entropy by decision kind, approximate KL, clipping fraction, gradient norm, value/auxiliary losses, explained variance or calibration, and stale-data drops. Record batch sizes and update cadence in addition to nominal learning rates.

Compare A1/B/C at the same total environment-interaction budget. Also report actual processed samples, learner updates/FLOPs when measurable, actor/learner GPU hours, and wall time. A separate compute-matched comparison is useful if batch efficiency differs materially. Neither expert receives an unreported extra baseline-sized data budget.

## 8. Validation plan

### 8.1 Gate V0: reproducible baseline and compatibility

Required evidence before implementation is treated as a usable training setup:

- Pinned advisor/host/trainer commits, game version, checkpoint/hashes, resolved configurations, and evaluation panel identities.
- Successful load of the selected checkpoint with the exact model/tokenizer contract; actual parameter counts and active feature flags recorded.
- An original-model baseline run and a captured decision-frame suite spanning both modes and the handoff cases in Section 4.
- A documented choice of raw policy evaluation versus deployment rules. Keep CycleBan/UXGuard and all other masks/overrides consistent across each comparison; report raw and guarded results separately if both are evaluated.
- Actual training discount, shaping, cap/truncation, and auxiliary-target semantics resolved from the selected code/configuration.

### 8.2 Gate V1: initial behavior and state parity

Before any specialization update, the routed copies must reproduce the original outputs on identical inputs:

| Check | Acceptance condition |
|---|---|
| Ownership | Every fixture selects the expected expert, including combat card selections and post-combat rewards |
| Tokenization and legal candidates | Equal semantic inputs, candidate rows, and action-index-to-execution mapping |
| Policy outputs | Compare finite raw/masked logits and normalized probabilities, not just the selected action; masks match exactly |
| Value and auxiliaries | Equal within the declared numerical tolerance |
| Session continuity | Switching mode does not clear public history, rules, or run metadata |
| Independent storage | For C, updating one expert does not mutate the other's parameters or optimizer/EMA state. For B, pointer-head parameters are independent while the trunk is explicitly shared under the declared loss-aggregation rule |
| Pair loading | Character/schema/tokenizer/feature mismatches are detected before a run |

Use one fixed device/backend/dtype for parity. For identical deterministic paths, expect exact agreement; otherwise first measure repeatability of the unchanged baseline, declare justified tolerances before evaluating the split, and investigate any excess mismatch. Do not loosen tolerance simply to conceal a routing bug. Near-tied actions require checking logits and tie-breaking separately.

### 8.3 Gate V2: return and persistent-state correctness

Construct small transitions with known rewards/values and verify ordinary TD, combat-to-macro and macro-to-combat bootstrap, multi-step macro discounting, segment stitching, terminal outcomes, cap handling, truncations, and dropped episodes. Numerically compare against a direct discounted-return calculation where the target is known.

Use controlled game states to verify actual resource semantics, including:

- Feed succeeds versus does not meet its growth condition; distinguish max HP from current HP.
- Two Genetic Algorithm instances with different persistent values; growth survives combat resolution and remains attached to the correct instance.
- Pen Nib/Nunchaku near a threshold; triggering and reset do not appear as a naive negative resource change.
- One-time relic charge consumption and revival, including the distinction between apparent death and resolved run termination.
- Temporary buffs/upgrades or generated cards disappearing after combat.
- Full potion inventory, potion consumption, and later acquisition opportunities.
- A useful counter/growth opportunity in an early room versus the final fight.

Run these with version-verified mechanics and public observations. This plan does not assume that every fixture can be represented by the existing wire format; missing observability must be reported and addressed as the separate migration described in Section 5.

### 8.4 Gate V3: stability pilot

Run short continuation experiments with the smallest practical host/learner setup after V0-V2 pass. Stop and fix implementation defects if targets are non-finite, handoffs lose state, legal actions mismatch, or the configured KL/optimizer guard is repeatedly hit. Record macro data scarcity, value-support saturation, batch fragmentation, and synchronization costs.

The pilot establishes correctness, throughput, and a feasible predeclared training budget. It is not evidence of a win-rate improvement. Numerical hyperparameter adjustments discovered here must be applied fairly to controls or identified as additional experimental factors.

### 8.5 Gate V4: complete-run effectiveness

Run A1/B/C with at least three independent training seeds once the budget is fixed. Keep A0 as the frozen reference, and select checkpoints with a separate development panel.

**Proposed evaluation schedule:** use approximately 100 development games for operational screening, 1,000 paired development games for checkpoint comparison, and a sealed panel of at least 2,000 previously unused game seeds for the final comparison. These are starting panel sizes, not a promise of statistical power for a particular effect. Use pilot variability and a predeclared minimum effect of interest to fix the final sample size before opening the sealed panel. At high baseline win rates, small gains may require a larger panel.

Pair methods on the same starting game seeds and settings. Divergent actions can consume RNG differently, so pairing reduces some nuisance variation without guaranteeing identical later encounters or random outcomes. Held-out evaluation seeds and snapshots must never enter hard-case replay or checkpoint selection after being declared sealed.

Report:

- Complete-run win rate, failures by stage/encounter, and uncertainty for both individual rates and paired differences.
- Per-training-seed results; use paired seed-level resampling or an appropriate paired test for game-level comparisons, and account for variability across training seeds instead of pooling all games as one independent sample.
- Data and compute costs from Section 7, actual parameter counts, model/optimizer/activation memory where measurable, and per-mode median/p95 inference latency.
- Any change in overrides, illegal-action failures, dropped episodes, caps, or stalls. Count/report configured cap failures and invalid/dropped runs explicitly; do not silently remove poor outcomes from the denominator.

**Decision rule:** call specialization an effectiveness improvement only if the predeclared full-run comparison supports a positive difference with its chosen uncertainty criterion and the reported costs are acceptable. A lower-damage result with worse run survival does not pass. An inconclusive interval calls for an explicitly planned extension or an inconclusive finding, not a claim of improvement.

### 8.6 Diagnostic evaluation and interaction tests

Use a fixed held-out combat snapshot panel spanning acts, encounter types, deck strengths, HP levels, potion inventories, and persistent-resource opportunities. Record survival together with unconditional HP outcomes and damage conditional on survival; the conditional metric alone can hide deaths. Compare counter phases, verified permanent growth, potion use, turns, stalls, and eventual run outcomes where continuation is available. Do not turn raw counter totals into a quality score.

For snapshot continuations, maintain the public information boundary and the same supported hidden-state/resampling protocol across methods. Snapshots from a sealed evaluation panel are evaluation-only. If the host cannot support a trustworthy fixture, use captured full-run contexts and state the limitation.

Evaluate the 2-by-2 composition table below with compatible checkpoints:

| Combat policy | Macro policy | What it helps diagnose |
|---|---|---|
| Original | Original | Original paired baseline |
| Specialized | Original | Combat contribution with the original partner |
| Original | Specialized | Macro contribution with the original partner |
| Specialized | Specialized | Joint behavior and co-adaptation |

Cross-pair outcomes are diagnostics, not an additive decomposition: partners change the distribution of later states. If C improves, an additional capacity control is needed before attributing the gain specifically to reduced gradient interference rather than more stored parameters. Report that distinction even if the initial engineering comparison only uses A1/B/C.

## 9. Milestones and deliverables

These milestones describe the original plan. The completed formal comparison is recorded in Section 11.

| Milestone | Deliverable | Exit gate |
|---|---|---|
| M0: pin baseline | Versioned run manifest, resolved settings, baseline results, captured states | V0 |
| M1: implement routing | Paired-checkpoint contract, persistent sessions, routed inference, parity report | V1 |
| M2: implement training integration | Expert losses/optimizers, coherent pair versions, cross-mode targets, state diagnostics | V2 |
| M3: pilot | Stability/throughput report and a fixed numeric experiment budget | V3 |
| M4: compare | A0/A1/B/C results, three training seeds, held-out complete-run comparisons, resource/compute accounting | V4 |
| M5: refine | Optional partial sharing, compression, or resource-value auxiliary/shaping ablation | A specific unresolved limitation in M4 |

For each future run, retain: repository and host versions; checkpoint pair hashes and versions; resolved model/tokenizer/reward/GAE/PPO configuration; panel and seed identifiers; raw counts and outcome classifications; per-mode training diagnostics; selected checkpoints; compute accounting; and the final comparison report. Do not include game binaries, checkpoint binaries, private credentials, or bulky generated rollouts in this documentation branch.

Open items to resolve during M0 are compatibility of the selected host/trainer with the fork base, exact public visibility of persistent growth, effective discount/shaping semantics, available training hardware, and the resulting numeric data/compute budget. None requires changing the agreed starting architecture: two full original-capacity experts, initialized from the same checkpoint, coordinated through a consistent complete-run return.

## 10. Source references

The links below pin the evidence used for the design. Proposed behavior elsewhere in this document is not represented as already implemented by these sources.

- **S1 — Fork model and presets:** [server/spire/model.py](https://github.com/Roushelfy/spire-advisor/blob/8206a105dabb4c090b351b7977f1186e07302614/server/spire/model.py).
- **S2 — Public observation encoding:** [ObsEncoder.cs](https://github.com/Roushelfy/spire-advisor/blob/8206a105dabb4c090b351b7977f1186e07302614/mod/HostSrc/SpireHost.Obs/Encoding/ObsEncoder.cs), [ObsEncoder.Items.cs](https://github.com/Roushelfy/spire-advisor/blob/8206a105dabb4c090b351b7977f1186e07302614/mod/HostSrc/SpireHost.Obs/Encoding/ObsEncoder.Items.cs), and [ObsEncoder.Cards.cs](https://github.com/Roushelfy/spire-advisor/blob/8206a105dabb4c090b351b7977f1186e07302614/mod/HostSrc/SpireHost.Obs/Encoding/ObsEncoder.Cards.cs).
- **S3 — Nested card-selection context:** [mod/src/Decisions/CardSelect.cs](https://github.com/Roushelfy/spire-advisor/blob/8206a105dabb4c090b351b7977f1186e07302614/mod/src/Decisions/CardSelect.cs).
- **S4 — Loading, inference, and session lifecycle:** [server/infer.py](https://github.com/Roushelfy/spire-advisor/blob/8206a105dabb4c090b351b7977f1186e07302614/server/infer.py).
- **S5 — Released model configurations and parameter counts:** [SpireNet models/manifest.json](https://github.com/YuuLuo/spirenet/blob/192d5c650e8156481db515c67fc5fa182e6c7a13/models/manifest.json).
- **S6 — Base reward and auxiliary targets:** [SpireNet py/spire/rewards.py](https://github.com/YuuLuo/spirenet/blob/192d5c650e8156481db515c67fc5fa182e6c7a13/py/spire/rewards.py).
- **S7 — Macro/micro returns and segment handling:** [SpireNet py/spire/rollout.py](https://github.com/YuuLuo/spirenet/blob/192d5c650e8156481db515c67fc5fa182e6c7a13/py/spire/rollout.py).
- **S8 — Training system and run configurations:** [SpireNet docs/TRAINING.md](https://github.com/YuuLuo/spirenet/blob/192d5c650e8156481db515c67fc5fa182e6c7a13/docs/TRAINING.md) and [py/configs/runs](https://github.com/YuuLuo/spirenet/tree/192d5c650e8156481db515c67fc5fa182e6c7a13/py/configs/runs).

## 11. Completed Ironclad A10 comparison

On 2026-12-04, C finished **1.23 percentage points below A1** on the primary paired comparison (95% CI **−2.29 to −0.19 pp**). Its three paired training-seed differences were −1.16, −1.01, and −1.52 pp for seeds 20261231, 20261307, and 20261313, respectively. B's interval included zero.

| Arm | Mean sealed win rate | Paired difference vs. A1 (95% CI) |
|---|---:|---|
| A0, frozen v2.1 S49 EMA | 87.13% | Reference checkpoint |
| A1, single-model continuation | 86.90% | — |
| B, shared trunk and value head with separate action heads | 86.56% | −0.34 pp (−1.43, +0.75) |
| C, independent combat and macro experts | 85.67% | −1.23 pp (−2.29, −0.19) |

The run used the Slay the Spire 2 v0.114.0 local Host, SpireNet `192d5c6`, the original Ironclad S49 EMA, standard A10 with no card bans, and `reset_flags=15131`. B matched the original model on 72 real Host decisions before training. A1, B, and C each trained three seeds with exactly 1,000,000 environment decisions per seed and the same reward and GAE settings. Each run saved an intermediate and final checkpoint. All nine runs resumed from verified checkpoints after the rollout profiling pause and used per-run single-GPU CUDA Graph inference for the remainder.

Checkpoint selection used wins on a separate 128-seed development panel, with ties going to the final checkpoint. The preregistered 2.5 pp target and paired discordance rule yielded a 3,356-seed sealed panel, shared by all ten evaluated checkpoints. The 95% intervals jointly resampled training seeds and paired game seeds. The final evaluation covered 33,560 complete games with no invalid outcomes. One shard exceeded its wall-clock budget. The retry evaluated its single missing game and retained the other 255 outcomes.

The study recorded 4.924 training GPU-hours, 18.7825 sealed evaluation GPU-hours, and 27.979 GPU-hours including development, calibration, and profiling. An independent audit reproduced the confidence intervals and checked the accounting.

### Source and artifact provenance

The [SpireNet training implementation](https://github.com/Roushelfy/spirenet/commit/18ca38da759221afed537abfbac62b533fead8e8) starts from upstream commit `192d5c650e8156481db515c67fc5fa182e6c7a13`. It matches the archived formal source patch plus the CUDA Graph overlay. The run artifacts are stored under `runs/formal-20261204/` in the project data directory. The original release checkpoint is under `checkpoints/`.

| File relative to the run directory | SHA-256 |
|---|---|
| `REPORT.md` | `7948a3e2b56a23fd19a940417e364c5b7486255343634d09a94eff1b97fa7ecb` |
| `results.json` | `bcc1c644e03c03d73d180cc977a4e50edd12d14ebec7a43ebbdfe1427075d338` |
| `protocol.json` | `b054f10abfd5ba902248c85107225a8376ac28d173a9b19f7fe1c2ba73031af8` |
| `selection.json` | `1dc5dd756dc9b9fdb4a16dda1576839038f93c7edd2d74394e102e4cb01f9284` |
| `panels/final.json` | `74902509e98e7159ea444c0a0cb30c3fdb3f4fee443d54901fa2fd43f51eebf1` |
| `resource-audit/final-pairing-audit.json` | `fbdc2464d17e7ffe0e00016f23c04015b9948f4a30dd480fe3a678f89dfb6d3b` |

## 12. Completed broad follow-up and current C-focused plan

The [broad win-rate improvement plan](winrate-improvement-plan.md) following Section 11 completed its diagnostic, screening, replication, and sealed-evaluation stages. The [final confirmation](winrate-confirmation.md) did not establish an improvement over A0. Preserve its results and opened evaluation panels as historical/development evidence.

The [C-focused plan](c-specialist-improvement-plan.md) completed its bounded optimizer screen, five-seed replication and teacher follow-up. See the [C results](c-specialist-status.md). The follow-up [fixed validation and continuation plan](c-validation-and-continuation-plan.md) produced the [formal C versus A0 result](c-validation-result.md) and the [nine-run continuation report](c-continuation-result.md). Those reports give the current deployment and research incumbents, source commits, and evaluation evidence.

The next [continuous C research cycle](c-continuous-improvement-plan.md) preserves these completed decisions. Its first new training comparison is UNFREEZE10 versus full-budget suffix-only training and UNFREEZE10 with half the base LR, after repeatability and intermediate-checkpoint checks. It separates provisional research candidates from the validated deployment baseline and requires new sealed evidence for adoption.
