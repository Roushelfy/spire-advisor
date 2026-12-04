# C 与 A1 的九分支续训登记

每个训练种子各运行 C-CONT、C-UNFREEZE10 和 A1-CONT，种子固定为 54001、54002、54003。已核对 140 份旧训练种子来源。每次续训以完整父检查点开始，生成恰好 1,000,000 条新环境决策。三臂都在 100,000 条时停机保存并重启，随后在 250,000、500,000 和 1,000,000 条时保存与筛查。排名只用追加的第 1,000,000 条决策处的检查点。C-UNFREEZE10 的两个专家在第一次停机前只更新最后两个 Transformer 块和登记的输出模块。

| 父检查点 | 版本／学习轮数 | 已见样本数 | EMA 时钟 | 基础学习率 |
|---|---:|---:|---|---:|
| C-fixed | 179 | 750,564 | 总计 180，战斗 180，局外 180 | 7.5e-6 |
| A1-fixed | 171 | 711,468 | 单模型 172 | 7.5e-6 |

C 和 A1 使用各自的 Adam 状态、在线权重、EMA、回报统计和调度年龄，均使用 eager PPO。参数和持久、非持久 buffer 所属项在数据目录登记。首启在恢复父检查点后初始化新的 Torch、PPO shuffle 和置信度过滤随机流，普通重启恢复本分支状态。留出的正式验证面板加入九次续训的种子排除文件。训练和评估协议在 [Advisor 计划](https://github.com/Roushelfy/spire-advisor/blob/5e7f892a3f7b1a575cfefb72ff0e58d2d9d95d5b/docs/experiments/c-validation-and-continuation-plan.md) 定义，分支运行器固定使用 [SpireNet d2ddad8](https://github.com/Roushelfy/spirenet/commit/d2ddad8)。

训练作业的墙钟上限为 C 每次 34 分钟、A1 每次 27 分钟，归档的对应 1M 决策用时分别是 1,300.813 秒和 1,060.924 秒。预算保留新增停机的时间及 25% 余量。开发评估最多 18,688 局，包含两个父策略完整复评的容量。训练加评估共限 20.57 GPU 小时、164.53 CPU 小时，满并发的计算时间上限为 73 分钟，排队另计。两项固定轨迹回放另限合计 30 GPU 分钟和 240 CPU 分钟，直接读取旧真实游戏轨迹。新增 rollout 试跑额度登记为零。V 和 U 的提交共用账号 32 张 `rtx-mid` GPU 上限。

证据根目录为 `/mnt/data/zhaofeng/projects/workspace/spire-advisor-combat-macro-policy/runs/c-validation-continuation/ironclad-a10-20261204/continuation/`。

| 文件 | SHA-256 |
|---|---|
| `protocol.json` | `28d5a4d7909b60f8fa29361cf776d658d01cde794a96d7b77611466e84949089` |
| `inputs.SHA256SUMS` | `a3fd33280337d3fc96b1342511928b4f5a06231cf34dc0d01f2c0f077c3d54ce` |
| `references.json` | `399e04eebf8aa41c44221e9ba6686a4badd0a09f3b744ee73f29959a464bc1a2` |
| `seed-assignments.json` | `0ca38def728757def96110a1b2f6eeeab429835b13d7fdc92ade9db0a611472b` |
| `seed-exclusions.json` | `9880767ba365da4bc10e266c28f7abac690292a5d3a732a847d9ae4ffc97ca09` |

## 固定轨迹收据修正

C／A1 首轮回放作业 920403 和 920404 在全部校验返回后写入 JSON 时退出。写入器遇到父 Adam 参数组里以张量保存的标量学习率。修正将收据中的标量转换为数字，保留原校验、模型和轨迹。原作业共计 70 GPU 秒、560 CPU 秒，纳入另行登记的回放额度。修正收据 `replay-amendment/manifest.json` 的 SHA-256 为 `4ed77af77cdfbf07573fcee9bfc6ed11f7331e587547b1c4251a67140bdb4a9d`。[SpireNet 3dc8e79](https://github.com/Roushelfy/spirenet/commit/3dc8e79)

## 续训作业启动修正

首批九个作业 920484 至 920492 在 `jq` 读取里程碑时退出，生成 0 条新决策，共占用 77 GPU 秒和 616 CPU 秒。作业脚本改用 `milestone` 变量读取同一冻结协议。补发沿用九个分支的原检查点、种子、里程碑和算力上限。修正收据 `train-launcher-amendment/manifest.json` 的 SHA-256 为 `a4bca610a0ed593769dec3a479a5e1d3835b2abe713223d5f68fb1fac792aa79`。[SpireNet 71d0bb8](https://github.com/Roushelfy/spirenet/commit/71d0bb8)

## A1 的 500k 重启恢复

三个 A1 分支都已保存精确的 500,000 条决策检查点。V 工作树提前移除后，A1 的第四次启动缺少 U 排除表引用的 18 个历史面板。这三次启动均生成 0 条新决策。恢复了原提交和原路径，U 的整份输入校验表重新通过。三个失败启动的在线权重、EMA、已有 Adam 状态、学习计数和随机状态均与各自的 500k 检查点一致。后续继续从各自的冻结 500k 检查点恢复原分支，额外的空启动会计入 `run_start` 和用量。收据 `roster-recovery/manifest.json` 的 SHA-256 为 `94f0ac94836432451d4f6be612f454d4091088a00a63bf5f62602735dc66faa7`。
