# Lifegame · 亡灵幸存者

一个用 Unity 2D 制作的俯视角生存射击小游戏（仿《吸血鬼幸存者》玩法）：**角色自动攻击，玩家只负责走位**。不断击杀涌来的敌人积累经验，升级时从三个强化中选一个，撑到倒计时结束即为胜利。

基于经典 *Undead Survivor* 教程实现，并在此之上补全了角色差异、成就解锁与结算流程，是一个用于练习 Unity 2D 完整开发链路（对象池、ScriptableObject 数据驱动、Input System、URP 2D）的项目。

> 详细的操作说明、数值表、脚本职能与排错手册见 **[help.md](help.md)**。

---

## 特性

- **自动战斗**：武器自动索敌开火，环绕型近战 + 追踪型远程两种武器
- **成长循环**：击杀 → 拾取经验 → 升级 → 三选一强化（伤害 / 数量 / 射速 / 移速 / 回血）
- **4 名可选角色**：分别在移速、攻速、伤害、弹量上有不同加成
- **数据驱动**：物品配置为 ScriptableObject，刷怪节奏按时间分阶段由数组配置，改数值不用改代码
- **对象池复用**：敌人与子弹统一走 `PoolManagner`，避免频繁实例化造成卡顿
- **无尽地图**：地块与敌人离开视野后自动重新摆位，视觉上形成无缝场景
- **完整流程**：标题 → 游戏 → 升级暂停 → 胜负结算 → 重开 / 退出
- **音频系统**：单 BGM + 多通道 SFX，升级时用 HighPass 滤镜压低背景音乐
- **成就解锁**：达成条件后解锁新角色，进度保存在 PlayerPrefs

## 环境要求

| 项目 | 版本 |
| --- | --- |
| Unity | `2021.3.45f1c1` |
| 渲染管线 | URP 14.0.11（2D） |
| 输入系统 | Input System 1.7.0 |
| 其他关键包 | Cinemachine 2.10.3、TextMeshPro 3.0.7 |

建议使用完全一致的 Unity 版本打开，避免触发工程升级。

## 快速开始

```bash
git clone https://github.com/mxnuoya/lifegame.git
```

1. Unity Hub → Add → 选择克隆下来的目录，用 `2021.3.45f1c1` 打开（首次会重建 `Library/`，耗时较长属正常）
2. 若提示启用新输入系统，选 **Yes** 并重启编辑器
3. 打开场景 `Assets/Scenes/SampleScene.unity`（唯一可玩的完整场景）
4. 点击 Play

## 操作

| 操作 | 按键 |
| --- | --- |
| 移动 | `WASD` / 方向键 |
| 攻击 | 自动 |
| 选择强化 | 鼠标点击 |
| 开始 / 重开 / 退出 | 界面按钮 |

## 玩法概要

- 单局时长默认 **20 秒**（`gamemanager.maxGameTime`，测试用数值，正式体验建议调高）
- 玩家 **100** 点生命，与敌人接触时按 **10/秒** 掉血，归零判负
- 经验达到 `nextExp` 曲线对应值时升级，弹出三选一面板并暂停游戏
- 敌人按时间阶段刷新，阶段越高刷新越快、属性越强
- 倒计时结束判胜，同时清场

可获取的强化：手刀（环绕近战）、枪（穿透远程）、手套（射速）、鞋子（移速）、恢复（回满生命）。

## 项目结构

```
Assets/
├─ Scenes/SampleScene.unity   # 主场景（可玩）
├─ Settings/                  # URP 渲染设置
├─ Undead Survivor/
│  ├─ Codes/                  # 游戏脚本
│  ├─ Data/                   # itemData 物品数值资源
│  ├─ Prefabs/                # 敌人、武器、子弹预制体
│  ├─ Sprites / Animations / Audio / Fonts / Tiles
│  └─ Demo/Demo.unity         # 素材演示场景（无游戏逻辑）
└─ Samples/Input System/      # 官方输入示例（可删）
ProjectSettings/               # 项目设置
Packages/manifest.json         # 依赖清单
```

核心脚本：

| 脚本 | 职责 |
| --- | --- |
| [gamemanager.cs](Assets/Undead%20Survivor/Codes/gamemanager.cs) | 全局状态、计时、经验、胜负与暂停 |
| [Player.cs](Assets/Undead%20Survivor/Codes/Player.cs) | 移动、朝向、受伤与死亡 |
| [Wapon.cs](Assets/Undead%20Survivor/Codes/Wapon.cs) | 武器行为：环绕旋转 / 定时索敌发射 |
| [item.cs](Assets/Undead%20Survivor/Codes/item.cs) · [LevelUp.cs](Assets/Undead%20Survivor/Codes/LevelUp.cs) | 升级面板与强化生效 |
| [Spawner.cs](Assets/Undead%20Survivor/Codes/Spawner.cs) · [Enemy.cs](Assets/Undead%20Survivor/Codes/Enemy.cs) | 分阶段刷怪与敌人行为 |
| [PoolManagner.cs](Assets/Undead%20Survivor/Codes/PoolManagner.cs) | 对象池（文件名沿用原拼写） |

完整 20 个脚本的职能说明见 [help.md](help.md)。

## 注意事项

- 仓库不包含 `Library/`、`Logs/`、`Obj/`、`*.csproj`、`*.sln`，这是 Unity 的标准做法，用 Unity 打开一次会自动重建；`.meta` 文件已纳入版本管理，不会丢引用。
- 主场景是 `Assets/Scenes/SampleScene.unity`，`Demo.unity` 与 `Assets/Samples/` 下的场景仅为素材或输入演示。
- 重开逻辑使用 `SceneManager.LoadScene(0)`，若新增场景请保持主场景在 Build Settings 索引 0。
- `Assets/Undead Survivor/Audio/BGM.wav` 约 12.5 MB，在 GitHub 单文件限制内；后续素材大量增加时建议启用 Git LFS。

## 素材与版权

美术、音频素材来自 *Undead Survivor* 教程，仅作为个人学习练习使用，**不可直接用于商业发布或再分发**。若要商业化，请替换为自己的原创素材。

## 参考

- 玩法参考：[Vampire Survivors](https://poncle.itch.io/vampire-survivors)
- 开发教程：*Undead Survivor*（Unity 2D 系列）
