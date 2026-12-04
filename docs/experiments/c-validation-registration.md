# C-fixed 对 A0 的新种子验证登记

本次登记对应 [Advisor 计划 5e7f892](https://github.com/Roushelfy/spire-advisor/blob/5e7f892a3f7b1a575cfefb72ff0e58d2d9d95d5b/docs/experiments/c-validation-and-continuation-plan.md) 和 [SpireNet 实现 37d811b](https://github.com/Roushelfy/spirenet/commit/37d811b158114fe5b5e7390ec6914d220c1117d7)。模式为 `fixed_policy_pair_v1`。此前三策略 G2 的状态 `g2_not_met`、零新种子和剩余预算照原登记保留。本次采用独立的两策略验证预算。旧 G2 记录 SHA-256 为 `7907fd8eb0234ae6cd401ae0553fb735c1cb2d1d13d678c8bc6530fa5c1d2c1b`。

| 策略 | 固定检查点 | 版本 | SHA-256 |
|---|---|---:|---|
| C-fixed | C-LR25-both／52004／d1m | 179 | `462b11ef53b633ec302d3d2b2f123c8566e360246a1d26ebbb53dd4f5517b3fd` |
| A0 | IRONCLAD-S49-v41954-ema | 41954 | `7834cb9f99c75aaee9eb7b919f4fcf1b2ed443b529907e9d014df23ee33fc686` |

旧排名面板的 1,024 对结果为两者均输 49、仅 A0 赢 62、仅 C 赢 88、两者均赢 825。假定 C 比 A0 高一个百分点并保持 A0 边际概率，四类概率依次为 0.0493349962、0.0744540663、0.0844540663、0.7917568712。在 16,384 个配对种子的上限内，以 256 为步长选择 13,056。20,000 次模拟估计功效 81.53%，95% Wilson 区间为 80.986% 至 82.062%。100,000 次重采样的有限规则预期功效为 81.510%，与规划判定的预期分歧为 0.1660%，条件分布尾部截断容差为 `2e-12`。规划种子 54811，最终分析种子 54812。最终按 `inverted_cdf` 取 95% 配对区间，下界严格大于零才达到主要条件，之后还需通过适用的推理集成检查。

新面板排除了 802 份已知来源中的 93,757 个不同旧种子。这份冻结面板同时用于 U 的训练种子排除。环境固定为 Ironclad A10、规则与游戏环境沿用归档检查、EMA 贪心 eager、64 个 Host、每局最多 30,000 次决策。无单独的试跑局。102 个分片各 256 局，每个分片最多两次分配。基础速度按同一策略旧分片中最慢的 573 秒，保留 25% 余量及关闭进程的时间。每个分片单张 RTX PRO 6000 Blackwell Server Edition、八个 CPU、36 GB、13 分钟。上限 26,112 局、44.2 GPU 小时、353.6 CPU 小时，含所有分片的第二次分配。使用满 32 张账号额度的调度批次最多计 91 分钟，实际排队时间另计。提交前计入账号在 `rtx-mid` 所有已排队和运行中的 GPU 请求。

原始证据在 `/mnt/data/zhaofeng/projects/workspace/spire-advisor-combat-macro-policy/runs/c-validation-continuation/ironclad-a10-20261204/validation/`。

| 文件 | SHA-256 |
|---|---|
| `registration.SHA256SUMS` | `9ab363eaf0807ed4aaf8bbd853cca710cee84f24954236b18b729c644ba5468b` |
| `protocol.json` | `13a620ba3327cc4e4ad945dfea33f9b2c46e7c337ee0268da2b71348c24ffbc7` |
| `fresh-panel.json` | `afb16a4038677681ff2ee2e3a8f1926b02dc209ff3ba0744aee19ad0073d0ad3` |
| `validation-jobs.json` | `3e7b1d3ec4c1f61ba68e9eb77694bf4e5bea5c13214d8b6efac97f89a0db02c1` |
| `power-audit.json` | `9cbc4feb828489a0dcb7dd26b6ffa625c059a3dbf346e4f0ad4fb64725dfd093` |
| `environment.json` | `63bfe8787c045c961933cdd0a886fdc8554ffcdfcb1ae338e1545c669f5982a5` |
| `development-pair.json` | `2b464e4e2266fd117678b21d81633babe89c079fad2c3c36b7d4a9ab2a19242e` |
| `seed-exclusion.json` | `728ed1e7d85b73d1ee61ef7b153537a004e39226de21595f5e64cd44bfde64cc` |

## 首批作业启动修正

数组 920330 有 32 个分片在启动校验处退出，共占用 192 GPU 秒、1,536 CPU 秒，完成 0 局。集群报告的显卡名称带 `NVIDIA` 前缀。修正仅统一这个前缀的比较方式，仍逐项验证型号、显存、驱动、CUDA、Python 和原训练器提交。原登记及算力上限维持有效。修正收据 `runtime-amendment/manifest.json` 的 SHA-256 为 `512d0774e85a0e357d5626120a71eeaea9bb7604d8af79697a769dd9471cf89e`。[SpireNet 修正 f18ecf3](https://github.com/Roushelfy/spirenet/commit/f18ecf3)
