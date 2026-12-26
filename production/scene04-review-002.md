# Scene 04 检查点审查 002 — Data Core Recovery（第 2 阶段精修）

- 日期：2026-12-26
- 分支：`modeling/scene-04-data-core`（基于第 1 阶段提交 `966ebb7`）
- 参考图：`references/04-Data-Core-Recovery.png`（`1672 × 941`）
- Sculta 严格校验：`tools/validate_sculta_assets.sh` — **36/36 项资产全部通过（`WT=ok`、`NM=0`）**
- Unity 可重复验证命令：`tools/unity-validation/run_reference04_same_angle.sh`
- 最终 Unity 退出码：`0`（Unity `6000.6.0f1`，glTFast `6.22.0`，URP `17.6.0`）
- 最终输出（均位于 gitignored 的 `build/unity-validation/screenshots/` 下）：
  - `reference04_same_angle.png`（`1600 × 900`）
  - `reference04_detail_cartridge.png`（`1600 × 900`）
  - `reference04_overview.png`（`1600 × 900`）

## 作用域与仓库边界确认

- **未修改** `production/continuation.md`。
- **未修改** `tools/unity-validation/create_project.sh`、`tools/unity-validation/Editor/ValidationRunner.cs`、`tools/unity-validation/Editor/ValidationScenes.cs`。
- **未修改** `production/scene04-review-001.md`（完整保留第 1 阶段基线记录）。
- **未编辑** `build/unity-validation/DeepOrbitValidation/` 下任何生成副本。
- 所有硬表面几何均仅使用 Sculta 制作（无 Blender）；未投影参考图；未调用 Unity 的 `Mathf.SmoothStep`（使用显式 `GlslSmoothStep`）。

## 第 2 阶段 Sculta 几何精修与 GLB/Lint 指标

指标采集自最终 `tools/validate_sculta_assets.sh` 后的 `python3 tools/inspect_sculta_glb.py` 与 `build/sculta/*.log`：

| 资产 | 状态 | Parts | Insts | GLB 节点 | 网格节点 | Meshes | 材质 | glTF 尺寸 X×Y×Z (m) | 严格 `WT/NM` | `PART_INTERSECTION` | `FLOATING_SHELL` | `GRAZING_GAP` | 其他 Lint |
|---|---|---:|---:|---:|---:|---:|---:|---|---|---:|---:|---:|---:|
| `data_core_rack` | 精修 | 48 | 342 | 408 | 390 | 76 | 55 | `0.920 × 1.550 × 1.256` | `ok / 0` | 500 | 2 | **0** | 0 |
| `avionics_bay_bulkhead` | 精修 | 36 | 153 | 199 | 189 | 40 | 27 | `2.560 × 2.500 × 2.899` | `ok / 0` | 677 | **0** | **0** | `EXTREME_ASPECT` 3 |
| `machinery_shaft_spool_deck` | 未改 | 18 | 74 | 98 | 92 | 26 | 18 | `13.700 × 4.244 × 9.459` | `ok / 0` | 139 | 5 | 0 | `THIN_WALL` 1, `EXTREME_ASPECT` 1 |
| `scene04_floating_hardware` | 未改 | 19 | 14 | 42 | 33 | 21 | 11 | `0.596 × 0.196 × 0.036` | `ok / 0` | 26 | 0 | 0 | 0 |

### 关键几何修复

1. **`assets/sculta/data_core_rack.sculta`：**
   - **彻底修复导轨槽洋红错误色块（关键缺陷）：** 原先作为 `union([...])` 中间变量的 `slide_rail_lower_left` 与 `slide_rail_lower_right` 未加 `_` 前缀，导致 Sculta 将二者作为独立未赋材质节点（`mats= ['NONE']`）导出并与 `slide_rails_lower` 重叠，在 Unity/glTFast 中渲染为刺眼的洋红色错误着色器条纹。改为 `_slide_rail_lower_left` / `_slide_rail_lower_right` 后，导轨槽内恢复为干净的机加工钢质滑轨、减重槽与滚柱保持架（`parts` 从 50 降为 48）。
   - **平滑铜热管弯头与法兰套环：** `heat_pipe_front`、`heat_pipe_side`、`heat_pipe_lower` 提升至 `segs=16` 并增加 `heat_pipe_shoulder_collars`，使前端三根铜管更紧实贴合肩部端口。
   - **PCB 内腔围框与盖板贴合：** 新增深色 `pcb_cavity_curb`（高 `0.027 m`），`top_cover`（厚 `0.018 m`）抬升至 `core_top_z + 0.0275`，与芯片引脚保持约 `3.5 mm` 光学间隙，消除此前的 42 条 `GRAZING_GAP` 警告；下压 `cover_retaining_frame` 与 `cover_screws` 紧压盖板倒角边缘，无悬空感。
2. **`assets/sculta/avionics_bay_bulkhead.sculta`：**
   - **消除 `GRAZING_GAP`：** 将 `identity_band_plate` 调至 `front_y - 0.018`、厚 `0.046 m`，与主体墙体实现可靠贴合（`GRAZING_GAP=0`）。
   - **加密百叶通风窗与新增接线盒：** 左侧、上方、右侧通风窗均加密为更深邃的百叶/格栅组合（左 12 片斜百叶 + 9 根横筋，上 9 根防护杆，右 9 片斜百叶），背衬压暗至 `(0.010, 0.012, 0.014)`；新增右上 `upper_junction_box`。
   - **悬链电缆束升级：** 将 3 根折线电缆替换为 5 根 11 点平滑悬链线电缆（`segs=14`，半径 `0.009–0.019 m`）及顶部 `cable_top_collars`。
   - **修复悬空空心检修框（关键缺陷）：** 第 7 轮发现 `aux_plate_frame` 原位置 `(0.92, 1.12)` 跨压在横竖板缝交叉口且内部中空。第 8 轮将其移入最右侧独立装甲板 `(1.26, 1.29, 0.52, 0.34)` 内居中位置 `(1.18, 1.29)`，补齐实心倒角 `aux_hatch_plate` 及配套 4 颗角栓，不再跨越任何板缝。

### Lint 警告与重复材质说明

- **所有 36 个资产均为 `WT=ok`、`NM=0`、`GRAZING_GAP=0`（本阶段修改的两个资产）。**
- `data_core_rack` 保留 2 条预期 `FLOATING_SHELL`（`cartridge_side_frame` 4 壳体、`cover_retaining_frame` 8 壳体，为同一静态零件下各自紧贴机匣/盖板的多个独立加强筋与压夹）；`PART_INTERSECTION=500` 为紧固件/散热片/滑轨轴承的预期结构咬合。
- `avionics_bay_bulkhead` 保留 3 条预期 `EXTREME_ASPECT`（`conduit_left` 50.0:1、`work_deck_grate_xbar` 110.0:1、`work_deck_grate_ybar` 54.4:1），符合细长管线与格栅钢条实际比例；`PART_INTERSECTION=677`。
- `inspect_sculta_glb.py` 报告的重复 glTF 材质名（退出码 1，不影响 Unity 导入）：
  - `data_core_rack.glb`：`cartridge_frame_dark`、`control_strip_dark`、`front_plate_paint`（共 3 组）；
  - `avionics_bay_bulkhead.glb`：`bulkhead_amber_lamp_lens`、`bulkhead_armor_ivory_dark`、`bulkhead_corner_dark_steel`、`vent_slat_steel`、`vent_surround_dark`（共 5 组）。

## Unity 渲染管线升级与诚实替代项说明

`tools/unity-validation/Editor/ReferenceFourSameAngleShot.cs` 在第 1 阶段基础上完成以下升级：

1. **贴图分辨率与质感升级：** `IvoryAlbedo`/`IvoryNormal`/`IvoryMetalGloss`/`OchreAlbedo`/`EvaSleeveAlbedo` 升至 `1024 × 1024`（增加重力油渍垂流、边角积垢、掉漆裸钢点与粗斜纹 Ripstop Nomex 织纹及双道缝线）；`Fabric`/`PouchCanvas`/`WristBlue` 升至 `512 × 512`；`CreateHeroPcbTextures` 升至 `1024 × 1792`（深海军蓝底板、更密青色微走线、6 组 QFP 芯片引脚、160 个金过孔与 60 颗琥珀金边缘灯珠）。
2. **蓝宝石烟熏透明盖板真介质化：** 移除原 `CoverDustGloss` 中误写 `RGB=42/255` 金属度导致的乳白高反光，改为纯电介质亚克力（`_Metallic = 0.0`、`alpha = 0.36`、`smoothness = 0.96`、`bumpScale = 0.04`、关闭 `_METALLICGLOSSMAP`），压低顶部蓝光散射并提升 PCB 自发光（`3.2×`），使深海军蓝电路板与暖金灯珠清晰透出。
3. **修复材质双重染色：** 移除 `SafetyOchrePaint`（导致 `GF-731`、`truss_column`、阳台护栏与拉手轭座偏锈橙）、`PaintedIvoryMetal`、`pouch_cordura_canvas` 的过深色双重相乘，并将 `BrushedCopper` 调为浅香槟青铜底色搭配中性暖光斜掠，消除铜鳍砖红色饱和失真。
4. **深化竖井背景层次：** 扩展为 19 个错落 `cable_spool`、11 段 `catwalk_bay`、3 座 `curved_balcony`、12 段 `truss_column`、9 组 `structural_rib` 以及 20 颗远景冷青/暖琥珀 `shaft_beacon_*` 信标点。
5. **无人机位置与光束清晰化：** `recovery_drone` 移至左侧开阔蓝雾井道 `(3.15, 1.58, -0.68)`、缩放 `0.96`，避免被舱壁转角遮挡，视口坐标 `(0.152, 0.686, z=3.995)`，双冷白头灯体积光束 `alpha = 0.068`。
6. **EVA 手臂与手套平滑重构：** 保持诚实的 Unity 程序化替代定位——移除第 7 轮突兀的方块式手背甲与方块指节垫，改用贴合手背曲线的扁平管状背垫与低轮廓扁球深灰皮革指节垫，配合双环带齿暗钴蓝腕锁与织物袖口暗部过渡。
7. **仍保留的诚实 Unity 原生替代项：** EVA 前臂/手腕锁环/手套；工具包帆布外壳（内插 4 件工具为 Sculta `scene04_floating_hardware.glb`）；舱壁与卡匣腐蚀喷漆贴花（`GF-731`、`AVIONICS-A4`、`DATA CORE BAY 02`、警告三角与条码）；烟熏蓝透明材质及高分 PCB 贴图；无人机加法混合体积光锥；井道深处封闭暗蓝墙面。

## 迭代记录（第 6 轮 → 第 9 轮）

| 轮次 | 主要修改 | 关键视觉观察与问题定位 |
|---|---|---|
| Pass 6（第 1 阶段基线） | 提交 `966ebb7` | 整体构图与曝光接近参考图（`mean=0.2521`），但舱口上方偏亮、手套指背偏球形、井道远景偏空、铜鳍偏橙红、电缆为折线。 |
| Pass 7 | 写入 Sculta 几何精修 + 贴图升级 + 方块 dorsal pad/knuckles + 无人机深移 | **视觉审查抓出 5 项严重缺陷：** ① 下滑轨槽内出现刺眼洋红条纹（查明 `slide_rail_lower_left/right` 未加 `_` 导致未赋材质节点重叠）；② `aux_plate_frame` 为空心线框且跨压板缝交叉口；③ 蓝盖板因 `_MetallicGlossMap` 误含金属度呈乳白不透；④ 手套方块背甲与指节垫突兀如积木；⑤ 无人机退得太靠舱壁转角且安全黄/帆布因双重相乘偏锈橙/近黑。 |
| Pass 8 | 全部根因修复（`_slide_rail_*`、`aux_hatch_plate` 实心内移、蓝玻璃纯电介质化、圆润背垫/指节垫、去双重染色、浅青铜铜鳍、无人机左移、微调漂浮螺栓） | **洋红条纹 100% 消失**，导轨槽与滚柱保持架锐利清晰；铜鳍呈现真实金属古铜光泽；蓝玻璃清晰透出深蓝 PCB 与灯珠；安全黄与实心检修盖板质感正确；但去除双重染色加上曝光偏高导致画面过亮（`mean=0.3453`, `p90=0.7231`）。 |
| Pass 9（最终） | 曝光收口至 `-0.48`、`contrast=11`、`saturation=4`，微调 `fgKey=0.36`、`Ivory`/`Ochre` 色彩系数、`light_bulkhead_amber_bar=0.30`、`light_pouch_fill=0.18`，略提 PCB 发光 `3.2×` 与无人机高度 `y=1.58` | 均值精确收敛至参考图（`mean=0.2493` vs `0.2466`，偏差 `+0.0027`），无过曝白斑，关键地标均在安全构图内。 |

## 客观亮度对比（Rec.709）

| 图像 | 分辨率 | 均值 Mean | p10 | p90 | 标准差 Std |
|---|---:|---:|---:|---:|---:|
| `references/04-Data-Core-Recovery.png` | `1672 × 941` | `0.2466` | `0.0506` | `0.4669` | `0.1855` |
| Pass 6（第 1 阶段基线） | `1600 × 900` | `0.2521` | `0.0179` | `0.5435` | `0.1995` |
| Pass 7（第 2 阶段初渲） | `1600 × 900` | `0.2274` | `0.0103` | `0.4938` | `0.1878` |
| Pass 8（修Bug后过亮） | `1600 × 900` | `0.3453` | `0.0112` | `0.7231` | `0.2646` |
| **Pass 9 最终（`reference04_same_angle.png`）** | `1600 × 900` | **`0.2493`** | **`0.0078`** | **`0.5538`** | **`0.2070`** |

## 最终视口地标坐标（Pass 9）

- `handle`: `(0.237, 0.300, z=1.031)`
- `copper_fins`: `(0.563, 0.392, z=1.283)`
- `blue_cover`: `(0.456, 0.500, z=1.385)`
- `drone`: `(0.152, 0.686, z=3.995)`
- `gf731_band`: `(0.888, 0.899, z=1.153)`
- `datacore_bay02`: `(0.823, 0.293, z=1.336)`
- `pouch`: `(0.942, 0.117, z=0.600)`
- `eva_glove`: `(0.148, 0.267, z=0.995)`

## 视觉结论与诚实剩余差距

第 9 轮在整体曝光（均值 `0.2493` vs `0.2466`）、硬表面锐度、暖冷对比、烟熏蓝盖板透视感、纯金属铜鳍光泽、无缺陷滑轨细节、悬链线电缆以及清晰的三组工业喷字标识上，较第 1 阶段基线有实质性跃升。

仍需诚实记录的剩余差距（距离最终影视级实机品质）：

1. **暗部底噪与高光动态范围：** `p10=0.0078` 低于参考图 `0.0506`（井道深处阴影与格栅暗面偏黑，缺乏间接反弹与体积雾散射），`p90=0.5538` 略高于参考图 `0.4669`（主要源于舱壁浅色装甲板与卡匣前脸局部受光）。
2. **EVA 手套解剖结构：** 当前已无方块穿帮，但本质仍是程序化放样管体与低轮廓球体垫，缺少真实宇航手套的指蹼褶皱、厚缝线、皮革折痕及蒙皮骨骼绑定。
3. **烟熏蓝盖板物理折射：** `URP/Lit` 透明混合仍无法模拟亚克力板（IOR 1.49）的真实厚度折射与多层内菲涅耳反射。
4. **无人机背景剪影干扰：** 无人机虽已完全避开舱壁转角，但其机身与前臂后方仍有黄色走廊栏杆穿过，剪影清晰度略逊于参考图中纯粹深蓝背景下的反差。
5. **舱壁微细节与烘培 AO：** 盒投影程序化贴图仍缺少基于 UV 的接缝 AO、边角掉漆遮罩与滑轨处油污渐变；`aux_hatch_plate` 位于画面最右缘被轻微裁切。
6. **工程收口项：** 两个修改资产的重复 glTF 材质名尚未合并；物理碰撞、抽拉运动学与 Windows 播放器最终验证仍属下游工作。
