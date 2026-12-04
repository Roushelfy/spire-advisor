# C-fixed 对 A0 的正式验证

配对区间包含零，A0 保留为部署基线。 C-fixed 相对 A0 的胜率差为 +0.069 pp，95% 配对区间 [-0.590, +0.728] pp。固定验证使用 13,056 个配对种子，合计 26,112 局。结果只适用于已冻结的两份策略。

| 策略 | 胜局 | 胜率 | 全部终局类型 |
|---|---:|---:|---|
| C-fixed | 11,399 / 13,056 | 87.309% | `loss` 1,655，`turn_cap` 2，`win` 11,399 |
| A0 | 11,390 / 13,056 | 87.240% | `loss` 1,665，`turn_cap` 1，`win` 11,390 |

仅 C-fixed 赢 968 对，仅 A0 赢 959 对。配对精确检验的双侧 p 值为 0.8554。主要判定采用预登记的 100,000 次配对重采样及区间下界。所有完成终局均计入分母。

共核对 102 个评分分片。累计用量为 15.420 GPU 小时及 123.362 CPU 小时，含首次环境检查失败和后来分配。V 与 U 同用账号 32 张 RTX Mid 额度。原 G2 记录和剩余旧预算保留在归档。

Advisor 在归档的 32 个战斗输入和 32 个局外输入上，复现训练器的专家路由、合法动作掩码、贪心动作及已比较的预测张量。RESET flags 为 15131。EMA 导出逐张量对应正式验证的 C-fixed 完整检查点。

| 证据 | SHA-256 |
|---|---|
| `validation/protocol.json` | `13a620ba3327cc4e4ad945dfea33f9b2c46e7c337ee0268da2b71348c24ffbc7` |
| `validation/result.json` | `0cdb4a4cf9dfeed631015df442fb667043204733f09765800a7f0223868819f3` |
| `validation/decision.json` | `47120c6819fc2dd6d983e37b21a3a9bbc506481a17a4526a34c6361a8427b60e` |
| `validation/allocation.json` | `ab5ccf9f6a98ce18452fc651d0a7c58582378b9639e29aef341748c2e24bce02` |
| `validation/job-submissions.jsonl` | `65aa704af4f1a2dafbe58a1712c432195735073910a6d5ef614a1c782e2a6e7b` |
| `inference-integration/advisor-parity.json` | `fe2c5b69dbdca2b8baeec6bbffecae4e211eb70bb6185af781dbb8233e5e2dbe` |
| `inference-integration/export-correspondence.json` | `802ec02759e6c4d9a02879b2492ae5c353ad4f73c15032f234bbb8887f00a560` |

完整证据位于 `/mnt/data/zhaofeng/projects/workspace/spire-advisor-combat-macro-policy/runs/c-validation-continuation/ironclad-a10-20261204/`。参见 [登记记录](c-validation-registration.md)。
