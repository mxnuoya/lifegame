# 项目使用帮助（help.md）

一个仿《吸血鬼幸存者 / Undead Survivor》的 2D 俯视角生存射击练习项目：角色自动攻击，玩家只需走位，击杀敌人获取经验，升级时三选一强化，撑到时间结束即为胜利。

---

## 一、环境要求

| 项目 | 版本 / 说明 |
| --- | --- |
| Unity | `2021.3.45f1c1`（见 ProjectSettings/ProjectVersion.txt，建议用同一个版本打开，避免升级弹窗） |
| 渲染管线 | URP 14.0.11（2D 模板） |
| 输入系统 | Input System 1.7.0（`Player.InputSystem`，不是旧版 Input Manager） |
| 关键包 | Cinemachine 2.10.3、TextMeshPro 3.0.7、2D Feature Set |

> 首次打开时如果提示 “This project uses the new Input System”，选择 **Yes** 并重启编辑器。

## 二、快速开始

1. 用 Unity Hub 以 `2021.3.45f1c1` 打开本目录（首次会重建 `Library/`，耗时较长属正常）。
2. 打开场景 **`Assets/Scenes/SampleScene.unity`**（这是唯一可玩的完整场景，`gamemanager` 挂在这里，且它在 Build Settings 中排第 0 位）。
3. 点击 Play，在标题界面选择角色开始游戏。

> `Assets/Undead Survivor/Demo/Demo.unity` 与 `Assets/Samples/.../OnScreenControlsSample.unity` 是素材/输入演示场景，**不包含游戏主逻辑**，不要用它来试玩。

## 三、操作方式

| 操作 | 按键 |
| --- | --- |
| 移动 | WASD / 方向键（由 Input System 的 `OnMove` 回调驱动） |
| 攻击 | 自动，无需按键 |
| 升级选择 | 鼠标点击三选一面板 |
| 开始 / 重开 / 退出 | UI 按钮（`gamemanager.GameStart / GameRetry / GameQuit`） |

角色与其他角色、敌人都没有主动攻击键，伤害来自「武器自动发射的子弹」和「接触敌人时持续掉血」。

## 四、玩法与数值

**基础规则**（全部在 Inspector 上可调）

- 单局时长：`gamemanager.maxGameTime = 20` 秒（`2 * 10f`，仅测试用，正式版改成 120 秒左右更合适）
- 玩家生命：`maxHealth = 100`，接触敌人时按 `10 / 秒` 掉血；血量 < 0 判负
- 经验曲线：`nextExp = {5,10,30,60,100,150,210,280,350,450,600}`，达到即升级并弹出三选一
- 击杀计数：`gamemanager.kill`，用于成就判断

**角色差异**（`Character.cs` 中的静态属性，按 `playerId` 索引）

| playerId | 特性 | 加成 |
| --- | --- | --- |
| 0 | 移速型 | Speed × 1.1 |
| 1 | 攻速型 | WeaponSpeed × 1.1、WeaponRate × 0.9 |
| 2 | 伤害型 | Damage × 1.2 |
| 3 | 弹量型 | Count + 1 |

**强化物品**（`Assets/Undead Survivor/Data/Item 0~4.asset`，ScriptableObject）

| 资源 | 名称 | 类型 | 效果 |
| --- | --- | --- | --- |
| Item 0 | 手刀 | Melee | 环绕在身边的旋转刀，升级加伤害与数量（初始 3 把） |
| Item 1 | 枪 | Range | 自动向最近敌人发射穿透弹，升级加伤害与穿透数 |
| Item 2 | 手套 | Glove | 全部武器射速提升 |
| Item 3 | 鞋子 | Shoe | 移动速度提升 |
| Item 4 | 恢复 | Heal | 回满生命值（满级物品的替代项） |

每件物品的 `damages[]` / `counts[]` 数组长度即为该物品的**最高等级**，满级后不再出现在选项里。

**敌人与时间轴**

- `Spawner` 按 `maxGameTime / spawnData.Length` 把一局切成若干阶段，阶段越高刷怪越快、越强
- `SpawnData`（在 Spawner 的 Inspector 数组里配置）：`spriteType`（外观）、`spawnTime`（刷新间隔）、`health`、`speed`
- 时间到 `maxGameTime` 触发 `GameVictory()`，同时开启 `enemyCleaner` 清场

**成就 / 解锁**（`AchiveManagers`，存于 PlayerPrefs）

- `UnlockPotato`：单局击杀 ≥ 10
- `UnlockBean`：存活到时间结束（`gameTime == maxGameTime`）
- 想重置进度：删掉 PlayerPrefs 中的 `MyData` 键，或菜单 `Edit → Clear All PlayerPrefs`

## 五、目录结构

```
Assets/
├─ Scenes/SampleScene.unity     # 主场景（可玩）
├─ Settings/                    # URP 渲染设置
├─ Undead Survivor/
│  ├─ Codes/                    # 全部游戏脚本
│  ├─ Data/                     # itemData 资源（物品数值）
│  ├─ Prefabs/                  # 敌人、武器、子弹等预制体
│  ├─ Sprites / Animations / Audio / Fonts / Tiles
│  └─ Demo/Demo.unity           # 素材演示场景
└─ Samples/Input System/...     # 官方输入示例（可删）
ProjectSettings/                # 项目设置（务必提交）
Packages/manifest.json          # 依赖清单（务必提交）
```

## 六、脚本职责速查

| 脚本 | 作用 |
| --- | --- |
| [gamemanager.cs](Assets/Undead%20Survivor/Codes/gamemanager.cs) | 全局单例：游戏状态、计时、生命、经验、胜负流程、暂停/恢复 |
| [Player.cs](Assets/Undead%20Survivor/Codes/Player.cs) | 玩家移动、朝向、动画、接触受伤与死亡 |
| [Character.cs](Assets/Undead%20Survivor/Codes/Character.cs) | 按角色 ID 返回各项属性倍率 |
| [Wapon.cs](Assets/Undead%20Survivor/Codes/Wapon.cs) | 武器逻辑：环绕型（id 0）旋转、远程型定时索敌发射 |
| [Buliet.cs](Assets/Undead%20Survivor/Codes/Buliet.cs) | 子弹伤害、穿透计数、出界回收 |
| [itemData.cs](Assets/Undead%20Survivor/Codes/itemData.cs) | 物品数据模板（ScriptableObject） |
| [item.cs](Assets/Undead%20Survivor/Codes/item.cs) | 升级面板单个选项：显示文案、点击后建武器/装备或回血 |
| [LevelUp.cs](Assets/Undead%20Survivor/Codes/LevelUp.cs) | 升级面板：随机抽 3 个选项、暂停游戏、满级替换为回血 |
| [Gear.cs](Assets/Undead%20Survivor/Codes/Gear.cs) | 装备类加成：手套提升射速、鞋子提升移速 |
| [Spawner.cs](Assets/Undead%20Survivor/Codes/Spawner.cs) | 按时间阶段从边缘刷新敌人 |
| [Enemy.cs](Assets/Undead%20Survivor/Codes/Enemy.cs) | 敌人追踪、受击、击退、死亡与给经验 |
| [PoolManagner.cs](Assets/Undead%20Survivor/Codes/PoolManagner.cs) | 对象池（敌人与子弹复用，避免频繁 Instantiate） |
| [Scanner.cs](Assets/Undead%20Survivor/Codes/Scanner.cs) | 圆形检测，返回最近敌人，供自动瞄准 |
| [HUD.cs](Assets/Undead%20Survivor/Codes/HUD.cs) | 经验条、等级、击杀数、倒计时、血条显示 |
| [AudioManager.cs](Assets/Undead%20Survivor/Codes/AudioManager.cs) | BGM 与多通道音效播放，升级时压低 BGM（HighPass） |
| [AchiveManagers.cs](Assets/Undead%20Survivor/Codes/AchiveManagers.cs) | 成就检测与角色解锁提示 |
| [reposition.cs](Assets/Undead%20Survivor/Codes/reposition.cs) | 无缝地图：地块与敌人移出区域后重新摆位 |
| [Reset.cs](Assets/Undead%20Survivor/Codes/Reset.cs) | 结算界面胜负标题切换 |
| [hand.cs](Assets/Undead%20Survivor/Codes/hand.cs) | 手部图层与手持武器的左右翻转、层级排序 |
| [Follow.cs](Assets/Undead%20Survivor/Codes/Follow.cs) | UI 跟随世界坐标（角色头顶元素） |

## 七、常见改动入口

| 想改什么 | 改哪里 |
| --- | --- |
| 一局时长 | 场景中 `GameManager` 的 `Max Game Time` |
| 升级所需经验 | `gamemanager.nextExp` 数组 |
| 玩家血量 / 受伤速度 | `maxHealth`；掉血在 `Player.OnCollisionStay2D`（10/秒） |
| 刷怪节奏与强度 | 场景中 `Spawner` 的 `Spawn Data` 数组 |
| 物品数值与描述 | `Assets/Undead Survivor/Data/Item*.asset`（`{0}`、`{1}` 是数值占位符） |
| 新增一种武器 | 复制一个 Item 资源改 `itemId`，再在 `Wapon.cs` 的 `switch (id)` 里加分支 |
| 帧率上限 | `gamemanager.Awake` 中 `Application.targetFrameRate = 60` |

## 八、常见问题

**1. 打开后报错 `gamemanager.instance` 为空 / NullReference**
确认运行的是 `Assets/Scenes/SampleScene.unity`，且场景里存在挂载 `gamemanager` 的物体。`gamemanager`、`AudioManager` 都是单例，依赖在 `Awake` 中赋值，脚本执行顺序不要随意调整。

**2. 角色不能移动**
检查 Edit → Project Settings → Player → Active Input Handling 是否为 `Input System Package (New)` 或 `Both`；`Player.OnMove` 依赖 Input System 的 PlayerInput 组件。

**3. 点了重开却回到空白场景**
`GameRetry()` 用的是 `SceneManager.LoadScene(0)`，即 Build Settings 的第 0 个场景。若你新增了场景，记得把主场景保持在索引 0，或改用场景名加载。

**4. 克隆下来少了很多文件**
`Library/`、`Logs/`、`Obj/`、`*.csproj`、`*.sln` 都被 `.gitignore` 排除了，这是 Unity 的标准做法。用 Unity 打开一次即可自动重建，`.meta` 文件是有提交的，不会丢引用。

**5. 提示时间被冻结（游戏卡住）**
升级面板与结算会调用 `gamemanager.Stop()` 把 `Time.timeScale` 置 0，`Resume()` 恢复为 1。自己写暂停逻辑时注意别漏掉恢复。

## 九、代码提交

```bash
git add -A
git commit -m "改动说明"
git push
```

远程仓库：`https://github.com/mxnuoya/lifegame.git`（分支 `main`）。

注意：`BGM.wav` 约 12.5 MB，仍低于 GitHub 单文件 100 MB 限制；若后续音频、贴图大量增加，建议启用 Git LFS，避免仓库体积失控。
