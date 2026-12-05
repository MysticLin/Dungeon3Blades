# 地牢三刀流（Dungeon 3 Blades）

一个专注**战斗系统**的 Unity 2D 小 demo，与 ARPG_DEMO 组成「大而全 + 小而深」。单场景、一局往下走，核心是「三把武器共用同一套挥剑动画、靠数值与代码拉开手感」。

## 环境

- Unity **2022.3.62f3c1**
- 依赖包见 [`Packages/manifest.json`](Packages/manifest.json)（含 `com.unity.2d.aseprite`、2D Sprite / Tilemap、TextMeshPro、UGUI）

## 当前进度

已完成：

- **数据层（SO）**：`WeaponData` / `EnemyData` / `RoomData` / `AccessoryData` / `GameConfig` / `DamageInfo`
- **纯 C# 核心**：`Health` / `WeaponInventory` / `PlayerStats`（可脱离 Unity 单测）
- **玩家**：移动（`PlayerController`）、三段挥剑与判定（`PlayerCombat`）、受击硬直（`PlayerHealthComponent`）、动画桥（`PlayerAnimatorBridge`）
- 三把武器 SO 资产（`Assets/Prefabs/Weapon1/2/3.asset`）与 `MainScene`

规划中：三个管理器（GameManager / RunManager / RoomManager）、敌人状态机、宝箱三选一、层数递增、打击感与 UI。

## 架构

轻量分层组件架构：

```
表现层 UI  →  实体层（玩家/敌人/Boss/宝箱/拾取物）
           →  逻辑层（武器背包/属性汇总/掉落/打击感/对象池）
           →  核心层（3 个管理器）
           →  数据层（SO + 纯 C# 的 Health）
```

铁律：管理器封顶 3 个；下层不反找上层、跨层只走事件；数值全在 SO；核心规则抽纯 C# 可单测；单场景跑完一局。

## 目录结构

```
Assets/
├── Scripts/
│   ├── Data/       # SO 数据与 DamageInfo 结构体
│   ├── Model/      # 纯 C#：Health / PlayerStats / WeaponInventory
│   └── Player/     # 移动 / 战斗 / 血量组件 / 动画桥
├── Scenes/         # MainScene
├── Prefabs/        # Weapon1/2/3 武器 SO
└── Sprites/        # 动画片段与控制器（第三方源图未入库，见下）
```

## 素材来源与许可

本仓库**不包含**第三方美术源文件（其许可证允许免费商用与修改，但**禁止单独再分发**）。仓库只保留同名 `.meta` 文件以维持 GUID。

需要运行完整画面时，请自行下载以下免费素材包，并把对应 PNG 放回 `Assets/Sprites/Picture/`：

| 项目内文件 | 来源包 | 来源路径 |
|---|---|---|
| `Knight-Idle/Run/Swing/Walk-Original.png`、`Original Swords.png` | Dungeons 3.0（SavvyCow） | `Source Art/`（.aseprite 导出） |
| `Tileset.png`、`Animated_Decorations_sheet.png` | Bitcrawl Free Roguelike | `Tileset/` |

放回后 Unity 会按已有 `.meta` 自动恢复 GUID，动画与场景引用无需重新关联。

Credit：Dungeons 3.0 © SavvyCow；Bitcrawl Free Roguelike；像素素材的完整许可见各包内 Licence.txt。
