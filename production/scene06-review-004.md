# Scene 06 review 004 — 第四阶段舱垫几何、体积光柱与阴影层级收敛（Pass 10–15）

- 日期：2026-12-26（分支 `modeling/scene-06-cryo-archive`，基于检查点 `04910bf`）
- 视觉目标：`references/06-Cryogenic-Archive.png`
- 本阶段修改的权威源码：
  - `assets/sculta/cryo_archive_pod.sculta`
  - `tools/unity-validation/Editor/ReferenceSixSameAngleShot.cs`
- 明确未修改：`create_project.sh`、`ValidationRunner.cs`、`production/continuation.md`、原有 33 个 `.sculta` 资产，以及 `build/unity-validation/DeepOrbitValidation/` 下的任何生成副本。
- 生成的验证产物（均在 gitignored 的 `build/` 下）：
  - `build/unity-validation/screenshots/reference06_same_angle.png`（`1600 × 900`，Pass 15 当前检查点）
  - `build/unity-validation/screenshots/reference06_pod_closeup.png`
  - `build/unity-validation/screenshots/reference06_flashlight_hand_closeup.png`
  - `build/unity-validation/screenshots/reference06_overview_elevated.png`
  - `build/unity-validation/screenshots/pass10_backup.png` … `pass14_backup.png`（迭代对比基准）
  - `build/unity-validation/logs/unity-reference06-same-angle.log`

## 一、Sculta 源码改动与严格校验

运行全量严格校验：

```bash
tools/validate_sculta_assets.sh
```

结果：全部 **39** 个 `.sculta` 主文件以 `exit 0` 通过；未发现 `WT=(bad|fail)` 或 `NM>0` 标记。未使用 Blender 或任何外部建模工具。

`cryo_archive_pod.sculta` 的关键变化：

- 英雄舱内饰垫基底网格从 `5 × 6` 加密到 `11 × 12`，`cushion_back` 当前严格输出为 `V=264`、`F=262`、`WT=ok`、`NM=0`。
- 新增单行参数函数 `cushion_surface_z(px, ps)`，在原横向弧度和纵向 soften 起伏上叠加低频菱形绗缝位移：
  - 周期约为 `x=0.16 m`、`s=0.34 m` 的双对角余弦乘积；
  - 最终振幅 `0.014 m`，足以在近景形成真实凹凸，但不穿透 48 mm 厚的内饰垫壳体。
- Sculta 语法记录：函数参数不能命名为 `x`（会与轴向标识冲突）；多行函数体在当前语法下无法解析局部参数，单行 `def` 形式可用。
- 现有 `PART_INTERSECTION` 警告仍集中在舱体导轨、铰链、内饰垫嵌入壳体、螺栓/装饰件贴合等刻意硬表面装配位置，与前几轮记录的容忍策略一致；没有新增 watertight/non-manifold 失败。

`cryo_archive_pod.glb` 当前导出统计：`nodes=107`、`mesh_nodes=98`、`meshes=44`、`primitives=45`、`materials=34`。`eva_flashlight_arm_proxy.glb` 保持 Pass 9 的精简统计：`nodes=24`、`mesh_nodes=20`、`meshes=16`、`primitives=16`、`materials=9`。

## 二、Unity Pass 10–15 Lookdev 改动

本阶段主要修改 `tools/unity-validation/Editor/ReferenceSixSameAngleShot.cs`，目标是修正 Pass 9 遗留的四个问题：地板偏湿混凝土、光柱过宽而不连续、舱盖过乳白、阴影死黑。

### 1. 地板、脚印与雾气

- 湿地板材质从高亮连续湿混凝土调整为更暗的工业金属板 + 间歇水膜：
  - albedo 基值降低；
  - 高频颗粒亮度差收窄，减少盐粒/混凝土斑点感；
  - 加入微弱面板接缝暗化与接缝粗糙度变化；
  - smoothness 更明显地随 wetness 从粗金属过渡到局部水面。
- 湿润赤脚轨迹整体向内/向右移动，前排脚印更贴近手电光池；脚印弯月面稍提亮，并加入极弱 emission，避免在暗金属地板上完全消失。
- 低地寒雾 alpha 降低、径向衰减放宽，并用 wisp 调制替代简单云层阈值：目标是破碎、分层的寒气，而不是均匀牛奶雾。

### 2. 舱盖霜花与透明中心

- 英雄舱盖中心雾度从 Pass 9 的乳白半透明板压低至更透明的冷灰玻璃。
- 厚霜更集中在边框与蕨叶状边缘；中心只保留低 alpha 薄雾。
- 闭合舱盖最大霜 alpha 也同步降低，让右/左排舱体不再都像实心塑料盖。

### 3. 手电、光柱与光池

- 前景手电 rig 轻微右移、前移并压向地面，瞄准点从偏左改为接近中心走廊。
- 主 spot 从宽角泛光收回：`spotAngle 46° → 38°`、`innerSpotAngle 20° → 12°`，range 与 floor bounce 同步收窄，避免整个前景地板都被均匀照亮。
- 双层 `DeepOrbit/VolumetricBeam` 锥壳变窄、变短，outer/inner 对比增强。
- 新增两条相机对齐的 additive tapered ribbon（外层宽软、内层窄亮）补足主视角中的连续锥形光柱；ribbon 使用程序化径向高斯/轴向衰减纹理，Pass 13 起放宽边缘羽化，避免硬剪纸边。
- 这不是物理体积渲染，而是验证构图用的混合锥壳 + billboard ribbon 近似；在近景诊断图中仍会造成局部过曝，需如实记录。

### 4. 手臂、袖管与材质

- 袖管 base color 略压暗，织纹 normal strength 从 `0.16` 降到 `0.08`，减少规则布纹/塑料感。
- 橙色识别带先从过亮橙红压暗，再在 Pass 14 回到更饱和的红橙，以接近参考图右下角的强识别色。
- 腕部断开环改为更深、更低金属度/光滑度的藏青蓝，减少玩具感。

### 5. 阴影层级与最终调色

- Pass 10 曾过度压暗 ambient 与钢材，导致画面 mean 降到 `0.1508`、`p10=0.0003`；Pass 14 将钢材和冷色 fill 部分恢复到中间值。
- Pass 15 不再继续盲目增加灯光，而是在 URP post volume 中降低全局 contrast（`11 → 4`）并添加轻微 `LiftGammaGain`：
  - neutral lift `w=0.006`；
  - neutral gamma `w=0.10`；
  - gain 不动。
- 结果：顶棚管线、右侧舱体边缘、地板金属纹理和远处门口层次变得可读；阴影不再死黑，画面整体比 Pass 14 明显更接近参考图的“黑但可见”工业空气感。

## 三、渲染与目视检查记录

Passes 10–15 均通过：

```bash
tools/unity-validation/run_reference06_same_angle.sh
```

最终 Pass 15 Unity `exit status: 0`。日志确认：

```text
Reference06 custom shader compiled cleanly: DeepOrbit/VolumetricBeam
Reference06 Pass 15 renders completed under build/unity-validation/screenshots
```

无 C# 编译错误、无 Shader 编译错误、无缺失材质/脚本错误。

最终四张输出均已目视检查：

- `reference06_same_angle.png`：主构图、右侧手臂、手电光池、门口暖色纵深、左右舱体排布均稳定；Pass 15 的顶棚与右排舱体可读性明显优于 Pass 14。
- `reference06_pod_closeup.png`：英雄舱菱形绗缝垫现在既有纹理也有真实几何起伏；霜化边缘、枕垫、双插头和约束带清晰。
- `reference06_flashlight_hand_closeup.png`：手电光束连续性增强，但近景光池仍偏爆；手套指节仍有分段圆珠感。
- `reference06_overview_elevated.png`：低雾层、湿地板反射、两侧舱体透视与暖色门口层次最接近参考图整体氛围。

## 四、客观亮度统计（Rec.709 PNG luminance）

| 图像 | mean | p10 | p90 | std |
|---|---:|---:|---:|---:|
| `references/06-Cryogenic-Archive.png` | `0.2106` | `0.0493` | `0.4364` | `0.1588` |
| Pass 9 | `0.1823` | `0.0034` | `0.5030` | `0.2080` |
| Pass 10 | `0.1508` | `0.0003` | `0.4304` | `0.1869` |
| Pass 11 | `0.1548` | `0.0003` | `0.4457` | `0.1900` |
| Pass 12 | `0.1559` | `0.0003` | `0.4511` | `0.1917` |
| Pass 13 | `0.1581` | `0.0003` | `0.4574` | `0.1963` |
| Pass 14 | `0.1598` | `0.0003` | `0.4584` | `0.1964` |
| Pass 15 | `0.2300` | `0.0866` | `0.5032` | `0.1774` |

解释：Pass 10–14 的 `p90` 已接近目标，但 `p10` 几乎纯黑，目视上顶棚和右侧舱体细节被压死。Pass 15 的 mean 与 `p10` 超过参考图，`p90` 仍偏高，说明它不是完全匹配的终点；不过 std 从 Pass 14 的 `0.1964` 降至 `0.1774`，明显更接近参考图 `0.1588`，并且实际目视的暗部可读性改善大于轻微整体偏亮的问题。

## 五、诚实剩余差距（下一步优先级）

1. **英雄舱占比与舱盖形状仍不完全匹配**：参考图中的 `CA-734` 更大、更近，透明舱盖是圆润气泡/弧面；当前舱盖仍偏平板化、角度化，英雄舱在画面左侧占比偏小。
2. **体积光仍是验证近似**：cone shell + camera-facing ribbon 在主视角可读，但近景诊断图会暴露平面/过曝问题；后续若要继续提高，应换成真正的 volumetric scattering 或更柔和的多平面交叉体积，而不是继续单纯加亮 ribbon。
3. **前景手套和手电近景仍不够自然**：手指黑段落像一串圆珠，手电尾部/指节比例仍偏硬；这是静态代理网格与材质共同造成的，不是单靠 lighting 能解决。
4. **地板颗粒仍偏密**：虽然已经不再像 Pass 9 的大片湿混凝土，但高频细点在主视角仍偏多；参考图更依赖大尺度水膜反射与门口橙色倒影。
5. **脚印仍不够清晰**：脚印现在位于光池附近且有弱弯月面亮度，但 reference 中湿脚印是明确的叙事中心；后续应专门调整 footprint spacing、尺寸和局部反射，而不是继续全局增亮。
6. **Pass 15 轻微偏亮**：mean `0.2300` 高于参考 `0.2106`，`p10=0.0866` 也高于 `0.0493`；如果继续调色，应只微调 gamma/lift，避免回到 Pass 14 的死黑。
7. **程序化替代仍需标注**：雾气、脚印、霜晶、菱纹法线、织纹、湿地板与体积光都属于 Unity validation lookdev 替代，不是最终游戏资产或完整渲染管线。


