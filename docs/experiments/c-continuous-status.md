# C 连续改进执行记录

研究范围固定在 [Advisor d20ac77](https://github.com/Roushelfy/spire-advisor/blob/d20ac777c806dfe8bb51a5cfe007c115fbbe78cf/docs/experiments/c-continuous-improvement-plan.md)。首轮研究父模型为 D1 选出的 C-CONT-54002 500k 检查点，部署基线为 A0。数据根目录为 `/mnt/data/zhaofeng/projects/workspace/spire-advisor-combat-macro-policy/runs/c-continuous/ironclad-a10-20261204/`。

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

## D0 完成与 D1 登记

128 局均完成，占用 586 GPU 秒和 4,688 CPU 秒。179 项轨迹对照的首处分歧发生在观察、编码输入和合法动作一致的状态，分歧均与批次形状变化及 logits 变化同时出现。两边各自的首选与次选分差至多 0.0625，其中 178 次持平。12 项对照的最终胜负也改变，全部先出现同一输入的动作分歧。一个 A1 同版本对照在第 658 步先出现 Host 观察差异，两个重复保留该步动作和最终获胜，现有轨迹无法确定变化字段。历史复评只有终局记录，无法逐项定位当时的首次分歧。

本周期固定使用 U 的评估器 `d2ddad8`、RTX PRO 6000 Blackwell、动态批次 BF16 greedy eager、EMA、64 Host 和 RESET 15131。相同输入的低精度近似平局会随批次变化。D0 结论收据 SHA-256 为 `ecf94b0526db0f797dc87dd56c27d2f0054ae062beb68cdfca171f246517c05a`。

D1 冻结六份 U 的 500k 检查点和一份按本契约复评的 C-anchor，共 7,168 局。旧 U 源码守卫范围和评分时限与本周期登记不同，因此复评参照。每分片按旧 C 评分任务实测最慢 635 秒加 25% 及关闭进程时间，固定为 14 分钟。含最多四个缺失分片恢复分配的上限为 7.467 GPU 小时和 59.733 CPU 小时。D1 网格 SHA-256 为 `0a0f72d0200ff886f0ed312d96d2c4f633c146946bceffffc0c32482e37aeefc`。

## D1 完成与首轮训练登记

28 个分片全部完成，7,168 局均为胜或负。D1 用了 16,905 GPU 秒、135,240 CPU 秒和零条新训练决策。三个筛查时间点来自旧 U 的同一 256 局面板，最右列为这次 1,024 局固定评估器排名。

| 策略与种子 | U 250k | U 500k | U 1M | D1 胜局 |
|---|---:|---:|---:|---:|
| C-CONT 54001 | 227 | 222 | 229 | 894 |
| C-CONT 54002 | 221 | 223 | 218 | 915 |
| C-CONT 54003 | 225 | 223 | 220 | 908 |
| C-UNFREEZE10 54001 | 216 | 226 | 218 | 890 |
| C-UNFREEZE10 54002 | 216 | 225 | 219 | 905 |
| C-UNFREEZE10 54003 | 221 | 230 | 219 | 888 |
| C-anchor | — | — | — | 912 |

C-CONT 三种子平均 88.44%，最低 87.30%。C-UNFREEZE10 平均 87.34%，最低 86.72%。相对 C-anchor，C-CONT 为 −0.62 个百分点，描述性配对 95% 区间 [−2.64, +1.37]。C-UNFREEZE10 为 −1.73 个百分点，区间 [−3.61, +0.20]。C-UNFREEZE10 相对 C-CONT 为 −1.11 个百分点，区间 [−2.80, +0.59]。

C-CONT-54002 比本次 C-anchor 多赢三局，作为 D1 的唯一提名者及首轮研究父模型。完整检查点哈希为 `0046c1ba0ea5cf4e37bd1b55db68d0153d3bae72855a642f47a7700494fc8600`，训练血缘为 150 万条决策，继承绝对学习率 7.5e-6。D1 的逐种子效应和收据位于 `midpoint/decision.json`，SHA-256 为 `d4e5b58a3e54d725e970bf155183b6310e5711f279829483eed8a00827d4c2ef`。

固定真实回放耗用 52 GPU 秒。新版对照与旧版在 2,210 项张量检查上一致。冻结前缀的四个边界均通过在线、EMA、Adam 及缓冲检查。LR50 分支恢复已有续训权重和 150 万决策血缘，2,202 项状态张量一致，重启保留绝对学习率 3.75e-6。证据 `replay/result/result.json` 的 SHA-256 为 `c957d3008810cd348a0d67d257c5f94bddeec17f29161ab38778c800aeacc000`。

首轮 Slurm 作业为 `920803`，三条预定配方各用 55001、55002、55003。每个分支执行 100k、250k、500k 和 1M 的精确停点。训练和评估完整上限合计为 25.13 GPU 小时，另为共同比较和可能的确认预留 38.27 GPU 小时。首轮登记 SHA-256 为 `0e6a1f0ef7ea10a19a78ddade6553fd839be2b6a06d3f33ec68b5109b23ced93`。训练、四停点审计和 256 局筛查完成后才会冻结独立排名名单。[SpireNet 769d835](https://github.com/Roushelfy/spirenet/commit/769d835)

## 首轮训练完成与筛查登记

九个分支在 100k、250k、500k 和 1M 四个停点均有完整收据。新训练决策合计 9,000,000，使用 13,287 GPU 秒和 106,296 CPU 秒。九份对局日志中的已记录种子与 83,879 个排除种子无交集。三条 C-SUFFIX100 轨迹的四个停点均验证前缀在线权重、EMA 和 Adam 精确保持，两个专家的后缀和 EMA 时钟均推进。

筛查使用预先冻结的 256 局面板，每个分支评分 250k、500k 和 1M 三个检查点，加上当前研究父模型与 C-anchor，共 29 个分片、7,424 局。Slurm 作业为 `920845`。训练审计 `rounds/01/training-audit.json` 的 SHA-256 为 `c02ae0921d2a4240e07343a15c3e6d413bc3fab19cadc1bd12f4dd0b800e5814`。筛查网格 SHA-256 为 `5b07e79c6010b53e9d66fa2a1212054dab98298077a256a3fb5aa0a5811e5d8b`。
