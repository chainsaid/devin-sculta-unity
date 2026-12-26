# Scene 04 检查点审查 005 — 共享 EVA 左手接入

- 日期：2026-12-26
- 分支：`modeling/scene-04-data-core`（基于第 4 阶段提交 `a161d5c`）
- 参考图：`references/04-Data-Core-Recovery.png`（`1672 × 941`）
- 共享 EVA 接口固定提交：`09c8e545bb031ec068369f78db53167bef3a6134`
- 本阶段重点：**按跨场景统一要求，实际接入共享 EVA 左手，替代 Scene 04 旧程序化手套调用；不修改共享手部资产、姿势、网格、材质或实现。**
- Sculta 严格校验：`tools/validate_sculta_assets.sh` / Unity 同角度脚本内批量校验 — **38/38 项资产全部通过（`WT=ok`、`NM=0`）**
- Unity 可重复验证命令：`tools/unity-validation/run_reference04_same_angle.sh`
- 最终 Unity 退出码：`0`（Unity `6000.6.0f1`，glTFast `6.22.0`，URP `17.6.0`）
- 最终输出（均位于 gitignored 的 `build/unity-validation/screenshots/` 下）：
  - `reference04_same_angle.png`（`1600 × 900`）
  - `reference04_detail_cartridge.png`（`1600 × 900`）
  - `reference04_overview.png`（`1600 × 900`）

## 作用域与共享依赖边界

严格遵守共享手部约束：

- **未修改** `assets/sculta/eva_gloved_hand_left.sculta` / `eva_gloved_hand_right.sculta`；本分支甚至没有这些母版文件。
- **未修改、未复制、未补丁** `stage_eva_hands.sh`、`SharedEvaHands.cs`、`EvaHandMaterials.cs`、`EvaSuitMaps.cs`、`ValidationMapMath.cs` 或 ghost-ring 分支。
- 共享文件只在每次运行验证脚本时从固定提交直接 stage 到 gitignored 的 `build/` 生成项目中。
- **未给共享手套套用 Scene 04 的统一材质替换路径**；材质完全由共享接口自己的 `EvaHandMaterials` 处理。
- 本分支只修改：
  1. `tools/unity-validation/run_reference04_same_angle.sh` — staging 接线；
  2. `tools/unity-validation/Editor/ReferenceFourSameAngleShot.cs` — 场景入口调用与整手定位；
  3. `assets/sculta/data_core_rack.sculta` — 拉柄道具接触套筒；
  4. 本文档与 continuation 状态。

## 运行脚本 staging 接线

`tools/unity-validation/run_reference04_same_angle.sh` 已按要求在 `create_project.sh` 之后、Unity 启动前加入固定提交 staging：

```bash
EVA_REV=09c8e545bb031ec068369f78db53167bef3a6134
git -C "$ROOT" show "${EVA_REV}:tools/unity-validation/stage_eva_hands.sh" | bash -s -- "$ROOT" "$EVA_REV"
```

本地已存在该提交，无需执行 `git fetch origin modeling/ghost-ring`。最终运行输出确认：

```text
Shared EVA hands staged from 09c8e545bb031ec068369f78db53167bef3a6134
```

并输出共享接口自带的指尖/垫片接触测量（例如 left minimum `index_intermediate_pad -0.68 mm`）。这些输出是共享 staging 的验证信息，本场景未改写其逻辑。

## 场景入口接入方式

`ReferenceFourSameAngleShot.cs` 现在只创建一次共享接口并用左手 `AtGrip` 绑定拉柄：

```csharp
var evaHands = new SharedEvaHands();
evaHands.AtGrip(EvaHand.Left, root.transform, gripCenter, evaGripRot);
```

关键选择：

- 使用 `EvaHand.Left`，符合“Scene 04 用左手绑定拉柄”的接口说明。
- 父级为 `root.transform`，单位缩放。
- 没有对手实例做场景材质替换、网格修改、缩放或手指姿势修改。
- `gripCenter` 改用 `pullHandleTf.position`，即 Sculta 导出的拉柄直握段 pivot，而不是整 U 形拉手 bounds center。最终日志：
  - `handlePivotWorld=(0.03, 0.88, 0.99)`
  - `gripCenter=(0.03, 0.88, 0.99)`
- 整手朝向为：

```csharp
Quaternion.Euler(26f, 0f, 0f) * Quaternion.Euler(0f, 180f, 0f)
```

  含义：局部 `+X` 保持在拉柄轴上，局部 `+Z`（腕到指）朝舱壁方向，`+Y` 手背向上并绕握杆前倾，使共享前臂从左下画外进入。

## 旧 Scene 04 程序化手套处理

- 旧 `BuildEvaArmAndGlove(...)` 调用已被共享接口替代。
- 旧函数本体及其程序化手掌、手指、手腕环网格生成代码已从 Scene 04 脚本中删除，避免仓库继续保留一个场景私有替代手套实现。
- 个别早期纹理/通用 loft 工具仍被工具包等其他场景元素使用或作为通用验证工具保留；它们不再生成任何 EVA 手套网格。

## 拉柄道具接触适配

共享左手按 **42 mm 直径握杆**（半径 `21 mm`）设计，而 Scene 04 原 bent-steel pull handle 为半径 `14.5 mm`。单纯移动整手无法消除这种径向尺寸差，因此按“可调整道具”的边界对拉柄做了最小适配：

- 在 `assets/sculta/data_core_rack.sculta` 新增 `pull_handle_grip_sleeve`；
- 位置：覆盖原拉柄直握段；
- 尺寸：半径 `0.021 m`、长度约 `0.150 m`；
- 原 `r=0.0145 m` bent-steel core 完全保留；
- 材质名 `pull_handle_grip_bare_steel`，进入现有 machined bare-metal 验证材质类；
- pivot 与原 `pull_handle` 相同，保证 `pullHandleTf.position` 同时是芯棒和套筒中心线。

这使共享左手的目标握持圆柱、拉柄套筒中心线和半径在几何上匹配，而不是用视觉错位伪装接触。

## 修改后 `data_core_rack` 指标

最终严格校验和 GLB 检查结果：

| 资产 | Parts | Insts | GLB 节点 | 网格节点 | Meshes | 材质 | glTF 尺寸 X×Y×Z (m) | 严格 `WT/NM` | `PART_INTERSECTION` | `FLOATING_SHELL` | `GRAZING_GAP` | `THIN_WALL` |
|---|---:|---:|---:|---:|---:|---:|---|---|---:|---:|---:|---:|
| `data_core_rack` | 49 | 344 | 411 | 393 | 78 | 56 | `0.920 × 1.550 × 1.263` | `ok / 0` | 451 | 2 | **0** | **0** |

解释：

- `PART_INTERSECTION` 增加主要来自套筒与原拉柄芯体的 intentional mechanical embedding；这与既有紧固件/滑轨/散热片嵌入策略一致。
- 2 条 `FLOATING_SHELL` 仍是此前记录的 `cartridge_side_frame` 与 `cover_retaining_frame` 多壳体静态零件，不是新增悬浮错误。
- 没有新增 `GRAZING_GAP` 或 `THIN_WALL`。

## 迭代与视觉检查

1. **初次接入（yaw 180°）**：共享手质量和材质明显优于旧替身，但前臂断口完全暴露在左下画面；同时使用 bounds center 造成握点偏离真实直握段中心线。
2. **pivot 修正 + 22° 前倾**：握点改到 `pullHandleTf.position` 后中心线正确；前臂大部分退出画外，但沿握杆偏移量使手覆盖位置偏于一侧。
3. **居中 + 26° 前倾**：取消额外 x 偏移，手位于直握段中心；前臂断口在 hero 同角度画面基本退出左下边框。
4. **42 mm 套筒**：共享左手的目标握持半径与道具半径一致；最终画面中手指、拇指和掌垫围绕拉柄套筒， exposed curved end 仍可见为原有 U 形拉手结构。
5. **删除旧手套实现后最终渲染**：画面与第 4 步一致，编译和全部资产验证再次通过。

最终同角度图检查结果：

- 共享 EVA 左手在画面左下第一人称位置抓住拉柄；
- 橙色 sleeve band、cobalt wrist lock、织物/橡胶材质由共享实现正确呈现；
- 前臂不再像旧替身那样占据过大画面面积，舱壁和深层竖井环境仍保持第 4 阶段状态；
- hero 同角度中前臂末端基本被画框裁掉；overview 诊断视角仍能看到共享资产自然结束的前臂截面，这不是 hero 构图问题，也不允许通过修改共享网格掩盖。

## Rec.709 指标

| 图像 | mean | p10 | p90 | std |
|---|---:|---:|---:|---:|
| reference | 0.2466 | 0.0506 | 0.4669 | 0.1855 |
| 最终共享手接入渲染 | 0.2629 | 0.0497 | 0.5654 | 0.1960 |

指标比第 4 阶段略亮、对比略高，主要因为共享手套织物在前景占比和亮度高于旧替身；这不是深层竖井环境变亮。整图指标仍不能作为手部接触验收依据。

最终视口日志：

| 元素 | viewport x | viewport y | z |
|---|---:|---:|---:|
| handle | 0.238 | 0.289 | 0.995 |
| eva_glove | 0.145 | 0.254 | 0.960 |

## 剩余限制

- 共享左手是固定姿势资产；本场景未也不得调整手指姿势。接触正确性依赖共享手型、42 mm 套筒中心线和整手刚体朝向的几何匹配。
- Overview 诊断视角会暴露前臂截面；要彻底隐藏需要人体/袖管 continuation 或镜头构图约束，不能通过修改共享手网格解决。
- 本阶段没有继续推进第 4 阶段遗留的体积雾、服务墙 AO/shadow readability 或高光再分配；这些仍是后续环境任务。
- 旧程序化手套网格实现已删除，但 Scene 04 材质库中仍有个别早期通用纹理生成工具；它们不再驱动任何手套网格，后续可在材质管线重构时一并清理。

## 验收结论

本检查点完成了共享 EVA 左手在 Scene 04 的实际接线、固定提交 staging、旧场景私有手套移除、拉柄 42 mm 接触套筒适配和最终渲染验证。它满足当前跨场景统一手部依赖要求；剩余问题应进入共享手/身体 continuation 或后续环境 lookdev，而不是在 Scene 04 内重新制作手套。
