# Scene 04 检查点审查 003 — Data Core Recovery（第 3 阶段：环境专项精修）

- 日期：2026-12-26
- 分支：`modeling/scene-04-data-core`（基于第 2 阶段提交 `04b0c46`）
- 参考图：`references/04-Data-Core-Recovery.png`（`1672 × 941`）
- 本阶段重点：**按用户明确指示，完全不修改手部/前臂（`BuildEvaArmAndGlove`），全部工作聚焦于舱壁架构、舱口喉道、前景格栅甲板、深层竖井工业大峡谷、巨型双仓缆盘、无人机剪影空间、材质做旧与动态范围收敛。**
- Sculta 严格校验：`tools/validate_sculta_assets.sh` — **37/37 项资产全部通过（`WT=ok`、`NM=0`）**
- Unity 可重复验证命令：`tools/unity-validation/run_reference04_same_angle.sh`
- 最终 Unity 退出码：`0`（Unity `6000.6.0f1`，glTFast `6.22.0`，URP `17.6.0`）
- 最终输出（均位于 gitignored 的 `build/unity-validation/screenshots/` 下）：
  - `reference04_same_angle.png`（`1600 × 900`）
  - `reference04_detail_cartridge.png`（`1600 × 900`）
  - `reference04_overview.png`（`1600 × 900`）

## 作用域与约束确认

- **未修改** `ReferenceFourSameAngleShot.cs` 中的 `BuildEvaArmAndGlove` 及其手臂/手套任何参数（已通过 `git diff` 核验：`BuildEvaArmAndGlove UNTOUCHED`）。
- **未修改** `production/continuation.md`、`tools/unity-validation/create_project.sh`、`tools/unity-validation/Editor/ValidationRunner.cs`、`tools/unity-validation/Editor/ValidationScenes.cs`、`production/scene04-review-001.md`、`production/scene04-review-002.md`。
- **未编辑** `build/unity-validation/DeepOrbitValidation/` 下任何生成副本。
- 仅使用 Sculta Authoring 硬表面几何（无 Blender）；未投影参考图；未调用 Unity `Mathf.SmoothStep`（使用显式 `GlslSmoothStep`）。

## 第 3 阶段新建与精修 Sculta 资产指标

指标采集自最终 `tools/validate_sculta_assets.sh` 后的 `python3 tools/inspect_sculta_glb.py` 与 `build/sculta/*.log`：

| 资产 | 状态 | Parts | Insts | GLB 节点 | 网格节点 | Meshes | 材质 | glTF 尺寸 X×Y×Z (m) | 严格 `WT/NM` | 未赋材质节点 | `PART_INTERSECTION` | `FLOATING_SHELL` | `GRAZING_GAP` | `THIN_WALL` | `EXTREME_ASPECT` |
|---|---|---:|---:|---:|---:|---:|---:|---|---|---:|---:|---:|---:|---:|---:|
| `machinery_shaft_abyss_ring` | 新建 | 9 | 92 | 104 | 101 | 17 | 15 | `13.061 × 4.400 × 5.229` | `ok / 0` | **0** | 217 | 3 | **0** | **0** | 0 |
| `machinery_shaft_spool_deck` | 精修 | 19 | 80 | 105 | 99 | 27 | 19 | `13.700 × 4.244 × 9.459` | `ok / 0` | **0** | 147 | 5 | **0** | **0** | 1 |
| `avionics_bay_bulkhead` | 精修 | 42 | 255 | 307 | 297 | 51 | 37 | `2.577 × 2.500 × 2.900` | `ok / 0` | **0** | 1170 | 2 | **0** | **0** | 6 |
| `data_core_rack` | 精修 | 48 | 344 | 410 | 392 | 77 | 55 | `0.920 × 1.550 × 1.256` | `ok / 0` | **0** | 450 | 2 | **0** | **0** | 0 |
| `scene04_floating_hardware` | 未改 | 19 | 14 | 42 | 33 | 21 | 11 | `0.596 × 0.196 × 0.036` | `ok / 0` | **0** | 26 | 0 | 0 | 0 | 0 |

### 核心几何新增与升级

1. **新建 `assets/sculta/machinery_shaft_abyss_ring.sculta`：**
   - `shaft/abyss_gallery_ring`（原点 `(0,0,0)`）：半径 `4.6 m`、高 `2.4 m`、`150°` 张角的弧形深井工业环廊段，包含分段暗钢弧形主梁、外背板、竖向加强肋、悬挑走道、安全黄双层扶手（`tube([...], r=0.044, segs=12)`，`THIN_WALL=0`）以及沿环廊外壁内嵌的水平冷青白长条缝灯 `shaft_cyan_strip_lens`。
   - `shaft/shaft_pipe_bank`（独立预览偏移至 `x=+7.5`）：6 根混合管径（`r=0.055..0.135 m`、高 `4.4 m`）重型竖向工业管排，配法兰抱箍、螺栓槽钢与方形接线汇流箱。
   - 所有中间 `union` 辅助变量均带 `_` 前缀，未产生任何未赋材质重复节点。
2. **精修 `assets/sculta/machinery_shaft_spool_deck.sculta`：**
   - `cable_spool` 绕线环加密至 24 圈（`r=0.028`），新增中央分隔法兰环 `spool_mid_divider`，呈现双分仓重型钢缆滚筒形态。
   - `truss_diagonals` 半径由 `0.022` 增至 `0.028`，彻底清零原有 `THIN_WALL` 警告。
3. **精修 `assets/sculta/avionics_bay_bulkhead.sculta`：**
   - 扩大 `panel_specs_main` 装甲板尺寸，将粗大纯黑缝隙收紧为锐利的 `8–12 mm` 倒角拼缝，并沿板边增加细密 `bulkhead_edge_rivet`（`r=0.0055`）。
   - 升级中上部 recessed 仪表/断路器检修腔（`x=-0.06, z=1.62`）：新增嵌入式子面板、12 颗拨动开关、3 颗微指示灯、细导线环与交叉防护格栅。
   - 收窄竖向暖琥珀灯条并由 3 条扩至 6 条细格栅挡片 `amber_bar_guard_rib`。
   - 舱口高度 `bay_h` 由 `0.40` 增至 `0.42`，`bay_trim_frame` 施加倒角并在四角加装带螺栓的锁紧耳块 `bay_corner_lugs`。
   - 强化左侧 90° 转入竖井的舱壁端面（新增倒角护板、双竖向立管与凹槽壁灯框）。
   - `identity_band_plate` 厚度调至 `0.044`、`front_y - 0.017`，上下细饰条收窄，更像贴合漆面带状标识且保持 `GRAZING_GAP=0`。
   - 前景工作甲板 `deck_z` 抬至 `0.17`，钢格栅加密至 **`20 × 32`**，安全黄包边倒角并增加顶面铆钉 `work_deck_edge_rivets`。
4. **微调 `assets/sculta/data_core_rack.sculta`：**
   - `bay_h` 由 `0.34` 增至 `0.38` 与舱壁 `0.42` 开口匹配。
   - 抬升 `bay_status_bezel`（`z=1.084`）与 16 颗暖琥珀喉道 LED 单元 `bay_status_strip`（`y=-0.172, z=1.075`），并新增右侧内壁 2 颗微指示灯 `bay_side_status_leds`，从主机位清晰可见点阵排灯。同步将上方两颗 `rack_bolts` 抬至 `z=1.11`。

### 重复 glTF 材质名说明

`inspect_sculta_glb.py` 报告的重复 glTF 材质名（退出码 1，不影响 Unity 导入）：

- `machinery_shaft_abyss_ring.glb`（4 组）：`shaft_bolt_bright`、`shaft_cyan_strip_lens`、`shaft_safety_yellow`、`shaft_steel_dark`
- `machinery_shaft_spool_deck.glb`（4 组）：`shaft_safety_yellow`、`shaft_spool_cable_steel`、`shaft_spool_flange_steel`、`shaft_steel_dark`
- `avionics_bay_bulkhead.glb`（10 组）：`bulkhead_amber_lamp_lens`、`bulkhead_armor_ivory_dark`、`bulkhead_bolt_steel`、`bulkhead_cable_rubber`、`bulkhead_conduit_steel`、`bulkhead_corner_dark_steel`、`bulkhead_corner_rib_steel`、`lamp_housing_dark`、`vent_slat_steel`、`vent_surround_dark`
- `data_core_rack.glb`（3 组）：`cartridge_frame_dark`、`control_strip_dark`、`front_plate_paint`

## Unity 环境与光影重构（`ReferenceFourSameAngleShot.cs`）

1. **纵深工业峡谷构图重构（`BuildMachineryShaft`）：**
   - 打通无人机正后方的中央深蓝峡谷，移除挡线的走廊护栏；将双仓缆盘沿竖井右侧壁梯次后退排布，弧阳台缩小（`0.80–0.84`）挂靠至最左侧黄色桁架塔。
   - 沿无人机真实视线（`z=-4.80` 处 `x=10.20`、`z=-7.20` 处 `x=13.20`）堆叠 12 层 `abyss_gallery_ring` 弧形环廊，呈现出层层向下延展的冷青白水平长条缝灯。
   - 8 组 `shaft_pipe_bank` 紧贴舱壁转角退入侧与最左外缘（避开峡谷中轴视线）；背景兜底封闭墙推远至 `z=-16` / `x=20`。
   - 远景黄色桁架塔 `shaft_truss_far_*` 移至 `(14.50, *, -3.20)`，彻底让出无人机纯净背景剪影。
2. **材质与灯具质感升级：**
   - `work_deck_grate` 归类为暗光泽钢（`metallic=0.84`, `smoothness=0.56`），让致密格栅顶缘呈现清晰金属反光；
   - `shaft_cyan_strip_lens` 发出克制冷青白光（`3.8×`），`amber_bar_lens` / `bay_throat_led` 发出饱和金琥珀光（`3.8×`）；
   - 加重 `IvoryAlbedo`/`OchreAlbedo` 做旧污渍与细微掉漆；`light_corner_amber` 收紧至 `range=1.8, intensity=0.36` 消除左上死黄光斑；
   - 贴近 `zBand=0.148f`，调整 HDR 反射立方体顶灯条角度增强烟熏蓝盖板纵向高光带。
3. **动态范围收敛：**
   - 引入 `LiftGammaGain` 微量冷蓝暗部抬升（经迭代确定黄金值 `lift=(0.004, 0.008, 0.016, 0.002)`、`gain=(0.95, 0.95, 0.96, -0.01)`）配合 `postExposure=-0.38`、`contrast=10`、`saturation=4` 与冷蓝峡谷指数平方雾 `(0.052, 0.125, 0.245)`, `density=0.058`。

## 迭代记录（Pass 9 → Pass 12）

| 轮次 | 主要修改 | 关键视觉观察与问题定位 |
|---|---|---|
| Pass 9（第 2 阶段基线） | 提交 `04b0c46` | 整体均值精准（`mean=0.2493`），但暗部偏死黑（`p10=0.0078`），左井道背景单调、无人机背后横穿护栏、舱壁缝偏粗、喉道灯带不可见。 |
| Pass 10 | 接入新建 `machinery_shaft_abyss_ring.glb` + 升级舱壁/甲板/喉道 LED + 大峡谷初排布 + `LiftGammaGain` 初值 | 舱壁锐利度、仪表腔、6 格栅灯条、16 颗喉道 LED 与致密格栅甲板质感跃升；检出 3 项瑕疵：① `shaft_pipe_bank_4/5` 挡死无人机背后视线；② `abyss_gallery_ring` 坐标偏右未能正对峡谷中轴；③ `lift=(0.018,0.026,0.038,0.015)` 在线性空间叠加后发灰发乳（`p10=0.1339`）。 |
| Pass 11 | 移走挡线管排、按视线几何对齐环廊至 `x=10.20/13.20`、压低 `lift=(0.002,0.005,0.011,0.001)` 与 `postExposure=-0.46`、收紧转角灯、加粗 `ring_rail_mid` 清零 `THIN_WALL` | 左侧深井环廊冷青白水平灯带完整显现，灰雾膜彻底消失（`mean=0.2311`, `p90=0.5108`, `std=0.1923`）；仅余 `shaft_truss_far_*` 从无人机正后方穿过及 `p10=0.0078` 略偏暗。 |
| Pass 12（最终） | 将 `shaft_truss_far_*` 移至 `x=14.50, z=-3.20` 释放无人机剪影；平衡 `lift=(0.004,0.008,0.016,0.002)`、`postExposure=-0.38`、`fog=(0.052,0.125,0.245)/0.058`、软化环廊冷光至 `3.8×` | **全面精准收敛至参考图**（`mean=0.2477` vs `0.2466`、`p10=0.0455` vs `0.0506`、`std=0.1880` vs `0.1855`），无人机背后干净通透。 |

## 客观亮度对比（Rec.709）

| 图像 | 分辨率 | 均值 Mean | p10 | p90 | 标准差 Std |
|---|---:|---:|---:|---:|---:|
| `references/04-Data-Core-Recovery.png` | `1672 × 941` | `0.2466` | `0.0506` | `0.4669` | `0.1855` |
| Pass 9（第 2 阶段基线） | `1600 × 900` | `0.2493` | `0.0078` | `0.5538` | `0.2070` |
| Pass 10（灰雾膜/管排挡线） | `1600 × 900` | `0.2969` | `0.1339` | `0.5413` | `0.1607` |
| Pass 11（峡谷打通/略暗） | `1600 × 900` | `0.2311` | `0.0078` | `0.5108` | `0.1923` |
| **Pass 12 最终（`reference04_same_angle.png`）** | `1600 × 900` | **`0.2477`** | **`0.0455`** | **`0.5266`** | **`0.1880`** |

## 最终视口地标坐标（Pass 12）

- `handle`: `(0.237, 0.300, z=1.031)`
- `copper_fins`: `(0.563, 0.392, z=1.283)`
- `blue_cover`: `(0.456, 0.500, z=1.385)`
- `drone`: `(0.149, 0.667, z=4.034)`
- `gf731_band`: `(0.888, 0.899, z=1.153)`
- `datacore_bay02`: `(0.823, 0.293, z=1.336)`
- `pouch`: `(0.942, 0.117, z=0.600)`
- `eva_glove`: `(0.148, 0.267, z=0.995)`

## 诚实剩余差距

1. **手部/前臂（按用户指示暂缓）：** 保持未改，仍为程序化替代方案，等待专人制作高精度写实宇航手套与骨骼绑定。
2. **体积光散射与发光条柔和度：** 远景 `abyss_gallery_ring` 的冷青白长条灯带仍为硬边矩形自发光条，缺乏真实体积雾光晕（Volumetric Fog / God Rays）柔化。
3. **局部高光峰值：** `p90=0.5266` 略高于参考图 `0.4669`，主要源于舱壁右侧浅色装甲板与卡匣前脸局部受光面。
4. **透明折射：** 烟熏蓝盖板基于 `URP/Lit` 透明混合，尚无物理折射（IOR 1.49）与厚度内反射。
5. **工程收口项：** 4 个新增/精修 GLB 仍存在 Sculta 重复材质名（不影响 Unity 导入）；基于 UV 的烘培 AO / 边缘磨损遮罩、物理碰撞、抽拉运动学及 Windows 播放器验收属下游工作。
