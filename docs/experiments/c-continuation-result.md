# C 与 A1 的 9M 决策续训结果

九个分支各完成 1,000,000 条新环境决策。三臂都在 100,000 条时完成相同的保存重启。C-UNFREEZE10 在该边界内，两个专家的冻结在线权重、EMA 和已有 Adam 状态均与父检查点逐张量一致。三个 A1 分支在 500k 后各有一次面板路径缺失造成的空启动，恢复后继续使用各自的精确 500k 检查点。原环境种子生成规则按正常重启递增 `run_start`，因此 A1 的最后一段使用第五次启动的随机流。

## 固定 1M 排名

每份策略在同一 1,024 局开发排名面板评分。筛查另用 256 局，三个时间点共 6,912 局候选评估。两份父策略的完整旧源码校验记录与本波不同，按登记容量各复评两份面板。

| 策略 | 54001 | 54002 | 54003 | 三种子平均胜率 |
|---|---:|---:|---:|---:|
| C-CONT | 884 | 894 | 895 | 87.012% |
| C-UNFREEZE10 | 893 | 911 | 914 | 88.477% |
| A1-CONT | 896 | 893 | 895 | 87.370% |

- C-fixed 赢 916 / 1,024 局，胜率 89.453%。
- A1-fixed 赢 908 / 1,024 局，胜率 88.672%。
- 筛查共 7,424 局，终局为 `loss` 968，`win` 6,456。
- 排名共 11,264 局，终局为 `loss` 1,364，`turn_cap` 1，`win` 9,899。

## 配对差值

区间同时按配对训练种子和共享游戏种子重采样。三种子结果用于比较本次父检查点的续训表现。

| 对比 | 均值（百分点） | 95% 描述区间（百分点） | 正向种子 |
|---|---:|---:|---:|
| C-UNFREEZE10 minus C-CONT | +1.465 | [-0.195, +3.125] | 3/3 |
| C-CONT minus C-fixed | -2.441 | [-4.395, -0.488] | 0/3 |
| C-UNFREEZE10 minus C-fixed | -0.977 | [-3.027, +1.074] | 0/3 |
| A1-CONT minus A1-fixed | -1.302 | [-3.158, +0.586] | 0/3 |
| C-CONT minus A1-CONT | -0.358 | [-2.344, +1.562] | 1/3 |
| C-UNFREEZE10 minus A1-CONT | +1.107 | [-1.074, +3.223] | 2/3 |

## 研究决定

- C-CONT 未达到登记的后续研究信号门槛。
- C-UNFREEZE10 未达到登记的后续研究信号门槛。
- A1-CONT 未达到登记的后续研究信号门槛。
- C 路线研究基线为 C-fixed，固定排名胜局 916。
- A1 路线研究基线为 A1-fixed，固定排名胜局 908。

跨路线最高开发分由 C-fixed 持有，固定排名胜局 916。最高的新续训终点为 C-UNFREEZE10／54003，固定排名胜局 914。当前已验证策略基线为 A0。后续提名需要独立的新种子确认。

## 采样和资源

| 路线 | 新环境决策 | 战斗实际应用价值样本 | 局外实际应用价值样本 | 置信度过滤 | 过期丢弃 | 训练 GPU 小时 | 评估 GPU 小时 |
|---|---:|---:|---:|---:|---:|---:|---:|
| C | 6,000,000 | 2,076,564 | 767,490 | 1,522,315 | 1,341,584 | 2.501 | 7.580 |
| A1 | 3,000,000 | 1,021,080 | 372,635 | 734,449 | 719,425 | 1.020 | 3.496 |

训练与开发评估共使用 14.598 GPU 小时和 116.780 CPU 小时，含零决策启动失败。固定回放诊断另使用 143 GPU 秒。

| 路线 | 实际平均 CPU 核数 | GPU 利用率采样均值 | GPU 显存峰值 |
|---|---:|---:|---:|
| C | 2.77 | 62.87% | 9.90 GiB |
| A1 | 3.11 | 80.51% | 9.02 GiB |

V 与 U 共用的 `rtx-mid` 排队加运行 GPU 请求峰值为 32 张。

学习曲线列出每个训练种子在相同筛查面板上的三个点，横轴依次为新决策数、实际应用价值样本和 Slurm 分配的 GPU 时间。C-UNFREEZE10 的筛查均值从 250k 的 85.03% 升至 500k 的 88.67%，到 1M 时为 85.42%。图的 SVG、PDF、源数据及最终报告之外的逐局证据均保存在数据目录。

## 可复核证据

证据根目录为 `/mnt/data/zhaofeng/projects/workspace/spire-advisor-combat-macro-policy/runs/c-validation-continuation/ironclad-a10-20261204/continuation/`。

| 文件 | SHA-256 |
|---|---|
| `protocol.json` | `28d5a4d7909b60f8fa29361cf776d658d01cde794a96d7b77611466e84949089` |
| `stage-boundary-audit.json` | `8456be19dff4fbe786a772879c76c98538cc6b3b46554299a19f7978311d6ee2` |
| `training-audit.json` | `4f01005e3db976185c761b7b8b1f97c1aaa73e48aaf5e64bca00a72b91ea8a54` |
| `screening-evidence.json` | `ffa1c2d9ee2d67ea0f03699c0fd8dc2e5fbc3103d4638aa2a399e681ba9cf40f` |
| `ranking-evidence.json` | `fe49d41ae50b185617c8e971284b763b43fe64f4b8ce559df0e5e6be72ead3aa` |
| `result.json` | `cede0c0acbe4ee217859e1a33d4d0680ba2172b831073bc5f457b43281158b97` |
| `decision.json` | `9f28bcccee4e5ea57b8dccf05ed981d631ef0eed3139ebbdcb6b3584b97c7951` |
| `job-submissions.jsonl` | `0d56bd0df490d59f7869209f8c4a0192d4ba2c8f80be3c9619a2fb202328b834` |
| `curves/source.csv` | `dd1bd984555c6ad206e7a267ceb1ebcad72388ecdc9153c774bbdbe1802bc62c` |
| `curves/sources.json` | `fa60244103c28cd99c5eb1dec862ace1acda896a8fd71860290373b2038ff0d5` |
| `curves/visual-qa.json` | `49aadebf9223c708aac8eb5df9e3bb8a4ce7600d5695faaed7a61de02d938e6f` |
| `../rtx-mid-account-audit.json` | `e191acda769cce91e9880b8bca343c9a6e6707de4fad887a7add29fa6c089c8e` |

参见 [U 登记](c-continuation-registration.md) 与 [正式验证](c-validation-result.md)。
