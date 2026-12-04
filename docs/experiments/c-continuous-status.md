# C 连续改进执行记录

研究范围固定在 [Advisor d20ac77](https://github.com/Roushelfy/spire-advisor/blob/d20ac777c806dfe8bb51a5cfe007c115fbbe78cf/docs/experiments/c-continuous-improvement-plan.md)。当前研究父模型为 C-anchor，部署基线为 A0。数据根目录为 `/mnt/data/zhaofeng/projects/workspace/spire-advisor-combat-macro-policy/runs/c-continuous/ironclad-a10-20261204/`。

## 周期登记

统一预算为最多 2,700 万条新训练决策、102,272 局评估、100 GPU 小时、800 CPU 小时和一次有条件的最终确认。排队与运行中的 `rtx-mid` 请求共用账号 32 张 GPU 额度。

已恢复 113,918 个不同历史种子和 261 份训练种子来源。三轮各自的 256 局筛查面板与 1,024 局排名面板、独立提名面板和 16,384 局最终储备都已冻结。历史评估排除表随本周期保存。

## D0 复评诊断登记

旧 C 和 U 复评的 1,024 个种子及顺序逐一对应，C 有 11 个种子的胜负改变，A1 有 17 个。两个父检查点的完整权重身份一致，C 的 EMA 导出逐张量对应完整检查点。旧评估代码固定为 SpireNet `0a14630`，U 评估代码固定为 `d2ddad8`。诊断带观察器的实现为 [SpireNet 649bc22](https://github.com/Roushelfy/spirenet/commit/649bc22)。

按登记种子选出 C 胜负改变 4 局、A1 胜负改变 4 局和两者稳定 8 局。两策略、两份评估器各重复两次，总上限 128 个已打开的诊断局。记录观察、模型输入、合法动作、贪心选择和推理批次形状。每项单张 RTX PRO 6000、八个 CPU、七分钟，整个诊断的上限为 0.933 GPU 小时和 7.467 CPU 小时。六份 U 的精确 500k 检查点已恢复，D1 等待 D0 的稳定契约。

| 登记文件 | SHA-256 |
|---|---|
| `protocol.json` | `18e905abafc20d5e5452291cb1e9650213257239dc05555677d71e90276ef0ef` |
| `diagnostics/protocol.json` | `7333f3beab2c41c7f937225209fbf3e1eaf565bdf5165f4612ec5152a61be7cf` |
| `diagnostics/historical-pairs.json` | `d2f847a3826bfc24236ae1549b9b0923b526883c61f68c4aefa3de29b67f6df6` |
| `midpoint/frozen-policies.json` | `9ada04c78548643cf0c7301785c4ad0ed00c306b0a7e44310642e94e67c3dad7` |
| `source/d0-launch.SHA256SUMS` | `052832b2fcb2f1ae8d0c592d9809bdd53d9e01bd34aacf9dad0daf36bbe6d8fb` |
